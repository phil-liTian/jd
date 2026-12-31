# ts 定时发送服务领域知识库

> 适用范围：改、评审或排查 `mc-cardvoucher-ts-*` 模块中与定时任务、MQ 消息发送、券状态通知、历史数据保留相关的代码时必读。

---

## §1 业务域定义

**主称谓**：ts 定时发送（模块前缀 `mc-cardvoucher-ts-*`）

**核心职责**：通过 HTTP 调度任务轮询 MySQL 任务表，将券生命周期中的状态变化（领取、核销、撤销核销、作废、过期）以 RabbitMQ 消息的形式通知下游业务系统，同时负责券历史数据清理、V 码补全等数据维护任务。

**本域边界**：

| 属于本域 | 不属于本域 |
|---------|----------|
| Spring `@Scheduled` 触发的所有定时任务 | 外部调度平台（Hangfire/TSP）触发的任务 → taskservice 域 |
| RabbitMQ 消息发送（MQClient / MQClientTopic） | API 对外接口的业务逻辑 → hostweb 独立模块 |
| 券状态变更通知（UseStateNotify） | 小程序推送 → ts-mpsend 域（`mc-cardvoucher-ts-mpsend-hostweb`） |
| 过期券通知（CouponExpiredNotice） | |
| 发券成功通知（SendSuccessHandle） | |
| 历史数据清理（historydatakeep） | |
| V 码补全（updatevcode） | |

---

## §2 核心流程

### 2.1 状态通知总体流程

券状态变化时，业务代码（如核销、作废、过期）在完成主流程后，将一条 `CouponUseStateNotifyTask` 记录写入 MySQL 任务表。外部调度任务轮询读取待处理记录，按 `ChangeType` 分发到对应的通知处理逻辑，最终通过 RabbitMQ 发送消息到下游，处理完成后删除任务记录。

```
券状态变化
  → 写入 CouponUseStateNotifyTask（MongoDB）
  → UseStateNotifyTask.notifyJob() / UseStateNotifyQuickTask.notifyJob()
      → 读取待处理批次（一次最多 Large=2000 / Quick=1000 条）
      → 按 ChangeType switch 分支处理
          → Receive（领取）    → sendNotify    → RabbitMQ Send Exchange（V1 + V2）
          → Expire（过期）     → expireNotify  → RabbitMQ Use Exchange（V1 + V2）
          → Use（核销）        → useNotify     → RabbitMQ Use Exchange
          → ReturnCoupon（作废）→ invalidNotify → RabbitMQ Use Exchange
          → CancelVerification（撤销核销）→ useCancelNotify → RabbitMQ Use Exchange
      → 完成后删除任务记录（finish）
```

### 2.2 双通道处理机制

任务表中的 `ChangeType` 被分为两个处理通道：

- **普通通道（Large）**：处理 `Receive（领取）`、`Expire（过期）` — 由 `UseStateNotifyTask` 处理，每批 2000 条
- **快速通道（Quick）**：处理 `Use（核销）`、`CancelVerification（撤销核销）`、`ReturnCoupon（作废）` — 由 `UseStateNotifyQuickTask` 处理，每批 1000 条

分通道的原因：核销类操作对实时性要求更高，避免被大量发券/过期通知堵塞。

### 2.3 防主从延迟机制

任务表查询时加了 5 秒前置过滤（`CreateTime <= now - 5s`），防止数据刚写入就被轮询到，规避 MongoDB 主从同步延迟导致的通知消息数据不全问题。

### 2.4 过期券处理流程

```
CouponExpiredTask.expire()
  → 从 couponExpireTaskRepository 读取到期任务
  → expireCoupon()：将券状态更新为已过期
  → couponExpireFollowHandle()：
      → saveExpiredCoupon()：仅团购渠道（PutInChannelID=4）写入 CouponExpiredNoticeTask
      → saveCouponLife()：写入券生命周期记录
      → saveCouponUseStateNotifyTask()：写入状态通知任务（Expire 类型）
```

### 2.5 发券成功通知流程

```
SendSuccessService.send()
  → 从 SendCouponNoticeTask 读取待处理任务
  → 查询对应券信息（CardVoucherInfo）
  → 发送通知后删除任务记录
```

### 2.6 核销后续补全（CouponLifeCycle）

核销成功时 coupon-api `savenUseFollowUp` 写入 `ChangeCouponFollowUpTask`，并把本批核销方节点快照到任务的 `NodeType/NodeID/NodeName`。Hangfire 调用 ts-hostweb `POST Coupon/v1/UseCoupon/FollowUp`：

```
UseCouponService.useCouponFollowUp()
  → 锁定 ChangeCouponFollowUpTask
  → 按 CouponIDList 取券
  → followUp()：
      → CouponLifeCycle.OperateNodeType/ID/Name ← 任务 NodeType/ID/Name
      → 缺用户信息的券写 CouponUserComplementTask
      → 写 CouponUseStateNotifyTask（ChangeType=Use）
  → finish 任务
```

### 2.7 券码导出发券任务

入口：`POST Coupon/v1/CouponCodeExport/Handle`（`CouponController` → `CouponCodeExportService.handle`），由 Hangfire 周期触发，单次处理一整条任务。两张表（`CouponCodeExportTask`、`CouponCodeExportDetail`）均在 `Coupon_Ext` 库（MySQL/MyBatis-Plus）。

流程：
1. **抢占任务**（`acquireTask`）：候选为 `TaskStatus=Wait` 或 `Handling 且 LastProcessTime 超时>60min`（异常残留恢复）；用条件 UPDATE（WHERE 重述候选条件）保证并发下只有一个调用抢到，抢不到返回成功不发券
2. **补齐明细**（top-up）：按 `ExportCount - 已生成数` 多值 INSERT，每条独立无连字符 UUID 作 `BusinessID` 与 `TraceID`（TraceID 全表唯一，保证发券幂等）
3. **逐批发券**：每批 20 张走 RuleNo 路径（`nodeID=task.NodeID`、`changePlatform=Web`、`changeChannel=CouponCodeExport`、`allSuccess=false`、不传 UserID；`ThirdPartyID=taskId`、`TPIID=detailId`），按 `TraceID` 回写券码/失败原因，单条失败重试 ≤3 次
4. **心跳**：top-up 后及每批发券后刷新 `LastProcessTime`，让长任务不被误判超时抢占
5. **汇总完成**：成功=全部→AllSuccess、=0→AllFail、否则→PartialSuccess；`TaskStatus=Success`，并把关联 `UserExportTask` 回置 `Queue`（**不设 ExportEndTime**，Excel 产出为后续阶段）

完整设计以 `docs/superpowers/specs/2026-08-14-coupon-code-export-design.md` 为权威源；MP 侧创建入口见 MP 管理知识库 §3.6。

---

## §3 通知 Provider 模式（当前状态）

**重要说明**：`notifyprovider` 包下的 5 个 Provider 类（`ExpireNotify`、`InvalidNotify`、`SendNotify`、`UseCancelNotify`、`UseNotify`）以及配套的 `IUseStateNotify` 接口和 `UseStateNotifyService` **全部被注释掉**，当前并未启用。

代码注释 `TODO 应该要用接口统一封装不同的状态推送，但时间来不及` 说明 Provider 模式是原设计意图，但实际实现选择了在 `UseStateNotifyTask` 和 `UseStateNotifyQuickTask` 中用 `switch` 分支处理。

**已注释的 Provider 与对应状态映射**（保留作设计参考）：

| Provider 类 | 对应 `CouponChangeType` | 业务含义 |
|------------|------------------------|---------|
| `SendNotify` | `Receive` | 发券通知 |
| `ExpireNotify` | `Expire` | 过期通知 |
| `UseNotify` | `Use` | 核销通知 |
| `UseCancelNotify` | `CancelVerification` | 撤销核销通知 |
| `InvalidNotify` | `ReturnCoupon` | 作废通知 |

---

## §4 关键枚举

### UseCouponState（券使用状态）

| 枚举值 | Code | 说明 |
|------|------|-----|
| None | 0 | 无意义占位 |
| Used | 1 | 已使用 |
| Expire | 2 | 已过期 |
| Normal | 3 | 未使用 |
| Donation | 4 | 转赠 |
| GroupbuyCancel | 5 | 已作废（领取撤销） |
| Abandoned | 6 | 废弃（批量发券部分失败后成功部分的状态） |

### PushState（推送状态）

| 枚举值 | Code | 说明 |
|------|------|-----|
| None | 0 | 无意义占位 |
| Waited | 1 | 等待中 |
| Pushed | 2 | 已推送 |

---

## §5 流程入口：@Scheduled 任务 + MQ Topic

### 5.1 @Scheduled 定时任务一览

**注意**：以下 4 个 Handle 类目前全部被注释掉，尚未激活为 Spring Bean。任务通过 `CouponController` 的 HTTP API 由外部调度平台触发。

| 类名 | 配置键 | 默认间隔 | 业务含义 |
|-----|-------|---------|---------|
| `CouponExpiredNoticeHandle` | `task.couponExpiredNoticeTime` | 60000ms（1分钟） | 过期券通知指定业务系统 |
| `SendSuccessHandle` | `task.sendCouponNoticeTime` | 60000ms（1分钟） | 发券成功后通知用户 |
| `QuickCouponUserComplementHandle` | `task.quickMakeCouponUserTaskTime` | 300000ms（5分钟） | 券用户信息快速补全 |
| `DeleteExpFileHandle` | `task.deleteExpFileInterval` | 3600000ms（1小时） | 删除过期导出文件 |

`CouponExpiredNoticeHandle` 还有时间段限制：`task.couponExpiredNoticeStartTime`（默认 00:01）到 `task.couponExpiredNoticeEndTime`（默认 02:00）之间不执行推送。

### 5.2 HTTP API 入口（实际调度方式）

外部调度平台通过以下 HTTP 接口触发任务，对应 `CouponController`（`Coupon/v1/`）：

| 接口路径 | 对应 Service | 业务含义 |
|---------|------------|---------|
| `POST Coupon/v1/UseState/Notify` | `UseStateNotifyTask.notifyJob()` | 状态通知-普通通道（领取+过期） |
| `POST Coupon/v1/UseState/NotifyQuick` | `UseStateNotifyQuickTask.notifyJob()` | 状态通知-快速通道（核销+撤销+作废） |
| `POST Coupon/v1/UseCoupon/FollowUp` | `UseCouponService.useCouponFollowUp()` | 核销后续补全（CouponLifeCycle.OperateNode* 取自任务 NodeType/NodeID/NodeName） |
| `POST Coupon/v1/SendSuccess/Inform` | `SendSuccessService.send()` | 发券成功通知 |
| `POST Coupon/v1/CouponExpired/Notice` | `CouponExpiredNoticeService.work()` | 过期后通知业务系统 |
| `POST Coupon/v1/Expire` | `CouponExpiredTask.expire()` | 券自动过期（所有渠道） |
| `POST Coupon/v1/Expire/Common` | `CouponExpiredTask.expire(false)` | 券自动过期（普通渠道：非团购非电商） |
| `POST Coupon/v1/Expire/Fast` | `CouponExpiredTask.expire(true)` | 券自动过期（快速渠道：团购+电商） |
| `POST Coupon/v1/BeAbuoutToExpire/Inform` | `CouponBeAboutToExpirePushService` | 券即将过期推送给用户 |
| `POST Data/v1/History/Keep` | `DataKeepService.work()` | 历史数据清理 |
| `POST Data/v1/VCode/Complement` | `UpdateVcodeService.couponVcodeUpdate()` | V 码补全 |

### 5.3 RabbitMQ Exchange 与 RoutingKey

MQ 中间件类型：**RabbitMQ**（代码中直接注入 `RabbitTemplate`，配置键前缀 `spring.rabbitmq.*`）

| 业务场景 | Exchange | RoutingKey |
|---------|---------|-----------|
| 核销通知（V1） | `Coupon.Node.Notify` | `Coupon.Node.UseStatus` |
| 发券通知（V1） | `Coupon.Node.SendNotify` | `Coupon.Node.UseStatusSend` |
| 过期通知（V1） | `Coupon.Node.Notify` | `Coupon.Node.UseStatusExpire` |
| 作废通知 | `Coupon.Node.Notify` | `Coupon.Node.UseStatusInvalid` |
| 撤销核销通知 | `Coupon.Node.Notify` | `Coupon.Node.UseStatusUseCancel` |
| 转赠通知 | `Coupon.Node.Notify` | `Coupon.Node.Donation` |
| 发券通知（V2 Topic 模式） | `Coupon.Node.SendNotify` | `Coupon.Node.UseStatusSendV2.[business].[mallid]` |
| 过期通知（V2 Topic 模式） | `Coupon.Node.NotifyV2` | `Coupon.Node.UseStatusExpireV2.[business].[mallid]` |

V2 Topic 模式路由键中的 `[business]` 替换为 `PutInChannelID`，`[mallid]` 替换为 `MallID`，实现按渠道和商场细粒度订阅。

---

## §6 隐性约束与踩坑点

1. **新增状态变更类型时必须同步两个 Task**：`UseStateNotifyTask` 和 `UseStateNotifyQuickTask` 中各有一个 `switch` 分支，新增 `CouponChangeType` 后必须判断该类型属于"普通通道"还是"快速通道"，并在 `CouponUseStateNotifyTaskRepository` 中更新对应的 `changeTypeLarges` 或 `changeTypeQuick` 列表，同时在对应 Task 的 `handle()` 中添加 case 分支。

2. **@Scheduled Handle 类全部注释，实际未运行**：4 个 Handle 类（`CouponExpiredNoticeHandle` 等）代码均被 `//` 注释掉，不会作为 Spring Bean 加载。若要激活自调度模式，必须取消注释并确保 `@EnableScheduling` 已配置。

3. **调度频率在 properties 中配置**：所有定时间隔通过 `task.*` 前缀的配置键注入，生产环境值在 `application.properties` 或环境专属 `properties` 文件中。开发环境连接信息见 `dev.properties`，不要将该文件中的凭据用于其他环境。

4. **过期通知仅面向团购渠道（PutInChannelID=4）**：`CouponExpiredTask.saveExpiredCoupon()` 中硬编码了 `expireNoticeIncludeList = [4L]`，仅团购渠道的过期券才会写入 `CouponExpiredNoticeTask` 表，其他渠道（含后台发券渠道 9、22、28）被排除。

5. **数据库已迁移为 MySQL**：任务表（`CouponUseStateNotifyTask`、`CouponExpiredNoticeTask`、`SendCouponNoticeTask` 等）通过 MyBatis-Plus 访问。Repository 层继承 `CardVoucherBaseRepository` 或 `ExtCardVoucherBaseRepository`，分别路由到 `coupon` 或 `couponext` 数据源；每个实体必须在 `ts.repository.mapper` 下有对应的 `BaseMapper`，并由 ts-hostweb 启动类的 `@MapperScan` 注册，否则 `MySqlBaseRepository.getMapper()` 会报 `Cannot find mapper for entity`。

6. **历史数据清理策略**：`CouponExpiredNoticeTask` 和 `SendCouponNoticeTask` 表保留 10 天内数据；`OperatingLog` 表保留最近 6 个月。超期数据直接物理删除，不做归档（`keep()` 方法抛 `UnsupportedOperationException`）。

7. **`UseStateNotifyService`（含 Hangfire 压入逻辑）已注释**：原来的 Hangfire 批量压入方案被注释掉，注释说明是"对数据库并发读取操作太频繁，影响性能，改为直接批量处理方式"。不要在不了解背景的情况下重新启用该类。

8. **`CouponExpiredPushService`（即将过期推送）逻辑为空**：该类仅保留了原 C# 注释，Java 侧逻辑未实现，`@Service` 注解存在但无任何业务代码。若需实现须从头开发。

9. **无用户券（UserID=0）在异步后续任务中的处理**：免 UserID 渠道（见 `demand/SEND_COUPON_LOGIC.md §2.4`）发出的券 `UserID=0`。这些券没有可推送/可归属的用户对象，故在后续任务中按 `UserID>0` 门控，只跳过用户相关的产物，其余（生命周期、状态通知、过期通知）照常：
   - `SendCouponService.saveSendNoticeTask`：`UserID<=0` 的券不生成领券通知任务（`SendCouponNoticeTask`）。
   - `SendCouponService.saveBeToExpireTimeRecord`：`UserID<=0` 的券不生成过期前推送记录（`CouponBeToExpireTimeRecord`）。
   - `SendCouponService.userGetRuleStatistics`：`UserID<=0` 的券不计入用户领取统计。
   - `UseCouponService.followUp`：`UserID<=0` 的券不生成用户信息补全任务（`CouponUserComplementTask`）。
   - 生命周期（`CouponLifeCycle.UserID` 落 0）、状态变更通知（`UseStateNotifyTask` 按 PutInChannelID/SendNodeId 推 MQ）、过期任务/过期通知（按 NodeID/BussinessID/TraceID）均不依赖 UserID，无需特殊处理。

---

## §7 验证路径与排查指引

### 7.1 验证状态通知是否正常发送

1. 在 MongoDB `Coupon` 数据库中查看 `CouponUseStateNotifyTask` 集合是否有积压记录（`CreateTime` 过老说明任务未被消费）
2. 调用接口 `POST Coupon/v1/UseState/Notify` 和 `POST Coupon/v1/UseState/NotifyQuick` 触发一次处理，观察日志输出
3. 检查 RabbitMQ Management 控制台对应 Exchange（`Coupon.Node.Notify`、`Coupon.Node.SendNotify`）的消息发送计数是否增长

### 7.2 验证过期任务是否执行

1. 检查 `CouponExpireTask` 集合中是否有 `OverdueTime < now` 且未处理的记录
2. 调用 `POST Coupon/v1/Expire` 触发过期任务，观察日志 `处理完成，本批次共处理 N 条任务`
3. 如果团购渠道（`PutInChannelID=4`）券过期后下游未收到通知，检查 `CouponExpiredNoticeTask` 集合，确认记录是否正确写入，再调用 `POST Coupon/v1/CouponExpired/Notice`

### 7.3 验证 RabbitMQ 配置是否生效

查看 `application.properties` 中的 `rabbitmq.*` 配置，与 `ServiceConfig` 中的 `@Value` 字段对应关系：

- `rabbitmq.use.exchange` → `rabbitMqUseExchange`（核销/过期/作废/撤销核销共用）
- `rabbitmq.send.exchange` → `rabbitMqSendExchange`（发券通知）
- `rabbitmq.send.exchangev2` → `rabbitMqSendExchangeV2`（发券通知 V2 Topic 模式）
- `rabbitmq.use.exchangev2` → `rabbitMqUseExchangeV2`（过期通知 V2 Topic 模式）

若 RabbitMQ 连接配置在某环境下为空，`ServiceConfig` 中字段默认值为空字符串，消息会发向默认交换机（可能静默丢失，不会抛异常直到发送时才报错）。

### 7.4 排查历史数据积压

调用 `POST Data/v1/History/Keep` 触发清理，若 `CouponExpiredNoticeTask` 或 `SendCouponNoticeTask` 集合中有大量超过 10 天的旧记录，说明清理任务未被外部调度平台周期性触发。

---

## §8 模块与文件速查

### 8.1 核心 Service 文件

| 文件 | 包路径 | 职责 |
|-----|-------|-----|
| `UseStateNotifyTask.java` | `ts.service.couponusestate` | 状态通知普通通道（Receive+Expire），每批 2000 条 |
| `UseStateNotifyQuickTask.java` | `ts.service.couponusestate` | 状态通知快速通道（Use+CancelVerification+ReturnCoupon），每批 1000 条 |
| `CouponExpiredTask.java` | `ts.service.expired` | 券自动过期主逻辑，支持全渠道/普通/快速三种模式 |
| `SendSuccessService.java` | `ts.service.sendcouponinform` | 发券成功通知处理 |
| `ServiceConfig.java` | `ts.service.config` | MQ Exchange/RoutingKey 及 Hangfire 配置集中管理 |
| `MQClient.java` | `ts.service.core` | RabbitMQ 封装客户端（默认模式） |
| `MQClientTopic.java` | `ts.service.core` | RabbitMQ Topic Exchange 模式客户端 |
| `UpdateVcodeService.java` | `ts.service.updatevcode` | V 码为空的券补全券码（调用唯一码服务） |

### 8.2 已注释的文件（保留为设计参考）

| 文件 | 状态 | 说明 |
|-----|-----|-----|
| `IUseStateNotify.java` | 全注释 | Provider 模式接口定义 |
| `UseStateNotifyService.java` | 全注释 | Hangfire 压入方案，已废弃 |
| `UseStateNotifyHandle.java` | 全注释 | 状态通知 @Scheduled Handle |
| `UseStateNotifyQuickHandle.java` | 全注释 | 快速通知 @Scheduled Handle |
| `CouponExpiredNoticeHandle.java` | 全注释 | 过期通知 @Scheduled Handle |
| `SendSuccessHandle.java` | 全注释 | 发券成功 @Scheduled Handle |
| `QuickCouponUserComplementHandle.java` | 全注释 | 用户信息补全 @Scheduled Handle |
| `DeleteExpFileHandle.java` | 全注释 | 删除过期导出文件 @Scheduled Handle |
| `notifyprovider/ExpireNotify.java` | 全注释 | 过期通知 Provider |
| `notifyprovider/InvalidNotify.java` | 全注释 | 作废通知 Provider |
| `notifyprovider/SendNotify.java` | 全注释 | 发券通知 Provider |
| `notifyprovider/UseCancelNotify.java` | 全注释 | 撤销核销通知 Provider |
| `notifyprovider/UseNotify.java` | 全注释 | 核销通知 Provider |

### 8.3 Repository 文件

| 文件 | 存储位置 | 职责 |
|-----|---------|-----|
| `CouponUseStateNotifyTaskRepository.java` | `ts.repository.taskr` | 状态通知任务表操作，含 Large/Quick 分通道查询、锁机制 |
| `MpSendUserMsgTaskRepository.java` | `ts.repository.taskr` | 小程序消息发送任务表 |

### 8.4 配置文件

| 文件 | 说明 |
|-----|-----|
| `mc-cardvoucher-ts-hostweb/src/main/resources/application.properties` | 主配置，含 RabbitMQ Exchange/RoutingKey 硬编码值，Git 变更最频繁（5次） |
| `mc-cardvoucher-ts-hostweb/src/main/prop/dev.properties` | 开发环境专属配置，含 MongoDB/Redis/RabbitMQ 连接信息 |

---

## §9 跨域关联

- **coupon-api 域**：ts 读取券状态后通过 RabbitMQ 通知下游；下游通过订阅对应 Exchange 的 Queue 接收消息
- **ts-mpsend 域**：独立子模块 `mc-cardvoucher-ts-mpsend-hostweb` 处理小程序推送，不在本域范围内
- **Hangfire/TSP 调度平台**：通过 HTTP POST 触发 `CouponController` 和 `DataController` 的接口来驱动本域所有定时业务（`hangfire.*` 相关配置见 `ServiceConfig` 和 `dev.properties`）
- **唯一码服务（ucode-service）**：`UpdateVcodeService` 调用 `UniqueCodeClient` 补全 V 码时依赖此服务，开发环境地址 `http://ucode-service`
