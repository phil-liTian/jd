# 短信验证码查看防泄漏改造 — 任务拆分

MP 后台短信明细列表脱敏（列表/导出不再返回验证码明文）+ 小眼睛单条查看留痕 + 验证码查看历史记录审计页面。

## 任务表

| 任务 | 交付内容 | 前置任务 |
|---|---|---|
| [task-001-vcode-view-log-entity-repo](tasks/task-001-vcode-view-log-entity-repo.md) | `SMSVCodeViewLog` 实体 + `SMSVCodeViewLogRepo`（商场/姓名/手机号/时间查询）+ `SMSVCodeRepo.GetByID` 双条件单查 + `PermissionList.SMSVCodeViewLogList` 权限点 | 无 |
| [task-002-vcode-detail-api-and-list-masking](tasks/task-002-vcode-detail-api-and-list-masking.md) | `GetSMSVCodeDetail` 单条查看接口（权限+越权防护+落查看日志）+ 列表接口/视图/导出脱敏 + 小眼睛前端交互 | task-001 |
| [task-003-vcode-view-log-list-page](tasks/task-003-vcode-view-log-list-page.md) | 验证码查看历史记录页面（视图×2 + Controller Action×2 + JS，独立权限点，mallID 必传双层防越权） | task-001 |

## 依赖图

```mermaid
flowchart LR
    T001[task-001 实体/仓储/权限点] --> T002[task-002 单条查看+脱敏]
    T001 --> T003[task-003 历史记录页]
```

task-002 与 task-003 依赖同一数据层（task-001），二者无代码依赖，可在 task-001 完成后并行实施（task-003 的 Action 内局部解析 `SMSVCodeViewLogRepo` 实例，不引用 task-002 在类顶部新增的 `smsVCodeViewLogRepo` 字段）。注意两者都修改 `MessageController.cs`（002 改 `SMSVCodeListView`+新增 `GetSMSVCodeDetail`+类字段；003 新增两个 Action），并行时注意文件合并冲突。

## 实施前确认项

- 上线需平台侧同步操作：权限平台配置 `SMSVCodeViewLogList` 权限点给相应角色 + 菜单入口（指向 `/Message/SMSVCodeViewLogList?mallID=...`，链接需携带 mallID 参数）；新集合 `SMSVCodeViewLog` 建 `{MallID: 1, CreateTime: -1}` 索引。菜单挂载位置与开放范围待产品确认（spec open 项，不阻塞开发）。
