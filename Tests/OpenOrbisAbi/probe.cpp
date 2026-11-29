// Cross-compilation/link probe only. This program is never run or packaged.
#include <cstdint>
#include <cstdio>
#include <string>
#include <vector>
#include <orbis/Pad.h>

static_assert(sizeof(void*) == 8, "PS4 requires 64-bit pointers");
static_assert(sizeof(long) == 8, "The target must use the LP64 ABI");
static_assert(sizeof(std::uint32_t) == 4, "32-bit integer ABI mismatch");

int main()
{
    OrbisPadData pad{};
    std::vector<std::uint32_t> values{1, 2, 3};
    std::string label("EpicPort toolchain ABI probe");
    label.append("; not the game");
    values.push_back(static_cast<std::uint32_t>(label.size()));
    std::printf("%s %zu %zu\n", label.c_str(), values.size(), sizeof(pad));
    return static_cast<int>(values.back());
}
