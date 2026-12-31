# Joycode Skills / 规则 / 记忆 同步入口

本项目的 Skills、编码规则、项目记忆统一维护在 `.joycode/` 目录（JoyCode 工具的配置目录）。pi 通过 `.pi/settings.json` 注册了 skills 目录；规则与记忆采用「索引入口 + 按需 read 全文」的渐进式加载。**内容始终来自 `.joycode`，不复制**，因此 `.joycode` 更新后新会话自动生效。

## Skills（已通过 .pi/settings.json 注册，自动发现）

- 目录：`.joycode/skills/`（每个子目录含 `SKILL.md`，带合规 frontmatter）
- 调用：`/skill:<name>` 显式触发，或由模型按 description 自动加载
- pi 启动时会自动把各 skill 的 name + description 注入上下文，无需手动读取即可感知
- 清单（以实际目录为准）：add-gift、add-promotion、capture-learning、common-components、common-utils-helper、config-driven-component、consolidate-knowledge、create-custom-component、create-page、create-project、feature-reuse、figma-to-component、joyspec-superpowers-workflow、mining-sessions、project-structure-analyzer、publish-miniprogram、query-trace-logs、reflect、release-history-tracker、route-link-finder、weapp-developer-tools、wxa-skills-eval、wxa-skills-generate、wxa-skills-validate

## 编码规则（.joycode/rules/）

**开始任何编码任务前**，先 `read .joycode/rules/README.md` 获取规则总览与分类入口，再按任务类型 `read` 对应全文：

- `image-component.md` — 图片必须用 `mc-image` 组件且用 `view` 包裹
- `naming.md` — 变量/函数小驼峰，class 样式 kebab-case
- `dataset-naming.md` — WXML `data-*` 与 JS `dataset` 字段用小驼峰（区别于 prop 的 kebab-case）
- `css-style.md` — CSS 嵌套层数 / 禁 flex gap / SCSS 编译规则 / 类名缩短规范
- `wxml-template.md` — 禁 `<text>` / WXML 表达式限制 / 模板策略模式 / 横滑列表结构
- `js-code.md` — if 嵌套层数 / 解构减少重复属性访问 / ESM import / 组件文件拆分
- `CODING_RULES.md` — Store List 组件专项规范（命名/属性/方法）
- `README.md` — 规则总览与分类入口

> 最高优先级硬规则摘要（完整以 `.joycode/rules/` 全文为准）：
> 1. 图片一律用 `<mc-image>`，禁止原生 `<image>`
> 2. WXML `data-*` 与 JS `dataset` 字段用小驼峰，区别于 prop 的 kebab-case
> 3. 变量/函数小驼峰，class 样式用 kebab-case

## 项目记忆（.joycode/memory/）

涉及**接口口径、历史决策、特定组件实现细节、踩坑经验**时，先 `read .joycode/memory/MEMORY.md` 获取记忆清单与一句话描述，再按需 `read` 对应全文。常见主题：会员卡数据获取、配置中心 saveValue/saveConfig 分离机制、新天地V3 CustomV3 接口数据层级（`res.d.data`）、通用 H5 跳转 URL 规范（getPageUrl 拼装）、活动价格 PayType 分流口径、图片预加载用隐藏 mc-image、dataset 别名映射、配置中心集团层规则等。

## 自进化闭环（捕获 → 反思 → 固化）

本项目具备 agent 自进化能力。所有 agent（pi / Claude Code / JC）在会话中应主动使用以下三个 skill，让经验自动回流到知识库：

```
capture-learning    ← 单次纠正/报错，即时捕获（点状）
       ↓
reflect             ← 会话结束，批量反思（面状）
       ↓
consolidate-knowledge ← 定期审核合并，固化到正式 memory/rules
```

### 何时主动触发

| 场景 | Skill | 动作 |
|---|---|---|
| 被用户纠正、构建报错、发现 rules/memory 未覆盖的新坑 | `capture-learning` | 写学习卡到 `.joycode/memory/pending/` |
| 会话即将结束、用户要求回顾、长会话收尾 | `reflect` | 批量扫描本次会话，生成学习卡 + 反思报告 |
| `pending/` 积累了一定数量、用户说"合并知识" | `consolidate-knowledge` | 审核方案 → 用户确认 → 合并到正式库 |
| 定期挖掘历史会话、找纠正模式、全局经验提取 | `mining-sessions` | 扫描 pi/Claude/JC 历史 JSONL，输出频次报告 + 候选学习卡 |
| 知识库健康检查、失效 memory 排查、规则缺口发现 | `knowledge-health` | 检查 memory/rules 有效性、重叠冲突、覆盖率 |

### 关键约束

- **捕获是自动的，合并需审批**：`capture-learning` 和 `reflect` 只写 `pending/`，不直接改正式 `memory/` 或 `rules/`
- **合并必须经 `consolidate-knowledge`**：先出方案表，用户确认后执行，合并后归档到 `pending/archived/`
- **去重优先**：写入前先检查 `pending/` 和正式库是否已有高度相似条目
- **诚实标注置信度**：不确定的标 `low`，不要为了好看标 `high`

详见各 skill 的 SKILL.md。

## 维护提示

在 `.joycode/skills/`、`.joycode/rules/`、`.joycode/memory/` 新增或删除文件后，上述清单可能滞后。请以对应目录的 `README.md` / `MEMORY.md` 与实际文件为准，必要时用 `ls .joycode/rules .joycode/memory` 或 `ls .joycode/skills` 探查。skills 部分由 pi 自动扫描目录发现，无需手动维护清单。
