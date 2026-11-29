; Experimental private profile. Hardware compatibility has not been verified.
; Parser source: prospero-win 2e7f5a52641047a7079cacdc0dd7a6d514e6a3fc.
[application]
id = epic-port-lab
name = Angry Birds Epic - private port lab
executable = C:\Games\EpicPortLab\EpicPortLab.exe
working_directory = C:\Games\EpicPortLab
arguments = -force-d3d11 -job-worker-count 1 -epic-console -screen-fullscreen 0 -screen-width 1920 -screen-height 1080
dll_overrides = d3d8,d3d9,d3d10core,d3d11,dxgi=n
prefix = epic-port-lab
runtime = wine-wow64
architecture = pe64
graphics = dxvk

[display]
desktop = 1920x1080

[input]
mode = keyboard
mouse = none
keyboard_stick = left_stick
stick_up = up
stick_down = down
stick_left = left
stick_right = right
cross = enter
circle = escape
up = up
down = down
left = left
right = right
r1 = tab
triangle = space
l2 = h
options = escape
