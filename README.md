# DualGray · 双屏滤镜

按 **Ctrl + Alt + 1**，在鼠标所在屏幕打开面板。比如，主屏看图保留彩色，副屏读文档打开黑白、反色和柔和，把白底黑字变成深灰底、浅灰字。

## 实际效果

| 双屏控制面板 | 同一页笔记的切换演示 |
| :---: | :---: |
| ![双屏滤镜面板](panel.png) | ![从黑白到反色再到柔和](demo.gif) |

在主屏依次点「黑白」「反色」「柔和」，副屏可以保持原样。动图每两秒切换一次，最后一帧使用适中强度。

| 黑白 | 黑白 + 反色 | 黑白 + 反色 + 柔和 |
| :---: | :---: | :---: |
| ![白底黑字](plain.png) | ![黑底白字](invert.png) | ![深灰底浅灰字](soft.png) |

以上是 Windows 桌面实测截图，内容为专门制作的建筑学习示例。显卡端的数字振动通常不会写入截图，因此选用黑白线稿来展示反色和柔和的区别。

## 快速使用

1. 从 [Releases](https://github.com/jclapton43-crypto/DualGray/releases/latest) 下载 DualGray-win-x64.zip，解压到当前用户可写的独立目录，运行 DualGray.exe。程序未签名。
2. 按快捷键或左击托盘图标，分别选择主屏和副屏的滤镜。再次按快捷键或按 Esc 收起。
3. 选择「全部还原」关闭所有效果。要退出，右击托盘图标，选择「恢复彩色并退出」。

| 控件 | 效果 |
| --- | --- |
| 黑白 | 将 NVIDIA 数字振动调到 0，关闭时恢复之前的值 |
| 反色 | 需先打开黑白。关闭黑白时，反色随之关闭 |
| 柔和 | 可独立开关。两屏共用轻柔、适中、更柔和三档强度 |
| 两屏黑白 | 同时开启黑白，并清除反色和柔和 |

## 环境与限制

在 Windows 10 x64、NVIDIA RTX 4070 Ti SUPER 和两块由 NVIDIA 驱动管理的显示器上测试。需要 .NET Framework 4.8、支持数字振动的 NVIDIA 驱动和 Windows 放大镜组件。未验证其他显卡、HDR 或独占全屏应用。多于两屏时，副屏按钮会同时作用于所有非主屏。

程序使用 NVAPI 和 Windows Magnification API。反色和柔和会定时刷新屏幕，可能增加 GPU 占用。程序不上传或保存屏幕图像。程序目录下的文本文件保存原始数字振动值、柔和强度和快捷键注册状态。不会自动添加开机启动项。

若快捷键被占用，可点击托盘图标。若异常退出后仍是黑白，请在原目录重新运行并点击「全部还原」，或在 NVIDIA 控制面板中恢复每块屏幕原来的数字振动设置。

## 本地编译

在 Windows x64 上运行 build.cmd。使用系统 .NET Framework 的 C# 编译器，无需下载第三方包。重新编译前请先退出正在该目录运行的程序。

## 致谢与许可

开发时参考了 [NVidiaHotkeys](https://github.com/KovaaK/NVidiaHotkeys) 和 [NvidiaColorProfiles](https://github.com/ProfeLvL99/NvidiaColorProfiles) 的功能与 NVAPI 调用方式。项目为独立实现，未附带 NVIDIA 驱动或第三方程序。

[MIT License](LICENSE)

