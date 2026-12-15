# DualGrayCtl v1.1 · local CLI

Run DualGray.exe first in the same interactive Windows session, without elevation. The tray owns display state. DualGrayCtl.exe prints one JSON object to stdout and exits. No network port or background CLI process. The --json flag is optional.

~~~powershell
.\DualGrayCtl.exe --help
.\DualGrayCtl.exe status --json
.\DualGrayCtl.exe diagnose --json
~~~

The three commands above do not apply a filter. With permission, use `set --display secondary --mode reading` to request reading mode. `reset --display secondary` requests normal colors.

**先查状态、保存原模式、授权后再设置。** reset 将指定屏幕设为 normal，不会自动恢复之前的滤镜组合。用 set 传回原模式才能恢复原组合。程序以显示器名保存打开黑白前的数字振动值。如果开启前显卡已由其他工具设成 0，旧值可能未知，请先记录显卡设置。

## Contract

- status reads the NVIDIA vibrance and tray layer state. diagnose also attempts to initialize Windows Magnification. Neither applies a filter. Check ok AND the target display error and mode. A missing secondary can coexist with ok=true for a functioning primary. A diagnostic probe does not test visible pixels.
- set requires --display primary or secondary followed by --mode. secondary is valid only with one non-primary screen. reset requires the same explicit display. Repeating a mode leaves it enabled. No all-displays default.
- normal = color. soft = soft color. gray = grayscale. gray-soft = softened grayscale. invert = inverted grayscale. reading = inverted grayscale with softer contrast. Strength is shared and configured from the panel. soft_edge is the configured endpoint even when soft is off. At medium intensity reading maps black to 215, white to 40.
- Output fields include version, display_count, hotkey_registered, magnification_initialized (null unless probed), and displays with display, mode, vibrance, soft_edge, error. Only same-session apps should invoke it. No shell commands, text paths or scripts are accepted over the tray protocol.
- Exit 0 success, 2 usage, 3 tray absent/incompatible or timeout, 4 display or apply failure. If tray_not_running start DualGray.exe. If incompatible_tray exit v1.0 via tray and start v1.1. For missing_or_ambiguous_display do not guess. For nvapi_unavailable check the GPU and driver attached to the requested monitor. For rollback_failed or timeout_check_status recheck status and inspect the display before taking further action. Do not retry blindly.

## Read on the secondary screen and restore its previous mode

下面的示例只用于两块屏幕都能被正确读取、位置和连接保持稳定的情况。先得到更改副屏的同意。期间不要插拔屏幕、改主副屏、调整强度或用其他工具调色。记录两屏的原始数字振动值。若状态变化或报错，先检查屏幕和状态，勿反复执行。

Run this PowerShell block from the extracted folder after checking the unsigned release. A human should verify both displays before pressing Enter. The CLI identifies roles, not physical devices. It cannot detect a same-role hardware swap. Stopping the process or closing the terminal can prevent restoration.

~~~powershell
& {
    $ErrorActionPreference = 'Stop'
    function Invoke-DualGray {
        $raw = & .\DualGrayCtl.exe @args
        $code = $LASTEXITCODE
        $state = $raw | ConvertFrom-Json
        if ($code -ne 0 -or !$state.ok) {
            throw "Check status and both displays. Exit $code $($state.error)"
        }
        $p = @($state.displays | Where-Object display -eq 'primary')
        $s = @($state.displays | Where-Object display -eq 'secondary')
        if ($state.display_count -ne 2 -or $p.Count -ne 1 -or $s.Count -ne 1) {
            throw 'Expected a primary and one secondary. Check the monitor layout.'
        }
        foreach ($item in @($p[0], $s[0])) {
            if ($item.error -or $item.mode -notin @('normal','soft','gray','gray-soft','invert','reading') -or
                $null -eq $item.vibrance -or $null -eq $item.soft_edge) {
                throw 'Cannot verify both displays.'
            }
        }
        [pscustomobject]@{Main=$p[0]; Other=$s[0]; Ready=$state.magnification_initialized}
    }
    function Test-SameDisplay ($a, $b) {
        $a.mode -eq $b.mode -and $a.vibrance -eq $b.vibrance -and $a.soft_edge -eq $b.soft_edge
    }
    $old = Invoke-DualGray diagnose --json
    if (!$old.Ready) { throw 'Magnification unavailable.' }
    $previous = $old.Other.mode
    Write-Host "Previous secondary mode $previous"
    if ($previous -eq 'reading') { Write-Host 'Already in reading mode.'; return }
    try {
        $null = Invoke-DualGray set --display secondary --mode reading
        $now = Invoke-DualGray status
        if (!(Test-SameDisplay $old.Main $now.Main) -or $now.Other.mode -ne 'reading' -or
            $now.Other.vibrance -ne 0 -or $now.Other.soft_edge -ne $old.Other.soft_edge) {
            throw 'Unexpected state. Check both displays.'
        }
        Read-Host 'Check the PDF, image viewer and primary colors. Press Enter to restore'
    } finally {
        $current = Invoke-DualGray status
        if (!(Test-SameDisplay $old.Main $current.Main) -or
            $current.Other.soft_edge -ne $old.Other.soft_edge) {
            throw 'Display state changed. Check manually before restoring.'
        }
        if (!(Test-SameDisplay $old.Other $current.Other)) {
            if ($current.Other.mode -ne 'reading' -or $current.Other.vibrance -ne 0) {
                throw 'Secondary changed unexpectedly. Check manually before restoring.'
            }
            $null = Invoke-DualGray set --display secondary --mode $previous
            $end = Invoke-DualGray status
            if (!(Test-SameDisplay $old.Main $end.Main) -or !(Test-SameDisplay $old.Other $end.Other)) {
                throw 'Restore mismatch. Check both displays manually.'
            }
        }
    }
}
~~~

**Manual recovery** · If checks fail, run `.\DualGrayCtl.exe status` and inspect the actual screens. Verify which monitor is the secondary before restoring its saved mode. Check Digital Vibrance in NVIDIA Control Panel if necessary. A successful status read cannot prove visible pixels changed. The grayscale stage may be missing from screenshots.
