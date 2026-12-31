# AGENTS.md — Mallcoo.CardVoucher（商场卡券系统）

## 项目简介

Mallcoo 商场卡券系统：面向商场/集团/商户的卡券全链路平台——券模板配置 → 多渠道发券 → C端用户持券 → 核销/转赠 → 过期/结算处理。.NET 6 多解决方案 monorepo（5 个 solution、约 47 项目）。

四条产品线：

| 产品线 | 服务名 | 入口 |
|--------|--------|------|
| 管理后台 | coupon.mp | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/` |
| 券操作 API | couponmc（券系统接口服务2.0） | `source/Mc.Coupon.API/Mc.Coupon.API.HostWeb/` |
| 后台任务 | ts-* | `source/Mc.CardVoucher.TS/`（HostWeb + MpSend.HostWeb） |
| C端 api | — | `source/Mc.CardVoucher.ClientApp/Mc.CardVoucher.ClientApp.WebSite/` |

**遗留代码（已废弃，勿当活跃入口）**：`Mc.CardVoucher.Service/`（旧内部 API，已被 couponmc 取代）、`*.HostWins/`（.NET 4.5 Windows 服务，已被 TS 服务替代）。来源：2026-09-15 用户确认。

## 代码约定

- 分层：0.Shared（契约/ClientCode）→ 1.Entity/Enum → 2.Repository → 3.Business → 4.Service → 5.Host（WebSite/HostWeb）
- `source/Mc.CardVoucher.Shared/` 下的项目被多个 solution 引用——改共享项目影响全部产品线
- 数据栈：MongoDB（主库，券明细读写全部走 V2 表，V1 已废弃）；Elasticsearch（查询，独立卡券集群）；Doris（分析/导出）；MySQL（Dapper+FluentMap）；Redis（Raven.CacheClient）；RabbitMQ
- 配置中心 Apollo：端口、连接串等运行时下发，仓库内 `appsettings.json` 为 test 环境默认值；环境文件 `appsettings.{Development,test,product}.json`
- JSON：API 侧 Newtonsoft.Json；MP WebSite 侧 System.Text.Json
- DI：MongoDB 仓储经 `AddRepositoryContainer()`；服务经 `ServiceCoreConfig.InitShardServiceClient()`；Dapper 映射经 `MapInit.Init()`
- 无 lint/format 工具、无 CI、无 Dockerfile——跟随邻近文件既有风格
- 分支命名 `{username}_{type}_{feature}`；提交信息中文

## 构建与验证

```powershell
# 构建某个 solution（5 个：Mc.Coupon.API / Mc.CardVoucher.MP / Mc.CardVoucher.TS / Mc.CardVoucher.ClientApp / Mc.Coupon.UnitTest）
dotnet build source\Mc.Coupon.API.sln
# 最小编译验证（已实测通过，约 37s，SDK 6.0.201）
dotnet build source\Mc.CardVoucher.Shared\Mc.CardVoucher.Enum\Mc.CardVoucher.Enum.csproj
```

本地可运行，改动验证靠 test 环境（来源：用户确认）。启动矩阵与环境依赖见 `docs/OPERATIONS_GUIDE.md`。

## 运维速查

| 服务 | 模块 | 启动命令 | 备注 |
|------|------|---------|------|
| couponmc（券操作API） | `source/Mc.Coupon.API/Mc.Coupon.API.HostWeb/` | `dotnet run --project source/Mc.Coupon.API/Mc.Coupon.API.HostWeb` | AppId=mc.coupon.config；SystemID=Couponmc_Service |
| coupon.mp（管理后台） | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/` | `dotnet run --project source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite` | 端口由 Apollo 下发 |
| ts-couponmc（任务服务） | `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.HostWeb/` | `dotnet run --project source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.HostWeb` | 同上 |
| ts-mpsend（发券任务） | `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.MpSend.HostWeb/` | `dotnet run --project source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.MpSend.HostWeb` | 同上 |
| C端 api | `source/Mc.CardVoucher.ClientApp/Mc.CardVoucher.ClientApp.WebSite/` | `dotnet run --project source/Mc.CardVoucher.ClientApp/Mc.CardVoucher.ClientApp.WebSite` | 同上 |
| 导出服务 | `source/Mc.CardVoucher.MP/Mc.CardVoucher.Export.HostWeb/` | `dotnet run --project source/Mc.CardVoucher.MP/Mc.CardVoucher.Export.HostWeb` | 同上 |

- 端口/日志路径由 Apollo 配置中心运行时下发，仓库内不固定（待运行验证确认）。
- 常见编译问题：（初始为空，待 doc-update 沉淀；Shared/Enum 项目有存量 CS1591 XML 注释警告，非错误）

## 文档导航

> 以下文档在涉及对应领域的开发、评审或排查时先读取。

- `docs/COUPON_TEMPLATE_KNOWLEDGE_BASE.md`：券模板配置（商场层/集团层）、审核流转、批量导入、券中心冗余模板同步。改、评审或排查券模板前**必读**。
- `docs/COUPON_INFO_KNOWLEDGE_BASE.md`：券明细多存储体系（Mongo V2/ES/Doris/冷表 Keep）、券状态机权威定义、隐私数据控制、冷热分离。改、评审或排查券数据存储与查询前**必读**。
- `docs/COUPON_DONATION_KNOWLEDGE_BASE.md`：券转赠完整链路（发起/领取/查询三接口、DonationState 状态机、1 个月有效期+发起即续期、对外不返回赠与人手机号、MP 转赠记录列表/导出、TS 领取后续任务）。改、评审或排查转赠接口、领取流程、有效期/续期、DonationState 或转赠记录列表/导出前**必读**；漏读易踩「Create 永不返回过期、有效期只在领取/查询校验、续期会刷新赠与发起时间」等硬约束。
- `docs/COUPON_SEND_KNOWLEDGE_BASE.md`：后台发券、营销发券、投放渠道（微信/宜家/科传等）、发券异步任务链。改、评审或排查发券前**必读**。
- `docs/COUPON_VERIFICATION_KNOWLEDGE_BASE.md`：核销检查/核销/撤销核销、结算任务联动、数量上限配置、多币种。改、评审或排查核销前**必读**。
- `docs/COUPON_TASK_KNOWLEDGE_BASE.md`：后台任务双层调度（TSP 调度中心 + Hangfire 准实时）、任务生命周期（锁定+删除即完成）、冷热分离执行、废弃任务。改、评审或排查 ts-couponmc/ts-mpsend 与任意任务表前**必读**。
- `docs/COUPON_EXPORT_KNOWLEDGE_BASE.md`：导出任务链路（发起→任务表→ts-couponexport 执行→OSS 上传→下载/邮件）、7 类导出任务、猫管家导出、Doris 分页。改、评审或排查导出与下载列表前**必读**。
- `docs/MALL_MERGE_KNOWLEDGE_BASE.md`：商场合并刷数据工具 `Mc.CardVoucher.RefreshData.MallMerge`（三个 Mongo 库 20 个集合，含冷表；Doris 两轮冷热表更新、字段限制、检查点升级与恢复、验证清单）。**改、评审、排查、优化、调整批次或检查点、验证或运行该工具前必读**——它直接改写生产库、无 dry-run，跳过会踩出数据迁移错误与生产事故。
- `docs/OPERATIONS_GUIDE.md`：本地启动矩阵、环境依赖与待验证清单。尝试本地运行前读。
- `docs/消息中心1.0下线调整记录.md`：消息中心 1.0 下线的完整调整记录。排查消息推送丢失、旧端点 404、`Service_MessageCenter` 配置问题时必读。

## 领域地图（doc-init）

<!-- 覆盖度复核基线：2026-09-15 · 源码指纹 扫描 6693 文件 / C# 1352 · JS 125 / 31 子模块 · 基线提交 f23b59798 -->

| 领域 | 入口锚点 |
|------|---------|
| 券模板 | source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/Controllers/CardVoucherController.cs |
| 券明细与多存储 | source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/Info/CardVoucherInfoRepository.cs |
| 发券与投放渠道 | source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/Areas/API/Controllers/MPPutInCouponController.cs |
| 核销与撤销核销 | source/Mc.Coupon.API/Mc.Coupon.API.Service/Operating/UseCouponService.cs |
| 券转赠 | source/Mc.Coupon.API/Mc.Coupon.API.Service/Operating/DonationService.cs |
| 后台任务调度 | source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.Service/TaskR/SendAbandonedTaskService.cs |
| 导出下载中心 | source/Mc.CardVoucher.MP/Mc.CardVoucher.Export.HostWeb/Controllers/ExportController.cs |

## 待补充知识库（doc-init backlog）

- [待补充] C端用户券 KB —— 入口锚点：source/Mc.CardVoucher.ClientApp/Mc.CardVoucher.ClientApp.WebSite/Areas/API/Controllers/MyCouponController.cs；触发场景：改/排查我的券、即将过期券、券详情接口前。
- [待补充] 券码与凭证生成 KB —— 入口锚点：source/Mc.CardVoucher.Shared/Mc.CardVoucher.Entity/Task/GenerateQRCode.cs；触发场景：改/排查二维码、PDF、小票码生成前。
- [待补充] 消息通知 KB —— 入口锚点：source/Mc.CardVoucher.Shared/Mc.CardVoucher.Entity/Task/CouponUseStateNotifyTask.cs；触发场景：改/排查券状态变更通知、发券/过期通知前。
- [待补充] 运维工具 KB —— 入口锚点：source/Mc.CardVoucher.MP/Mc.CardVoucher.ControlSystem/；触发场景：使用/修改刷数据工具、手工作废工具前。
