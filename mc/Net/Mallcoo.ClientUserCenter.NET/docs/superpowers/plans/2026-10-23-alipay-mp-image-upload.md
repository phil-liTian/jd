# 支付宝 3.1 图片 MP 预上传实施计划

目标：仅在 3.1 配置界面（包括升级待配置阶段）提前从 MP 调 OP 上传图片，减少模板保存链路耗时，并保留猫酷图片来源。

## 存储与边界

- 直接扩展现有 `AliPayCRMConfig` 集合，不建立独立图片表。
- 背景图保存 `UploadedBackgroundImageUrl/Id/Hash/Time`，Logo 保存 `UploadedLogoImageUrl/Id/Hash/Time`。URL 是当前环境的猫酷图片地址，Hash 为 SHA256。
- `UnifiedBackgroundImage` 保持正式配置的猫酷背景 URL。预上传仅写上传快照；模板同步成功后才保存正式配置。
- 背景图和当前商场 Logo 并发处理，成功项目先留存，失败后重试复用已成功项目。
- MP 再次保存时验证来源和内容；URL、摘要及有效 ID 一致则复用。Service 从可信配置快照取 ID，旧 3.1 配置缺快照时补传。
- 沿用商场权限、编辑权限及升级执行阶段禁写规则。浏览器提交的图片 ID 不作为可信数据。
- 3.0 保持原流程，不新增或升级包依赖，不改变项目引用。MP 站点将图片处理通过委托传入 MP.Business。

## 实施步骤

1. 确认原有串行上传耗时及 MP 到 Service 的 4 秒等待限制。
2. 添加现有配置表上传字段、公共来源规范化和图片复用规则；补充失败及复用测试。
3. MP 新增预上传入口，并在正式保存前补齐可信快照；上传字段独立 CAS 写入，3.1 模板通知使用单独 30 秒 RPC 客户端。
4. 前端等待 OP 上传完成才选中新图，期间禁止保存；选择、删除及失败使过期回调失效，展示猫酷原图链接。
5. Service 模板保存复用可信快照；旧配置及升级任务并发补上传，不更改升级状态或正式背景配置。
6. 执行 Util、MP、Service 与跨层组合回归、JS 检查和代码审查，更新配置存储与调用说明。

测试归属遵循 AGENTS.md：公共规则放 Util.Tests；MP 编排放 MP.WebSite.Tests；Service/第三方模板行为放 Service.Tests；跨层流程放 Integration.Tests。真实 MongoDB、OP 和生产 RPC 耗时需环境联调。
