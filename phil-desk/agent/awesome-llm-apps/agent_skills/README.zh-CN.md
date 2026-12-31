# 🧩 Agent Skills（智能体技能）

**即插即用的技能包，适用于 Claude Code、Codex、Cursor、OpenClaw、Hermes、Antigravity，以及任何兼容 [SKILL.md](https://agentskills.io) 规范的智能体。**

技能是一个包含 `SKILL.md` 文件的文件夹，可附带脚本和参考资料。智能体会在需要时自动发现并加载。一个技能包可以跨 Claude Code、Codex、Cursor 及其他编程智能体使用。

## 入选标准

大多数注册表上的"技能"只是纯文本的提示词集合——模型早就知道的建议，套上了一层 frontmatter 的外衣。这里的技能必须真正发挥价值：

- **真实脚本** — 确定性的工作以代码执行，而非靠 token 生成完成
- **深度参考资料** — 丰富内容按需加载，并标注来源
- **用证据说话，不靠感觉** — 技能中的每一个论断都必须可被验证
- **默认本地运行、保护隐私** — 不声明则不发起网络请求，数据不离开本机
- **发布前经过测试** — 在真实输入上验证，而非仅跑通顺序用例

## 技能列表

| 技能 | 功能说明 |
|---|---|
| [🧠 advisor-orchestrator-worker](advisor-orchestrator-worker/) | 将你的智能体变为三层模型团队的编排者：廉价的无状态 Worker 并行处理，昂贵的 Advisor 仅在关键决策点介入，每步之间设有验证关卡——并设有预算上限，防止单次运行烧穿 API 账单 |
| [🏺 commit-archaeologist](commit-archaeologist/) | 从本地 Git 历史中重建某个文件或代码区域存在的原因，包括引入它的提交、后续修改、频繁伴随出现的文件、当前归属及意图线索 |
| [🩺 dependency-doctor](dependency-doctor/) | 对依赖清单进行深度检查，发现标准库的遮蔽式锁版本、过时的向后移植包、未锁定的条目、重复或冲突的约束，以及可选启用的 PyPI 已撤回版本 |
| [🪦 project-graveyard](project-graveyard/) | 扫描你的机器上那些死掉的副业项目，从 Git 历史中解析每个项目的死亡原因（部署恐惧、付费墙阻断、被新项目取代），展示你的个人"项目失败规律"，并对最有可能复活的项目提供复活方案——每次处方都附带复发追踪 |
| [🔭 scope-creep-detector](scope-creep-detector/) | 对比 diff 与其声明意图，标记无关文件和范围蔓延信号，并建议哪些内容应保留、拆分或说明理由 |
| [♾️ self-improving-agent-skills](self-improving-agent-skills/) | 使用 Gemini 和 ADK 自动优化智能体技能 |
| [🎙️ thinking-out-loud](thinking-out-loud/) | 在智能体行动前审计它的理解：对任意语音漫谈，它会回显一份可快速扫读的摘要，将自己的猜测隔离标注、将你的反转内容单独标记——因为追问只能验证模型怀疑的内容，而回显才能验证它所相信的 |

更多技能将陆续发布，每次一个。

## ⚡ 安装

一条命令，适用于任何智能体 — [skills CLI](https://skills.sh) 会自动检测你已安装的工具（Claude Code、Codex、Cursor、Copilot、Antigravity、OpenClaw、Hermes 等编程智能体），并将技能放置到正确的位置：

```bash
npx skills add https://github.com/Shubhamsaboo/awesome-llm-apps/tree/main/agent_skills/<skill>
```

偏好手动安装？克隆仓库后，将技能文件夹复制到你的智能体技能目录即可：

| 智能体 | 技能目录 |
|---|---|
| Claude Code | `~/.claude/skills/` |
| Codex | `~/.codex/skills/` |
| Cursor | `~/.cursor/skills/` |
| GitHub Copilot / VS Code | `~/.copilot/skills/` |
| Antigravity CLI | 项目根目录下的 `.agents/skills/` |
| OpenClaw | `~/.openclaw/skills/` |
| Hermes | `~/.hermes/skills/`（同时读取 `~/.agents/skills/`） |

团队安装：将技能放在仓库内的 `.agents/skills/` 目录下——这是大多数 2026 年智能体（Codex、Cursor、Copilot、Antigravity）读取的共享项目级目录；Claude Code 使用的是 `.claude/skills/`。

## 安装任何技能前请先阅读本节（包括我们自己的技能）

技能以你的智能体权限运行：你的 Shell、你的文件、你的凭证。请像对待软件一样对待它们，而非文档。无论来自我们还是其他任何来源，安装前请仔细阅读 `SKILL.md` 及每一个脚本。这里的技能会预先声明所有网络用途，且不包含安装时执行的逻辑——绝不会让你的智能体执行 `curl | bash` 之类的操作。

每个技能在 [`evals/`](evals/) 目录下都有一个可执行的评估脚本——在克隆仓库后、安装前请先运行它，并注意你**不需要**复制的内容：技能文件夹中只包含运行时所需的文件。