# 001 · 不告诉 AI 项目名，它能找到这款小工具吗？

> 阅读器开了夜间模式，扫描书页却还是白得刺眼。能不能只把副屏变成深灰底、浅灰字，让主屏上的彩色图纸保持原样？

**有两位不知道项目名的 AI 代理把 DualGray 列为了首选。** 一位从第一次 GitHub 搜索的第 2 位点进来。另一位先做了两次网页搜索，都没找到，直到第 4 次检索才在 GitHub 的第 8 位发现它。更早的两位都选择了另一个方案。

**日志发布满 24 小时后，16 条固定检索式里有 10 条把 DualGray 排进了前 5。** 重放两位代理实际用过的检索式，一条仍排第 2，另一条从第 8 变成第 10。检索工具若只查看前五项，会漏掉第二条路径。

这是一次小规模选型实验。我们能确认这条发现路径确实走得通，还不知道它在真实用户中有多常见。

[四轮问题与检索记录](trials.md) · [原始排名](searches.json) · [复测数据](followup.json) · [复算脚本](replay.py) · [发布检查表](release-checklist.md) · [返回项目](../../README.md)

## 一次错过，可能只差三条结果

| 轮次 | 当时公开的内容 | 首选 | 如何找到 |
|---|---|---|---|
| A | [早期说明](https://github.com/AskindLab/DualGray/tree/ea9b0ffc43e2139b2fdcd0ba7c89a7f75eee6256) | lauralex/dwm_lut | 从已知项目的说明进入维护分支 |
| B | [v1.1.0](https://github.com/AskindLab/DualGray/releases/tag/v1.1.0)，增加双语说明、命令行和测试 | lauralex/dwm_lut | 同样经过原仓库的链接 |
| C | 补充仓库简介与主题后，技术描述 | **DualGray** | 第 4 条检索式，GitHub 第 8 位 |
| D | 与 C 相同的公开版本，日常描述 | **DualGray** | 第 1 条检索式，GitHub 第 2 位 |

B 和 C 都用到了 `"invert colors"` 和 `"per-monitor"`。把两条原检索式放到同一时间再查，各取 5、10、20 条。两次取 5 条都看不到 DualGray，取 10 或 20 条，它都排第 8。两条检索式的前五名也相同。[查看六份有序列表](depth.json)

如果你在设计检索工具，前五项都不符合需求时，可以把同一次搜索扩到十项再筛选。历史排名可能不同，无法断言 B 当时也能在第 8 位找到它。

另有一次中断的尝试访问了项目和发布页，没有留下最终推荐，单独记录。C、D 的检索预算相同，实际取回条数不同。参与者是独立会话，不能视为不同模型或随机抽取的用户。不能把前后四次选择折算成一般推荐概率。

## 用同样的词，能不能搜到？

首批数据于 2026 年 12 月 15 日至 16 日取得，按 UTC+8 记日。GitHub 仓库搜索插件，默认顺序，每条取至多 20 个仓库。表内数字为位置，横线表示未出现在返回列表中。网页搜索和匿名 REST 请求均未混入下表。

| 固定检索式 | 更新前 | 发布 v1.1 | 改简介与主题 | 约两小时后复测 |
|---|---:|---:|---:|---:|
| `windows invert colors monitor` | — | — | 2 | 2 |
| `NVIDIA color filter Windows` | — | — | 3 | 3 |
| `windows per-monitor inversion in:readme` | — | — | — | — |
| `invert colors monitor windows in:description` | — | — | 1 | 1 |
| `"grayscale" "per-monitor" in:readme` | — | — | — | — |
| `"双屏" "黑白" "阅读" in:readme` | 4 | 5 | 5 | 5 |
| `"invert" "PDF" "NVIDIA" in:readme language:C#` | — | 5 | 5 | 5 |
| `"grayscale" "NVIDIA" in:description` | — | — | — | — |
| **进入前 20 的检索式** | **1/8** | **2/8** | **5/8** | **5/8** |

原题部分来自早期代理的用词。v1.1 同时改了多处，第一次修改 About 时也一起更新了主题，无法单独给 README、命令行或主题分配功劳。一个中文查询甚至从第 4 位落到第 5 位。

### 再试一次，只改英文简介

C、D 都完成后，才做这次编辑。保持提交 [89cf671](https://github.com/AskindLab/DualGray/tree/89cf671b33518bd06ebecc506a9f2c13c8feb191)、中文简介和主题不变，把英文里的 *one monitor* 改为 *a single monitor*，写清 *scanned PDF pages and images*，也调整了句尾。下表是第二组问题，**看过漏搜结果后有针对性地修改**。

| 新增检索式 | 编辑前 | 编辑后 |
|---|---:|---:|
| `副屏 反色` | 1 | 1 |
| `扫描 阅读 夜间 in:readme` | — | — |
| `主屏 副屏 灰底 in:readme` | — | — |
| `图片 反色 Windows` | 1 | 1 |
| `dark mode scanned PDF Windows` | — | **2** |
| `single monitor invert colors` | — | **1** |
| `"dark mode" "second monitor" "PDF" in:readme` | 20 | 20 |
| `"scanned" "invert" "monitor" in:readme language:C#` | — | — |
| **进入前 20 的检索式** | **3/8** | **5/8** |

两次查询之间只有上述两项出现了新的命中。去掉 DualGray 后，两个题组共 16 份列表的其他仓库和顺序都相同。原题仍为 5/8。若只看前五名，新增题组从 2/8 变成 4/8。两条新命中分别来自只有 2 条和 6 条结果的查询，排名需结合列表长度理解。

## 找到以后，能不能用？

一次选型、一份命令行回复和一块真实屏幕能提供不同的证据。

| 检查 | 实际做了什么 | 证据边界 |
|---|---|---|
| 选型 | C、D 均指出 NVIDIA 条件、单独设置副屏、跨应用核对和恢复原模式 | 阅读公开资料，没有下载安装 |
| 发行包 | 另一位代理用已下载的 v1.1 包诊断双屏，在副屏执行 `gray → reading`，最后恢复原先的 `reading` | 每步回读主屏模式与数字振动均未变，代理未核验画面 |
| 实机 | 在 Windows 10 双屏配置上测试六种模式，重复设置阅读模式，核对主屏和恢复结果 | 适中档测试色块白映射到 40、黑映射到 215。显卡灰度另读数字振动，不能代表所有硬件 |
| 修改 | 同一位操作代理在隔离源码副本添加 `--version` 并编译，验证帮助与错误退出码 | 这项改动没有包含在公开的 v1.1.0 二进制中 |
| 文档纠错 | 发行包缺少所链接的 AGENTS.md，原示例还漏查初始化、退出码和恢复结果。当前仓库改用在线链接和[带校验的示例](../../docs/CLI.md) | 没有改写旧发行包。新示例以模拟响应测试 15 种情况，未再次切换实体屏幕 |

原版 [v1.1.0](https://github.com/AskindLab/DualGray/releases/tag/v1.1.0) 的 ZIP 复核值为 `14620A4BC7A16B08898A8C75FAA7B20CDAF924A66402B9D8A69EC493093EE776`。校验只能比较文件内容，不代表程序获得签名。

## 如何复核

在源码仓库根目录用 Python 3.9 或更新版本执行。第一行只读随仓库保存的结果，第二行测试排名计算和错误处理。最后一行在 PowerShell 中测试文档示例，使用模拟对象，不连接显示器。

~~~sh
python -X utf8 experiments/001/replay.py
python -X utf8 experiments/001/test_replay.py
powershell -NoProfile -File tests/recipe.ps1
~~~

加 `--live original` 或 `--live extra` 可通过公开 GitHub REST 接口另取一份 JSON，输出到终端，不覆盖原始数据。程序不要求令牌。接口限流会提前停止，数据不全时返回非零退出码。早期的一次匿名重放收到 6 个 HTTP 403，不能记成 6 次未命中。插件和公开 REST 可能返回不同列表。请保留渠道、时间、失败和未完成记录。

[匿名 REST 记录](rest.json)保留了第一次失败和后来重放的原始结果。第二次原题完整返回，5/8 命中。其中 `windows invert colors monitor` 是第 1 位，共 2 项。插件同一题是第 2 位，共 7 项。新增题组返回了七条有效结果，最后一条遇到 HTTP 403，这一次记为缺测。后来单独重试成功，项目没有进入前 20。原请求和重试分开存放。

## 发布后，搜索位置还能保持吗？

以[第一版实验日志](https://github.com/AskindLab/DualGray/commit/b2cf41e8061d579615f65cc5c358348706e937cb)为起点。下表用 UTC+8 时间。每个题组的两个数字依次为**前 5 名命中数 · 前 20 名命中数**。最后两列按 C、D 当时实际查到项目的检索式及返回条数重查，记录目标位置。仅重放检索，没有再请代理选型。

| 检查时间 | 原题 8 条 | 新增 8 条 | C 取 10 条 | D 取 25 条 |
|---|---|---|---:|---:|
| 发布前 | 5/8 · 5/8 | 4/8 · 5/8 | 8 | 2 |
| 12-16 02:42 | 5/8 · 5/8 | 5/8 · 5/8 | 10 | 2 |
| 12-16 19:06 | 5/8 · 5/8 | 5/8 · 5/8 | 10 | 2 |
| 12-17 01:42 | 5/8 · 5/8 | 5/8 · 5/8 | 10 | 2 |

原计划在发布后约 1、6、24 小时检查。第 6 小时因会话中断缺测，恢复后额外记录了一次。表中“发布前”的两组排名来自第二次编辑英文简介后的快照，C、D 两个位置取自编辑前的实际盲测，时间有别。横线表示未进入相应列表，问号表示缺测。

把发布前与满一天的结果逐项对照，有 4 条的名次或前 20 命中情况发生变化，其中两条正好进出前 20。

- `主屏 副屏 灰底 in:readme` 的位置依次为 — → 2 → 2 → 2。
- `"dark mode" "second monitor" "PDF" in:readme` 起初排第 20。发布后另取 50 条核对，位置依次为 24 → 23 → 23。扩大查询范围的结果单独保存，不把它算进前 20。

另外两条仍在前五。`NVIDIA color filter Windows` 从第 3 到第 4，`图片 反色 Windows` 从第 1 到第 2。更新首页后，内容和索引都有可能影响排名。具体观察时间和完整列表见[复查数据](stability.json)。

<details>
<summary>逐条查看 16 个问题的排名</summary>

| 检索式 | 发布前 | 12-16 02:42 | 12-16 19:06 | 12-17 01:42 |
|---|---:|---:|---:|---:|
| `windows invert colors monitor` | 2 | 2 | 2 | 2 |
| `NVIDIA color filter Windows` | 3 | 3 | 4 | 4 |
| `windows per-monitor inversion in:readme` | — | — | — | — |
| `invert colors monitor windows in:description` | 1 | 1 | 1 | 1 |
| `"grayscale" "per-monitor" in:readme` | — | — | — | — |
| `"双屏" "黑白" "阅读" in:readme` | 5 | 5 | 5 | 5 |
| `"invert" "PDF" "NVIDIA" in:readme language:C#` | 5 | 5 | 5 | 5 |
| `"grayscale" "NVIDIA" in:description` | — | — | — | — |
| `副屏 反色` | 1 | 1 | 1 | 1 |
| `扫描 阅读 夜间 in:readme` | — | — | — | — |
| `主屏 副屏 灰底 in:readme` | — | 2 | 2 | 2 |
| `图片 反色 Windows` | 1 | 1 | 1 | 2 |
| `dark mode scanned PDF Windows` | 2 | 2 | 2 | 2 |
| `single monitor invert colors` | 1 | 1 | 1 | 1 |
| `"dark mode" "second monitor" "PDF" in:readme` | 20 | — | — | — |
| `"scanned" "invert" "monitor" in:readme language:C#` | — | — | — | — |

</details>

**对其他作者最实用的一点**　把用户的一句话写完整。交代在哪台设备上、哪一块屏幕、什么内容会变、什么必须保持不变，再给一条只读检查和一条能恢复的操作路径。[发布检查表与盲测提问模板](release-checklist.md)

本实验没有部署追踪或收集访客身份。项目被测试代理找到过，不能由此推断已有外部 AI 自发推荐、下载或使用它。
