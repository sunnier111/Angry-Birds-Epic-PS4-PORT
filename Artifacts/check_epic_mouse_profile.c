#include "pw_game_profile.h"
#include <assert.h>
#include <stdio.h>
#include <string.h>

int main(int argc, char **argv) {
    assert(argc == 2);
    FILE *file = fopen(argv[1], "rb");
    assert(file);
    unsigned char bytes[PW_APP_PROFILE_MAX_BYTES + 1];
    size_t size = fread(bytes, 1, sizeof(bytes), file);
    assert(!ferror(file) && size > 0 && size <= PW_APP_PROFILE_MAX_BYTES);
    fclose(file);
    PwGameProfile profile;
    int status = pw_game_profile_parse(bytes, size, &profile);
    printf("Pinned upstream profile parser result: %d\n", status);
    assert(status == PW_OK);
    assert(!strcmp(profile.app.id, "epic-port-lab"));
    assert(!strcmp(profile.app.prefix, "epic-port-lab"));
    assert(!strcmp(profile.app.executable, "C:\\Games\\EpicPortLab\\EpicPortLab.exe"));
    assert(profile.app.architecture == PW_APP_ARCH_PE64);
    assert(profile.app.graphics == PW_APP_GRAPHICS_DXVK);
    assert(profile.input.mode == PW_GAME_INPUT_KEYBOARD);
    assert(profile.input.mouse == PW_GAME_STICK_LEFT);
    assert(profile.input.mouse_speed == 800);
    assert(profile.input.bindings[0].kind == PW_GAME_BIND_MOUSE && profile.input.bindings[0].code == 0);
    assert(profile.input.bindings[1].kind == PW_GAME_BIND_KEY && profile.input.bindings[1].code == 0x1b);
    assert(strstr(profile.app.arguments, "-job-worker-count 1"));
    puts("Epic profile: parser, identity, architecture, renderer and input checks passed; hardware unverified.");
    return 0;
}
