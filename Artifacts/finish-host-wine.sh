#!/bin/sh
set -eu
task_work=/opt/prospero-win/.deps/wine-host
task_install=$task_work/install
# Resume the configured upstream build; retain its source, stamp and compiled objects.
make -C "$task_work/build" -j4 >> "$task_work/make.log" 2>&1
test ! -e "$task_install"
make -C "$task_work/build" install DESTDIR="$task_install" > "$task_work/install.log" 2>&1
task_lib=$task_install/usr/lib/wine
find "$task_lib/i386-windows" -type f -exec i686-w64-mingw32-strip -s {} + 2>/dev/null || true
find "$task_lib/x86_64-windows" -type f -exec x86_64-w64-mingw32-strip -s {} + 2>/dev/null || true
find "$task_lib/x86_64-unix" "$task_install/usr/bin" -type f -exec strip --strip-unneeded {} + 2>/dev/null || true
"$task_install/usr/bin/wine" --version
cd /opt/prospero-win
tools/build_wowprospero.sh --build "$task_work/build" --source "$task_work/source" --jobs 4
test -s "$task_work/build/dlls/wowprospero/x86_64-windows/wowprospero.dll"
echo 'HOST_WINE_AND_CPU_DLL_READY'
