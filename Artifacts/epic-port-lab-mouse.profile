; Experimental private profile. Hardware compatibility has not been verified.
; Parser source: prospero-win 2e7f5a52641047a7079cacdc0dd7a6d514e6a3fc.
[application]
id = epic-port-lab
name = Angry Birds Epic - private port lab
executable = C:\Games\EpicPortLab\EpicPortLab.exe
working_directory = C:\Games\EpicPortLab
arguments = -force-d3d11 -job-worker-count 1 -screen-fullscreen 0 -screen-width 1920 -screen-height 1080
dll_overrides = d3d8,d3d9,d3d10core,d3d11,dxgi=n
prefix = epic-port-lab
runtime = wine-wow64
architecture = pe64
graphics = dxvk

[display]
desktop = 1920x1080

[input]
mode = keyboard
mouse = left_stick
mouse_speed = 800
cross = mouse_left
circle = escape
options = escape
