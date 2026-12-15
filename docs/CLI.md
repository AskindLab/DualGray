# DualGrayCtl v1.1 · local CLI

Run DualGray.exe first in the same interactive Windows session, without elevation. The tray owns display state. DualGrayCtl.exe prints one JSON object to stdout and exits. No network port or background CLI process. The --json flag is optional.

~~~powershell
.\DualGrayCtl.exe --help
.\DualGrayCtl.exe status --json
.\DualGrayCtl.exe diagnose --json
.\DualGrayCtl.exe set --display secondary --mode reading
.\DualGrayCtl.exe reset --display secondary
~~~

**先查状态、保存原模式、授权后再设置。** reset 将指定屏幕设为 normal，不会自动恢复之前的滤镜组合。用 set 传回原模式才能恢复原组合。程序以显示器名保存打开黑白前的数字振动值。如果开启前显卡已由其他工具设成 0，旧值可能未知，请先记录显卡设置。

## Contract

- status reads the NVIDIA vibrance and tray layer state. diagnose also attempts to initialize Windows Magnification. Neither applies a filter. Check ok AND the target display error and mode. A missing secondary can coexist with ok=true for a functioning primary. A diagnostic probe does not test visible pixels.
- set requires --display primary or secondary followed by --mode. secondary is valid only with one non-primary screen. reset requires the same explicit display. Repeating a mode leaves it enabled. No all-displays default.
- normal = color. soft = soft color. gray = grayscale. gray-soft = softened grayscale. invert = inverted grayscale. reading = inverted grayscale with softer contrast. Strength is shared and configured from the panel. soft_edge is the configured endpoint even when soft is off. At medium intensity reading maps black to 215, white to 40.
- Output fields include version, display_count, hotkey_registered, magnification_initialized (null unless probed), and displays with display, mode, vibrance, soft_edge, error. Only same-session apps should invoke it. No shell commands, text paths or scripts are accepted over the tray protocol.
- Exit 0 success, 2 usage, 3 tray absent/incompatible or timeout, 4 display or apply failure. If tray_not_running start DualGray.exe. If incompatible_tray exit v1.0 via tray and start v1.1. For missing_or_ambiguous_display do not guess. For nvapi_unavailable check the GPU and driver attached to the requested monitor. For rollback_failed or timeout_check_status recheck status and inspect the display before taking further action. Do not retry blindly.

## Safe example · PowerShell

~~~powershell
$before = .\DualGrayCtl.exe diagnose | ConvertFrom-Json
$target = $before.displays | Where-Object display -eq secondary
if (!$before.ok -or $target.error -or !$target.mode) { throw 'Unsupported setup' }
try {
  .\DualGrayCtl.exe set --display secondary --mode reading
  if ($LASTEXITCODE) { throw 'Check display state' }
  .\DualGrayCtl.exe status
  Read-Host 'Press Enter to restore'
} finally {
  .\DualGrayCtl.exe set --display secondary --mode $target.mode
}
~~~

Use this example only with a stable monitor configuration, no concurrent manual changes, and permission to change the secondary screen. Test across two applications and check a white page, black text and primary-screen colors. The NVIDIA grayscale stage may be invisible to screenshots.
