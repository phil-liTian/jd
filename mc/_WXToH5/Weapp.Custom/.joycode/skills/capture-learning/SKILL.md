---
name: capture-learning
description: 捕获 agent 被纠正或踩坑的经验，结构化写入待审队列。触发词：用户纠正、被指出错、构建失败、类型检查报错、回滚代码、"不对"、"应该是"、"又犯了"、"上次说过"、capture-learning、记录教训、学习记录。在 agent 犯错被纠正时主动调用。
---

# 捕获学习（capture-learning）

## 0. 一句话定位

agent 在会话中被纠正、构建报错、或发现已有 memory/rules 未覆盖的新坑时，把这次教训结构化写入 `.joycode/memory/pending/` 待审队列，供 `consolidate-knowledge` skill 定期合并。

**核心原则**：捕获是自动的，合并是需审批的。只记录，不直接改正式 memory/rules。

## 1. 何时触发

满足**任一**条件即应触发：

| 场景 | 信号 |
|---|---|
| 用户纠正 | "不对" / "应该是" / "又犯了" / "上次说过" / 回滚了代码 |
| 构建失败 | eslint / typecheck / build / `wxa audit` 报错且当前 rules 未覆盖 |
| 重复犯错 | 同一类错误在本次会话出现 2+ 次，或 memory 已有类似条目但仍犯错 |
| 新发现 | 发现了一条 rules/memory 未记录的项目约定、接口口径、数据层级 |
| 用户要求 | "记一下这个" / "记录教训" / "这个要写进规则" |

**不触发**：
- 纯粹的代码笔误，无规律性
- 已有 rules 明确覆盖的错误（agent 只是没遵守 → 不需要新知识，需要的是加载已有 rule）
- 用户说"不用记"
- **无法填充具体内容的空壳卡**：如果捕获时无法确定具体的错误和正确做法（错误/正确做法只能写"待人工补充"），**不要创建卡片**。空壳卡只会污染待审队列，不会被合并，最终被删除。要么当场分析上下文填入实质内容，要么不记。

## 2. 学习卡格式

每条学习卡是一个 Markdown 文件，文件名 `YYYY-MM-DD-简短关键词.md`，写入 `.joycode/memory/pending/`。

```markdown
---
timestamp: 2025-09-11T14:30:00+08:00
trigger: user_correction | build_failure | repeated_mistake | new_discovery | user_request
confidence: high | medium | low
status: pending
agent: pi | claude-code | jc | unknown
---

# <一句话标题>

## 上下文

<发生了什么，在哪个组件/页面/接口/商场>

## 错误

<agent 做错了什么，或踩了什么坑>

## 正确做法

<应该怎么做，被纠正后的正确方向>

## 归属判断

proposed_target: memory/<文件名>.md (新建|更新) | rules/<文件名>.md (新建|更新) | skill:<name> (更新)
reasoning: <为什么归到这里——普适硬约束归 rules，特定组件/接口/数据流归 memory，流程性知识归 skill>

## 相关条目

- <已有的 memory/rules 条目，如有>
```

## 3. 写入流程

1. **判断是否值得记录** — 符合第 1 节触发条件且不属于排除项。
2. **填写学习卡** — 按第 2 节格式，字段尽量完整；不确定的字段写 `unknown` 或 `uncertain`，不要编造。
3. **去重检查** — 先 `ls .joycode/memory/pending/` 和 `read .joycode/memory/MEMORY.md`，看是否已有高度相似的待审卡或已合并条目。有则在旧卡追加补充，不新建。
4. **写入文件** — 文件名 `YYYY-MM-DD-<2-4个关键词>.md`，写入 `.joycode/memory/pending/`。
5. **告知用户** — 简短告知"已记录到待审队列，可运行 `/skill:consolidate-knowledge` 审核合并"。

## 4. 写入路径

```
.joycode/memory/pending/
  ├── 2025-09-11-dataset-camelcase-bug.md
  ├── 2025-09-11-config-savevalue-miss.md
  └── README.md  ← 队列说明（首次写入时自动创建）
```

> `pending/README.md` 在首次写入时由 agent 自动创建，说明这是待审队列、合并流程、文件格式。

## 5. 质量要求

- **诚实**：不确定 confidence 标 `low`，不要为了好看标 high。
- **具体**：错误和正确做法要写清组件名/接口名/字段名，不要泛泛说"注意命名"。
- **归属明确**：`proposed_target` 必须填，这是后续合并的依据。
- **不越权**：只写 `pending/`，**绝不直接改** `memory/` 或 `rules/` 正式文件。
- **不写空壳卡**：错误和正确做法必须有实质内容。如果触发时无法判断具体错误或正确做法，**不创建卡片**，而非创建后留"待人工补充"。空壳卡无法合并，只会被 `consolidate-knowledge` 删除。

## 6. Quick Reference

| 操作 | 路径/动作 |
|---|---|
| 写入待审队列 | `.joycode/memory/pending/YYYY-MM-DD-<关键词>.md` |
| 查看待审队列 | `ls .joycode/memory/pending/` |
| 合并到正式库 | `/skill:consolidate-knowledge` |
| 会话结束反思 | `/skill:reflect`（会批量生成学习卡） |

## 7. Common Mistakes

- 直接改正式 memory/rules → ❌ 只写 `pending/`
- 学习卡太笼统（"注意写法"）→ ❌ 要写清组件/接口/字段
- confidence 全标 high → ❌ 不确定就标 low/medium
- 重复记录已有条目 → ❌ 先去重检查
- 编造上下文 → ❌ 不确定的写 `uncertain`
- 创建错误/正确做法留"待人工补充"的空壳卡 → ❌ 无法判断实质内容就不创建，空壳卡只会被删除
