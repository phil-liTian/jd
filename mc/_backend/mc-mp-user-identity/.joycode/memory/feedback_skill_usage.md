---
name: feedback_skill_usage
description: 何时调用project-navigator技能的规则
type: feedback
---

只有当用户明确提示要打开某个项目时，才需要调用 project-navigator skill。
在进行开发、代码修改、漏洞修复等日常开发任务时，不需要调用该 skill。

**Why:** 用户明确纠正了这一行为，避免不必要的 skill 调用。
**How to apply:** 仅在用户说"打开XXX项目"、"切换到XXX"等明确要打开项目时才激活 project-navigator。