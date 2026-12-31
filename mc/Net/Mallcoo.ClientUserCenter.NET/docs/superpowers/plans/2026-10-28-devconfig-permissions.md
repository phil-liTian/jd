# 研发配置用户权限管理 Implementation Plan

> **For agentic workers:** Use subagent-driven-development for the independent UI task and requesting-code-review for final review. The main worker owns authorization and integration.

**Goal:** 配置管理员通过页面为已有 MP 用户管理研发工具授权。

**Architecture:** 在 Shared.Entity/Repository 增加账号文档，在 MP.Business 实现授权及变更，在 MP.WebSite 增加管理员控制器和独立权限页面。保留现有 MP 校验及配置键；按工具验证每个研发接口。

**Tech Stack:** .NET 6、MongoDB Repository、MVC/Razor、jQuery、Bootstrap 3、xUnit、Node。

## Global Constraints

- 使用现有 feature 分支与工作区，保留用户已有未提交改动；不提交、推送或部署。
- 不引入前端框架、ORM、RPC 模式或新依赖。
- MP 测试仅引用 MP.WebSite，不引用 Service 实现。
- `DevConfig.AccountWhitelist` 为唯一配置管理员来源，普通账号不能管理授权。
- 权限读 Primary、写 majority；更新通过版本 CAS 原子追加历史。

## Task 1: 授权业务及存储

Files: `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/DevConfig/DevConfigAccount.cs`；`source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/DevConfigAccountRepo.cs`；`source/Mc.ClientUser.MP/Mc.ClientUser.MP.Business/DevConfig/*.cs`；`source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/DevConfig/DevConfigPermissionBusinessTests.cs`。

- [x] 写失败用例：配置管理员全部工具、普通启用授权、停用拒绝、MP 权限缺失、受保护管理员、重复添加、未知工具和空授权、CAS 冲突及前后历史。
- [x] 运行 `dotnet test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/Mc.ClientUser.MP.WebSite.Tests.csproj --no-restore --filter FullyQualifiedName~DevConfig --verbosity quiet -m:1`，确认功能缺失导致失败。
- [x] 实现 `DevConfigPermissionBusiness`、`IDevConfigAccountStore` 和原子更新的 MongoDB Repository。主体接口为 `GetAccessAsync(DevConfigUser user, bool hasMpPermission)`、`AddAsync(DevConfigUser actor, DevConfigUser target, string[] tools)`、`UpdateAsync(DevConfigUser actor, long userId, long revision, string[] tools, bool enabled)`、`QueryAsync(string keyword, bool? enabled, int pageIndex)`、`GetAsync(long userId)`。
- [x] 运行相同用例，检查 Primary/majority、版本 Filter 和历史 Push 的 BSON。

## Task 2: 页面（独立分身实施）

Files: `Views/DevConfigPermission/List.cshtml`、`ListView.cshtml`、`HistoryView.cshtml`；`wwwroot/assets/scripts/devconfig/permissions.js`；`wwwroot/assets/css/devconfig-permissions.css`；`WebSite.Tests/DevConfig/permissions.test.cjs`。

- [x] 先写 Node VM 交互失败用例，使用现有 jQuery 模拟方式。
- [x] 建立页面模型约定：`DevConfigPermissionListModel.Administrators`（字符串列表）；`DevConfigAccountPage.Items`（`DevConfigAccount` 列表）、`PageIndex`、`HasNextPage`。账号包含 `ID`、`Account`、`Tools`、`Enabled`、`Revision`、`CreatedBy`、`CreateTime`、`Changes`；记录包含 `Action`、`Operator`、`Time`、`BeforeTools`、`AfterTools`、`BeforeEnabled`、`AfterEnabled`。
- [x] 创建受保护管理员区域、普通授权表格、Bootstrap 弹窗和历史片段。用户 ID 与 Revision 均使用字符串传给 JS。
- [x] 接口约定：POST `/DevConfigPermission/ListView`（keyword、enabled、pageIndex）；`Add`（account、tools CSV）；`Update`（userId、revision、tools CSV、enabled）；`HistoryView`（userId）。写操作发送 `__RequestVerificationToken`，JSON 返回 success、msg。
- [x] `node --test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/DevConfig/permissions.test.cjs` 通过后提交工作区文件给主代理复核，不执行 dotnet。

## Task 3: 控制器与访问接入

Files: `Filters/CheckDevConfigAttribute.cs`、`Controllers/DevConfigPermissionController.cs`、`Controllers/DevConfigController.cs`、`Util/DevConfigIdentityProvider.cs`、`Models/DevConfigPermissionListModel.cs`、服务注册、`Views/DevConfig/Index.cshtml`。

- [x] 写过滤器用例确认普通账号无法访问管理接口，未授权工具无法访问任何工具动作，已通过权限才执行 next。
- [x] 注册身份 Provider 与业务 Store；过滤器在请求内保存 `DevConfigAccess` 供首页展示。
- [x] `DevConfigController.Index` 允许已授权用户查看首页；其余动作统一要求 `AliPayCardUpgrade`；管理控制器统一 AdminOnly。
- [x] 查已有 MP 账号后调用业务；写接口标注 `[ValidateAntiForgeryToken]`，无权限/失败返回对应状态与可读消息。
- [x] 首页仅显示已授权工具，管理员增加用户权限管理卡。

## Task 4: 验证与规则

- [x] 验证 Razor 管理员区域、状态、历史、特殊字符转义和首页入口。
- [x] 运行相关 MP/Node 测试及 MP build，依次执行 dotnet 避免产物争用。
- [x] 分身审查新增文件及 diff，处理实际问题并补充验证。
- [x] 更新 `AGENTS.md`、`.joycode/rules/mp-development.md`、`data-access.md` 及 `source/tests/README.md` 中的授权约定与运行入口。

## 完成验证（2026-10-28）

- MP 相关回归 219/219；Node 相关回归 53/53。
- MP build 退出 0，0 个错误；仓库现有警告仍在。
- 独立审查未发现重要缺陷；Razor 示例在 Chrome 无头模式检查桌面和手机宽度。
- 日志：`/tmp/devconfig-permissions-final-tests.log`、`/tmp/devconfig-permissions-final-node.log`、`/tmp/devconfig-permissions-build.log`。
- 本地预览：`/tmp/devconfig-preview/index.html`，示例账号来自替身数据。真实 MP 身份服务与 MongoDB 联调未执行。
- 改动保留在工作区，无提交、推送或部署。
