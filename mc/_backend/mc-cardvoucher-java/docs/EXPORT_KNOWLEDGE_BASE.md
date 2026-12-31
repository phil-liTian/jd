# 数据导出服务知识库（EXPORT）

> 适用场景：改、新建或排查数据导出功能前必读。
> 不包含：mp 管理端的导出入口触发逻辑（见 `MP_MANAGEMENT_KNOWLEDGE_BASE.md`）、taskservice 域内的导出任务具体实现细节（见 `TASKSERVICE_KNOWLEDGE_BASE.md`）。

---

## §1 服务定位

`mc-cardvoucher-export-hostweb` 是独立的数据导出 HTTP 服务，职责单一：

- **接收外部（Hangfire 调度平台）HTTP 触发**，启动异步导出任务
- 任务逻辑（查询数据、生成 Excel、上传 OSS）全部委托给 `mc-cardvoucher-taskservice` 中的 `ExportUnificationService`
- 本服务自身不包含下载接口，下载功能由 mp 管理端的 `DownloadController` / `ExportController` 承担

启动命令：`mvn -pl mc-cardvoucher-export-hostweb spring-boot:run -Dport=8086`

健康检查：`GET http://127.0.0.1:8086/actuator/health`

---

## §2 核心流程

### 2.1 导出任务触发流程

```
外部调度（Hangfire HTTP 调用）
  → POST/GET /Export/{TaskEndpoint}
    → ExportController（export-hostweb）
      → CompletableFuture.runAsync(异步)
        → ExportUnificationService.xxxServiceTaskLock()
          → TaskLockRedis.jobLock(lockKey, 7200秒, task)
            → 取 Redis 分布式锁（锁名格式 Coupon_Task_{Name}）
              → ExportUnificationService.handleTask(ExportTaskType)
                → UserExportTaskRepository.getWaitList(limit=1, taskType)
                  → 查 MongoDB（UserExportTask 集合，Status=Queue, 5天内, ExportTiming≤now）
                    → 遍历 IExportService 实现类列表.export(task)
                      → 各具体 Service 执行：检查任务类型 → 改状态为导出中 → 查数据 → 生成 Excel → 上传 OSS → 改状态为成功/失败
```

**关键约束**：
- 每次触发只取 `LIMIT=1` 条待处理任务（`ExportUnificationService` 硬编码）
- Redis 锁超时时间固定为 7200 秒（2小时），同类型任务同一时刻只有一个锁存在
- 接口立即返回 `JobResponse.ok("触发完成")`，实际导出异步进行，调度方无法从 HTTP 响应得知导出结果

### 2.2 任务状态流转

```
Queue（排队中）
  → ExportIn（导出中）  ← exportIn() 更新
    → ExportSuccess（导出成功）  ← success() 更新，同时写入 DownloadUrl
    → Failure（失败）  ← failure() 更新，写入 Desc（失败原因）
  → Expired（已失效）  ← 定时任务批量更新
```

任务数据存储在 MongoDB `UserExportTask` 集合（coupon 实例），由 `UserExportTaskRepository` 管理。

### 2.3 文件生成与上传

- 临时目录：`{user.dir}/CouponExport/{年}/{月}/{日}/{uid}/{类型}/`
- 上传至阿里云 OSS，key 格式：`{upload_base_key}/{类型}/{uid}`
- 上传成功后将 `DownloadUrl` 写回 MongoDB，供 mp 管理端下载
- 导出上限由 `max_export_count` 配置项控制，超过则任务失败

### 2.4 券码导出数据流（CouponCodeExport，code=19）

券码导出与通用流程共用 UserExportTask 队列与 Redis 锁机制，但数据来源和分页方式不同：

```
ts 发券任务完成 → 把 UserExportTask.Status 回置 Queue（ExportTaskType=CouponCodeExport）
  → export 通道触发 /Export/CouponCodeExportServiceTask
    → ExportUnificationService.couponCodeExportServiceTaskLock()
      → TaskLockRedis.jobLock("Export_CouponCodeExportService", 7200, ...)
        → handleTask(ExportTaskType.CouponCodeExport) 取 1 条 Queue 任务
          → CouponCodeExportExcelService.export(task)
            → 按 CouponCodeExportTask.UserExportTaskID 反查主任务
            → 分页读 CouponCodeExportDetail（按 id 升序，pageSize=min(single-query-count, 60000)）
            → 逐页生成 .xls（文件名「券码列表 ...-[i].xls」）
            → ExportCore.uploadFile 压缩上传 OSS + 写 DownloadUrl + 置 ExportSuccess/Failure
```

- **幂等**：依赖 `UserExportTask.Status`（checkExportIn / exportIn），未新增状态字段。
- **并发正确性**：靠调度器 jobLock（`Export_CouponCodeExportService`）串行执行，`checkExportIn` 只用于崩溃恢复（跳过已过 Queue 阶段的任务）。
- **Excel 列（9 列，顺序固定）**：券模板编号、节点ID、一级渠道ID（=CouponCodeExportTask.id）、二级渠道ID（=CouponCodeExportDetail.id）、三级渠道ID（=BusinessID）、四级渠道ID（=TraceID）、券码（VCode）、导出时间（=CouponCodeExportDetail.CreateTime，逐行）、发券状态（CouponCodeExportDetailState desc）。

---

## §3 代码入口索引

### 3.1 export-hostweb 模块（触发层）

| 文件 | 说明 |
|------|------|
| `mc-cardvoucher-export-hostweb/.../controller/ExportController.java` | 唯一 Controller，8 个导出触发端点，全部异步 |
| `mc-cardvoucher-export-hostweb/.../controller/BaseApiController.java` | Controller 基类 |
| `mc-cardvoucher-export-hostweb/.../ServiceInitializer.java` | 启动类 |
| `mc-cardvoucher-export-hostweb/src/main/resources/application.properties` | 配置文件（含 max_export_count、single_query_count、upload_base_key 等） |

### 3.2 taskservice 模块（执行层）

| 文件 | 说明 |
|------|------|
| `mc-cardvoucher-taskservice/.../export/ExportUnificationService.java` | 统一分发入口，持有 Redis 锁，调用各 IExportService 实现 |
| `mc-cardvoucher-taskservice/.../export/IExportService.java` | 导出服务接口，所有导出实现类必须实现此接口 |
| `mc-cardvoucher-taskservice/.../export/CardVoucherInfoListService.java` | 券明细列表导出 |
| `mc-cardvoucher-taskservice/.../export/McCardVoucherInfoListService.java` | 猫管家券明细导出（废弃系统，勿新增逻辑） |
| `mc-cardvoucher-taskservice/.../export/CardVoucherPutInChannelService.java` | 券库存投放渠道记录导出 |
| `mc-cardvoucher-taskservice/.../export/DeliveryPointListService.java` | 主动发券投放点导出 |
| `mc-cardvoucher-taskservice/.../export/MPPutInCouponListService.java` | 后台发券详情导出 |
| `mc-cardvoucher-taskservice/.../export/TPVCodeService.java` | 第三方券记录导出 |
| `mc-cardvoucher-taskservice/.../export/CouponDonationExportService.java` | 券转赠记录导出 |
| `mc-cardvoucher-taskservice/.../export/CouponCodeExportExcelService.java` | 券码导出（ExportTaskType.CouponCodeExport，code=19），分页读明细逐页写 .xls |
| `mc-cardvoucher-taskservice/.../redis/TaskLockRedis.java` | Redis 分布式锁工具 |

### 3.3 mp 管理端（下载层）

| 文件 | 说明 |
|------|------|
| `mc-cardvoucher-mp-website/.../controller/ExportController.java` | 下载列表查询、文件下载、PDF 列表接口（面向管理后台用户） |
| `mc-cardvoucher-mp-website/.../controller/DownloadController.java` | 下载相关接口 |
| `mc-cardvoucher-mp-service/.../basic/UserExportTaskService.java` | 导出任务 CRUD 业务逻辑 |
| `mc-cardvoucher-mp-repository/.../task/UserExportTaskRepository.java` | MongoDB 访问层，管理 UserExportTask 集合 |
| `mc-cardvoucher-mp-repository/.../task/CouponCodeExportDetailRepository.java` + `.../mapper/CouponCodeExportDetailMapper.java` | 券码导出明细分页查询仓储（放在 mp-repository：taskservice 经 mp-service 传递依赖 mp-repository；export-hostweb 的 `@MapperScan` 已覆盖 `mp.repository.mapper`） |

### 3.4 枚举

| 文件 | 说明 |
|------|------|
| `mc-cardvoucher-enum/.../enums/Task/ExportTaskType.java` | 导出任务类型枚举（19 个值） |
| `mc-cardvoucher-enum/.../enums/Task/ExportTaskStatus.java` | 导出状态枚举（5 个值） |
| `mc-cardvoucher-enum/.../enums/Task/DownLoadType.java` | 下载范围类型枚举（全部/未下载/选择区间） |

---

## §4 导出任务类型清单（ExportTaskType）

| code | 名称 | 对应触发端点 | IExportService 实现类 |
|------|------|------------|----------------------|
| 1 | CardVoucherInfoList（券明细） | `/Export/CardVoucherInfoListServiceTask` | CardVoucherInfoListService |
| 2 | ThirdPartyVCode（第三方券） | `/Export/ThirdPartyVCodeServiceTask` | TPVCodeService |
| 3 | VoucherChannelList（渠道领取详细） | 无独立端点（由 MP 侧触发） | — |
| 5 | OfflineCouponList（猫管家发券）| 废弃 | — |
| 6 | OfflineDeliveryList（线下主动发券操作记录） | 废弃 | — |
| 7 | DeliveryPointList（投放点数据） | `/Export/DeliveryPointListServiceTask` | DeliveryPointListService |
| 9 | MPPutInCouponList（发券详情） | `/Export/MPPutInCouponListServiceTask` | MPPutInCouponListService |
| 13 | CancelList（撤销核销记录） | 由 mp 管理端触发 | — |
| 14 | PutInChannelList（券库存投放渠道） | `/Export/CardVoucherPutInChannelServiceTask` | CardVoucherPutInChannelService |
| 17 | CouponDonationList（券转赠记录） | `/Export/CouponDonationExportTask` | CouponDonationExportService |
| 18 | McCardVoucherInfoList（猫管家核销明细） | `/Export/McCardVoucherInfoListServiceTask` | McCardVoucherInfoListService（废弃系统） |
| 19 | CouponCodeExport（券码导出） | `/Export/CouponCodeExportServiceTask` | CouponCodeExportExcelService |

> ExportTaskType 中 code=5/6/10/11/12/15/16 对应的 IExportService 实现在 export-hostweb 内无对应端点，属于旧系统遗留枚举值。

---

## §5 下载类型（DownLoadType）

mp 管理端发起导出请求时，用户可选择下载范围：

| code | 名称 | 说明 |
|------|------|------|
| 1 | All | 全部下载 |
| 2 | NotDownLoad | 仅未下载过的数据 |
| 3 | SelSection | 按时间区间选择 |

---

## §6 隐性约束

1. **每次只处理一条任务**：`ExportUnificationService.LIMIT=1` 硬编码，每次触发最多取 1 条 Queue 状态任务处理。如果导出队列积压，需要调度平台多次调用接口才能消费。不要改为批量，除非同步评估并发安全性。

2. **Redis 锁超时 2 小时**：`taskLockRedis.jobLock(name, 7200, ...)` 同类型导出任务最长锁定 2 小时。如果某次导出任务卡住（未抛异常），同类型任务的下一次触发将等待或跳过，直到锁自动超时。锁 key 格式为 `Coupon_Task_{Name}`。

3. **待处理任务的时间窗口为 5 天**：`getWaitList` 查询 `CreateTime >= now-5days`，超过 5 天的未处理任务不会被取到。

4. **敏感数据导出需权限检查**：`CardVoucherInfoListService.export` 中调用 `authCommon.sensitiveDataExportCheck(uid)`，无权限则任务直接失败并记录原因，不会抛异常。其他导出类型是否有此检查需逐一确认。

5. **McCardVoucherInfoList 对应废弃系统**：`McCardVoucherInfoListService` 处理 ExportTaskType.McCardVoucherInfoList（code=18），属于已废弃的猫管家系统，新需求禁止引用。

6. **IExportService 实现类通过 Spring 注入为列表**：`ExportUnificationService` 注入 `List<IExportService>`，每次 `handleTask` 时遍历所有实现类，各自通过 `item.getExportTaskType()` 判断是否处理。新增导出类型时必须实现 `IExportService` 并注册为 Spring Bean。

---

## §7 验证路径

### 7.1 手动触发导出任务

```bash
# 触发券明细导出（需提前在 MongoDB UserExportTask 集合中有 Status=Queue、ExportTaskType=1 的记录）
curl -X POST http://127.0.0.1:8086/Export/CardVoucherInfoListServiceTask

# 预期响应：{"code":0,"msg":"触发完成","data":null}
```

查看 MongoDB 中任务状态变化（期望由 Queue → ExportIn → ExportSuccess）：
```
db.UserExportTask.find({ExportTaskType: 1}).sort({_id: -1}).limit(5)
```

### 7.2 验证 Redis 锁行为

并发调用同一端点时，第二个请求应在日志中输出：`任务 Export_CardVoucherInfoListService 已被锁定，本次无法执行`。  
日志位置：`TaskLockRedis.java` 的 `logger.info`。

### 7.3 验证导出列表查询（mp 管理端）

mp 管理端 `ExportV2Controller.getList` 查询导出历史（按当前登录用户）：
```
POST http://127.0.0.1:8083/Export/V2/getList
Body: {
  "exportTaskType": 1,
  "status": null,
  "exportTimeBegin": "2026-08-01T00:00:00",
  "exportTimeEnd": "2026-08-11T23:59:59",
  "pageIndex": 1,
  "pageSize": 10
}
```

`exportTaskType` / `status` 为 `null` 时不过滤；传 `0` 会按等值过滤。时间按 `ExportInTime`。

成功时返回 v2 形态：
```json
{
  "bizCode": 1,
  "data": {
    "list": [ /* UserExportTaskModel */ ],
    "total": 10
  }
}
```

---

## §8 跨域关联

| 域 | 关联点 |
|---|--------|
| **mp 管理端** | 导出任务的创建入口（各 Controller 调用 `UserExportTaskService.taskInsert`），以及任务列表查询、文件下载接口 |
| **taskservice** | `ExportUnificationService` 和全部 `IExportService` 实现类均位于 `mc-cardvoucher-taskservice` 模块，export-hostweb 仅作为 HTTP 触发入口 |
| **MongoDB** | 任务记录存储在 coupon 实例的 `UserExportTask` 集合，多个模块共用 |
| **Redis** | `TaskLockRedis` 用于防重入，Redisson 客户端，锁 key 前缀 `Coupon_Task_` |
| **阿里云 OSS** | 生成的 Excel 文件上传至 OSS，`DownloadUrl` 写回 MongoDB 供用户下载 |
