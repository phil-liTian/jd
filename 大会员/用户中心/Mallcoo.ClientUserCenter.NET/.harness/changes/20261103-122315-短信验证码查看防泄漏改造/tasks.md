---
change_id: 20261103-122315-短信验证码查看防泄漏改造
mode: full
profile: react16-hibo
status: confirmed
version: 1
upstream:
  - spec.md@1
  - design.md@2
  - tasks.md@1
---

# 任务拆分（总览）

本变更的任务拆分采用「README 总览 + tasks/ 目录下独立任务文件」布局（任务数 >3 时的 hibo-web 布局）：

- `README.md`：任务表、依赖图、实施前确认项。
- `tasks/task-001-vcode-view-log-entity-repo.md`：数据层支撑（实体/Repo/GetByID/权限点枚举）。
- `tasks/task-002-vcode-detail-api-and-list-masking.md`：单条查看接口 + 列表/导出脱敏 + 小眼睛前端。
- `tasks/task-003-vcode-view-log-list-page.md`：验证码查看历史记录页面三件套。

本文件是任务拆分的 frontmatter 载体（validator 的 `tasks.md` 期望位）；任务的唯一事实源是上述三个 task 文件与 README，本文件不重复其内容。
