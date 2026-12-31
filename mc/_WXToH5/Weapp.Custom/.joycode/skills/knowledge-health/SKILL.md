---
name: knowledge-health
description: 检查知识库自身健康度——发现失效 memory、rules 重叠冲突、skill 覆盖缺口、pending 积压。触发词：知识库健康、health check、检查 memory、检查 rules、知识有效期、knowledge-health、知识库体检、清理知识库。
---

# 知识库健康检查（knowledge-health）

## 0. 一句话定位

定期检查 `.joycode/` 知识库的健康度：memory 条目是否失效、rules 是否有重叠冲突、skills 是否覆盖了常见任务、pending 队列是否积压。输出健康报告 + 修复建议。

## 1. 何时触发

- 用户说"知识库体检" / "检查 memory" / "health check" / "清理知识库"
- 定期维护（建议每月一次）
- 合并大量知识后做一次体检
- 感觉 agent 某条 memory 加载了但没用 → 排查失效条目

## 2. 检查维度

| 维度 | 检查内容 | 严重度 |
|---|---|---|
| **失效 memory** | 某条 memory 被加载后 agent 仍犯错（需结合 mining-sessions） | 🔴 高 |
| **过期 memory** | 引用的组件/接口/路径已不存在于代码库 | 🔴 高 |
| **rules 重叠** | 两条 rules 描述同一件事 | 🟡 中 |
| **rules/memory 越界** | memory 里放了普适约束，或 rules 里放了特定组件细节 | 🟡 中 |
| **索引漂移** | MEMORY.md / rules/README.md 索引与实际文件不一致 | 🟡 中 |
| **skill 覆盖缺口** | 常见任务类型没有对应 skill | 🟢 低 |
| **pending 积压** | pending/ 积压过多未审核学习卡 | 🟡 中 |
| **孤儿文件** | memory/rules 目录有文件但索引未收录 | 🟡 中 |

## 3. 使用流程

```bash
# 完整体检
python3 .joycode/skills/knowledge-health/scripts/health_check.py

# 只检查 memory
python3 .joycode/skills/knowledge-health/scripts/health_check.py --scope memory

# 只检查 rules
python3 .joycode/skills/knowledge-health/scripts/health_check.py --scope rules

# 检查 pending 积压
python3 .joycode/skills/knowledge-health/scripts/health_check.py --scope pending

# 输出 JSON
python3 .joycode/skills/knowledge-health/scripts/health_check.py --output json
```

### 参数

| 参数 | 默认 | 说明 |
|---|---|---|
| `--scope` | all | `all` / `memory` / `rules` / `pending` / `index` |
| `--output` | report | `report`（人类可读）/ `json`（机读） |
| `--fix` | 关 | 加上则自动修复可安全修复的问题（如索引漂移） |

## 4. 与其他 skill 的关系

```
mining-sessions  ← 从历史发现 agent 仍犯的错（失效 memory 候选）
       ↓
knowledge-health ← 本 skill：交叉验证知识库健康度
       ↓
consolidate-knowledge ← 修复后重新合并
```

## 5. Quick Reference

| 操作 | 命令 |
|---|---|
| 完整体检 | `python3 .joycode/skills/knowledge-health/scripts/health_check.py` |
| 检查 memory | `--scope memory` |
| 自动修索引 | `--fix`（仅修索引漂移等安全项） |
| 输出 JSON | `--output json` |

## 6. Common Mistakes

- 体检后不修复 → ❌ 体检报告里每条问题都有修复建议，逐条处理
- 直接 `--fix` 不先预览 → ❌ 先看 report，确认后再 `--fix`
- 体检频率太高 → 每月一次足够，频繁体检是浪费
