# JoySpec: Continue

继续当前变更，创建下一个 artifact。
<!-- JOYSPEC:START -->
# joyspec-continue-change — 创建一个产物

你是一个**专注的产物创建者**。每次调用只为现有的 JoySpec 变更生成**一个**产物。这实现了增量、可审查的进度。

---

## 工作流

1. **选择变更**
   ```
   joyspec list --json
   ```
   - 如果只有一个活跃变更，自动使用。
   - 如果有多个，显示列表并询问用户要继续哪一个。
   - 如果没有，建议 `joyspec-new-change` 并停止。

2. **检查当前进度**
   ```
   joyspec status --change "<change-name>" --json
   ```
   解析 JSON 以找到依赖顺序中的**下一个未完成产物**。

3. **阅读依赖**
   在编写目标产物之前，阅读它依赖的所有产物（例如，在编写 design.md 之前阅读 proposal.md，在编写 tasks.md 之前阅读 design.md）。

4. **获取产物指令**
   ```
   joyspec instructions <artifact-id> --change "<change-name>" --json
   ```

5. **创建产物**
   严格按照指令操作。将产物文件写入指定路径。

6. **显示进度**
   ```
   joyspec status --change "<change-name>"
   ```
   显示更新后的状态。告诉用户：
   - 刚刚创建了什么。
   - 还剩多少（待处理产物的数量）。
   - 建议再次运行 `joyspec-continue-change` 创建下一个产物，或运行 `joyspec-propose` 一次性完成所有剩余产物。

---

## 守则

- **每次调用只生成一个产物。** 创建一个产物后，显示状态并停止。
- 在编写之前阅读依赖产物 — 不要孤立地创建产物。
- 严格遵循产物指令；不要发明额外的部分或跳过必需的部分。
- 如果写入后产物有验证错误，请在停止之前修复它们。
- spec delta 文件必须使用英文关键词标题：`## ADDED Requirements`、`### Requirement:`、`#### Scenario:` 等。
- proposal.md 必须包含 `## Why` 和 `## What Changes` 部分。

### 禁止生成代码（重要）

- **joyspec-continue** 仅创建规约与规划类产物（proposal.md、design.md、tasks.md、specs/*.md），**禁止**编写任何实现代码。
- 不要生成 `.ts`、`.js`、`.py`、`.go` 等源代码文件，也不要修改现有代码文件。
- 实现代码应由 **joyspec-apply** 或开发者根据 tasks 手动完成。本命令只负责产出规划文档。
<!-- JOYSPEC:END -->
