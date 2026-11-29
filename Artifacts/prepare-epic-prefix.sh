#!/bin/sh
set -eu
task_library=/opt/epic-library
task_prefix=$task_library/prefixes/epic-port-lab
task_wine=/opt/prospero-win/.deps/wine-host/install/usr/bin/wine
test -x "$task_wine"
test "$(git -C /opt/prospero-win rev-parse HEAD)" = 2e7f5a52641047a7079cacdc0dd7a6d514e6a3fc
test "$(git -C /opt/prospero-win/.deps/wine-host/source rev-parse HEAD)" = 490f6d5dcbb2a5047345b8af88d114bbcaad69a8
test ! -e "$task_prefix"
id prospero >/dev/null 2>&1 || useradd --create-home prospero
install -d -o prospero -g prospero "$task_prefix"
runuser -u prospero -- env USER=prospero LOGNAME=prospero WINEARCH=win64 \
    WINEPREFIX="$task_prefix" WINEDEBUG=-all \
    WINEDLLOVERRIDES='winemenubuilder.exe=d;mshtml=;mscoree=' \
    xvfb-run -a "$task_wine" wineboot --init
runuser -u prospero -- env WINEPREFIX="$task_prefix" \
    /opt/prospero-win/.deps/wine-host/install/usr/bin/wineserver -w
test -s "$task_prefix/system.reg"
test -s "$task_prefix/user.reg"
test -s "$task_prefix/userdef.reg"
test -s "$task_prefix/drive_c/windows/system32/ntdll.dll"
test -s "$task_prefix/drive_c/windows/syswow64/ntdll.dll"
test -d "$task_prefix/drive_c/users/prospero"
mkdir -p "$task_prefix/drive_c/Games/EpicPortLab" "$task_library/profiles"
cp -a /workspace/Game/Builds/WindowsLab/. "$task_prefix/drive_c/Games/EpicPortLab/"
for task_dll in d3d8 d3d9 d3d10core d3d11 dxgi; do
    cp "/opt/dxvk/dxvk-2.6.2/x64/$task_dll.dll" "$task_prefix/drive_c/windows/system32/"
done
cp /workspace/Artifacts/orbis-win-library/profiles/epic-port-lab.profile "$task_library/profiles/"
/tmp/check-epic-profile "$task_library/profiles/epic-port-lab.profile"
python3 /workspace/Tools/Prepare-OrbisWin.py --library "$task_library" \
    --report /workspace/Reports/orbis-win-complete-prefix-validation.json \
    > /workspace/Reports/orbis-win-complete-prefix-validation-output.json
echo 'EPIC_PREFIX_LOCAL_VALIDATION_PASSED'
