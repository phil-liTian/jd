# 支付宝 3.1 手工模板 ID Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** 沿用 3.0 的编辑交互，支持各商场手工配置同一 3.1 项目模板 ID，保存只写本地关联。

**Architecture:** MP 专用接口调用独立保存业务；Repository 用现有 MongoDB 事务保存映射和配置快照，升级准备阶段复用父租约。版本选择、SPI、集团关系复用及远端通知不变。

**Tech Stack:** .NET 6、现有 MongoDB Repository/Driver、jQuery 1.10.2、Bootstrap 3、xUnit、Node 内置测试。

## Global Constraints

- 保存 ID 不调用模板创建、修改、图片上传、表单同步、改卡或任务投递。
- 项目映射限定 MallID + AliPay + CardVersion=31 + MemberCardConfigID=0 + IsDeleted=false。
- 正常配置允许更换已有 ID；当前升级目标锁定或执行中禁止更换；配置 12 更换后回到 11。
- 新接口要求 MP 登录、编辑权限、商场权限、POST、防伪令牌。
- 不修改现有 3.0 ID 保存、SPI 或公共绑定；不增加集团同步或新数据字段。
- 复用 Snapshot/Primary/majority 事务；所有 CAS 失配整体回滚；不降级为独立跨文档写入。
- 工作保持在当前支付宝功能分支，不提交、推送或部署；仅本地可评审修改。

## Task 1：保存业务及本地事务

文件：新增 `MP.Business/AliPay/AliPayProjectTemplateEditBusiness.cs`、`Shared/Repository/AliPay/IAliPayProjectTemplateEditStore.cs`、`AliPayProjectTemplateEditRules.cs`、`AliPayProjectTemplateEditStore.cs`；在现有 UpgradeStore 提取控制租约；MP UpgradeMpBusiness 扩展 CheckConfigAsync 租约范围。

接口：`SaveAsync(AliPayProjectTemplateEditRequest request, long operatorId, string operatorName)` 返回错误字符串或 null；请求包含 MallID、MemberCardConfigSNSID、ExpectedTemplateID、TemplateID、UpgradeTaskID。Store 暴露配置/任务/映射读取、准备租约获取/释放、事务保存与日志写入，业务无通知依赖。

- [x] 先补行为测试：双商场同 ID、正常替换、准备 12→11、锁目标及执行状态拒绝、过期快照、唯一记录与幂等、存储失败租约释放。
- [x] 运行测试证明功能尚缺；实现聚焦业务与事务；验证父/config/project 共用 session，CAS 失配中止，历史缺字段条件兼容。
- [x] 更新升级检查为租约内读取及写状态；缺模板提示允许手工填写。
- [x] 运行 MP 与 Service 对应测试，记录结果。

## Task 2：MP 页面及保存接口

文件：新增 `Controllers/AliPayController.ProjectTemplate.cs`；修改 `FillCardVersionView`；修改 `_AliPayCardTemplates.cshtml` 和 `alipayopencardconfig.js`；测试放 MP.WebSite.Tests/AliPay。

页面约定：ViewBag.ProjectTemplateRecordId、ProjectTemplateId、CanEditProjectTemplate、ProjectTemplateEditError、ProjectTemplateUpgradeTaskId、HasProjectTemplateEditPermission。编辑/保存按钮 ID 为 aEditAlipayProjectTemplate/aSaveAlipayProjectTemplate，独立 input `AliPayProjectTemplateID`，使用专用表单令牌；AJAX POST `/AliPay/DoEditAlipayProjectTemplateID`，仅上述五个业务字段和防伪令牌。成功刷新页面，失败保留输入。

- [x] 先补 Razor/Node 用例：空模板准备入口、普通 31 编辑、受限/无权限只读、长 ID 精度、独立请求、错误保留输入。
- [x] 实现专用 Controller，仅读取服务端身份/校验权限并调用 Task 1；不调用配置通知。
- [x] 实现安全 Razor 输出和 jQuery 交互；保留旧等级选择器及接口。
- [x] 运行 Razor/Node 回归，审查请求路径没有远端通知。

## Task 3：评审、规则及最终验证

- [x] 独立评审本地 diff、事务/租约与请求路径；修复重要问题并运行覆盖测试。
- [x] 更新 MP/data-access/AGENTS 的实际行为，解除旧“准备阶段隐藏空项目区块”规则；记录普通 ID 更换的在途边界。
- [x] 依次构建 MP 与 Service Host，运行相关 MP、Service、Util、Integration 及 Node 回归；不连接真实数据库或 OP。
- [x] 核对 git diff --check 和文件范围；设计状态更新为已实现并记录验证证据及环境联调范围。

## 执行记录

- 基线：MP 支付宝 425/425，Service 支付宝 671/671 通过（2026-11-05）；日志 `/tmp/alipay-manual-template-{mp,service}-baseline.log`。VSTest 沙箱本地端口受限，已按审批在沙箱外运行。

- 实施验证：MP476/476、Service682/682、Util136/136、Integration13/13，专项MP75/75，Node21/21及升级页54/54；MP/Service构建0错误。真实MongoDB/OP环境验收仍待执行，不在离线通过结论内。

- 独立评审P1旧等级接口旁路：已收紧渠道/版本/正常等级及未删除维度，校验商场权限并在写前完成批量准入；补6例兼容/拒绝用例，复审无未解决重要发现。
