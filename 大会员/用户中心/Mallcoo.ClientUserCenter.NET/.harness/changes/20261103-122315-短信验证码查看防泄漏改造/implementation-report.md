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

# 实现报告：短信验证码查看防泄漏改造

## 1. 输入

- 任务清单：`tasks/task-001-vcode-view-log-entity-repo.md`、`tasks/task-002-vcode-detail-api-and-list-masking.md`、`tasks/task-003-vcode-view-log-list-page.md`（均已确认，含评审整改）
- 设计依据：`design.md` v2（confirmed）
- 目标项目：Mallcoo.ClientUserCenter.NET — MP 管理后台（`Mc.ClientUser.MP.WebSite`，.NET 6 MVC + jQuery/Bootstrap）

## 2. 改动文件与关键实现

### task-001 数据层支撑（wave 1）

- **新增** `Mc.ClientUser.Shared/Mc.ClientUser.Entity/SMSVCodeViewLog.cs`：查看日志实体（MallID/SMSVCodeID/Mobile/OperatorID/Operator/CreateTime），`IAutoIncr<long>`，命名与字段风格对齐既有 `SMSVCodeListLog`。
- **新增** `Mc.ClientUser.Shared/Mc.ClientUser.Repository/SMSVCodeViewLogRepo.cs`：`GetList/GetCount`（`CreateTime` 倒序 + 分页）；`GetFilter` 中 `MallID` 无条件 `Eq` 过滤（防越权数据层），操作人按 `Operator` 姓名精确匹配，手机号/时间区间可选过滤。
- **修改** `Mc.ClientUser.Shared/Mc.ClientUser.Repository/SMSVCodeRepo.cs`：追加 `GetByID(long ID, long MallID)`，`ID+MallID` 双条件 `Filter.And` 查询，未命中（含越权 ID）返回 null。
- **修改** `Mc.ClientUser.Shared/Mc.ClientUser.Enum/PermissionList.cs`：枚举末尾追加 `SMSVCodeViewLogList`。

### task-002 单条查看 + 列表/导出脱敏 + 小眼睛（wave 2）

- **修改** `MessageController.cs`：
  - 类顶追加 `smsVCodeViewLogRepo` 字段（`RepositoryContainer.Resolve`，对齐既有字段写法）。
  - `SMSVCodeListView`：查询后 `foreach` 置空 `Content`/`VCode`（服务端脱敏），补 `ViewBag.mallID = mallID`（评审 R1）；既有列表查询日志 `SMSVCodeListLog` 插入逻辑不动（AC-010）。
  - 新增 `GetSMSVCodeDetail(long id, long? mallID)`：`[HttpPost]` + `[CheckPermission(PermissionList.SMSVCodeList)]`，双条件查库，未命中返回 `JsonError`；命中后 try-catch 落 `SMSVCodeViewLog`，写失败 `Console.WriteLine` 记错误消息与堆栈（对齐项目 `GlobalExceptionMiddleware` 的既有写法）不阻断明文返回；成功返回 `JsonSuccess`。
- **修改** `Util/DownExcelBLL.cs`：`GetSMSVcodeHistoryDataTable` 删除"短信内容""验证码"两列及对应行赋值，其余 5 列不动。
- **修改** `Views/Message/SMSVCodeListView.cshtml`：表头 7 列→6 列（合并为"短信内容/验证码"）；数据行合并单元格渲染小眼睛按钮（`data-id`/`data-mallid="@ViewBag.mallID"`）+ 隐藏明文 span；空态 `colspan` 13→6。
- **修改** `wwwroot/assets/scripts/message/smsvcodelist.js`：追加 `handleViewVCode`——`$(document).on` 事件委托（适配 `#list` innerHTML 局部刷新），已展示行短路，成功原位揭示明文并切 `icon-eye-close`，失败/无权限走 `modal_tip` 提示；`init` 中调用。

### task-003 查看历史记录页（wave 3）

- **修改** `MessageController.cs`：追加 `SMSVCodeViewLogList()`（直接返回视图）与 `SMSVCodeViewLogListView(long mallID, string @operator, ...)`——均 `[CheckPermission(PermissionList.SMSVCodeViewLogList)]`；`mallID` 非空必传不回落（缺省由类级 `[MallPermission]` 拦截）；Action 内局部 `RepositoryContainer.Resolve<SMSVCodeViewLogRepo>()`（评审 R1 选③，与 task-002 类字段解耦）。
- **新增** `Views/Message/SMSVCodeViewLogList.cshtml`：主页面，搜索区（手机号/操作人姓名/查看时间起止）+ 隐藏域 `MallID` 取 `@Context.Request.Query["mallID"]` + `Window.appInit` 引导。
- **新增** `Views/Message/SMSVCodeViewLogListView.cshtml`：`Layout = null` 局部视图，列：编号/商场ID/操作人/被查看记录编号/被查看手机号码/查看时间，空态 colspan=6，分页 `@Html.Raw(ViewBag.pager)`。
- **新增** `wwwroot/assets/scripts/message/smsvcodelist_log.js`：Revealing Module，`searchData` 拼 `mallID/operator/mobile/viewTimeStart/viewTimeEnd`，`window.searchData` 暴露分页回调，错误提示对齐既有 `modal_tip` 模式。

## 3. 并行执行情况

按依赖分 3 个波次串行实施（每波次单工作包，未启动并行 agent——波次间存在共享文件 `MessageController.cs` 与共享数据层依赖，串行更稳）：

- wave 1：task-001（实体/Repo/枚举）→ 编译通过
- wave 2：task-002（Controller 脱敏+接口+导出+视图+JS）→ 编译通过
- wave 3：task-003（Controller 追加+视图×2+JS）→ 编译通过

每波次结束后主流程检查了 diff、接线与编译。

## 4. 编译结果

- `Mc.ClientUser.MP.sln`（含 WebSite/HostApi/Tests 全部 23 项目）：**0 Error** ✅
- `Mc.ClientUser.Service.sln`（引用 Mc.ClientUser.Shared 共享包）：**0 Error** ✅
- `Mc.ClientUser.WebApp.sln`：7 个 `NETSDK1004` 错误（assets 文件缺失，需 `dotnet restore`）——**与本次改动无关的既有环境状态**（该 solution 未在本会话 restore 过；错误全部是 NuGet assets 文件不存在，非代码编译错误）。

## 5. 实现说明与遗留

- 逐项复核了 spec 验收标准 AC-001~AC-010 的实现落点：列表响应无明文（服务端置空+视图无明文渲染）、单条查看权限/越权双路径、留痕降级、历史页查询口径与双层防越权、导出脱敏、列表查询日志保留——全部落实。
- `GetSMSVCodeDetail` 的 catch 日志采用 `Console.WriteLine`（消息+堆栈两行），与项目 `GlobalExceptionMiddleware` 及 MP 站点无统一 Logger 的现状一致（全站无 log4net/NLog/Serilog 注册点）。
- `smsvcodelist_log.js` 中操作人参数名为 `operator`（`@` 仅为 C# 标识符转义，模型绑定按名称匹配，已在技术评审核验）。
- 上线前平台侧操作（不阻塞本次代码交付）：权限平台配置 `SMSVCodeViewLogList` 权限点与菜单（链接需带 mallID 参数）；MongoDB 新集合 `SMSVCodeViewLog` 建 `{MallID: 1, CreateTime: -1}` 索引。

## 6. 验证信息

- 编译验证：MP.sln / Service.sln 全量 0 Error（静态编译级）。
- 未执行：运行时验证、浏览器 UI 验收、权限拦截实测、MongoDB 实际读写——本环境无 MP 后台运行环境与测试商场账号，`visual_acceptance: skipped`，需在测试环境部署后验收。
