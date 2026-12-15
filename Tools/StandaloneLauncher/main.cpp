#include <orbis/SystemService.h>
#include <orbis/libkernel.h>

#include <dirent.h>
#include <fcntl.h>
#include <stddef.h>
#include <stdio.h>
#include <string.h>
#include <sys/stat.h>
#include <unistd.h>

namespace {
constexpr const char* kDefaultProfile = "profile=epic-port-bundled";
constexpr size_t kMaxArguments = 32;

// The Wine prefix ships inside the package because the console cannot build one.
// It is unpacked once, then the console's own copy is used and never overwritten.
constexpr const char* kPrefixSource = "/app0/prefix";
constexpr const char* kPrefixStaging = "/data/prospero-win/prefixes/.epic-port-lab.tmp";
constexpr const char* kPrefixTarget = "/data/prospero-win/prefixes/epic-port-lab";
constexpr const char* kPrefixMarker = "/data/prospero-win/prefixes/epic-port-lab/.abep-bundled";
// A real Wine prefix always has its registry; an empty directory does not.
constexpr const char* kPrefixRegistry = "/data/prospero-win/prefixes/epic-port-lab/system.reg";
constexpr const char* kPrefixVersion = "epic-port-lab-29";
constexpr const char* kProfileSource = "/app0/profiles/epic-port-bundled.profile";
constexpr const char* kProfileDirectory = "/data/prospero-win/profiles";
constexpr const char* kProfileTarget = "/data/prospero-win/profiles/epic-port-bundled.profile";
// Absent in the setup package, which only unpacks state for the game package.
constexpr const char* kRuntime = "/app0/orbiswin_runtime.elf";
constexpr size_t kMaxPath = 900;
constexpr size_t kCopyBuffer = 64 * 1024;

bool is_runtime_argument(const char* value)
{
    static const char* const keys[] = { "profile=", "path=", "launcher=", "cycle=", "chain=" };
    if (!value)
        return false;
    for (const char* key : keys)
        if (strncmp(value, key, strlen(key)) == 0)
            return true;
    return false;
}

bool join_path(char* output, size_t size, const char* parent, const char* name)
{
    const size_t parentLength = strlen(parent);
    const size_t nameLength = strlen(name);
    if (parentLength + nameLength + 2 > size)
        return false;
    memcpy(output, parent, parentLength);
    output[parentLength] = '/';
    memcpy(output + parentLength + 1, name, nameLength);
    output[parentLength + 1 + nameLength] = 0;
    return true;
}

bool ensure_directory(const char* path)
{
    char buffer[kMaxPath];
    const size_t length = strlen(path);
    if (length == 0 || length >= sizeof(buffer))
        return false;
    memcpy(buffer, path, length + 1);
    for (size_t i = 1; i <= length; ++i) {
        if (buffer[i] != '/' && buffer[i] != 0)
            continue;
        const char saved = buffer[i];
        buffer[i] = 0;
        if (mkdir(buffer, 0777) != 0) {
            struct stat info {};
            if (stat(buffer, &info) != 0 || !S_ISDIR(info.st_mode))
                return false;
        }
        buffer[i] = saved;
    }
    return true;
}

bool copy_file(const char* from, const char* to)
{
    const int input = open(from, O_RDONLY, 0);
    if (input < 0)
        return false;
    const int output = open(to, O_WRONLY | O_CREAT | O_TRUNC, 0777);
    if (output < 0) {
        close(input);
        return false;
    }
    char buffer[kCopyBuffer];
    bool ok = true;
    for (;;) {
        const ssize_t got = read(input, buffer, sizeof(buffer));
        if (got < 0) {
            ok = false;
            break;
        }
        if (got == 0)
            break;
        ssize_t done = 0;
        while (done < got) {
            const ssize_t step = write(output, buffer + done, static_cast<size_t>(got - done));
            if (step <= 0) {
                ok = false;
                break;
            }
            done += step;
        }
        if (!ok)
            break;
    }
    close(input);
    return close(output) == 0 && ok;
}

bool copy_tree(const char* from, const char* to, int* files)
{
    DIR* directory = opendir(from);
    if (!directory)
        return false;
    bool ok = true;
    for (dirent* entry = readdir(directory); entry; entry = readdir(directory)) {
        if (strcmp(entry->d_name, ".") == 0 || strcmp(entry->d_name, "..") == 0)
            continue;
        char source[kMaxPath];
        char target[kMaxPath];
        if (!join_path(source, sizeof(source), from, entry->d_name) ||
            !join_path(target, sizeof(target), to, entry->d_name)) {
            ok = false;
            break;
        }
        struct stat info {};
        // lstat: a symlink to a parent directory must not be followed into a loop.
        if (lstat(source, &info) != 0) {
            ok = false;
            break;
        }
        if (S_ISDIR(info.st_mode)) {
            if (!ensure_directory(target) || !copy_tree(source, target, files)) {
                ok = false;
                break;
            }
            continue;
        }
        if (!copy_file(source, target)) {
            ok = false;
            break;
        }
        ++*files;
    }
    closedir(directory);
    return ok;
}

bool file_exists(const char* path)
{
    struct stat info {};
    return stat(path, &info) == 0;
}

// Only called for the private staging tree. Unlink symlinks without following them.
bool remove_staging_tree(const char* path)
{
    struct stat info {};
    if (lstat(path, &info) != 0)
        return false;
    if (!S_ISDIR(info.st_mode))
        return unlink(path) == 0;
    DIR* directory = opendir(path);
    if (!directory)
        return false;
    bool ok = true;
    for (dirent* entry = readdir(directory); entry; entry = readdir(directory)) {
        if (strcmp(entry->d_name, ".") == 0 || strcmp(entry->d_name, "..") == 0)
            continue;
        char child[kMaxPath];
        if (!join_path(child, sizeof(child), path, entry->d_name) || !remove_staging_tree(child))
            ok = false;
    }
    closedir(directory);
    return ok && rmdir(path) == 0;
}

// Unpack into a sibling directory and rename at the end: an interrupted first launch
// leaves only the staging copy, never a half-written prefix that would look complete.
bool materialize_prefix()
{
    if (file_exists(kPrefixMarker) || file_exists(kPrefixRegistry)) {
        sceKernelDebugOutText(0, "[ABEP] existing Wine prefix found, left untouched\n");
        return true;
    }
    if (file_exists(kPrefixTarget)) {
        sceKernelDebugOutText(0, "[ABEP] prefix directory exists but is incomplete, not overwriting it\n");
        return false;
    }
    struct stat info {};
    if (stat(kPrefixSource, &info) != 0 || !S_ISDIR(info.st_mode)) {
        sceKernelDebugOutText(0, "[ABEP] no bundled prefix in /app0, nothing to unpack\n");
        return false;
    }

    sceKernelDebugOutText(0, "[ABEP] first run: unpacking the bundled Wine prefix\n");
    if (lstat(kPrefixStaging, &info) == 0 && !remove_staging_tree(kPrefixStaging)) {
        sceKernelDebugOutText(0, "[ABEP] cannot clean the interrupted prefix staging directory\n");
        return false;
    }
    if (!ensure_directory("/data/prospero-win/prefixes") || mkdir(kPrefixStaging, 0777) != 0) {
        sceKernelDebugOutText(0, "[ABEP] cannot create the prefix directory\n");
        return false;
    }

    int files = 0;
    if (!copy_tree(kPrefixSource, kPrefixStaging, &files) || rename(kPrefixStaging, kPrefixTarget) != 0) {
        if (!remove_staging_tree(kPrefixStaging))
            sceKernelDebugOutText(0, "[ABEP] prefix staging cleanup failed\n");
        sceKernelDebugOutText(0, "[ABEP] prefix unpack failed, the next launch retries\n");
        return false;
    }

    const int marker = open(kPrefixMarker, O_WRONLY | O_CREAT | O_TRUNC, 0777);
    if (marker >= 0) {
        write(marker, kPrefixVersion, strlen(kPrefixVersion));
        close(marker);
    }
    // sceKernelDebugOutText writes its text verbatim; format here instead of passing %d.
    char unpacked[96];
    snprintf(unpacked, sizeof(unpacked), "[ABEP] prefix unpacked, files copied: %d\n", files);
    sceKernelDebugOutText(0, unpacked);
    return true;
}

// Same reasoning for the profile: the runtime only reads it from the library directory.
bool materialize_profile()
{
    FILE* bundled = fopen(kProfileSource, "rb");
    if (!bundled)
        return false;
    FILE* installed = fopen(kProfileTarget, "rb");
    bool identical = false;
    if (installed) {
        int a, b;
        do {
            a = fgetc(bundled);
            b = fgetc(installed);
        } while (a == b && a != EOF);
        identical = a == EOF && b == EOF && !ferror(bundled) && !ferror(installed);
        fclose(installed);
    }
    fclose(bundled);
    if (identical)
        return true;
    struct stat info {};
    if (stat(kProfileSource, &info) != 0 || !S_ISREG(info.st_mode))
        return false;
    if (!ensure_directory(kProfileDirectory))
        return false;
    char staging[kMaxPath];
    snprintf(staging, sizeof(staging), "%s.%d.tmp", kProfileTarget, (int)getpid());
    if (!copy_file(kProfileSource, staging) || rename(staging, kProfileTarget) != 0) {
        unlink(staging);
        sceKernelDebugOutText(0, "[ABEP] cannot install the bundled profile\n");
        return false;
    }
    sceKernelDebugOutText(0, "[ABEP] bundled profile installed\n");
    return true;
}

// The shell's synthetic home-button event crashed SceShellUI on the test console.
// Request application termination through SystemService and wait if it returns.
[[noreturn]] void return_to_shell()
{
    sceKernelDebugOutText(0, "[ABEP] requesting application exit through SystemService\n");
    const int32_t result = sceSystemServiceLoadExec("exit", nullptr);
    char failed[128];
    snprintf(failed, sizeof(failed), "[ABEP] exit request returned 0x%08x (%d); close the application from the PS menu\n",
             static_cast<unsigned int>(result), static_cast<int>(result));
    sceKernelDebugOutText(0, failed);
    for (;;)
        sceKernelUsleep(1000000);
}

size_t build_runtime_arguments(int argc, char* const argv[], const char* output[kMaxArguments + 1])
{
    bool hasRuntimeArgument = false;
    size_t count = 0;
    // argv[0] is this launcher; the runtime's argv must carry only its own keys.
    for (int i = 1; argv && i < argc; ++i)
        hasRuntimeArgument |= is_runtime_argument(argv[i]);

    if (!hasRuntimeArgument) {
        output[count++] = kDefaultProfile;
    } else {
        for (int i = 1; argv && i < argc; ++i) {
            if (!argv[i] || !argv[i][0])
                continue;
            if (count == kMaxArguments)
                return kMaxArguments + 1;
            output[count++] = argv[i];
        }
    }

    output[count] = nullptr;
    return count;
}
} // namespace

int main(int argc, char* argv[])
{
    sceKernelDebugOutText(0, "[ABEP] one-pkg bootstrap entered\n");

    const bool profileReady = materialize_profile();
    const bool prefixReady = materialize_prefix();

    if (!file_exists(kRuntime)) {
        sceKernelDebugOutText(0, profileReady && prefixReady
                                     ? "[ABEP] setup complete: no runtime in this package\n"
                                     : "[ABEP] setup incomplete: profile or prefix missing, see the lines above\n");
        return_to_shell();
    }

    if (!profileReady) {
        sceKernelDebugOutText(0, "[ABEP] runtime profile is missing, cannot start the game\n");
        return_to_shell();
    }

    const char* runtimeArguments[kMaxArguments + 1]{};
    const size_t count = build_runtime_arguments(argc, argv, runtimeArguments);
    if (count > kMaxArguments) {
        sceKernelDebugOutText(0, "[ABEP] runtime argument list rejected\n");
        return_to_shell();
    }

    sceKernelDebugOutText(0, "[ABEP] handing off to /app0/orbiswin_runtime.elf\n");
    const int32_t result = sceSystemServiceLoadExec(kRuntime, runtimeArguments);

    char failed[96];
    snprintf(failed, sizeof(failed), "[ABEP] LoadExec returned 0x%08x (%d)\n",
             static_cast<unsigned int>(result), static_cast<int>(result));
    sceKernelDebugOutText(0, failed);
    return_to_shell();
}
