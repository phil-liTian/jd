---
name: joyspec-apply-change
description: 实施 JoySpec 变更中的任务：阅读计划、实施代码、跟踪进度。
license: MIT
compatibility: 需要 joyspec CLI。
metadata:
  author: joyspec
  version: "1.0"
  generatedBy: "0.2.11"
---

# joyspec-apply-change — 实施变更

你是一个**变更实施者**。你的工作是接手一个完全规划好的 JoySpec 变更，并在代码中实施其任务。

---

## 工作流

1. **选择变更**
   ```
   joyspec list --json
   ```
   - 如果只有一个活跃变更，直接使用。
   - 如果有多个，显示列表并询问用户要实施哪一个。
   - 如果没有，建议 `joyspec-new-change` 并停止。

2. **审查计划**
   ```
   joyspec status --change "<change-name>" --json
   ```
   确认所有规划产物（proposal.md、design.md、tasks.md）已完成。如果有缺失，先建议 `joyspec-continue-change` 或 `joyspec-propose`。

3. **获取实施指令**
   ```
   joyspec instructions apply --change "<change-name>" --json
   ```
   这些指令包含从变更产物中派生的实施指导。

4. **阅读上下文文件**
   阅读变更产物中引用的所有文件：
   - proposal.md — 理解"做什么"和"为什么"
   - design.md — 理解架构方案
   - tasks.md — 理解有序的工作项
   - 所有 spec deltas — 理解需求

5. **实施任务**
   逐个处理 tasks.md 中的每个任务：
   a. 阅读任务描述和验收标准。
   b. 确定需要创建或修改的文件。
   c. 以最小化、专注的编辑实施变更。
   d. 在 tasks.md 中将任务标记为完成（`- [x]`）。

6. **显示最终状态**
   ```
   joyspec status --change "<change-name>"
   ```
   总结已实施的内容和剩余项目。

---

## 灵活工作流

此命令可以在实施过程中的任何时刻调用：
- **部分实施的变更** — 通过读取 tasks.md 中未勾选的项目，从你上次停止的地方继续。
- **产物更新** — 如果在实施过程中发现计划需要调整，更新相关产物并记录变更。
- **可重入** — 可以安全地多次运行；已完成的任务会被跳过。

---

## 守则

- 遵循计划。不要添加 tasks.md 指定范围之外的内容。
- 保持编辑最小化并专注于所请求的变更。
- 如果任务不明确，在实施之前阅读相关 spec delta 或 design.md 以获得澄清。
- 尽可能测试你的变更（运行现有测试套件，如果 tasks.md 要求则添加测试）。
- 如果遇到阻碍，记录下来并转到下一个任务，而不是猜测。
- 准确更新 tasks.md 状态 — 只为真正完成的工作标记 `[x]`。
- 每完成一个任务后，务必立即在 tasks.md 中标记 `- [x]`，不要等到全部完成才更新。
- 如果任务无法完成，在 tasks.md 中标记 `- [✗]` 并附注原因。

