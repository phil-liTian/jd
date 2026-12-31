# AGENTS.md — mallcoo.catcoupon.net

## 项目简介

商场优惠券系统（.NET 6），服务商场运营人员、商户、顾客三类用户。核心业务循环：券配置 → 发券 → 领取 → 核销 → 记录/审计。系统由 4 个可独立部署的解决方案 + 1 个共享库组成，数据层使用 MongoDB（4 个 DB：CatCoupon / Coupon / Coupon_Ext / SP_Mall）。

「猫管家」（CatManager）是商场运营人员的发券助手品牌；CatCoupon 是猫管家下的一个发券渠道，它本身不是券实体，而是把卡券规则（CardVoucherRule）配置成可发放的发券配置，发放后在 Coupon_Ext DB 生成卡券实例（CardVoucherInfo）。

## 代码约定

- **框架**：.NET 6，ASP.NET Core Web API + MVC（MP/ClientApp 是 MVC，API 是 Web API）
- **数据层**：MongoDB（自定义 Mongo 仓储基类，非 EF Core）。基类位于 `source/Mc.CatCoupon.Shared/Mc.CatCoupon.Repository/Mongo/`
- **DI**：自定义 `[DependencyIoc(typeof(I...))]` Attribute 注册仓储
- **集合命名**：类名即集合名（如 `CatCouponConfigRespository` → 集合 `CatCouponConfig`）
- **跨库引用**：BsonElement 特性映射字段名（如 `[BsonElement("CVRID")]` 映射 `CardVoucherRuleID`）
- **多 App 架构**：API（核心后端）/ MP（后台管理）/ ClientApp（顾客领取端）/ Job（定时任务）/ Shared（跨应用共享）
- **跨服务调用**：CatManagerService 通过 `CouponAPIClient.GetInstance.PutInCouponBatch()` 调用 Coupon API（PutInChannelID=7 是猫管家渠道固定 ID）
- **分布式锁**：Redis（DistributeHelper.Instance().Lock），test 用 DB=0，prod 用 DB=6
- **编码**：所有代码注释使用中文

## 验证

### 启动命令

```bash
# API 核心后端
dotnet run --project source/Mc.CatCoupon.API/Mc.CatCoupon.API.HostWeb

# MP 后台管理
dotnet run --project source/Mc.CatCoupon.MP/Mc.CatCoupon.MP.WebSite

# ClientApp 顾客端
dotnet run --project source/Mc.CatCoupon.ClientApp/Mc.CatCoupon.ClientApp.WebSite

# Job 定时任务
dotnet run --project source/Mc.CatCoupon.Job/Mc.CatCoupon.Job.HostWins
```

### 构建命令

项目无统一 .sln，按需构建对应解决方案：

```bash
dotnet build source/Mc.CatCoupon.API.sln       # 核心后端
dotnet build source/Mc.CatCoupon.MP.sln         # 后台管理
dotnet build source/Mc.CatCoupon.ClientApp.sln  # 顾客端
dotnet build source/Mc.CatCoupon.Job.sln        # 定时任务
```

### 数据库连接（test 环境）

- MongoDB：`master-t.stand.mongo:29003`，`directConnection=true&readPreference=secondaryPreferred`
- Redis：`master-t.redis:6379`，DB=0（test）/ DB=6（prod，上线前确认）
- 连接串来源：各 App 的 `appsettings.{env}.json`

## 运维速查

| 服务 | 端口 | 启动命令 | 日志路径 |
|------|------|---------|---------|
| API 核心后端 | 见 appsettings | `dotnet run --project source/Mc.CatCoupon.API/Mc.CatCoupon.API.HostWeb` | 见 appsettings Logging |
| MP 后台管理 | 见 appsettings | `dotnet run --project source/Mc.CatCoupon.MP/Mc.CatCoupon.MP.WebSite` | 见 appsettings Logging |
| ClientApp 顾客端 | 见 appsettings | `dotnet run --project source/Mc.CatCoupon.ClientApp/Mc.CatCoupon.ClientApp.WebSite` | 见 appsettings Logging |
| Job 定时任务 | 无 | `dotnet run --project source/Mc.CatCoupon.Job/Mc.CatCoupon.Job.HostWins` | 见 appsettings Logging |

### 常见编译问题

- Redis DB 编号：test=0，prod=6，使用上线前请确认（来自 ClientApp appsettings 注释）
- MongoDB 连接必须带 `directConnection=true&readPreference=secondaryPreferred`（只读从库）
- 跨服务调用 Coupon API 必须可达，否则 PutInCoupon 失败

## 文档导航

> 以下文档在涉及对应领域的开发、评审或排查时先读取。

### 领域知识库

- `docs/CATCOUPON_CHANNEL_KNOWLEDGE_BASE.md`：猫管家发券渠道——发券配置（CatSendCoupon）、投放管理（CatPutInCouponManage）、发券记录、每日发券计数（EDSendCountRecord）、发券追踪、领取订单、长效/临时二维码、库存回滚、Redis 分布式锁、跨服务投放（PutInChannelID=7）
- `docs/REFRESH_DATA_KNOWLEDGE_BASE.md`：**改刷新数据控制台（`source/Mc.CatCoupon.RefreshData/`）或调整其 appsettings 配置（SourceMallIds/卡级映射/PageSize/检查点/TableRanges 区间）或日志输出前必读**——否则易踩坑：区间未覆盖目标库导致数据被跳过（启动仅告警不阻断）、有序写唯一索引冲突处理、主库读/w1写、检查点原子写与断点续刷格式、分页进度仅控制台不落文件、多源合并与 CatSendCoupon 卡级ID映射（未映射仅告警、已迁移记录不再处理）

## 待补充知识库（doc-init backlog）

> 以下域已完成领域地图登记，待后续 doc-init 批次深写。计划文件名仅作标识，未创建前不可作为路径引用。

### 领域知识库 backlog

| 计划文件名 | 域 | 证据锚点 |
|---|---|---|
| CARDVOUCHER_RULE_KNOWLEDGE_BASE.md | 卡券规则 | CardVoucherRule（Coupon DB，12949 文档，55+ 字段）、卡券类型、核销规则、有效期、微信卡券状态 |
| COUPON_RECEIVE_KNOWLEDGE_BASE.md | 券领取 | ClientApp.MyCouponController/Service、ReceiveOrder、ReceiveState、会员卡级限制（CouponReceiveLimit） |
| COUPON_VERIFY_KNOWLEDGE_BASE.md | 券核销 | CatOptCoupon（Coupon_Ext 7441 文档）、UseCouponState、VerificationType、核销码 |
| COUPON_RECORD_AUDIT_KNOWLEDGE_BASE.md | 发券记录与操作审计 | CatSendCouponRecord、SendCouponTrace、CatOperationRecord、OperatorType |
| CARDVOUCHER_INFO_KNOWLEDGE_BASE.md | 卡券实例 | CardVoucherInfo（Coupon_Ext 12.5M 文档）、CouponLifeCycle、券生命周期状态机 |
| COUPON_MENU_KNOWLEDGE_BASE.md | 券菜单与分组 | CatMenu（174 文档）、CatMenuGroup、MenuChannel、MenuType |
| MALL_CONFIG_KNOWLEDGE_BASE.md | 商场与店铺配置 | CatMallMiniAppConfig、JoinMallUser、JoinShop、BannerConfig、mid→mallID 越权防护 |
| MESSAGE_PUSH_KNOWLEDGE_BASE.md | 消息推送（猫管家） | MallNewsMessageSendTask、EDSendCountRecord、MallNewsMessageService、微信回调消息 |
| ASYNC_EXPORT_KNOWLEDGE_BASE.md | 异步导出 | UserExportTask、ExportExcel、ExportUnificationService、ExportTaskStatus |

### Guide backlog

| 计划文件名 | 机制 | 涉及域 | 优先级 |
|---|---|---|---|
| MULTI_APP_ARCHITECTURE_GUIDE.md | 多 App 架构与运维 | 全部 | 中 |
| MALL_CONTEXT_SECURITY_GUIDE.md | 商场上下文与越权防护 | 商场配置、猫管家发券、券领取 | 高（mid→mallID 安全机制） |
| EXCEPTION_FILTER_GUIDE.md | 异常处理与管道 | API 全域 | 中（Git fix acb515ff760a） |

### 低优先级 backlog

| 计划文件名 | 域 | 证据锚点 |
|---|---|---|
| PDF_GENERATION_KNOWLEDGE_BASE.md | PDF 生成 | GeneratePDF（Coupon DB 123 文档）、GeneratePDFService |
| CMS_CONTENT_KNOWLEDGE_BASE.md | CMS 内容管理 | CMSService |

## 领域地图（doc-init）

> 本段是 doc-init 生成的领域地图，是文档覆盖度复核的唯一锚点。新增/删除域或深写状态变化时必须同步更新本段。基线 commit：`c7b96f5`（2026-07-07）。

| 领域 | 证据锚点 | 状态 | 理由 |
|------|---------|------|------|
| 猫管家发券渠道（CatCoupon Channel） | CatSendCoupon/CatSendCouponRecord/CatPutInCouponManage/EDSendCountRecord/SendCouponTrace/ReceiveOrder/CatCouponConfig + CatManagerService（Git 热点 #1，18 commits）+ CatManagerController（12 HttpPost） | ✅ 已深写 | 用户选为主批深写；Git 热点 #1；跨服务投放核心 |
| 刷数据控制台（RefreshData） | `source/Mc.CatCoupon.RefreshData/`（Console + Service）+ 5 张表刷新仓储/处理器 + CheckpointStore + TableRanges 区间并行 + 多源商场合并与 CatSendCoupon 卡级映射 | ✅ 已深写 | 用户要求独立成域；多源 MallID 迁移、卡级ID同步替换、大表区间并行、断点续刷 |
| 卡券规则（CardVoucherRule） | Coupon DB CardVoucherRule（12949 文档，55+ 字段）+ CardVoucherRuleService（API/MP/Job） | backlog | 用户未选；待下一批 |
| 券领取 | ClientApp.MyCouponController/Service + ReceiveOrder + ReceiveState + API.CatManagerService 领取接口 | backlog | 用户未选；顾客侧核心 |
| 券核销 | CatOptCoupon（Coupon_Ext 7441 文档）+ UseCouponState + VerificationType | backlog | 用户未选 |
| 发券记录与操作审计 | CatSendCouponRecord + SendCouponTrace + CatOperationRecord + CatOperatorType | backlog | 部分在猫管家域已覆盖，待独立深写 |
| 卡券实例（CardVoucherInfo） | Coupon_Ext CardVoucherInfo（12.5M 文档）+ CouponLifeCycle | backlog | 用户未选；跨域依赖 |
| 券菜单与分组 | CatMenu（174 文档）+ CatMenuGroup + MenuChannel/MenuType | backlog | 用户未选 |
| 商场与店铺配置 | CatMallMiniAppConfig + JoinMallUser + JoinShop + BannerConfig | backlog | 用户未选；含越权防护机制，Guide 候选 |
| 消息推送（猫管家） | MallNewsMessageSendTask + EDSendCountRecord + MallNewsMessageService | backlog | 用户未选；与猫管家域关联 |
| 异步导出 | UserExportTask + ExportExcel + ExportUnificationService | backlog | 用户未选 |
| PDF 生成 | GeneratePDF + GeneratePDFService | backlog（低） | 非核心 |
| CMS 内容管理 | CMSService | backlog（低） | 非核心 |

## 项目行为规范

- 修改发券相关代码前必读 `docs/CATCOUPON_CHANNEL_KNOWLEDGE_BASE.md`，特别是 §6 隐性约束（库存回滚、Redis 锁 key 差异、超时校验基准、幂等校验）
- 修改 Mongo 仓储时注意跨库引用（CVRID 跨 Coupon DB，MallID 跨 SP_Mall DB）
- 改跨服务契约（CouponAPIClient）时保持 PutInChannelID=7 和 IsEPMaxGetInfinite/IsEPEDMaxGetInfinite/IsEDMaxGetInfinite 转换逻辑
- 改 Redis 锁逻辑时区分长效二维码（key 含 UserID）和短期二维码（key 不含 UserID）
- 改库存/每日计数逻辑时必须同时回滚 StoreOverCount 和 EDSendCountRecord.Count（Git fix c7b96f5880c3）
- 改刷数据控制台（`source/Mc.CatCoupon.RefreshData/`）或其 appsettings（SourceMallIds/卡级映射/PageSize/检查点/TableRanges 区间）前必读 `docs/REFRESH_DATA_KNOWLEDGE_BASE.md`；向生产库运行前必须按生产库 ID 上下限重划 `TableRanges` 区间（区间外数据会被静默跳过）

<!-- doc-init 基线：c7b96f5 (2026-07-07)；本文件由 doc-init 生成 -->
