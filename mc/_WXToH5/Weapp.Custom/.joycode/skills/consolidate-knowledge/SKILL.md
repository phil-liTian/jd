---
name: consolidate-knowledge
description: 扫描待审队列，将已审核的学习卡合并到正式 memory/rules，并更新索引。触发词：合并知识、审核学习、整理待审、consolidate、清理 pending、知识入库、批量合并。当 `.joycode/memory/pending/` 有待审学习卡时使用。
---

# 合并知识（consolidate-knowledge）

## 0. 一句话定位

扫描 `.joycode/memory/pending/` 待审队列，对每张学习卡判断归属、去重、合并到正式 `memory/` 或 `rules/`，并更新 `MEMORY.md` / `rules/README.md` 索引。**合并需用户确认**，不自动直接写入正式库。

## 1. 何时触发

- 用户说"合并知识" / "审核学习" / "整理待审" / "知识入库"
- `/skill:reflect` 后用户确认要落地反思成果
- `pending/` 目录积累了多条学习卡，用户主动清理
- 定期维护时（建议每周或每个迭代结束时）

## 2. 合并流程

### 步骤 1：扫描待审队列

```bash
ls .joycode/memory/pending/
```

读取所有 `.md` 文件（排除 `README.md`），提取每张卡的 `proposed_target`、`trigger`、`confidence`。

### 步骤 2：逐条分析

对每张学习卡，判断：

| 判断项 | 逻辑 |
|---|---|
| 归属是否正确 | `proposed_target` 指向 memory 还是 rules——普适硬约束→rules，特定组件/接口/数据流→memory，流程性→skill |
| 是否已有条目 | 读 `MEMORY.md` 索引和对应 `rules/README.md`，看是否已覆盖 |
| 去重 | 多张卡讲同一件事 → 合并为一条 |
| 冲突 | 新知识与已有条目矛盾 → 标记冲突，优先新知识但保留旧条目引用 |

### 步骤 3：生成合并方案

输出一份合并方案表（不直接写文件），供用户审核：

```markdown
# 知识合并方案 — 2025-09-11

## 待合并：3 条

| # | 学习卡 | 归属 | 动作 | 置信度 | 说明 |
|---|---|---|---|---|---|
| 1 | dataset-camelcase-bug | rules/dataset-naming.md | 更新 | high | 补充"归一化也要应用别名" |
| 2 | config-savevalue-miss | memory/配置中心saveValue写值机制.md | 更新 | high | 补充 saveValue vs saveConfig 场景 |
| 3 | scroll-hide-scrollbar | memory/scroll_view_hide_scrollbar.md | 新建 | medium | 新条目 |

## 冲突：0 条

## 跳过：1 条
- pending/2025-09-10-xxx.md — confidence: low，建议补充上下文后重新提交

## 索引更新
- MEMORY.md：新增 1 条索引（scroll-hide-scrollbar）
- rules/README.md：无变化
```

### 步骤 4：用户确认后执行

用户确认后，逐条执行：

1. **更新正式文件** — 按 `proposed_target` 写入 `memory/` 或 `rules/`
2. **更新索引** — `MEMORY.md`（memory 条目）/ `rules/README.md`（rules 条目）
3. **清理待审卡** — 根据卡片价值区分处理：
   - **已合并到正式库的卡** → **直接删除**（内容已进入正式文件，归档副本是纯重复，无保留价值）
   - **无具体内容的空壳卡**（auto-capture 但错误/正确做法为"待人工补充"）→ **直接删除**（无复用知识，合并方案中已标为跳过）
   - **含独特上下文细节但未合并的卡**（如 confidence: low 暂缓合并）→ 保留在 `pending/`
4. **输出结果** — 列出已合并条目、更新过的文件路径、已删除的卡片

### 步骤 5：跨 Agent 同步检查

合并后检查各 agent 的知识入口是否仍指向 `.joycode/`：

| Agent | 入口 | 检查 |
|---|---|---|
| pi | `.pi/APPEND_SYSTEM.md` | 读路径已打通，无需改 |
| Claude Code | `.claude/skills` → 软链 `.joycode/skills/` | 读路径已打通，无需改 |
| JC | `.joycode/` 原生 | 无需改 |

> 所有 agent 的知识读取都最终指向 `.joycode/`，合并后新会话自动生效。

## 3. 归属决策树

```
这条知识是什么性质？
├─ 任何项目/组件都应遵守的写法（命名、CSS、WXML 约束）
│   → rules/<分类>.md
├─ 特定组件/接口/数据流/商场的实现细节或踩坑
│   → memory/<主题>.md
├─ 多步骤流程性知识（创建组件、发布、排查日志）
│   → skills/<name>/SKILL.md（提示用户手动更新或新建 skill）
└─ 不确定
    → 保留在 pending/，标 confidence: low，等下次补充
```

## 4. 索引格式

### MEMORY.md 条目格式

```markdown
- [<标题>](<文件名>.md) — <一句话描述>
```

### rules/README.md 条目格式

```markdown
- [`<文件名>.md`](<文件名>.md) — <一句话描述>
```

## 5. Quick Reference

| 操作 | 命令/路径 |
|---|---|
| 扫描待审队列 | `ls .joycode/memory/pending/` |
| 生成合并方案 | `/skill:consolidate-knowledge`（输出方案表） |
| 确认合并 | 用户确认后执行写入 |
| 清理已合并卡 | **直接删除**（内容已在正式库，归档副本是重复） |
| 清理空壳卡 | **直接删除**（无具体内容，无复用价值） |
| 查看正式库 | `read .joycode/memory/MEMORY.md` / `read .joycode/rules/README.md` |

## 6. Common Mistakes

- 未经用户确认直接写正式库 → ❌ 必须先出方案表，确认后执行
- 已合并的卡归档到 `pending/archived/` 而非删除 → ❌ 内容已进正式库，归档副本是纯重复，直接删除
- 空壳卡（待人工补充）也归档保留 → ❌ 无具体内容的卡直接删除，不保留
- 忘记更新索引 → ❌ `MEMORY.md` / `rules/README.md` 必须同步更新
- 把特定组件踩坑放进 rules → ❌ rules 只放普适约束
- 合并后不检查跨 agent 同步 → ⚠️ 确认各 agent 入口仍指向 `.joycode/`
