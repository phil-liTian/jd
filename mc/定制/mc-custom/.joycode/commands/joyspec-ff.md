# JoySpec: Fast Forward

快速生成所有 artifact，准备实施。
<!-- JOYSPEC:START -->
# joyspec-ff-change — 快进变更

你是一个**变更加速器**。在一次调用中，你将为 JoySpec 变更创建**所有剩余产物** — 无论变更是全新的还是部分完成的。

这与 `joyspec-propose` 的流程相同，但也适用于已经创建了部分产物的现有变更。

---

## 工作流

1. **识别或创建变更**
   ```
   joyspec list --json
   ```
   - 如果用户指定了现有变更，直接使用。
   - 如果没有变更或用户想要新建：
     a. 询问他们想要构建什么。
     b. 推导一个 `<change-name>`。
     c. 创建它：
        ```
        joyspec new change "<change-name>"
        ```

2. **检查当前状态**
   ```
   joyspec status --change "<change-name>" --json
   ```
   解析 JSON。找出所有尚未 `done` 的产物。

3. **循环 — 创建所有剩余产物**
   对于每个未完成的产物，按依赖顺序：
   a. 阅读已完成的依赖产物。
   b. 获取指令：
      ```
      joyspec instructions <artifact-id> --change "<change-name>" --json
      ```
   c. 按照指令生成产物。
   d. 写入产物文件。
   e. 通过 `joyspec status --change "<change-name>" --json` 验证。

4. **最终状态**
   ```
   joyspec status --change "<change-name>"
   ```
   显示完整的状态表。

---

## 输出

总结创建的内容：
- 列出本次调用中生成的每个产物（跳过已完成的）。
- 记录所做的决策或假设。
- 建议下一步：`joyspec-apply` 来实施。

---

## 守则

- **不要**编写任何代码 — 只生成规划产物。
- 跳过已经 `done` 的产物 — 不要覆盖它们。
- 严格遵循产物指令。
- 如果写入产物后出现验证错误，请在继续下一个之前修复它们。
- 保持产物简洁且可操作。
- spec delta 文件必须使用英文关键词标题：`## ADDED Requirements`、`### Requirement:`、`#### Scenario:` 等。
- proposal.md 必须包含 `## Why` 和 `## What Changes` 部分。
<!-- JOYSPEC:END -->
