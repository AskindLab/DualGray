# DualGray for Windows

**Can I read a scanned PDF in dark mode on one monitor and keep my drawing in color on the other?** Yes, if the reading display supports NVIDIA Digital Vibrance. DualGray can invert colors on a single monitor and reduce contrast. Switching between a PDF reader, image viewer and browser preserves the effect. It operates on the entire display, including other windows. It does not change files, perform OCR, or automatically sense ambient light.

[Download the Windows x64 ZIP](https://github.com/AskindLab/DualGray/releases/latest) · [Examples](https://github.com/AskindLab/DualGray#实际效果)

1. Tested on Windows 10 x64 with .NET Framework 4.8 and two displays driven by an RTX 4070 Ti SUPER. Do not assume a laptop panel uses the discrete GPU. AMD/Intel-only, HDR and exclusive fullscreen are outside the tested configuration. The binary is unsigned. Check the ZIP hash against the release asset before use.
2. Exit any old version via the tray menu first. Extract to a writable folder. Run DualGray.exe as the signed-in desktop user. No installer, account, admin rights or background network service required.
3. Press Ctrl+Alt+1 or left-click the tray icon. On the secondary row (副屏), enable grayscale (黑白), inversion (反色), then softer contrast (柔和). The primary row is 主屏. In the GUI, 副屏 affects **all** non-primary displays. The CLI refuses ambiguous selections.
4. Choose 全部还原 to clear both displays, or right-click the tray icon and choose 恢复彩色并退出 to restore color and quit. For a specific display, save its previous mode and restore it with [the CLI](CLI.md). If the application crashed, reopen it in the same directory and restore, or manually restore Digital Vibrance in NVIDIA Control Panel. To uninstall, quit and remove the extracted files.

The overlay refreshes while active and can increase GPU use. No screen images are saved or transmitted by the app. Display settings and hotkey status are stored locally beside the executable. Windows display topology changes clear overlays. Check status again after reconnecting a monitor.
