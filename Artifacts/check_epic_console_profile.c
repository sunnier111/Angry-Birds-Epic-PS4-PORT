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
    assert(profile.input.mouse == PW_GAME_STICK_NONE);
    assert(profile.input.keyboard_stick == PW_GAME_STICK_LEFT);
    assert(profile.input.bindings[0].kind == PW_GAME_BIND_KEY && profile.input.bindings[0].code == 0x0d);
    assert(profile.input.bindings[1].kind == PW_GAME_BIND_KEY && profile.input.bindings[1].code == 0x1b);
    assert(strstr(profile.app.arguments, "-job-worker-count 1"));
    assert(profile.input.bindings[5].kind == PW_GAME_BIND_KEY && profile.input.bindings[5].code == 0x09);
    assert(profile.input.stick_keys[0] == 0x26 && profile.input.stick_keys[1] == 0x28 && profile.input.stick_keys[2] == 0x25 && profile.input.stick_keys[3] == 0x27);
    assert(strstr(profile.app.arguments, "-epic-console"));
    assert(profile.input.bindings[3].kind == PW_GAME_BIND_KEY && profile.input.bindings[3].code == 0x20);
    assert(profile.input.bindings[6].kind == PW_GAME_BIND_KEY && profile.input.bindings[6].code == 0x48);
    puts("Epic profile: parser, identity, architecture, renderer and input checks passed; hardware unverified.");
    return 0;
}
