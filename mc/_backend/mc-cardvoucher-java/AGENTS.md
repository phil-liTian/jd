# mc-cardvoucher 项目指南

优惠券发放核销系统（`com.jd.mallcoo`），从 .NET 迁移至 Spring Boot 3 / Java 17。
核心职责：为多端（客户端 App、后台管理系统、定时任务）提供优惠券全生命周期管理能力（制作券模板、发放、核销、查询、过期、作废、通知）。
**注意：迁移工作进行中，大量旧代码处于注释状态，不代表功能已实现。**

---

## 代码约定

- 语言：Java 17，框架：Spring Boot 3.4.2，构建：Maven（父 pom.xml 聚合）
- ORM：MyBatis（XML Mapper）；多存储：MySQL + MongoDB（多实例）+ Redis + Elasticsearch
- 枚举统一放在 `mc-cardvoucher-enum` 模块；合同模型（DTO/VO）放在 `*-contractmodel` 模块
- 启动类统一命名为 `ServiceInitializer.java`，端口通过 `${port}` 注入（本地需手动指定）
- `CatManager`/`CatCoupon` 相关代码均已废弃，禁止在新代码中引用
- `mc-cardvoucher-service-hostweb` 已废弃，唯一存活的内部券服务接口是 `mc-coupon-api-*`
- 调整实体（`mc-cardvoucher-entity`）字段时，必须同步修改 `docs/ddl/` 下对应表的建表 DDL，并向用户输出对应的 `ALTER TABLE` 表结构变更 SQL
- 对象间字段赋值（entity ↔ DTO/model/VO）优先用各模块 `objmapping/` 目录下的 MapStruct `*Mapping` 接口（`@Mapper` + `INSTANCE.toXxx(...)`，字段不同名用 `@Mapping` 指定），不要手写 `new` + 逐字段 setter；无对应 Mapping 时新建一个

---

## 运维速查

> 所有 hostweb 模块端口均通过 `${port}` 环境变量注入，本地启动需显式指定。管理端口统一为 9595。

| 服务 | 子模块 | 启动命令 | 说明 |
|------|--------|---------|------|
| coupon-api | mc-coupon-api-hostweb | `mvn -pl mc-coupon-api-hostweb spring-boot:run -Dport=8081` | 内部券service服务核心接口 |
| clientapp | mc-cardvoucher-clientapp-website | `mvn -pl mc-cardvoucher-clientapp-website spring-boot:run -Dport=8082` | C 端 App 接入层 |
| mp 管理端 | mc-cardvoucher-mp-website | `mvn -pl mc-cardvoucher-mp-website spring-boot:run -Dport=8083` | 后台管理平台 |
| ts-service | mc-cardvoucher-ts-hostweb | `mvn -pl mc-cardvoucher-ts-hostweb spring-boot:run -Dport=8084` | 定时任务（外部 Hangfire 驱动） |
| ts-mpsend | mc-cardvoucher-ts-mpsend-hostweb | `mvn -pl mc-cardvoucher-ts-mpsend-hostweb spring-boot:run -Dport=8085` | 后台发券业务的异步任务 |
| export | mc-cardvoucher-export-hostweb | `mvn -pl mc-cardvoucher-export-hostweb spring-boot:run -Dport=8086` | excel数据导出 |
| taskservice | mc-cardvoucher-taskservice | 无独立 Spring Boot 入口，给ts-service和ts-mpsend使用的service层 | 异步任务service层（大量代码注释中） |

### 构建命令

```bash
# 全量构建
mvn clean package -DskipTests

# 单模块构建
mvn -pl mc-coupon-api-hostweb clean package -DskipTests
```

### 健康检查

```
GET http://127.0.0.1:<port>/actuator/health
```

---

## 文档导航

> 以下文档在涉及对应领域的开发、评审或排查时先读取。

- `docs/COUPON_API_KNOWLEDGE_BASE.md`：优惠券发放、撤销、核销、冻结/解冻、作废、查询、三方核销码、转赠、V1/V2 接口差异、多存储路由
- `docs/CLIENTAPP_KNOWLEDGE_BASE.md`：C 端领券、我的券包查询、使用/核销、小票二维码（废弃）、PutID/投放规则、会员等级校验、MallID→NodeID 转换（NodeConvertService/OrgApi）
- `docs/MP_MANAGEMENT_KNOWLEDGE_BASE.md`：后台规则配置、MP 券模板管理、核销验证、撤销撤销、券转赠记录、第三方券码列表、权限过滤器、选券控件，注意这里分为集团层和商场层两个层级，一般通过MallID和GroupID来区分
- `docs/TASKSERVICE_KNOWLEDGE_BASE.md`：后台任务调度（Hangfire）、过期处理、PDF/二维码生成（废弃）、数据补全、导出任务、Handle 基类继承
- `docs/TS_SERVICE_KNOWLEDGE_BASE.md`：改、评审或排查 ts 定时任务、MySQL Mapper 注册、RabbitMQ 状态通知及 notifyprovider 模式前必读。

---
- `docs/OPERATIONS_GUIDE.md`：本地启动、环境变量配置、健康检查、启动阻碍排查。
- `docs/TS_MPSEND_KNOWLEDGE_BASE.md`：改/排查小程序消息推送、MpSend 任务分解、Hangfire 路由配置。
- `docs/EXPORT_KNOWLEDGE_BASE.md`：改/排查数据导出任务触发、导出类型、export-hostweb 与 taskservice 分工。
- `docs/MONGO_TO_MYSQL_MIGRATION_PLAN.md`：执行 MongoDB → MySQL (MyBatis-Plus) 全量迁移前必读：依赖清理、数据源配置、实体注解映射、Base 兼容层、Repository 改写规则、findOneAndUpdate 方案、索引提取、TODO 清单。
- `docs/er/CARD_VOUCHER_RULE_RELATIONS.md`：改/排查券模板（CardVoucherRuleV2）、券明细（CardVoucherInfo）、核销规则（VerificationRule）、组织架构（CardVoucherRuleOrg）、草稿、三方码、附属模板之间跨表关联与外键字段前必读。
- `docs/demand/券模板相关.md`：改/评审/排查券模板表结构、V1→V2 架构变化、券类型/状态机/有效期/核销规则/投放限领/转赠/三方码/生命周期逻辑、券模板变更通知任务（RuleChangeNotifyTask）V2 触发时机前必读（以 V2 新表为准）。
- `docs/demand/券模板创建逻辑.md`：改/新建券模板创建功能时必读：含 7 种券类型专属字段校验、完整创建流程（21 步）、CardVoucherRule 全字段说明、Controller/Service/Repository 调用链。
- `docs/demand/券明细V2查询逻辑.md`：改/评审/排查券明细分页查询（CardVoucherInfoV2）、coupon_ext 数据源、渠道ID层级体系（ThirdPartyID/TPIID/BussinessID/TraceID）、券码三字段匹配、CVRID/PICID 列名映射前必读。
- `docs/demand/DONATION_KNOWLEDGE_BASE.md`：改/评审/排查券转赠功能（创建转赠、查询转赠信息、领取转赠）、NodeID 权限校验、CardVoucherRuleOrg 可核销方匹配、转赠两步原子操作与回滚、CouponLifeCycle 节点赋值前必读。
- `docs/demand/SEND_COUPON_LOGIC.md`：改/评审/排查发券接口（SendCoupon）、PICMID 经 PutInCouponManage 投放记录路由（PICMID=投放ID→CVRID→券模板，与 RuleNo 二选一）、投放记录覆盖 NodeID/PICID/三方渠道字段、逐项可发放方权限校验、EP/ED/EPED 领取限制仅 PICMID 路径生效且按 PICMID 维度原子计数（INSERT IGNORE + 条件 UPDATE，coupon_ext）、CardVoucherRuleV2 库存操作、CardVoucherInfoV2 主键预分配（Sequence 表）、VCode 批量生成、失败按 PICMID 回滚计数、V1→V2 架构变化前必读。
- `docs/demand/USE_AND_CHECK_COUPON_LOGIC.md`：改/评审/排查券核销（Use）与券核销前检查（CheckVCode）接口、NodeID/NodeIDList 回退链、CardVoucherRuleOrg 可核销方（OrgType=2/VrID/Selected）匹配、UseNode*/UseChannelID1~4 落库、AllSuccess 回滚、CheckVCode 的 VrID 一致性过滤与 NodeList 交集、641 UseShopError 触发条件前必读。
- `docs/demand/CANCEL_VERIFI_LOGIC.md`：改/评审/排查券撤销核销（CancelVerifi）与撤销核销前检查（CancelVerifiCheck）接口、NodeID 回退链、撤销方印证（入参 NodeID==券上 UseNodeID→否则 641）、CardVoucherInfoV2 状态回退（updateUseStateAPI）、thirdCodeConduct 第三方码补全、CouponLifeCycle 的 OperateNode* 落库、通知任务表 NodeID、商场配置/撤销统计移除前必读。
- `docs/demand/CANCEL_BY_BUSINESSID_AND_VCODE_LOGIC.md`：改/评审/排查券领取撤销（券作废）家族 4 接口（CancelByBusinessID/CancelByVCodes/CheckCancelByBusinessID/CheckCancelByBusinessIDs）、NodeID 按券上 SendNodeID 匹配、作废置态 GroupbuyCancel、AllSuccess 回滚、picmid 回参改填 CVRID、通知任务写传入 NodeID、CouponLifeCycle 的 OperateNode* 取自券 SendNode*、PutInCouponManage 作废统计移除前必读。
- `docs/demand/FREEZE_AND_THAW_LOGIC.md`：改/评审/排查券冻结与解冻（V1 freezeAndThawAllSuccess / V2 freezeAndThaw）接口、NodeID 按券上 SendNodeID 匹配、CardVoucherInfoV2 单张原子状态变更（singleFreezeAndThaw）、AllSuccess 回滚、CouponLifeCycle 的 OperateNode* 取自券 SendNode*、MallID 废弃前必读。
- `docs/frontend/券模板新增编辑展示字段逻辑.md`：改/新建/评审券模板新增与编辑前端页面时必读：7 种券类型字段矩阵、联动规则、校验约束、编辑不可改字段、入场券特殊处理。
- `docs/superpowers/specs/2026-08-07-coupon-life-cycle-auto-id-design.md`：改/评审 CouponLifeCycle 自增主键设计、类型同步或存量迁移方案时必读。
- `docs/superpowers/plans/2026-08-07-coupon-life-cycle-auto-id.md`：实施或复核 CouponLifeCycle UUID 主键改自增 Long 的代码与 DDL 调整时读取。
- `docs/superpowers/plans/2026-08-12-sendcoupon-reintroduce-putin.md`：实施或复核 SendCoupon 重新引入 PutInCouponManage、PICMID 领取限制及回滚的代码与 DDL 调整时读取。
- `docs/superpowers/specs/2026-08-14-coupon-code-export-design.md`：改/评审/排查券码异步导出任务、百万级明细生成、发券重试与 UserExportTask 占位回置机制前必读。
- `docs/superpowers/plans/2026-08-14-coupon-code-export.md`：实施或复核券码异步导出的代码、DDL、枚举与测试时读取。
- `docs/superpowers/plans/2026-08-14-coupon-code-export-excel.md`：实施或复核券码 Excel 生成、分页、OSS 上传及 export-hostweb 调度端点时读取。
## 待补充知识库（doc-init backlog）


- [待补充] 卡券枚举与类型体系 KB —— 入口锚点：mc-cardvoucher-enum/；触发场景：新增/修改枚举值、状态流转变更前。
- [待补充] 外部服务调用客户端 KB —— 入口锚点：mc-cardvoucher-service-client/；触发场景：改/调用外部服务接口（AuthClient 等）前。
- [待补充] 合同模型层 KB —— 入口锚点：mc-cardvoucher-contractmodel/；触发场景：新增/修改对外 DTO 接口模型前。
- [待补充] 公共工具 KB/Guide —— 入口锚点：mc-cardvoucher-common/；触发场景：涉及 BizException、JsonUtils、时间工具时。

---

## 待确认发现（候选死代码/废弃模块）

- `mc-cardvoucher-service-hostweb`：用户确认已废弃，保留代码但不应再新增功能
- `mc-cardvoucher-service-client` 中的 `CatCouponClient`：用户确认已废弃
- `mc-cardvoucher-enum/enums/CatManager/`：CatManager 相关枚举（`CatOperatorType`、`CatSendCouponType`、`CatSendStatus`）来自已废弃系统，新代码勿引用
- `mc-cardvoucher-taskservice` 中大量 Handle 处于注释状态：迁移未完成，激活前需解注释并修正编译错误
- `mc-cardvoucher-ts-service` 中 notifyprovider 5 个类全被注释：设计了但未实现，当前用 switch 分支替代

---

## 领域地图（doc-init）

<!-- 覆盖度复核基线：2026-06-30 · 源码指纹 扫描 1576 文件 / Java 1466 / 29 子模块 · 基线提交 2f78bc1 · 已深写 7 个领域（coupon-api/clientapp/mp/taskservice/ts/ts-mpsend/export）-->

| 领域 | 入口锚点 |
|------|---------|
| 优惠券 API 核心（coupon-api）| mc-coupon-api-hostweb/ · mc-coupon-api-service/ |
| 客户端应用层（clientapp）| mc-cardvoucher-clientapp-website/ · mc-cardvoucher-clientapp-service/ |
| 后台管理系统（mp 管理端）| mc-cardvoucher-mp-website/ · mc-cardvoucher-mp-service/ |
| 定时任务服务（taskservice）| mc-cardvoucher-taskservice/ |
| 定时发送服务（ts 定时发送）| mc-cardvoucher-ts-hostweb/ · mc-cardvoucher-ts-service/ |
| 小程序推送（ts-mpsend）| mc-cardvoucher-ts-mpsend-hostweb/ |
| 数据导出服务（export）| mc-cardvoucher-export-hostweb/ |
| 卡券规则与枚举（enum）| mc-cardvoucher-enum/ |
| 外部服务调用客户端（service-client）| mc-cardvoucher-service-client/ |
| 合同模型层（contractmodel）| mc-cardvoucher-contractmodel/ · mc-cardvoucher-clientapp-contractmodel/ · mc-coupon-api-contractmodel/ |
| 公共工具（common）| mc-cardvoucher-common/ |
| 卡券核心服务（已废弃）| mc-cardvoucher-service-hostweb/（废弃，勿新增功能）|
