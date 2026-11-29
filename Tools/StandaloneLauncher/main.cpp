#include <orbis/SystemService.h>
#include <orbis/libkernel.h>

#include <stddef.h>
#include <string.h>

namespace {
constexpr const char* kDefaultProfile = "profile=epic-port-bundled";
constexpr size_t kMaxArguments = 32;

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

size_t build_runtime_arguments(int argc, char* const argv[], const char* output[kMaxArguments + 1])
{
    bool hasRuntimeArgument = false;
    size_t count = 0;
    for (int i = 0; argv && i < argc; ++i)
        hasRuntimeArgument |= is_runtime_argument(argv[i]);

    if (!hasRuntimeArgument) {
        output[count++] = kDefaultProfile;
    } else {
        for (int i = 0; argv && i < argc; ++i) {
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

    const char* runtimeArguments[kMaxArguments + 1]{};
    const size_t count = build_runtime_arguments(argc, argv, runtimeArguments);
    if (count > kMaxArguments) {
        sceKernelDebugOutText(0, "[ABEP] runtime argument list rejected\n");
        return 1;
    }

    sceKernelDebugOutText(0, "[ABEP] handing off to /app0/orbiswin_runtime.elf\n");
    const int32_t result = sceSystemServiceLoadExec("/app0/orbiswin_runtime.elf", runtimeArguments);

    sceKernelDebugOutText(0, "[ABEP] LoadExec returned 0x%08x (%d)\n",
                          static_cast<unsigned int>(result), static_cast<int>(result));
    return result;
}
