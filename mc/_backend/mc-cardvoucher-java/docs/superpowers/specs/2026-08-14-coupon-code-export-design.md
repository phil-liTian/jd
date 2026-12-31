# 券码导出功能设计

> 状态：定稿（2026-08-14）
> 范围（第一期）：两张新表 + mp 券码导出接口 + ts-hostweb 券码导出任务 + 配套枚举/DDL/Mapper。
> 范围（第二期，本文 §5 已定稿）：券码 Excel 文件生成，复用现有 export 通道（`IExportService`）。

---

## 1. 背景与定位

现有通用导出（`UserExportTask` + `IExportService`）本质是"查已有数据生成 Excel"。
**券码导出不同**：需要先按券模板批量**发券生成券码**，再把券码导出。因此本功能自带两张任务表来驱动发券进度，并复用现有 export 通道完成最终的 Excel 生成（Excel 部分另开一期）。

整体机制：

```
mp 接口 (POST /couponcodeexport/v2/create)
  ├─→ UserExportTask (已有表)            [Status = ExportIn 占位]
  │      占位为「导出中」→ 现有 export 通道 getWaitList 只取 Queue，不会取它，
  │      保证券没发完前不会去生成 Excel
  └─→ CouponCodeExportTask (新表)         [TaskStatus = Wait]

ts-hostweb 任务 (POST Coupon/v1/CouponCodeExport/Handle，外部 Hangfire 调度触发)
  → 取「Wait / (Handling 且 LastProcessTime 超阈值)」一条任务，置 Handling
  → 按已存在条数补差生成明细 CouponCodeExportDetail 至 ExportCount
       每行预生成: ThirdPartyID=任务ID · TPIID=明细ID · BusinessID=UUID · TraceID=UUID
  → 每批 20 条(未发送 / 发送失败且 RetryCount<3) → CouponClient.sendCoupon(RuleNo 路径)
       → 按 TraceID 回写券码 / 三态 / RetryCount
  → 循环直到无可发行
  → 汇总 SuccessCount / FailCount / SendResult，TaskStatus = Success
  → 关联 UserExportTask 置 Status = Queue（Excel 期接手；本期终点）
```

---

## 2. 数据表设计

约定沿用 `docs/ddl/coupon.sql`：**`Coupon_Ext` 库**、字段 PascalCase、自增主键 `BIGINT AUTO_INCREMENT`、MySQL 保留字（`Desc`/`Count`）加反引号。两张新表均建在 `Coupon_Ext` 库。

### 2.1 CouponCodeExportTask（券码导出任务表）

| 字段 | 类型 | 说明 |
|------|------|------|
| `id` | BIGINT AUTO | 主键。发券时作为**一级渠道 ThirdPartyID** |
| `RuleID` | BIGINT | 券模板ID |
| `RuleNo` | VARCHAR(64) | 券模板编号（创建时快照，发券 RuleNo 路径用） |
| `NodeID` | BIGINT | 发券节点ID（= 模板 `CreateNodeID`，创建时快照） |
| `ExportCount` | INT | 要导出/发放的券数量 |
| `SuccessCount` | INT default 0 | 发券成功数 |
| `FailCount` | INT default 0 | 最终失败数（RetryCount 耗尽） |
| `TaskStatus` | INT | 处理状态，**复用 `TaskStatusEnum`**：Wait(1)/Handling(2)/Success(3) |
| `SendResult` | INT default 0 | 发放结果，新枚举 `CouponCodeExportSendResult`：未开始(0)/全部成功(1)/部分成功(2)/全部失败(3) |
| `UserExportTaskID` | BIGINT | 关联的 `UserExportTask.id`（发完回置其为 Queue） |
| `MpUserID` | BIGINT | 发起导出的后台用户ID |
| `LastProcessTime` | DATETIME | 上次处理时间（判定「Handling 超时」重新捡起） |
| `CreateTime` | DATETIME | 创建时间 |
| `UpdateTime` | DATETIME | 更新时间 |

索引：`idx_ruleid`(`RuleID`)、`idx_taskstatus`(`TaskStatus`)

> `TaskStatus`（处理三态）与 `SendResult`（发放结果）是正交两个维度，故拆两个字段。
> `TaskStatus` 用途中只涉及 Wait/Handling/Success，`TaskStatusEnum` 的 Fail/NeedNotHandle 本设计不用。

### 2.2 CouponCodeExportDetail（券码导出任务明细表）

| 字段 | 类型 | 说明 |
|------|------|------|
| `id` | BIGINT AUTO | 主键。发券时作为**二级渠道 TPIID** |
| `TaskID` | BIGINT | 券码导出任务ID（= 一级 ThirdPartyID）。按 `count(TaskID)` 补差防重复添加 |
| `BusinessID` | VARCHAR(64) | 三级渠道ID，UUID(去连字符) |
| `TraceID` | VARCHAR(64) | 四级渠道ID，UUID(去连字符)，全局唯一，保证发券幂等 |
| `VCode` | VARCHAR(128) | 发券成功后回写的券码 |
| `SendState` | INT | 明细三态，新枚举 `CouponCodeExportDetailState`：未发送(0)/发送成功(1)/发送失败(2) |
| `RetryCount` | INT default 0 | 已重试次数，达 3 不再重试 |
| `FailReason` | VARCHAR(512) | 最近一次失败原因（发券返回 CodeMsg） |
| `CreateTime` | DATETIME | 创建时间 |
| `UpdateTime` | DATETIME | 更新时间 |

索引：`idx_taskid_state`(`TaskID`, `SendState`)

> **TPIID = 明细行自增主键 `id`**。因此流程是「先 insert 明细行（TraceID/BusinessID 先填、VCode 空、SendState=未发送）→ 拿到自增 id 作为 TPIID」，无需预分配 id。
> **防重复添加靠「按已存在条数补差」**：`需补 = ExportCount - count(CouponCodeExportDetail where TaskID=?)`，不加唯一索引。

---

## 3. mp-website 券码导出接口

**位置**：`mc-cardvoucher-mp-website` 新增 `CouponCodeExportController`；业务在 `mc-cardvoucher-mp-service` 新增 `CouponCodeExportService`。

**接口**：`POST /couponcodeexport/v2/create`
**入参**：`{ ruleID: Long, exportCount: Integer }`
**返回**：`{ success: Boolean, mess: String, taskId: Long }`

### 3.1 校验流程（全部通过才落库）

1. 取当前用户 `AuthContextUtil.getCurrentUser()` → `orgIdList`（关联组织节点集合）。
2. 按 `ruleID` 查 `CardVoucherRuleV2`；查该模板 `CardVoucherRuleOrg` 中 `OrgType=Send` 且 `Selected=true` 的实际选中可发放方节点，其节点必须与用户 `orgIdList` **有交集**，否则无权限。`Selected=false` 的父级展示补全节点不参与权限匹配。
3. **已激活**：`RuleStatus == 2`（已激活）。
4. **未过有效期**：`now ∈ [ValidStartTime, ValidEndTime]`。
5. **剩余库存足够**：`StoreOverCount >= exportCount`。
6. **单次数量上限**：`exportCount <= 1_000_000`（单次导出券码数量不能超过一百万）。
7. **支持券码导出**：`isAllSendChannel == true` 或 `sendChannelList` 包含 `CouponChangeChannelV2.CouponCodeExport.code`。
8. **无在途任务**：`CouponCodeExportTask` 中该 `RuleID` 不存在 `TaskStatus ∈ {Wait, Handling}` 的记录。

### 3.2 落库（全部通过后）

- a. 先插 `UserExportTask`：`ExportTaskType = CouponCodeExport`、`Status = ExportIn`(导出中占位)、`UID = 当前用户`、`Desc = "券码异步导出中"`、`QueryString` 存关联信息（至少含 `RuleID` 与后续可定位到 `CouponCodeExportTaskID` 的字段），拿到自增 `id`。
- b. 插 `CouponCodeExportTask`：`RuleID / RuleNo / NodeID(=CreateNodeID) / ExportCount / MpUserID`、`UserExportTaskID = 上一步 id`、`TaskStatus = Wait`、`SendResult = 未开始`。

> **库存只校验不预扣**。真实扣减在发券接口内逐张 `operatingStoreCount(-1)`。第 5 步的 `StoreOverCount >= exportCount` 仅为快速失败，不保证发券时库存仍足；发券期库存不足计入 FailCount，符合「部分成功」语义。

---

## 4. ts-hostweb 券码导出任务

**端点**：`CouponController`（`Coupon/v1/`）新增
`POST Coupon/v1/CouponCodeExport/Handle` → `CouponCodeExportService.handle()`（`mc-cardvoucher-ts-service`）。

### 4.1 handle() 流程

1. **捡取任务**：查一条 `TaskStatus = Wait`，或（`TaskStatus = Handling` 且 `LastProcessTime < now - 阈值`）的任务。无则返回「未获取到待处理任务」。
   - **阈值 = 5 分钟**。任务执行期间每批发券后都刷 `LastProcessTime`（心跳），只要任务仍在推进就不会被判超时；仅当进程崩溃/异常中断、心跳停止满 5 分钟后，才允许下一次触发重新捡起恢复，缩短故障恢复延迟。
2. 置该任务 `TaskStatus = Handling`、更新 `LastProcessTime`。
3. **补差生成明细**：
   - `已生成 = count(CouponCodeExportDetail where TaskID = taskId)`
   - `需补 = ExportCount - 已生成`
   - insert `需补` 条明细：`BusinessID = UUID`、`TraceID = UUID`、`SendState = 未发送`、`RetryCount = 0`、`VCode` 空。
4. **分批发券（每批 20 条）**：
   - 取「本次可立即发送」的前 20 条：`TaskID = taskId 且 (SendState = 未发送 OR (SendState = 发送失败 且 RetryCount < 3 且 UpdateTime < now - 1 分钟))`。**失败行有 1 分钟重试冷却**——`markFail` 会刷新 `UpdateTime`，本次失败的行冷却未满，本次不再被取，留待下一次触发（≥1 分钟后）重试；未发送行不受冷却限制。
   - 组装 `SendCouponParam`：`nodeID = 任务.NodeID`、`changeChannel = CouponChangeChannelV2.CouponCodeExport`、`changePlatform = CouponChangePlatformV2.Web`、`allSuccess = false`；
     每条明细 → 一个 `SendCoupon_UserInfo`：`ruleNo = 任务.RuleNo`、不传 `userID`（免用户）、`thirdPartyID = String(taskId)`、`thirdPartyItemID = String(明细.id)`、`businessID = 明细.BusinessID`、`traceID = 明细.TraceID`；`thirdPartyName = "券码导出"`。
   - 调 `couponClient.sendCoupon(param)`，**先判外层 `CouponResult.getCode()`**：
     - 外层 `code != 1`（如 `code=3 券模板不支持当前节点发放`、`Data=null`）：**整批失败**，本批每条明细 `markFail`（而非逐条判「结果缺失」）；HTTP 异常同样整批 markFail。
     - 外层 `code == 1`：按 `TraceID` 把返回 `SendCouponModel` 对回明细行：
       - 成功（`code == 1` 或 `code == 638`）：`SendState = 发送成功`、`VCode = model.vCode`。
       - 失败（含返回中缺该 TraceID）：`RetryCount += 1`、`FailReason = model.codeMsg`、`SendState = 发送失败`、刷新 `UpdateTime`（`RetryCount` 达 3 后不再被取，视为最终失败）。
   - 每批后更新 `LastProcessTime`；循环直到再无「本次可立即发送」行（含失败冷却收缩，循环必然终止）。
5. **收尾（保持执行中或置成功）**：本次可立即发的都发完后，用 `countPendingDetail`（**忽略 1 分钟冷却**：`SendState = 未发送 OR (发送失败 且 RetryCount < 3)`）判是否仍有待发/待重试明细——
   - **仍有待处理**（含处于重试冷却期的失败行）：任务**不置 Success**，`requeue` 转回 `TaskStatus = Wait`、刷 `LastProcessTime`，保持「执行中」语义等下一次触发继续。心跳会持续刷新 `LastProcessTime`，故不能靠「Handling 超时」等待恢复，必须显式回置 Wait。
   - **全部终态**（成功，或失败且 RetryCount 达 3）：汇总收尾——
     - `SuccessCount = count(SendState = 发送成功)`
     - `FailCount = count(SendState = 发送失败 且 RetryCount >= 3)`
     - `SendResult`：全成功→全部成功；全失败→全部失败；否则→部分成功。
     - `TaskStatus = Success`。
     - 关联 `UserExportTask` 置 `Status = Queue`（Excel 期接手，本期终点）。
   - 未预期异常：不置 Success 也不 requeue，保留 `Handling`，靠 5 分钟无心跳被重新捡起恢复（已成功明细不重发）。

### 4.2 防重入

仅靠 `TaskStatus` + `LastProcessTime`，无 Redis 锁。并发触发时，第二次因任务已是「Handling 且未超时」而跳过。补差 + 明细三态保证重跑不重复发、不丢发。

> **已知权衡（MP 创建侧非原子）**：mp `create` 的「无在途任务」检查（`existsInFlightByRuleID`）与两表插入是两条语句，`CouponCodeExportTask` 无 `RuleID` 唯一约束。同一 `RuleID` 的两个并发创建请求理论上可同时通过检查并各插一条 Wait 任务，导致重复发券。属可接受权衡：正常单请求窗口内极少发生，且券模板库存上限兜底真实损失。若需收紧，可加 `RuleID` 部分唯一索引或应用级锁。

### 4.3 发券调用先例

`CouponClient.sendCoupon`（Retrofit HTTP，`POST Coupon/Operating/v1/Send`）。返回值处理与 `MPSendCouponService.callCoupon/handCouponResult` 同构：**先判外层 `CouponResult.getCode() == 1`(Success)**，否则整批失败；外层成功后逐张按 `code == 1`(Success) 或 `638`(CouponReceive) 判成功。

---

## 5. 券码 Excel 生成（第二期）

第一期终点：ts 发券任务把 `UserExportTask.Status` 回置 `Queue`（`ExportTaskType = CouponCodeExport(19)`）。第二期在此基础上**复用现有 export 通道**（`IExportService` 分发机制）把已发券码导出成 Excel，与其余 7 个导出类型同构，不新增独立捡取/锁/幂等逻辑。

### 5.1 整体机制

```
Hangfire 周期触发 → POST /Export/CouponCodeExportServiceTask   (ExportController 新端点)
  → CompletableFuture.runAsync
    → ExportUnificationService.couponCodeExportServiceTaskLock()   (新增, 复用 Redis 锁 7200s)
      → handleTask(ExportTaskType.CouponCodeExport)                (复用现有分发)
        → getWaitList(1, CouponCodeExport)  取 Status=Queue 的一条 UserExportTask
          → List<IExportService> 遍历 → CouponCodeExportExcelService.export(task)   (新实现)
```

### 5.2 CouponCodeExportExcelService.export(UserExportTask task)（taskservice 新增）

与 `TPVCodeService` 同构，复用 `ExportCore` / `ExcelHelper` / `ConfigHelper`：

1. `task.ExportTaskType != CouponCodeExport.getCode()` → 直接 return（分发机制会对每个实现类都调一遍）。
2. `exportCore.checkExportIn(task.id)` → 已非 Queue 则 return。**幂等唯一手段**：并发或 Hangfire 重复触发时，第二个执行读到 Status 已非 Queue 而跳过。不加任务表状态字段、不加额外 Redis 逻辑（`jobLock` 已提供互斥）。
3. `exportCore.exportIn(task)` 置 `ExportIn`。
4. 反查 `CouponCodeExportTask`：`getByUserExportTaskID(task.id)`（`CouponCodeExportTask.UserExportTaskID = task.id`）。取到 `RuleNo`、`NodeID`、任务 `id`（= 一级渠道 ThirdPartyID）。取不到 → 置 Failure。
5. 分页查 `CouponCodeExportDetail where TaskID = 任务id`，按 `id` 升序、每页 `single_query_count` 条，逐页生成 `.xls`（`券码列表 …-[i].xls`）。**导出全部明细行（含发送失败行）**，最后一列如实反映每张成败。
6. `exportCore.uploadFile(fileKey, tempPath, saveAbsolutePath, "券码列表", task)`：压缩 → 上传 OSS → 写 `DownloadUrl` → 置 `ExportSuccess`；任一步异常置 `Failure`。

> **`.xls`（HSSF）单 sheet 上限 65536 行**，单次导出最多一百万张，必须分页多文件后 zip，与 `TPVCodeService` 完全同构，不用单文件。

### 5.3 Excel 列映射（9 列，LinkedHashMap 保序）

| Excel 列名 | 取值来源 |
|-----------|---------|
| 券模板编号 | `CouponCodeExportTask.RuleNo` |
| 节点ID | `CouponCodeExportTask.NodeID` |
| 一级渠道ID | `CouponCodeExportTask.id`（发券 ThirdPartyID） |
| 二级渠道ID | `CouponCodeExportDetail.id`（发券 TPIID） |
| 三级渠道ID | `CouponCodeExportDetail.BusinessID` |
| 四级渠道ID | `CouponCodeExportDetail.TraceID` |
| 券码 | `CouponCodeExportDetail.VCode`（失败行为空） |
| 导出时间 | `CouponCodeExportDetail.CreateTime`（各行明细创建时间，逐行取值，格式 `yyyy-MM-dd HH:mm:ss`） |
| 发券状态 | `CouponCodeExportDetailState` 的 desc（未发送/发送成功/发送失败） |

前 4 列在同一任务内为同值/顺序值，逐行重复写（符合四级渠道 ID 体系既有语义）。

### 5.4 配套改动清单（第二期）

1. **ExportController（export-hostweb）**：新增端点 `POST/GET /Export/CouponCodeExportServiceTask` → 异步 `couponCodeExportServiceTaskLock()`，与现有 7 端点同构。
2. **ExportUnificationService（taskservice）**：加 `couponCodeExportServiceTaskLock()` + 私有 `couponCodeExportServiceTask()` → `handleTask(ExportTaskType.CouponCodeExport)`；锁 key 常量 `Export_CouponCodeExportService`。
3. **CouponCodeExportExcelService（taskservice 新增）**：`implements IExportService`，Spring Bean，自动进 `List<IExportService>`。
4. **mp-repository 新增明细访问层**（第一期明细 repo 只在 ts-repository，taskservice 注入的是 mp-repository）：
   - `CouponCodeExportDetailMapper`（置于 `mp.repository.mapper` 包，被 export-hostweb `@MapperScan("...mp.repository.mapper")` 扫到）。
   - `CouponCodeExportDetailRepository extends MPExtCardVoucherBaseRepository`：`countByTaskId(taskId)`、`getPageByTaskId(taskId, offset, limit)`（按 id 升序）。
5. **mp-repository `CouponCodeExportTaskRepository`**：加 `getByUserExportTaskID(long userExportTaskId)` 反查。

> **不改**：实体、DDL、枚举（`ExportTaskType.CouponCodeExport(19)` 与 `CouponCodeExportDetailState` 均已存在）；无新表、无 ALTER。
>
> **中间态说明（第一期→第二期之间）**：第二期上线前，ts 回置的 Queue 记录会被 export 通道遍历但无 `CouponCodeExport` 实现处理，属可接受中间态；第二期实现类注册后即被接手。

---

## 6. 配套改动清单（第一期）

1. **`CouponChangeChannelV2` 新增 `CouponCodeExport` 枚举**（desc「券码导出」，code 取未占用值，如 79；注意勿与已存在的 `Coupon_CodeExport(57, "券码添加")` 混淆，后者是「券码添加」非本功能）。发券固定用新枚举。
2. **`SendCouponService.NO_USER_CHANNELS`**：**删除**其中原有的 `CouponChangeChannelV2.Coupon_CodeExport`（它是「券码添加」，非本功能），**改为**加入新的 `CouponChangeChannelV2.CouponCodeExport`——否则 RuleNo 路径免 UserID 发券会因缺 UserID 校验失败。
3. **`PutInChannel` 表新增一条「券码导出」发券业务渠道记录**（`PutInChannel` 才是存放发券业务渠道的表）——发券按 changeChannel 换取 PICID 需要，否则报「非法的业务渠道」。属数据初始化，输出 INSERT SQL。
4. **`ExportTaskType` 新增 `CouponCodeExport`**（选未占用 code；注意 15/16 遗留值不复用）。mp 接口创建 `UserExportTask` 占位时用。
5. **`docs/ddl/coupon.sql`** 补两张新表建表语句（建在 `Coupon_Ext` 库），并向用户输出 `CREATE TABLE`（新表无需 ALTER）。
6. **Mapper / Repository**：两张新表各建实体 + `BaseMapper` + Repository（`Coupon_Ext` 数据源）；ts-hostweb 启动类 `@MapperScan` 需覆盖到（否则 `Cannot find mapper for entity`）。mp 侧接口读写任务表也需对应 Repository。

---

## 7. 实施注意项（不影响方案，需实现期现场核实）

- `CardVoucherRuleOrg` 权限匹配固定使用 `OrgType.Send(1)` 且 `Selected=true` 的节点。
- `PutInChannel` 表结构（`entity/basic/PutInChannel.java`）与发券换 PICID 时按 changeChannel 匹配的具体字段。
- 两个新枚举（`CouponChangeChannelV2.CouponCodeExport`、`ExportTaskType.CouponCodeExport`）的具体 code 取未占用值。
- ts-hostweb 启动类 `@MapperScan` 路径，确保两个新 Mapper 被扫描注册。
- `Coupon_Ext` 数据源在各模块（mp / ts）的配置与 Mapper 归属目录。
- `UserExportTask` → `CouponCodeExportTask` 的定位**靠反向指针 `CouponCodeExportTask.UserExportTaskID`**（第二期 `getByUserExportTaskID` 反查），非靠 `QueryString`；`QueryString` 仅存 `ruleID`。
