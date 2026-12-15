"""Windows only. Explicit opt-in for real display changes. No image is saved."""
import ctypes as c
import json
from pathlib import Path
import subprocess
import sys
import time

ctl = Path(__file__).resolve().parents[1] / "DualGrayCtl.exe"
def call(*args, code=0):
    proc = subprocess.run([str(ctl), *args], capture_output=True, timeout=20)
    response = json.loads(proc.stdout)
    if proc.returncode != code or response["ok"] != (code == 0):
        raise RuntimeError((args, proc.returncode, response))
    return response

def check(value, message):
    if not value:
        raise RuntimeError(message)

def secondary(mode):
    return call("set", "--display", "secondary", "--mode", mode)["displays"]

def pixels(edge):
    # Paint a small white patch below our click-through filter, then turn it black.
    u, g = c.windll.user32, c.windll.gdi32
    u.SetProcessDpiAwarenessContext(c.c_void_p(-4))
    rect = (c.c_int * 4)()
    windows = [u.FindWindowW(None, r"DualGray.Invert.\\.\DISPLAY" + str(i)) for i in range(1, 33)]
    candidates = []
    for w in windows:
        if w and u.GetWindowRect(w, rect) and (rect[0] or rect[1]):
            candidates.append((w, rect[0]+90, rect[1]+110))
    check(len(candidates)==1, "Cannot identify secondary filter")
    layer,x,y = candidates[0]
    h = u.CreateWindowExW(0x8000080,"Static","",0x90000006,x,y,32,32,0,0,0,0)
    check(h, "Cannot create test patch")
    try:
        u.SetWindowPos(h,layer,x,y,32,32,0x50)
        u.UpdateWindow(h)
        for op,want in [(0xFF0062,edge),(0x42,255-edge)]:
            dc = u.GetDC(h)
            g.PatBlt(dc,0,0,32,32,op)
            u.ReleaseDC(h,dc)
            time.sleep(.45)
            screen = u.GetDC(0)
            mem = g.CreateCompatibleDC(screen)
            bitmap = g.CreateCompatibleBitmap(screen,1,1)
            old = g.SelectObject(mem,bitmap)
            copied = g.BitBlt(mem,0,0,1,1,screen,x+15,y+15,0x40cc0020)
            pixel = g.GetPixel(mem,0,0)
            g.SelectObject(mem,old)
            g.DeleteObject(bitmap)
            g.DeleteDC(mem)
            u.ReleaseDC(0,screen)
            check(copied and pixel >= 0 and all(abs(((pixel >> k)&255)-want)<=2 for k in [0,8,16]),
                  "Unexpected patch value or occlusion")
            print("patch",pixel&255,"expected",want)
    finally:
        u.DestroyWindow(h)

before = call("status","--json")
print(json.dumps(before))
check(call("diagnose")["magnification_initialized"],"magnifier unavailable")
call("set","--display","typo","--mode","reading",code=2)
call("reset",code=2)
check(call("status")==before,"unexpected state change")
if sys.argv[1:] != ["--exercise-secondary"]:
    print("PASS read-only checks")
    sys.exit(0)
first,second = before["displays"]
check(before["display_count"]==2 and not any(d["error"] for d in [first,second]),"need two supported displays")
try:
    for mode in ["normal","gray","soft","invert","gray-soft","reading","reading"]:
        p,s = secondary(mode)
        check(p==first and s["mode"]==mode,"mode or isolation mismatch")
        print(mode,s["vibrance"],"primary unchanged")
    pixels(second["soft_edge"])
    p,s = call("reset","--display","secondary")["displays"]
    check(p==first and s["mode"]=="normal","reset mismatch")
finally:
    secondary(second["mode"])
    check(call("status")==before,"check restoration manually")
print("PASS restored")
