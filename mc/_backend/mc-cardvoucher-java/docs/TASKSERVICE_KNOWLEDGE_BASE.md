# 定时任务服务（taskservice）领域知识库

**适用场景**：改、新建、评审或排查 taskservice 任务时必读。包含任务框架机制、各任务类型职责、状态枚举、隐性约束与验证路径。

---

## §1 领域定位与边界

### 1.1 定位

taskservice（`mc-cardvoucher-taskservice`）是后台任务处理服务，负责处理需要异步批量执行的后台任务。**由外部调度平台触发执行**，非 Spring Boot 应用内置定时器（无 `@SpringBootApplication`，无 `@Scheduled`）。

### 1.2 边界

**属于本域**：
- 过期券批量处理（`expired` 包）
- 微信临时带参二维码生成（`qrcode` 包）
- PDF 生成（`qrcode/pdf` 包）
- 卡券用户信息数据补全（`makeupcouponinfo` 包）
- 历史数据保留切割（`historydatakeep` 包）
- 券模板变更适用商场规则更新（`updatejoin` 包）
- V码更新（`updatevcode` 包）
- 邮件发送（`email` 包）
- 导出任务（`export` 包）
- 券状态变更通知（`couponusestate` 包）
- 发券成功通知（`sendcouponnotice` 包）
- 过期通知（`expirednotice` 包）

**不属于本域**：
- `@Scheduled` 定时推送 → ts 定时发送域
- 对外 API 接口（本模块无 hostweb，无 Controller）
- 数据库直写 → 通过调用 coupon-api 操作券状态

### 1.3 跨域关联

| 关联域 | 关联方式 | 说明 |
|--------|----------|------|
| coupon-api | 服务调用 | 过期处理、数据补全等操作通过 coupon-api 修改券状态，taskservice 不直接写主库 |
| ts 定时发送域 | 无直接调用 | 二者均处理时间相关任务；taskservice 是外部平台触发的一次性任务，ts 是内置 `@Scheduled` 循环任务 |
| email 外部服务 | HTTP 调用 | `SendEmailService` 通过 `RestTemplate` 调用 `http://email-service/mail/mailSend` |
| 阿里云 OSS | SDK 调用 | 导出任务将生成的 Excel 压缩后上传至 OSS，地址通过配置 `${site_upload}` 指定 |
| Redis（Redisson） | 分布式锁 | `TaskLockRedis.jobLock()` 保证导出任务等不被并发重复执行 |
| RabbitMQ | 消息发布 | 券状态变更通知通过 MQ 发布（路由键和 Exchange 均来自 `ServiceConfig` 注入） |
| 外部微信二维码服务 | SDK 调用 | `GenerateQRCodeService` 调用 `com.jd.mallcoo.opservice.client.ApiClient.getWxQrList()` |

---

## §2 任务框架：Handle 基类继承体系

### 2.1 Handle 抽象基类

**文件**：`mc-cardvoucher-taskservice/src/main/java/com/jd/mallcoo/cardvoucher/taskservice/Handle.java`

Handle 是所有任务处理器的抽象基类，对应 C# 原版 `Mc.CardVoucher.TaskService.Handle`。

**核心机制**：

```
Handle（抽象基类）
├── serverName        服务名称（日志标识）
├── intervalMilliseconds  执行间隔（毫秒，默认 1000ms）
├── isRun (volatile)  运行标志
├── isFirst           首次执行标志（首次跳过工作，直接等待）
├── resetLatch        CountDownLatch(1)  控制等待间隔 / 响应 stop 信号
├── resetLatch2       CountDownLatch(1)  等待工作线程完全结束
├── run()             启动守护线程
├── stop()            通知停止并等待线程结束
├── processWork()     线程主循环（调用 getProcessWorkAction）
└── getProcessWorkAction()  【抽象方法】子类实现具体工作逻辑
```

**执行流程**：
1. `run()` 启动一个守护线程（`daemon=true`）
2. 线程进入 `processWork()` 循环
3. 首次进入时（`isFirst=true`）跳过工作，直接等待 `intervalMilliseconds` 毫秒
4. 之后每次先调用 `getProcessWorkAction().run()` 执行任务，再等待间隔
5. `stop()` 调用后：`resetLatch.countDown()` 唤醒等待，线程退出循环后 `resetLatch2.countDown()` 通知主线程

**注意**：Handle 基类自带循环执行机制，但外部调度平台调用时，通常是触发一次性任务，实际使用中子类可能绕过 Handle 的循环直接提供静态入口方法。

### 2.2 Handle 子类继承模式

所有 Handle 子类遵循以下模式（当前代码为注释状态，翻译进行中）：

```java
public class XxxHandle extends TaskHandle {  // C# 对应继承 Handle

    // 单例持有（Lazy 双检锁）
    private static final Lazy<XxxHandle> LAZY = new Lazy<>(() -> new XxxHandle("服务名称"));
    public static XxxHandle getInstance() { return LAZY.getInstance(); }

    // 私有构造（防止外部直接实例化）
    private XxxHandle(String serverName) {
        super(serverName);
        // 部分子类设置 isFirst=false，表示首次即执行
    }

    // 声明执行间隔
    @Override
    protected Duration getInterval() { return Duration.ofMillis(间隔ms); }

    // 声明工作逻辑
    @Override
    protected Runnable getProcessWorkRunnable() { return this::具体方法; }
}
```

### 2.3 当前代码状态说明

taskservice 模块大量核心文件处于**全注释状态**（`//package...` 整文件注释），表示从 C# 翻译到 Java 的工作尚在进行中。**已激活（非注释）的代码**仅有：
- `Handle.java`（基类，已实现）
- `export/ExportCore.java`（已激活）
- `export/ExportUnificationService.java`（已激活）
- `export/IExportService.java`（已激活）
- `export/CardVoucherInfoListService.java` 等各具体导出 Service（已激活）
- `email/SendEmailService.java`（已激活）
- `redis/TaskLockRedis.java`（已激活）
- `config/ServiceConfig.java`（已激活）

---

## §3 代码入口索引

所有文件路径根目录为：`mc-cardvoucher-taskservice/src/main/java/com/jd/mallcoo/cardvoucher/taskservice/`

### 3.1 任务框架基础设施

| 文件 | 状态 | 职责 |
|------|------|------|
| `Handle.java` | 已激活 | 任务抽象基类，所有 Handle 必须继承 |
| `redis/TaskLockRedis.java` | 已激活 | 基于 Redisson 的分布式任务锁，`jobLock(name, seconds, job)` 保证互斥执行 |
| `config/ServiceConfig.java` | 已激活 | 各任务相关配置（Hangfire appid/route、RabbitMQ exchange/routekey、OSS 上传地址等） |

### 3.2 导出任务（Export）

| 文件 | 状态 | 职责 |
|------|------|------|
| `export/IExportService.java` | 已激活 | 导出服务接口，`export(UserExportTask task)` |
| `export/ExportCore.java` | 已激活 | 导出通用工具类：状态变更（`failure/success/exportIn`）、文件存在检测、压缩上传 OSS |
| `export/ExportUnificationService.java` | 已激活 | 导出任务统一调度；通过 Redis 分布式锁隔离各类型任务，依次处理排队中的导出任务 |
| `export/CardVoucherInfoListService.java` | 已激活 | 导出：券详细列表（`ExportTaskType.CardVoucherInfoList`） |
| `export/McCardVoucherInfoListService.java` | 已激活 | 导出：猫管家券核销明细（`ExportTaskType.McCardVoucherInfoList`） |
| `export/CardVoucherPutInChannelService.java` | 已激活 | 导出：券库存投放渠道记录（`ExportTaskType.PutInChannelList`） |
| `export/DeliveryPointListService.java` | 已激活 | 导出：投放点数据（`ExportTaskType.DeliveryPointList`） |
| `export/MPPutInCouponListService.java` | 已激活 | 导出：发券详情数据（`ExportTaskType.MPPutInCouponList`） |
| `export/TPVCodeService.java` | 已激活 | 导出：第三方券 V 码（`ExportTaskType.ThirdPartyVCode`） |
| `export/CouponDonationExportService.java` | 已激活 | 导出：券转赠记录（`ExportTaskType.CouponDonationList`） |

### 3.3 Handle 任务处理器（均为注释状态，待翻译激活）

| 文件 | 服务名称 | 执行间隔 | 职责 |
|------|----------|----------|------|
| `expired/CouponExpiredHandle.java` | 【券自动过期服务】 | 60s | 批量处理到期券，调用 `CouponExpiredTask.expire()` |
| `qrcode/GenerateQrCodeHandle.java` | 【生成微信临时带参二维码服务】 | 5000ms | 触发微信临时带参二维码生成 |
| `qrcode/CallBackQrCodeHandle.java` | 【回调临时带参二维码服务】 | 5000ms | 处理二维码回调 |
| `qrcode/GeneratePDFHandle.java` | GeneratePDF | 5000ms | 触发 PDF 生成，调用 `GeneratePDFService.start()` |
| `historydatakeep/DataKeepHandle.java` | 历史数据留存切割Task | 300s | 历史数据切割留存，调用 `DataKeepService.work()` |
| `updatejoin/RuleEditJoinPartHandle.java` | 【券模板变更适用商场任务】 | 5000ms | 处理券规则变更后关联商场数据更新 |
| `updatevcode/UpdateVcodeHandle.java` | 【生成券VCode服务】 | 5000ms | 批量生成/更新券 V 码 |

### 3.4 任务 Service（均为注释状态，待翻译激活）

| 文件 | 职责 |
|------|------|
| `expired/CouponExpiredTask.java` | 过期核心逻辑：批量查询待过期券 → 执行过期 → 写生命周期 → 触发过期通知任务 |
| `qrcode/GenerateQRCodeService.java` | 调用微信 API 批量生成带参二维码，写入 `SmallTicketQrCodeInfo` |
| `qrcode/GeneratePDFService.java` | PDF 生成服务 |
| `makeupcouponinfo/QuickCouponUserComplementTask.java` | 券用户信息快速补全，维护 `maxTaskId` 游标增量处理 |
| `couponusestate/UseStateNotifyQuickTask.java` | 券状态变更（核销/作废/撤销核销）通知，通过 RabbitMQ 发布消息 |
| `sendcouponnotice/SendSuccessService.java` | 发券成功通知，按商场分批处理 |

### 3.5 邮件服务（已激活）

| 文件 | 职责 |
|------|------|
| `email/SendEmailService.java` | 通过 HTTP POST 调用外部邮件服务（`http://email-service/mail/mailSend`）发送邮件 |
| `email/request/SendEmailRequest.java` | 邮件请求实体 |
| `email/response/EmailResponseBase.java` | 邮件响应基类 |
| `email/response/SendEmailModel.java` | 邮件响应数据模型 |

---

## §4 状态枚举（`mc-cardvoucher-enum`）

所有枚举位于 `mc-cardvoucher-enum/src/main/java/com/jd/mallcoo/cardvoucher/enums/Task/`

### 4.1 TaskStatusEnum — 通用任务状态

| 值 | code | 含义 |
|----|------|------|
| None | 0 | 占位，防序列化报错 |
| Wait | 1 | 待执行 |
| Handling | 2 | 执行中 |
| Success | 3 | 执行成功 |
| Fail | 4 | 执行失败 |
| NeedNotHandle | 5 | 无需执行 |

### 4.2 ExportTaskStatus — 导出任务状态

| 值 | code | 含义 |
|----|------|------|
| None | 0 | 占位 |
| Queue | 1 | 排队中 |
| ExportIn | 2 | 导出中 |
| ExportSuccess | 3 | 导出成功 |
| Failure | 4 | 失败 |
| Expired | 5 | 已失效 |

`ExportCore.checkExportIn()` 使用 `Queue(1)` 判断任务是否尚未开始执行。

### 4.3 ExportTaskType — 导出任务类型

| 值 | code | 含义 |
|----|------|------|
| None | 0 | 占位 |
| CardVoucherInfoList | 1 | 券详细 |
| ThirdPartyVCode | 2 | 第三方券 |
| VoucherChannelList | 3 | 渠道领取详细 |
| OfflineCouponList | 5 | 猫管家发券 |
| OfflineDeliveryList | 6 | 线下主动发券操作记录 |
| DeliveryPointList | 7 | 导出投放点数据 |
| MPPutInCouponList | 9 | 导出发券详情数据 |
| CatSendVoucherList | 10 | 猫管家发券列表 |
| OpRecordList | 11 | 猫管家券操作列表 |
| RecordList | 12 | 猫管家发券记录列表 |
| CancelList | 13 | 撤销核销记录列表 |
| PutInChannelList | 14 | 券库存投放渠道记录列表 |
| CouponCodeExport_Code | 15 | 券码导出-纯券码 |
| CouponCodeExport_ScanCode | 16 | 券码导出-可扫券码 |
| CouponDonationList | 17 | 券转赠记录列表 |
| McCardVoucherInfoList | 18 | 猫管家券核销明细 |

> 注：枚举 code 中不存在 4 和 8，新增导出类型不得复用这些编号。

### 4.4 CompletionStatus — 任务完成状态

| 值 | code | 含义 |
|----|------|------|
| None | 0 | 占位 |
| Completion | 1 | 已完成 |
| NotCompletion | 2 | 未完成 |

### 4.5 GenerateType — 二维码生成状态

| 值 | code | 含义 |
|----|------|------|
| None | 0 | 占位 |
| NotStart | 1 | 未开始 |
| GenerationIn | 1 | 生成中（与 NotStart 同 code，注意区分） |
| complete | 2 | 完成 |

> 注意：`NotStart` 和 `GenerationIn` 的 code 均为 1，这是原始 C# 代码的历史遗留，使用时需通过枚举名称区分而非 code 值。

### 4.6 GrantStatus — 券冻结状态

| 值 | code | 含义 |
|----|------|------|
| None | 0 | 占位 |
| FrozenIn | 1 | 冻结中 |
| Thawing | 2 | 解冻中 |
| Normal | 3 | 已解冻（正常状态） |

### 4.7 DownLoadType — 下载类型

| 值 | code | 含义 |
|----|------|------|
| None | 0 | 占位 |
| All | 1 | 全部下载 |
| NotDownLoad | 2 | 未下载 |
| SelSection | 3 | 选择区间 |

---

## §5 导出任务核心流程

导出任务是目前代码已激活的核心功能，流程如下：

```
外部调度平台触发
        ↓
ExportUnificationService.xxxServiceTaskLock()
        ↓
TaskLockRedis.jobLock(KEY, 7200s, task)  ← Redis 分布式锁（TTL 2小时）
        ↓
handleTask(ExportTaskType)
        ↓
UserExportTaskRepository.getWaitList(LIMIT=1, exportTaskType)  ← 每次仅取 1 条
        ↓
遍历 IExportService 列表，调用匹配类型的 export(task)
        ↓
具体 ExportService（如 CardVoucherInfoListService）:
  1. ExportCore.checkExportIn(id)  ← 检查状态是否仍为 Queue，防重复执行
  2. ExportCore.exportIn(task)     ← 状态改为 ExportIn(2)
  3. 查询数据，生成 Excel 文件到临时目录
  4. ExportCore.uploadFile(...)    ← 压缩 → 上传 OSS → 状态改为 ExportSuccess(3) 或 Failure(4)
```

**关键设计**：
- `LIMIT=1`：每次外部调度触发只处理一条导出任务，避免长时间占用
- Redis 锁 TTL 为 7200 秒（2 小时）：保证同类型导出任务在此期间不被并发重复触发
- 导出文件先写本地临时目录，压缩后上传 OSS，成功后删除本地文件

---

## §6 隐性约束

1. **新建任务处理器必须继承 Handle 基类**：`Handle.java` 是所有任务 Handle 的强制父类，不得绕过直接实现 Runnable 或使用 `@Scheduled`。

2. **taskservice 不直接写数据库**：所有涉及券状态变更的操作（过期、数据补全等）均通过调用 coupon-api 完成，taskservice 自身不持有主库写权限。

3. **导出任务必须经过 Redis 分布式锁**：`ExportUnificationService` 中所有导出入口方法均通过 `TaskLockRedis.jobLock()` 包装，直接调用内部 `handleTask()` 会绕过锁机制导致并发问题。

4. **导出任务状态流转不可逆**：状态只能从 Queue(1) → ExportIn(2) → ExportSuccess(3)/Failure(4)，`checkExportIn()` 判断非 Queue 状态即视为已执行，防止重复处理。

5. **GenerateType.NotStart 与 GenerationIn 的 code 值相同（均为 1）**：这是原 C# 代码的历史遗留问题，基于 code 做枚举反序列化时会产生歧义，需通过枚举名称或业务逻辑上下文区分，不得单纯依赖 code 值判断生成状态。

6. **Handle 子类使用 Lazy 单例**：所有 Handle 实现类使用双检锁单例模式（`Lazy<T>`），不得通过 `new` 直接创建，必须通过 `getInstance()` 获取实例。

7. **外部调度平台非 Spring Boot 内置**：taskservice 无 `@SpringBootApplication` 主类，由外部调度平台直接触发 Bean 方法，新增任务触发点需在外部平台配置对应的调度规则，代码侧不添加 `@Scheduled`。

---

## §7 验证路径

### 7.1 验证导出任务流程（已激活代码）

```
1. 检查 UserExportTask 表中是否存在 status=1(Queue) 的待处理记录
2. 调用 ExportUnificationService.cardVoucherInfoListServiceTaskLock()
3. 预期：
   - Redis 中出现锁键 Coupon_Task_Export_CardVoucherInfoListService
   - UserExportTask 状态变为 2(ExportIn)
   - 本地临时目录生成 .xls 文件
   - 文件压缩上传 OSS 后，状态变为 3(ExportSuccess)，downloadUrl 字段有值
   - 本地临时文件被清除
4. 异常路径验证：重复触发同一任务，checkExportIn() 应返回 true 直接跳过
```

### 7.2 验证 Redis 分布式锁互斥（已激活代码）

```
1. 在 TaskLockRedis.jobLock() 执行期间，同时触发相同 name 的第二次调用
2. 预期：第二次调用在 lockTake() 处 tryLock(0, seconds) 返回 false，
   打印日志"任务 xxx 已被锁定，本次无法执行"，不执行业务逻辑
3. 第一次任务完成后，finally 块释放锁，后续触发可正常执行
```

### 7.3 验证过期任务批处理（待激活后可验证）

```
激活 CouponExpiredHandle 和 CouponExpiredTask 后：
1. 构造过期时间已过的 CouponExpireTask 记录（overdueTime < now）
2. 触发 CouponExpiredTask.expire()
3. 预期：
   - 对应 CardVoucherInfo 的 useState 变为 EXPIRE
   - CouponLifeCycle 表写入 changeType=EXPIRE 的记录，changePeople="自动过期"
   - CouponExpiredNoticeTask 表写入待通知记录
   - 处理成功的 CouponExpireTask 记录被删除
4. 验证批次限制：单次最多处理 LIMIT(200) 条，超出时循环继续，每批次间 sleep 400ms
```

---

## §8 附：目录结构速查

```
mc-cardvoucher-taskservice/src/main/java/com/jd/mallcoo/cardvoucher/taskservice/
├── Handle.java                     任务抽象基类（已激活）
├── config/
│   └── ServiceConfig.java          配置项（已激活）
├── core/
│   └── AuthCommon.java             通用认证工具
├── couponusestate/
│   └── UseStateNotifyQuickTask.java 券状态变更 MQ 通知（注释中）
├── email/
│   ├── SendEmailService.java        邮件发送（已激活）
│   ├── request/
│   └── response/
├── expired/
│   ├── CouponExpiredHandle.java     过期 Handle（注释中）
│   └── CouponExpiredTask.java       过期核心逻辑（注释中）
├── expirednotice/
│   └── IExpiredNotice.java          过期通知接口
├── export/
│   ├── IExportService.java          导出接口（已激活）
│   ├── ExportCore.java              导出通用工具（已激活）
│   ├── ExportUnificationService.java 导出调度（已激活）
│   ├── CardVoucherInfoListService.java
│   ├── McCardVoucherInfoListService.java
│   ├── CardVoucherPutInChannelService.java
│   ├── DeliveryPointListService.java
│   ├── MPPutInCouponListService.java
│   ├── TPVCodeService.java
│   └── CouponDonationExportService.java
├── historydatakeep/
│   └── DataKeepHandle.java          历史数据留存（注释中）
├── makeupcouponinfo/
│   └── QuickCouponUserComplementTask.java 数据补全（注释中）
├── qrcode/
│   ├── GenerateQrCodeHandle.java    二维码生成 Handle（注释中）
│   ├── GenerateQRCodeService.java   二维码生成 Service（注释中）
│   ├── CallBackQrCodeHandle.java    二维码回调 Handle（注释中）
│   ├── GeneratePDFHandle.java       PDF 生成 Handle（注释中）
│   ├── GeneratePDFService.java      PDF 生成 Service（注释中）
│   └── pdf/
│       ├── PdfGenerator.java
│       └── CssData.java
├── redis/
│   └── TaskLockRedis.java           分布式任务锁（已激活）
├── sendcouponnotice/
│   └── SendSuccessService.java      发券成功通知（注释中）
├── updatejoin/
│   └── RuleEditJoinPartHandle.java  规则更新 Handle（注释中）
└── updatevcode/
    └── UpdateVcodeHandle.java       V码更新 Handle（注释中）
```
