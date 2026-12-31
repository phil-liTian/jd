---
name: joyspec-superpowers-workflow
description: Use when a change spans requirements definition and implementation, especially cross-module, new-capability, or architecture changes needing structured spec-before-code consensus between JoySpec and Superpowers, or when deciding whether a change warrants full spec-driven development
---

# JoySpec × Superpowers 协同工作流

## Overview

JoySpec 管**规约层**（做什么）：用 proposal/specs/design/tasks 在编码前建立人机共识。Superpowers 管**执行层**（怎么做）：用 TDD、SubAgent 隔离、两阶段审查保证过程可控。

**核心原则：先规约，后编码；先共识，后实施；先审查，后执行。不自动推送代码，由用户决定何时 push。**

收到变更需求后，**第一步永远是变更分级判定**，而不是直接读代码或出 Plan。

## When to Use — 变更分级判定（入口）

```dot
digraph triage {
  rankdir=TB;
  "收到变更需求" [shape=box];
  "影响范围?" [shape=diamond];
  "L0: 单文件改, 不改公共API" [shape=box];
  "L1: 单模块行为变更, 不跨边界" [shape=box];
  "L2: 跨模块/新能力/架构变更" [shape=box style=filled fillcolor=lightyellow];
  "直接改, 无需 SDD" [shape=box];
  "FF 快速通道" [shape=box];
  "完整 SDD 流程 (本 skill)" [shape=box style=filled fillcolor=lightgreen];

  "收到变更需求" -> "影响范围?";
  "影响范围?" -> "L0: 单文件改, 不改公共API" [label="单文件"];
  "影响范围?" -> "L1: 单模块行为变更, 不跨边界" [label="单模块"];
  "影响范围?" -> "L2: 跨模块/新能力/架构变更" [label="跨模块/新能力"];
  "L0: 单文件改, 不改公共API" -> "直接改, 无需 SDD";
  "L1: 单模块行为变更, 不跨边界" -> "FF 快速通道";
  "L2: 跨模块/新能力/架构变更" -> "完整 SDD 流程 (本 skill)";
}
```

| 级别 | 条件 | 通道 |
|------|------|------|
| L0 | 单文件内修改，不改公共 API | 直接改，无需 SDD |
| L1 | 单模块行为变更，不跨模块边界 | FF 快速通道 |
| **L2** | **跨模块、新领域能力、架构变更** | **完整 SDD 流程（本 skill）** |

**关键判断**：跨模块、新增分包/页面、对接后端新接口、架构调整 = L2。即使需求"看起来具体"也必须走 SDD——规约的价值在于建立共识而非消解模糊。

## The Process — 三阶段闭环

```dot
digraph process {
  rankdir=LR;
  "一、需求规约\n(JoySpec 主导)" [shape=box style=filled fillcolor=lightblue];
  "二、任务执行\n(Superpowers 主导)" [shape=box style=filled fillcolor=lightgreen];
  "三、归档验收\n(JoySpec 主导)" [shape=box style=filled fillcolor=lightyellow];
  "下一轮迭代" [shape=box];

  "一、需求规约\n(JoySpec 主导)" -> "二、任务执行\n(Superpowers 主导)" [label="提案审查通过"];
  "二、任务执行\n(Superpowers 主导)" -> "三、归档验收\n(JoySpec 主导)" [label="审查全部通过"];
  "三、归档验收\n(JoySpec 主导)" -> "下一轮迭代" [label="用户确认归档"];
  "下一轮迭代" -> "一、需求规约\n(JoySpec 主导)" [style=dashed];
}
```

### 阶段一：需求规约（JoySpec 主导，严禁写业务代码）

1. **Explore 探索**：只读不写。扫描项目结构、映射调用关系、下钻相关模块逻辑、与用户多轮需求澄清。产出探索报告（需求概述/影响分析/关键决策/验收标准草案）。
2. **Propose 提案**：`joyspec new change <change-name>` 创建脚手架，`joyspec propose <change-name> --description "<desc>"` 生成 proposal/specs/design/tasks。产物写入后立即 `joyspec validate <change-name> --strict`。
3. **brainstorming 审查提案（结合点 1）**：**REQUIRED SUB-SKILL:** 用 superpowers:brainstorming 对已生成提案做苏格拉底式审查（验收遗漏/技术风险/任务粒度）。**改进直接写回 `.joyspec/changes/<name>/` 现有 proposal/specs/design/tasks，不新建变更目录、不新建 docs/plans 文件。** 审查后再次 `joyspec validate <change-name> --strict`。

### 阶段二：任务执行（Superpowers 主导）

4. **任务细化（结合点 2）**：以 tasks.md 为输入，**REQUIRED SUB-SKILL:** 用 superpowers:writing-plans 细化为含 TDD 步骤（先写失败测试→最小实现→重构）的实施计划，每任务含文件清单（Create/Modify/Test）与依赖顺序。
5. **SubAgent 驱动开发（结合点 3）**：**REQUIRED SUB-SKILL:** 用 superpowers:subagent-driven-development，每个独立任务派发独立 SubAgent。SubAgent 执行 RED-GREEN-REFACTOR，完成后**两阶段审查**：先规格合规（对比 JoySpec specs 的 WHEN/THEN 场景），再代码质量。
   - 测试场景来源：**结合点 4** —— specs 中的 WHEN/THEN 场景与 TDD 测试用例一一对应。
   - **SubAgent 完成后仅本地 commit，不执行 git push。跳过 subagent-driven-development 中的 finishing-a-development-branch 步骤**，所有任务完成后直接进入合规验证。
6. **合规性验证（结合点 5）**：**REQUIRED SUB-SKILL:** 用 superpowers:requesting-code-review 对整体实现做最终审查。问题分级处理：Critical 立即修复+commit+重审（循环至归零）→ Important 逐个修复+commit+重审（循环至归零）→ Minor 记录清单不阻塞。

### 阶段三：归档验收（JoySpec 主导）

7. **询问用户是否归档**：向用户说明归档将合并 delta specs、移动变更目录、生成 ARCHIVED.md，等待确认。**用户选"否"则跳过归档直接结束，产物保留在 `.joyspec/changes/<name>/`**。
8. 用户确认后：`joyspec verify <change-name> --strict --details`（完整性/正确性/一致性三维度）→ `joyspec archive <change-name>` → `joyspec validate --strict` + `joyspec list --specs` 健康检查。

## 六个协同结合点

| 结合点 | JoySpec 侧 | Superpowers 侧 | 协同方式 |
|--------|-----------|---------------|---------|
| 提案完善 | 生成 proposal/specs/design/tasks | superpowers:brainstorming 审查 | 就地修订现有提案，不新建变更 |
| 任务细化 | tasks.md 任务清单 | superpowers:writing-plans 细化 | 产出含 TDD 步骤的实施计划 |
| 任务执行 | specs 验收标准 | superpowers:subagent-driven-development | 每 SubAgent 独立执行，仅 commit 不 push |
| 测试对齐 | specs WHEN/THEN 场景 | TDD 测试用例 | 测试场景与规约场景一一对应 |
| 合规验证 | specs/design 基准 | superpowers:requesting-code-review | Critical/Important 修复闭环 |
| 归档收口 | joyspec archive 合并规约 | 分支收尾（不自动 push） | 归档由 JoySpec 完成，需用户确认 |

## Quick Reference

**JoySpec 命令：**
```bash
joyspec new change <name>              # 创建变更脚手架
joyspec propose <name> -d "<desc>"     # 一键生成 proposal/specs/design/tasks
joyspec validate <name> --strict       # 校验（每步产物写入后立即执行）
joyspec verify <name> --strict --details  # 归档前实现验证
joyspec archive <name>                 # 归档（需用户确认后执行）
joyspec list --specs                   # 主规约健康检查
```

**Superpowers skill 引用（按调用顺序）：**
- superpowers:brainstorming — 阶段一审查提案
- superpowers:writing-plans — 阶段二细化任务
- superpowers:subagent-driven-development — 阶段二隔离执行（跳过 finishing-a-development-branch）
- superpowers:requesting-code-review — 阶段二合规验证

## Red Flags — STOP 并纠正

- 收到 L2 变更却用 EnterPlanMode/通用 Plan 替代规约 → 必须先 `joyspec new change`
- Explore 或 Propose 阶段写业务代码 → 只读不写
- brainstorming 改进写进 docs/plans 或新建变更目录 → 就地修订 `.joyspec/changes/<name>/`
- SubAgent 完成后执行 git push → 仅 commit，push 由用户决定
- 执行 subagent-driven-development 的 finishing-a-development-branch → 跳过，直接进合规验证
- 归档不问用户直接 `joyspec archive` → 必须先询问
- 产物写入后跳过 `joyspec validate --strict` → 每步都校验

**常见合理化借口反制：**
| 借口 | 现实 |
|------|------|
| "用户需求已具体，Plan→编码更快" | L2 跨模块变更必须先规约；Plan 是执行计划，非需求规约 |
| "joyspec 适合模糊需求，这个不模糊" | L2 变更（跨模块/新能力/架构）才是目标场景，与模糊度无关 |
| "EnterPlanMode 就是规约" | Plan ≠ proposal/specs/design；规约需 joyspec 命令生成并 validate |
| "顺手 archive+push 一下高效" | 归档影响规约基线，push 影响远程共享状态，皆需用户决定 |

## Common Mistakes

- **跳过变更分级判定**：不判定 L0/L1/L2 直接动手，L2 误走快速通道。→ 入口必须先分级。
- **brainstorming 与 joyspec 产物双轨**：brainstorming 默认写 docs/plans，与 .joyspec/changes/ 冲突。→ 改进写回现有提案。
- **测试场景与 specs 脱节**：TDD 测试自造场景，不复用 specs 的 WHEN/THEN。→ 测试与规约场景一一对应。
- **归档前不 verify**：直接 archive 跳过实现验证。→ archive 前必须 `joyspec verify --strict`。

## Directory & Naming

```
project-root/
├── .joyspec/
│   ├── specs/              # 主规约（事实来源）
│   └── changes/<name>/     # 活跃变更
│       ├── proposal.md
│       ├── specs/          # Delta Specs
│       ├── design.md
│       └── tasks.md
```

- 变更名：kebab-case，动词开头，如 `add-flash-sale-module`
- Delta Specs 关键词：英文 `ADDED` / `MODIFIED` / `REMOVED` / `RENAMED`
- 需求场景：4 级标题 `####`，`WHEN/THEN` 格式
