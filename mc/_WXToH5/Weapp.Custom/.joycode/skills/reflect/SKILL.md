---
name: reflect
description: 会话结束前的自动反思，扫描本次会话中的纠正、报错、重复犯错，批量生成学习卡写入待审队列。触发词：反思、reflect、会话总结、回顾本次、session reflection、结束前反思、/skill:reflect。在会话即将结束或用户要求回顾时触发。
---

# 会话反思（reflect）

## 0. 一句话定位

会话结束前扫描本次交互中的纠正、构建报错、重复犯错和成功模式，批量生成学习卡写入 `.joycode/memory/pending/`，并输出一份会话反思报告。是 `capture-learning` 的批量版本。

**核心原则**：反思是主动的、全面的；每条发现都走 `pending/` 待审，不直接改正式库。

## 1. 何时触发

- 用户说"反思一下" / "回顾本次" / "总结一下这次会话" / "reflect"
- 会话即将结束（用户说"就这样" / "好了" / "收工"）
- 长会话（20+ 轮交互）结束后主动建议
- 完成一个完整任务后用户要求复盘
- `/skill:reflect` 显式触发

## 2. 反思维度

扫描本次会话，从以下维度提取学习点：

| 维度 | 信号 | 学习卡 trigger |
|---|---|---|
| 被纠正 | 用户说了"不对"/"应该是"/回滚了代码 | `user_correction` |
| 构建报错 | eslint/typecheck/build/`wxa audit` 报错且 rules 未覆盖 | `build_failure` |
| 重复犯错 | 同类错误出现 2+ 次 | `repeated_mistake` |
| 新发现 | 发现了 rules/memory 未记录的约定/口径/数据层级 | `new_discovery` |
| 成功模式 | 某个实现方式被验证有效且可复用 | `new_discovery` |
| 失效 memory | 加载了某条 memory 但仍然犯错 → memory 表述需改进 | `repeated_mistake` |

## 3. 反思流程

### 步骤 1：扫描会话

回顾本次会话的所有交互，识别上述 6 个维度的信号。

### 步骤 2：去重与过滤

- 与已有 `memory/` / `rules/` 条目高度重合的 → 跳过（除非表述需改进）
- 与 `pending/` 已有卡重复的 → 合并到旧卡
- 纯笔误、无规律性的 → 跳过
- confidence 低的模糊感受 → 仍记录，标 `low`

### 步骤 3：批量生成学习卡

对每条值得记录的发现，按 `capture-learning` skill 的学习卡格式生成，写入 `.joycode/memory/pending/`。

### 步骤 4：输出反思报告

生成一份会话反思报告（直接输出给用户，不写文件）：

```markdown
# 会话反思报告 — 2025-09-11

## 本次会话概况
- 交互轮次：N 轮
- 涉及任务：<简述>
- 涉及商场/组件：<简述>

## 捕获学习点：N 条

### 1. [high] dataset 别名映射遗漏
- **触发**：user_correction
- **错误**：customActivity 组件 coupon sourceType 别名只在 fetch 映射
- **正确**：取数和归一化两处都要映射
- **归属**：memory/dataset大对象丢字段.md（更新）
- **已写入**：pending/2025-09-11-dataset-alias-normalize.md

### 2. [medium] scroll-view 隐藏滚动条
- **触发**：new_discovery
- **发现**：scroll-view 隐藏滚动条的标准写法
- **归属**：memory/scroll_view_hide_scrollbar.md（新建）
- **已写入**：pending/2025-09-11-scroll-hide-scrollbar.md

## 跳过：M 条
- <简述跳过原因>

## 建议下一步
- 运行 `/skill:consolidate-knowledge` 审核合并本次捕获的学习卡
- 其中 N 条标为 high 置信度，建议优先审核
```

### 步骤 5：引导合并

报告末尾提示用户可运行 `/skill:consolidate-knowledge` 审核合并。

## 4. 质量要求

- **全面但不滥记**：宁缺毋滥，每条卡要有明确的错误/发现和可操作的正确做法。
- **诚实标注置信度**：模糊的发现标 `low`，明确的标 `high`。
- **聚焦可复用知识**：只记对未来会话有价值的，不记一次性琐事。
- **不越权**：只写 `pending/`，不直接改正式库。

## 5. Quick Reference

| 操作 | 动作 |
|---|---|
| 触发反思 | `/skill:reflect` 或会话结束前主动触发 |
| 写入学习卡 | `.joycode/memory/pending/YYYY-MM-DD-<关键词>.md` |
| 输出报告 | 直接输出给用户，不写文件 |
| 后续合并 | `/skill:consolidate-knowledge` |

## 6. 与其他 skill 的关系

```
capture-learning    ← 单次纠正，即时捕获（点状）
       ↓
reflect             ← 会话结束，批量反思（面状）
       ↓
consolidate-knowledge ← 定期合并，审核入库（固化）
```

三者构成 **捕获 → 反思 → 固化** 的自进化闭环。

## 7. Common Mistakes

- 反思报告太长淹没重点 → ❌ 每条学习点 3-5 行，详细内容在学习卡里
- 把一次性琐事也记录 → ❌ 只记可复用知识
- 直接改正式 memory/rules → ❌ 只写 `pending/`
- 反思完不引导合并 → ❌ 报告末尾提示下一步
- 编造会话中没发生过的事 → ❌ 只基于实际交互提取
