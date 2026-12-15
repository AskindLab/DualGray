# DualGray · 双屏阅读滤镜

**读长篇 PDF、扫描书页和截图时，按环境光调整文字与背景的明暗，让阅读更舒适。**

DualGray 把滤镜应用到整块屏幕。从 PDF 阅读器切到浏览器，再打开图片，阅读效果会一直保留。即使软件没有深色模式，或文字已经印在图片里，也能直接调整显示效果，无需识别文字或修改原文件。

[下载 Windows x64 版](https://github.com/AskindLab/DualGray/releases/latest) · 适用于 NVIDIA 显卡 · **Ctrl + Alt + 1** 打开面板

## 跨软件阅读与自动化 · Windows x64 / NVIDIA

**DualGray is a per-monitor grayscale and color inversion tool for Windows.** Read scanned PDF pages and images on a second monitor with a dark gray background and light gray text. Keep the primary screen in color. Invert colors and soften contrast across desktop apps, even without a built-in dark mode. Manual control only. No OCR, file conversion or cloud service.

[English guide](docs/EN.md) · [命令行与错误处理](docs/CLI.md) · [设计决策](docs/Design.md) · [代理协作说明](AGENTS.md)

| 你想做什么 | 适用范围 |
| --- | --- |
| 主屏看彩色图纸，副屏读白底扫描件 | 只在副屏开启黑白、反色和柔和。主屏保留原设置 |
| 换一个阅读器或查看截图 | 滤镜作用于整块显示器。同屏的其他窗口也会改变 |
| 只修改一个窗口、自动感光或导出反色 PDF | 不支持。原文件保持不变 |
| 只有核显、AMD 显卡或屏幕由非 NVIDIA GPU 驱动 | 不适合当前版本。即使电脑有 NVIDIA 独显也请先检查屏幕连接 |

**v1.1 命令行**　先启动同目录的 DualGray.exe。下面的 PowerShell 示例只改变副屏，退出阅读时恢复副屏之前的模式。若要保留阅读模式，先不执行最后一行。

~~~powershell
$state = .\DualGrayCtl.exe diagnose --json | ConvertFrom-Json
$screen = $state.displays | Where-Object display -eq 'secondary'
if (!$state.ok -or !$screen.mode -or $screen.error) { throw 'Check display support' }
$previous = $screen.mode
.\DualGrayCtl.exe set --display secondary --mode reading
.\DualGrayCtl.exe status
# 阅读结束后再运行
.\DualGrayCtl.exe set --display secondary --mode $previous
~~~

## 实际效果

### 长篇阅读 · PDF 正文

光线充足时，可以保留浅色背景。夜间如果觉得整页白底太亮，打开「黑白」和「反色」即可切到深色背景。若白字与黑底反差太大，再打开「柔和」，把纯黑和纯白调成深灰与浅灰。

| 白底黑字 | 反色 + 柔和 |
| :---: | :---: |
| ![PDF 正文浅色背景](pdf-plain.png) | ![同一页 PDF 深灰底浅灰字](pdf-soft.png) |

### 图片阅读 · 文字笔记

有些看图软件能把工具栏换成深色，图片里的纸张却依旧是白的。DualGray 也能改变图中文字和纸面的明暗。下面是同一张 PNG 笔记的两种显示效果。

| 原图 | 反色 + 柔和 |
| :---: | :---: |
| ![图片中的文字笔记](image-plain.png) | ![同一张笔记切换为深色背景](image-soft.png) |

### 一块屏读资料，另一块屏保留原色

按 **Ctrl + Alt + 1**，在鼠标所在屏幕打开面板。比如在副屏阅读论文时，只调整副屏，主屏仍能查看彩色图纸。室内光线变化时，可随时手动切换，不必逐个软件设置。

| 主副屏独立控制 | PDF 正文从黑白切到反色，再开启柔和 |
| :---: | :---: |
| ![双屏滤镜面板](panel.png) | ![PDF 文字阅读切换演示](reading.gif) |

<details>
<summary>查看带建筑线稿的阅读示例</summary>

![庭院与采光切换演示](demo.gif)

</details>

以上是 Windows 桌面实测截图。示例使用原创 PDF 渲染页和 PNG 笔记，展示的是屏幕滤镜效果。显卡端的数字振动通常不会写入截图，因此使用黑白素材演示。
## 快速使用

1. 从 [Releases](https://github.com/AskindLab/DualGray/releases/latest) 下载 DualGray-win-x64.zip，解压到当前用户可写的独立目录，运行 DualGray.exe。程序未签名。升级前请从旧版托盘菜单恢复彩色并退出，保留原有设置文件。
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



