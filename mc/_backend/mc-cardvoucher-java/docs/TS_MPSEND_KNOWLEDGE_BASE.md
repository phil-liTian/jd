# 小程序推送服务（ts-mpsend）知识库

改、新建、评审或排查小程序消息推送、后台发券（MPSend）相关功能前必读。

---

## §1 服务概述

`mc-cardvoucher-ts-mpsend-hostweb` 是独立的 Spring Boot 服务，负责**后台批量发券任务的分解、调度与发券成功后的消息推送通知**。

- 应用名：`mc-cardvoucher-ts-mpsend-hostweb`
- 本地启动端口：`${port}`（dev 默认 8080）
- 管理端口：9595
- 与兄弟服务 `mc-cardvoucher-ts-hostweb`（状态通知）在部署上相互独立

---

## §2 核心流程

### 2.1 后台发券主流程（发券 → 写 Hangfire）

```
[外部定时调度] POST MPSend/v1/Disassemble/ToHangire
    → MpSendDisassembleService.startDisassemble()
        1. MPPutInCouponRuleRepository.findAndUpdate()     # 抢占一条待处理发券规则（MPPutInCouponRule）
        2. 调用 CouponClient.getPutListByIDs()            # 获取投放信息（PICM列表）
        3. 分页拉取发券详情（MPPutInCouponInfo），每页100条
           - 去重：按 phoneNumber + userID + cardNumber 三元组
           - 用户校验：按 手机号 / 会员卡号 / userID 三路并行调 ClientUserClient.getUserBatch()
           - 无效用户 / 重复用户 → 写入 MPPutInInfoTRuleInfo（失败记录） + 退还库存
        4. 按发券批次（每批20条）构建 SendCouponParam + TupleUserItem 列表
           - 每人发券张数 ≤ 20：按用户分组
           - 每人发券张数 > 20：按数量分组
        5. 每组任务写入 MPSendRequestTask（MongoDB）
        6. MpSendCommon.addToHangfire()
           → TSPService.batchEnqueueV3(TaskScheduleRequest)
             appId  = ${hangfire.appid.mpsendrequesttask}
             route  = ${hangfire.route.mpsendrequesttask}
           → 推送成功：MPSendRequestTaskRepository.pushToHfSuccess()
           → 推送失败：MPSendRequestTaskRepository.pushToHfError()，标记 IsHFError=true 待重试
```

### 2.2 Hangfire 驱动：单任务发券执行

```
[Hangfire] 按 hangfire.route.mpsendrequesttask 路由回调（非本服务暴露接口）
    → MPSendCouponService.sendCoupon(JobRequestString)
        1. MPSendRequestTaskRepository.getByLock()        # 悲观锁（IsLock，超时30秒自动释放）
        2. CouponClient.sendCoupon(SendCouponParam)        # 实际发券
        3. handCouponResult()
           - 逐条处理发券结果 → 写 MPPutInInfoTRuleInfo
           - 成功 → MpSendUserMsgTaskRepository.add()     # 记录用户消息推送任务（初始状态 NeedNotHandle）
           - 失败 → 退还库存（CouponClient.putInCouponBatch）
           - 更新 MPPutInCouponRule 成功/失败计数
           - 若整批发券结束（Success/PartSuccess/AllFail）→ MpSendMsgGroupTaskRepository.add()
        4. 完成：MPSendRequestTaskRepository.finish()     # 直接删除任务记录
```

### 2.3 消息推送流程

```
[外部定时调度] POST MpSendMsg/v1/LiftBanUserTask
    → MpSendMsgService.liftBanUserTask()
        1. MpSendMsgGroupTaskRepository.getWait()         # 抢占一条"解禁"聚合任务（最大3次）
        2. 分批（每批2000条）解禁 MpSendUserMsgTask
           NeedNotHandle → Wait（MpSendUserMsgTaskRepository.lifeBanByIds）
        3. 标记聚合任务完成

[外部定时调度] POST MpSendMsg/v1/SendUserMsgTask
    → MpSendMsgService.sendUserMsgTask()
        1. 获取最近3天内 Wait/Fail 且 Count<3 的任务（每批1000条）
        2. 逐条调用 MessageCenter2ProxyApi.sendMessage()（走出向代理，NodeID 形态）
           module = "cardvoucher"，event = "couponmpsend"
           参数：mallId(值取 NodeID), puttitle, sendtime（投放结束时间格式化）, successcount
        3. 成功 → 标记 Success；失败 → 标记 Fail，ExecTime 延后1分钟重试
```

### 2.4 失败任务重试

```
[外部定时调度] POST MPSend/v1/Retry/FailTask
    → MPSendRequestTaskRetryService.retry()
        1. 查询 IsHFError=true 的任务（限300条）
        2. MpSendCommon.addToHangfire() 重推
```

### 2.5 BI 导入接口（已下线）

```
POST MPSend/v1/Import/ForBI
    → MpSendImportBIUserService.importBIMPPutInCouponUserInfo()
    # 2023-11-03 BI 已下线，直接返回成功，@Deprecated 标注
```

---

## §3 代码入口索引

### Controller 层

| 文件 | 路由前缀 | 说明 |
|------|----------|------|
| `mc-cardvoucher-ts-mpsend-hostweb/.../controller/MpSendController.java` | `MPSend/v1` | 发券任务分解/BI导入/失败重试 |
| `mc-cardvoucher-ts-mpsend-hostweb/.../controller/MpSendMsgController.java` | `MpSendMsg/v1/` | 消息推送解禁/发送 |
| `mc-cardvoucher-ts-mpsend-hostweb/.../controller/TestController.java` | `test/` | 健康探针接口 `GET test/invoke` |

### Service 层（mc-cardvoucher-ts-service）

| 文件 | 说明 |
|------|------|
| `MpSendDisassembleService.java` | 任务分解核心逻辑，用户校验、去重、写 Hangfire |
| `MPSendCouponService.java` | 单任务发券执行，处理发券结果 |
| `MpSendMsgService.java` | 消息解禁与发送 |
| `MPSendRequestTaskRetryService.java` | Hangfire 推送失败任务重试 |
| `MpSendCommon.java` | Hangfire 推送公共方法（TSPService.batchEnqueueV3） |
| `MpSendImportBIUserService.java` | BI 导入（已下线，勿新增逻辑） |

### Repository 层（mc-cardvoucher-ts-repository）

| 文件 | 存储 | 说明 |
|------|------|------|
| `MPSendRequestTaskRepository.java` | MongoDB | 发券请求任务（悲观锁、推送状态管理） |
| `MpSendUserMsgTaskRepository.java` | MongoDB | 用户消息推送任务（按用户去重累计） |
| `MpSendMsgGroupTaskRepository.java` | MongoDB | 消息解禁聚合任务 |
| `MPPutInCouponRuleRepository.java` | MongoDB（mpsendcoupon） | 发券规则主表 |
| `MPPutInCouponInfoRepository.java` | MongoDB（mpsendcoupon） | 发券用户明细 |
| `MPPutInInfoTRuleInfoRepository.java` | MongoDB（mpsendcoupon） | 发券结果明细记录 |

---

## §4 接口清单

### MpSendController（`MPSend/v1`）

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `MPSend/v1/Disassemble/ToHangire` | 分解后台发券任务并写入 Hangfire |
| POST | `MPSend/v1/Import/ForBI` | BI 用户数据导入（**已下线**，直接返回成功） |
| POST | `MPSend/v1/Retry/FailTask` | 重试 Hangfire 推送失败的任务 |

### MpSendMsgController（`MpSendMsg/v1/`）

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `MpSendMsg/v1/LiftBanUserTask` | 发券结束后解禁用户消息任务 |
| POST | `MpSendMsg/v1/SendUserMsgTask` | 向发券成功用户发送消息通知 |

> 所有接口均由外部调度平台（Hangfire / 定时任务）通过 HTTP POST 驱动，**不对 C 端直接暴露**。

---

## §5 外部依赖

| 依赖服务 | 配置键 | 用途 |
|----------|--------|------|
| coupon-service | `coupon.service.url` | 获取投放信息、执行发券、退还库存 |
| user-service | `clientuser.service.url` | 批量校验用户（手机号/卡号/用户ID） |
| msg2-service | `msg2.service.baseurl` | 发送小程序消息（MessageCenter2Api） |
| TSP / Hangfire | `hangfireapi.baseUrl` | 任务调度写入（batchEnqueueV3） |

- Hangfire 任务调度参数通过 `${hangfire.appid.mpsendrequesttask}` 和 `${hangfire.route.mpsendrequesttask}` 注入（dev.properties 中**未配置**，需部署时填入）
- 消息发送模块标识：`module=cardvoucher`，事件节点：`event=couponmpsend`

---

## §6 隐性约束

1. **Hangfire 调度参数缺失会导致静默推送失败**：`hangfire.appid.mpsendrequesttask` 和 `hangfire.route.mpsendrequesttask` 在 dev.properties 中未配置（只有 `usecouponfollowuptask` 键组）。MpSendCommon 以 `@Value("...:")` 默认空值处理，推送会失败并进入 `IsHFError=true` 状态，需运维确保部署时注入。

2. **MPSendRequestTask 任务完成后直接删除**：`MPSendRequestTaskRepository.finish()` 执行的是 `delete` 而非状态更新。任务一旦完成即无记录，排查历史发券任务只能查 MPPutInInfoTRuleInfo 明细表。

3. **用户消息任务初始状态为 NeedNotHandle，不会立即执行**：发券成功后写入 MpSendUserMsgTask 时状态为 `NeedNotHandle`，必须等待 `LiftBanUserTask` 接口（解禁任务）运行后才切换到 `Wait`，再由 `SendUserMsgTask` 消费。若解禁任务未调度，消息永远不发出。

4. **悲观锁超时为30秒**：MPSendRequestTaskRepository.getByLock() 使用 `LockTime <= now()-30s` 作为锁超时判断。若单次发券接口耗时超过30秒，会有并发重复执行风险。

5. **BI 导入接口已下线，禁止新增逻辑**：`MpSendImportBIUserService.importBIMPPutInCouponUserInfo()` 标注 `@Deprecated(since = "2023-11-03")`，方法体仅返回成功，不做任何业务处理。

6. **用户校验失败时退还库存**：分解任务中，重复用户和无效用户（调用用户服务失败/用户不存在）均会触发 `resetStoreCount()`，调用 `CouponClient.putInCouponBatch()` 退还库存，StoreCount 按 `-(epMaxGet × 用户数)` 计算。

---

## §7 验证路径

### 验证1：服务存活与接口连通

```bash
# 健康检查
GET http://127.0.0.1:8085/actuator/health

# 接口连通（Swagger）
GET http://127.0.0.1:8085/swagger-ui.html

# 最简测试接口
GET http://127.0.0.1:8085/test/invoke
```

> 注：AGENTS.md 中端口定义为 8085，本地启动需 `-Dport=8085`

### 验证2：发券分解任务触发（需 MongoDB 中有待处理 MPPutInCouponRule）

```bash
# 触发分解任务
POST http://127.0.0.1:8085/MPSend/v1/Disassemble/ToHangire

# 预期：{"Code":1,"Message":"任务处理完成"} 或 "暂无需处理任务"
# 排查：检查 MongoDB MPSendRequestTask 集合是否有新记录，IsHFError 字段是否为 true
```

### 验证3：消息推送流程完整链路

```bash
# 步骤1：解禁消息任务（需 MongoDB 中有 MpSendMsgGroupTask 待处理任务）
POST http://127.0.0.1:8085/MpSendMsg/v1/LiftBanUserTask
# 检查：MpSendUserMsgTask 中对应任务状态从 NeedNotHandle 变为 Wait

# 步骤2：发送消息
POST http://127.0.0.1:8085/MpSendMsg/v1/SendUserMsgTask
# 检查：MpSendUserMsgTask 任务状态变为 Success，msg2-service 收到调用
```

### 验证4：失败重试

```bash
POST http://127.0.0.1:8085/MPSend/v1/Retry/FailTask
# 预期：返回处理任务条数，IsHFError=true 的任务重新推送
```

---

## §8 存储结构速查

| 集合名 | 用途 |
|--------|------|
| MPPutInCouponRule | 后台发券规则主表，记录发券批次状态（PutInState）|
| MPPutInCouponInfo | 发券用户明细，原始上传数据 |
| MPPutInInfoTRuleInfo | 发券结果明细，成功/失败/重复 均有记录 |
| MPSendRequestTask | 待调用发券接口的请求任务（完成后删除）|
| MpSendUserMsgTask | 用户消息推送任务，按（UserID + MPPICRID）唯一。MallID 已废弃，用 NodeID |
| MpSendMsgGroupTask | 消息解禁聚合任务，整批发券完成后创建 |

---

## §9 迁移状态说明

- `MpSendImportBIUserService`：已废弃，2023-11-03 BI 下线，接口保留但不执行
- `ProgramConfig.java`：全文注释，Jackson/Swagger 配置待迁移确认
- `hangfire.appid.mpsendrequesttask` / `hangfire.route.mpsendrequesttask`：dev.properties 未配置，生产环境须确认已注入
- `ClientUserClient.getUserBatch()`：MpSendDisassembleService 中 TODO 注释提示该方法实现需验证
