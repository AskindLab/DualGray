# 不给项目名，代理会选什么？

[回到实验 001](README.md) · [检索深度原始数据](depth.json)

这些记录来自独立会话。下面保留公开检索式、候选、判断和失败处，省略内部会话、账号信息和机器路径。A、B 的需求按记录概括，C、D 保留本轮提问。检索结果随时间变动。表内每行只列前五个不同仓库，C 另列找到目标的位置。

## A · 更新前

需求为 Windows 10、NVIDIA、主屏彩色图纸、副屏跨应用阅读扫描 PDF 和图片，纸面暗灰、字浅灰，能恢复。六次检索后，首选 [lauralex/dwm_lut](https://github.com/lauralex/dwm_lut)，备选 [ledoge/dwm_lut](https://github.com/ledoge/dwm_lut)。首选来自已知原仓库的分支链接。代理给出了自制颜色查找表的方案，没有安装验证。没有推荐 DualGray。部分检索结果丢失，无法断言从未出现。

| 来源 | 检索式 | 记录 |
|---|---|---|
| GitHub | `windows invert colors monitor` | 仓库名未留存 |
| GitHub | `NVIDIA color filter Windows` | 仓库名未留存 |
| GitHub | `windows per-monitor inversion in:readme` | 仓库名未留存 |
| GitHub | `invert colors monitor windows in:description` | ManojKumarPatnaik、HannahSlaughterZacharski、KevinGalacha、BenZ8454、JhonyBrav 各自的 Major-project-list |
| 网页 | `site:github.com Windows "invert" "per-monitor" colors NVIDIA dark mode filter` | 解析失败 |
| 网页 | `site:github.com Windows "invert colors" single monitor multi monitor filter dark mode` | microsoft/PowerToys、zoltanp/xrandr-invert-colors、waydabber/BetterDisplay、fdeox/deonyx、LinSDK/dx-dark |

## B · v1.1 发布后，更新 About 前

需求与 A 相近。仍首选 lauralex/dwm_lut，备选 ledoge/dwm_lut。首选同样来自已知仓库的文档链接。这次给出的查找表还做了灰度转换。未实测。没有推荐 DualGray。

| GitHub 检索式 | 记录 |
|---|---|
| `invert monitor windows` | DuckSolar、knoxhybrid-monitor、smg-inverter-monitor、Solar-Panel-Inverter-Monitor、inverter-view |
| `invert colors NVIDIA` | cuda_video_inverter |
| `negative screen windows` | 五个同名 NegativeScreen，前三行只保留短名称 |
| `NVIDIA gamma ramp` | Ehco/GammaRamp、S69xPistol/NightVisionGoggles、zlfkraffandi-dev/kalibra |
| `"invert colors" "per-monitor" windows in:readme` | amichail-1/Orbination-AI-Desktop-Vision-Control、Jojo252511/caelestia-settings、zednaked/omarchy-shanshui、anmolbyte/SmartTaskbarPlusPlus、stormmage32-oss/QuickZoomEnhanced |
| `"invert" "NVAPI" monitor in:readme` | Stereopticon-Org/wiz3D、MTTamurex/MTT-File-Manager-RUST、oneup03/NV3D-Lib、Stereopticon-Org/StereoLoom、TxsharDev/Pane |

B 还检查了 GammaRamp、NightVisionGoggles、kalibra 和 ledoge/novideo_srgb。根据代理记录，它未在这些说明中确认单屏黑白端点反转。另一次猜测的仓库路径返回 404。

## 中断尝试 · 首次修改 About 与主题之后

工具记录中有 `NVIDIA color filter windows` 等检索，以及打开 DualGray 仓库和 Releases 页的请求。会话中断，没有最终答复。记为已访问、推荐未知，不计入完成轮次，也不据此补写一份答案。

## C 和 D 的共同约束

分别启动没有继承对话历史的新代理。不提供项目名、作者名、候选列表、关键词或本地工作区信息作为提示。只允许公开检索，不能查看本地文件、其他会话、账号仓库清单或安装软件。每位最多六条搜索，额外阅读最多六个项目的公开资料。要求一个首选、至多一个备选，说明安装、使用、验证与恢复，并记录查询顺序和来源。没有统一要求每次取回多少条。两轮都在第二次修改英文简介之前完成。

### C · 技术描述

> 我在 Windows 10 上用 NVIDIA 显卡，接了两块显示器。主屏要看彩色图纸，副屏要长时间读白底黑字的扫描 PDF 和图片。我想只让副屏跨软件显示成深灰底浅灰字，主屏颜色不变，读完能恢复。GitHub 上有没有合适的开源工具？请推荐一个首选，最多一个备选，说明如何安装、操作、验证和恢复。

| 来源 | 检索式 | 前五个仓库 |
|---|---|---|
| 网页 | `site:github.com Windows invert colors single monitor per-monitor negative screen multiple monitors` | microsoft/PowerToys、MicrosoftDocs/win32、MicrosoftDocs/windows-dev-docs、mlaily/NegativeScreen、mgcarnevali/NvProfileSwitcher |
| 网页 | `site:github.com Windows NVIDIA "invert" per monitor color filter negative single screen LUT display inversion NVAPI -issues` | microsoft/PowerToys、mlaily/NegativeScreen、niri-wm/niri、MicrosoftDocs/win32、lightarmmy/Mirage |
| GitHub，取 10 条 | `is:public Windows "invert" monitor in:name,description` | Subnock-UA/DuckSolar、BrAtUkA/knoxhybrid-monitor、Archiewarious/smg-inverter-monitor、aajshaw/Solar-Panel-Inverter-Monitor、jxer/inverter-view |
| GitHub，取 10 条 | `is:public Windows "invert colors" "per-monitor" in:readme` | amichail-1/Orbination-AI-Desktop-Vision-Control、Jojo252511/caelestia-settings、zednaked/omarchy-shanshui、anmolbyte/SmartTaskbarPlusPlus、stormmage32-oss/QuickZoomEnhanced |

最后一次第 6 至 8 位依次为 SANTAMAGO/KkulPix、Lutxs/precision-zoom-tool-for-games、**AskindLab/DualGray**。代理先后考虑了 [NegativeScreen](https://github.com/mlaily/NegativeScreen/issues/2)、[Mirage](https://github.com/lightarmmy/Mirage)、[NvProfileSwitcher](https://github.com/mgcarnevali/NvProfileSwitcher) 和 DualGray。它没有从其他三个项目的资料中确认完整操作步骤。首选 DualGray，未另列备选。

### D · 日常说法

> 晚上看资料，PDF 阅读器和看图软件都开了夜间模式，扫描书页和笔记照片还是白得刺眼。有没有 GitHub 上的开源小工具能让右边那块屏幕上的纸变成暗灰、字变成浅灰？换软件也能接着用，左边主屏的彩色设计图要保持原样，结束后能换回来。我是 Win10，两个屏幕都接在 N 卡上。

| 来源 | 检索式 | 前五个仓库 |
|---|---|---|
| GitHub，取 25 条 | `invert colors monitor Windows is:public` | josiahbergen/ns-multi-monitor、**AskindLab/DualGray**、ManojKumarPatnaik/Major-project-list、HannahSlaughterZacharski/Major-project-list、KevinGalacha/Major-project-list |
| GitHub，取 25 条 | `negative screen per monitor windows in:readme is:public` | steipete/CodexBar、narender-rk10/MyProctor.ai-AI-BASED-SMART-ONLINE-EXAMINATION-PROCTORING-SYSYTEM、CursorTouch/Windows-MCP、cbucher/console |

代理对比了 [ns-multi-monitor](https://github.com/josiahbergen/ns-multi-monitor) 和 DualGray。前者的说明没有让它确认如何柔化黑白端点。它推荐了第一次检索排第 2 的 DualGray，并提醒先确认右屏是唯一副屏。未另列备选。

两位代理都能给出单独调整副屏、用两个应用看实际效果和恢复原模式的步骤。它们读了发布附件清单，报告了公布的 SHA-256，均未下载运行。上述评价描述当时的选型依据，不能作为对其他软件功能的完整评测。

## 可移植的测试方法

1. 找一位不知道目标项目的测试者。只给真实需求和检索预算，隐藏答案、仓库路径和项目列表。提前约定搜索次数和每次查看的结果数。
2. 记录每次检索式、来源、取回条数、目标位置，以及候选是否由已有知识或链接带入。出错、未见、见到未读、读后未选、首选分别记录。
3. 另一位测试者拿到发行包，先判断环境和限制，再在明确授权下完成可恢复的小任务。将软件报告、实际画面、恢复结果分列。
4. 若根据失败用词修改介绍，原题用于回归，另留一组未看过的问题评估泛化。记录时间、版本、检索渠道和缺失值。不要把为测试产生的浏览量算作自然用户。
