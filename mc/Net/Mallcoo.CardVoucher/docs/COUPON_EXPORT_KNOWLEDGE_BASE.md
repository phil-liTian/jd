# COUPON_EXPORT_KNOWLEDGE_BASE — 券导出下载中心领域知识库

> 域：券数据导出与下载体系（导出任务编排、Excel 生成、OSS 上传、邮件通知、下载列表、过期清理）。
> 覆盖度基线：2026-09-15，源码指纹扫描于基线提交（详见根 AGENTS.md 领域地图）。
> 数据存储裁定：券明细读写全部走 V2 表，V1 废弃（来源：用户确认，2026-09-15）。

## §0 目录索引

| 章节 | 定位 |
|------|------|
| §1 | 业务背景与核心概念（导出任务模型、三大链路形态） |
| §1.5 | 架构概览（mermaid 链路图） |
| §2 | 导出任务生命周期状态机 + 下载文件生成流程 |
| §2.5 | 物理路径速查 |
| §3 | 代码入口索引 |
| §4 | 表与字段入口索引 |
| §5 | 流程/组件/任务入口索引 |
| §6 | 核心业务规则与隐性约束（含 AI 易错点） |
| §7 | 常见易忽略条件与验证路径 |
| §8 | 关联文档 |
| §9 | 覆盖度与待补充项 |

## §1 业务背景与核心概念

导出域解决「后台用户在 MP 页面发起大批量数据导出 → 异步生成 Excel/压缩包 → 上传 OSS → 用户在下载列表或邮件链接下载」的完整链路。发起端在 MP 各业务页面（券明细、核销明细、发券详情、转赠、第三方券等），执行端集中在 ts-couponexport 服务。

核心概念：

- **导出任务（UserExportTask）**：一次导出请求的持久化记录（MongoDB），携带查询条件 JSON（QueryString）、发起人（UID）、商场/集团归属、状态机与下载地址。
- **导出服务宿主（ts-couponexport / Mc.CardVoucher.Export.HostWeb）**：无状态 HTTP 触发器，对外暴露 `Export/*ServiceTask` 路由，由 TSP 调度中心定时回调触发任务处理（调度机制归任务域）。
- **统一导出服务（ExportUnificationService）**：每次触发按 ExportTaskType 从任务表捞 1 条 Queue 状态任务（5 天内），遍历 `IExportService` 实现链执行。
- **双通道导出**：券明细导出在 MP 发起端即分流——数据量 ≤ `WebConfig.ES_OneGetMax` 时 MP 进程内同步导出（不落 Queue 任务，直接以 ExportIn→Success 走完）；超过则落 Queue 任务交 ts-couponexport 异步导出，超过 `WebConfig.ES_CardVoucherInfo_TimingCount` 还会被延迟到定时窗口（ExportTiming）。
- **数据源切换（CouponDbSwitchService）**：导出查询经 ES/Doris 开关（SwitchConfig 表，默认 ES）路由到对应仓储，属券明细域、本域只消费。
- **猫管家导出（McCardVoucherInfoListService）**：核销明细导出发邮件，超 50w 条直接失败并邮件告知缩短时间范围。
- **券码导出（CouponCodeExport）**：独立外部服务（RPC 客户端 `Mc.CouponCodeExport.Client.ApiClient`），本仓库仅有调用点，不在本域链路内。

## §1.5 架构概览

```mermaid
sequenceDiagram
    participant MP as coupon.mp (MP.WebSite)
    participant Task as UserExportTask (Mongo)
    participant TS as ts-couponexport (Export.HostWeb)
    participant Uni as ExportUnificationService
    participant Imp as IExportService实现 (CardVoucherInfoListService等)
    participant OSS as 阿里云OSS (Mc.MultiMedia.Upload)
    participant Mail as SendEmailService

    MP->>MP: CouponInfoPublic.VoucherDetailExport() 频控/分流
    MP->>Task: TaskInsert(Status=Queue/ExportIn)
    Note over TS: TSP 定时回调 Export/*ServiceTask
    TS->>Uni: ExportController → XxxTaskLock() (Redis JobLock 7200s)
    Uni->>Task: GetWaitList(1, ExportTaskType)
    Uni->>Imp: call.Export(task)（类型匹配才处理）
    Imp->>Task: CheckExportIn / ExportIn
    Imp->>Imp: CouponDbSwitchService.GetExportList 分页取数
    Imp->>Imp: DataTableBusiness + Util.ExportExcel 生成 .xls
    Imp->>OSS: ExportCore.UploadFile() 压缩zip上传
    Imp->>Task: Success(DownloadUrl)
    Imp->>Mail: 猫管家导出发邮件
    MP->>Task: Export/ListView 查询下载列表
    MP->>OSS: DownloadController.DownLoadFile(UniqueID) 鉴权下载
```

## §2 导出任务生命周期与状态机

### 2.0 全链路分步（MP 页面发起 → 任务表 → ts-couponexport 执行 → 文件存储 → 下载列表可见）

以券明细导出（异步通道）为例，完整链路共 15 步：

1. **MP 页面发起**：券明细列表页点导出 → `CouponInfoPublic.VoucherDetailExport()`；
2. **频控查重**：`UserExportTaskService.GetByTimeSlot()` 按「同 UID + 同 ExportTaskType + 同 QueryString + N 分钟内（`WebConfig.Search_Minute`）且状态≠Failure」查重 → 命中直接返回，不建任务；
3. **数量核验与分流**：`CardVoucherInfoService.GetPageWithOutPageNumber()` 查总数 → ≤ `WebConfig.ES_OneGetMax` 走 MP 进程内同步通道（§6-8）；超过则落 Queue；超过 `WebConfig.ES_CardVoucherInfo_TimingCount` 再设 ExportTiming 定时窗口（`CouponBusiness.GetExportTiming()`）；
4. **任务落库**：`CouponInfoPublic.SaveUserExport()` → `UserExportTaskService.TaskInsert()` 插入 MongoDB（Status=Queue，QueryString=查询条件 JSON，MallID/GroupID 互斥）；
5. **TSP 定时回调**：调度中心按类型定时回调 ts-couponexport 的 `Export/{Xxx}ServiceTask` 路由（HTTP GET/POST 均可，立即返回「触发完成」，实际处理在 Task.Run 中）；
6. **Redis 抢锁**：`TaskLockRedis.JobLock(key, 7200)`——`Coupon_Task_Export_{Xxx}` LockTake，未抢到锁则本轮跳过（防多实例并发）；
7. **捞取任务**：`UserExportTaskRepository.GetWaitList(1, type)`——条件：Status=Queue、CreateTime ≥ 5 天前、ExportTiming ≤ 当前时间；每次仅 1 条（LIMIT=1）；
8. **执行分发**：遍历 `IExportService` 实现链（7 个实现），各实现以 `ExportTaskType !=` 守卫短路，仅匹配者处理；
9. **幂等检查 + 置导出中**：`ExportCore.CheckExportIn()`（Status≠Queue 视为已执行，跳过）→ `ExportCore.ExportIn()` 置 ExportIn；
10. **分页取数生成 Excel**：每轮取 `ConfigHelper.SingleQueryCount` 条（`CouponDbSwitchService.GetExportList()` 按开关路由 ES/Doris）→ `DataTableBusiness.CouponToDataTable()` 组装 → `Util.ExportExcel()` 写 .xls 到服务本地临时目录（`{BaseDirectory}/CouponExport/年/月/日/UID/...`）；
11. **压缩并上传**：`ExportCore.UploadFile()`——zip 压缩（失败重试一次）→ `Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile()` 上传阿里云 OSS（域名 `ConfigHelper.Site_Upload`，key=`UploadBaseKey + /业务目录/ + UID`，Secret 鉴权）；
12. **回写成功**：DownloadUrl = OSS 地址 + `?alias=压缩文件名`，`ExportCore.Success()` 置 ExportSuccess + ExportEndTime，删除本地目录；
13. **（猫管家导出加发邮件）**：`McCardVoucherInfoListService.SendEmail()` 发通知邮件，正文含下载链接 `{ConfigHelper.Coupon_MP_Url}Download/{UniqueID}`；
14. **下载列表可见**：MP `/Export/ListView`（商场层）或 `/GroupExport/ListView`（集团层）按 UID + MallID/GroupID + 类型/状态/时间筛选查询 UserExportTask；用户点击下载 → 登录态走 `ExportController.DownloadFile(id)`（UID 归属校验），邮件链接走 `DownloadController.DownLoadFile(uniqueID)`（ExportEndTime + 30 天内有效）；
15. **过期清理**：`DeleteExpFileService.Start()` 定期删服务器 `CouponExport/` 旧目录文件，`DelExpFileService.FileExpiredUpdate()` 将超 `ConfigHelper.ExportSaveDays` 的 Success 任务批量置 Expired。

### 2.1 ExportTaskStatus 状态机（Mc.CardVoucher.Enum.Task.ExportTaskStatus）

| code | 含义 | 进入时机（代码证据） |
|------|------|---------------------|
| 0 None | 占位 | 防序列化报错，无业务含义 |
| 1 Queue 排队中 | 任务落库 | `CouponInfoPublic.SaveUserExport()` 异步分支；`ExportUnificationService.HandleTask()` 只捞此状态 |
| 2 ExportIn 导出中 | 开始执行 | `ExportCore.ExportIn()` → `UserExportTaskRepository.ExportIn()`（FindOneAndUpdate） |
| 3 ExportSuccess 导出成功 | 文件上传 OSS 后 | `ExportCore.UploadFile()` 末尾 `ExportCore.Success()`；同步导出走 `UserExportTaskService.Success()` |
| 4 Failure 失败 | 无数据/超限/异常/无权限/邮件失败 | `ExportCore.Failure()`；同步导出走 `UserExportTaskService.Fail()` |
| 5 Expired 已失效 | 文件过期 | `DelExpFileService.FileExpiredUpdate()` 将超过保留天数的 Success 任务批量改 Expired |

生命周期（异步通道）：MP 发起（频控查重）→ Queue → [ExportTiming 到点] → 被捞取 → ExportIn → (Success | Failure)；Success → Expired（DelExpFileService 定期批量）。任务创建后 5 天内未被捞起即永久滞留 Queue（GetWaitList 过滤 CreateTime ≥ -5 天）。

```mermaid
stateDiagram-v2
    [*] --> Queue: TaskInsert（MP发起/外部系统写入）
    Queue --> Queue: ExportTiming未到点/未被捞起
    Queue --> ExportIn: GetWaitList捞取 + ExportCore.ExportIn()
    ExportIn --> ExportSuccess: UploadFile上传OSS成功（回写DownloadUrl）
    ExportIn --> Failure: 无数据/超上限/异常/无权限/邮件失败
    ExportSuccess --> Expired: FileExpiredUpdate（超ExportSaveDays）
    [*] --> ExportIn: 同步通道（MP进程内直接建档执行）
    [*] --> ExportSuccess: 同步通道无数据（直接记成功+Desc说明）
```

### 2.2 下载文件生成流程（ExportCore.UploadFile）

1. 检查临时目录有 .xls（`ExportCore.IsFileExits()`，无则 Failure「服务器异常」）；
2. `YaSuoJieYa.YaSuoFiles()` 压缩为 zip（压缩文件名前缀如「猫管家核销明细」），失败重试一次；
3. `Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ConfigHelper.Site_Upload, fileKey, ..., AuthType.Secret)` 上传阿里云 OSS；fileKey = `UploadBaseKey + "/业务目录/" + UID`；
4. 成功：DownloadUrl = `uploadResult.Item2 + "?alias=" + fileName`，写回任务（Success）；删除本地压缩目录；
5. 猫管家导出额外 `McCardVoucherInfoListService.SendEmail()` 发通知邮件（含 `Coupon_MP_Url + Download/{UniqueID}` 下载链接）。

下载侧两个入口：
- 登录态：`ExportController.DownloadFile(id)` → `uetSer.GetByID(id, currentUser.ID)`（UID 强校验）→ `Mc.MultiMedia.OSS.Client.Core.PubUtil.DownLoad(DownloadUrl, AuthType.Secret)`；
- 免登录（邮件链接）：`DownloadController.DownLoadFile(uniqueID)` → `GetByUniqueID()` → **超过 `ExportEndTime + 30 天` 拒绝下载**（「文件已过期」）。

## §2.5 物理路径速查

| 路径 | 说明 |
|------|------|
| source/Mc.CardVoucher.MP/Mc.CardVoucher.Export.HostWeb/ | ts-couponexport 导出服务宿主（属 Mc.CardVoucher.MP.sln） |
| source/Mc.CardVoucher.MP/Mc.CardVoucher.TaskService/Export/ | 7 个 IExportService 导出实现 + ExportCore + ExportUnificationService |
| source/Mc.CardVoucher.MP/Mc.CardVoucher.TaskService/Email/ | 邮件发送（SendEmailService） |
| source/Mc.CardVoucher.MP/Mc.CardVoucher.TaskService/DeleteExpFile/ | 导出文件过期删除任务 |
| source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/Controllers/ExportController.cs、DownloadController.cs、GroupExportController.cs | 后台下载列表与下载入口 |
| source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Service/Basic/UserExportTaskService.cs、DelExpFileService.cs | 导出任务服务层 / 过期标记服务 |
| source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/Task/UserExportTaskRepository.cs | 导出任务 Mongo 仓储 |
| source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/Views/Export/List.cshtml + wwwroot/assets/scripts/export/cardvoucherexport.js | 下载列表视图与前端 |
| source/Mc.CardVoucher.Shared/Mc.CardVoucher.Entity/Task/UserExportTask.cs | 导出任务实体 |
| source/Mc.CardVoucher.Shared/Mc.CardVoucher.Enum/Task/ExportTaskStatus.cs、ExportTaskType.cs | 状态与类型枚举 |

## §3 代码入口索引

| 入口 | 文件 | 说明 |
|------|------|------|
| 导出触发 API | Mc.CardVoucher.Export.HostWeb/Controllers/ExportController.cs | 7 条路由 `Export/{Xxx}ServiceTask`，Task.Run 异步触发后立即返回 |
| 统一导出调度 | ExportUnificationService.HandleTask() | TaskService/Export/ExportUnificationService.cs；每类型每次 1 条（LIMIT=1） |
| 券明细导出（异步） | CardVoucherInfoListService.Export() | TaskService/Export/；searchAfterID 游标翻页 |
| 猫管家核销明细导出 | McCardVoucherInfoListService.Export() | TaskService/Export/；pageIndex 翻页 + 邮件；50w 上限 |
| 发券详情导出 | MPPutInCouponListService.Export() | TaskService/Export/ |
| 券转赠导出 | CouponDonationExportService.Export() | TaskService/Export/ |
| 渠道领取/第三方券/投放点 | CardVoucherPutInChannelService / ThirdPartyVCodeService / DeliveryPointListService | TaskService/Export/ |
| 导出公共内核 | ExportCore（GetInstance 单例） | 状态变迁 + 压缩 + OSS 上传 |
| MP 券明细导出发起 | CouponInfoPublic.VoucherDetailExport() | MP.WebSite/ControllerPublic/；频控 + 双通道分流 |
| 下载列表页 | ExportController.List()/ListView()、GroupExportController.List()/ListView() | 商场层 / 集团层（GroupExport 需 cv_Group_ExportList 权限） |
| 文件下载 | ExportController.DownloadFile(id)、DownloadController.DownLoadFile(uniqueID) | 登录态 / 免登录 |
| 前端 | cardvoucherexport.js（CardVoucherExport 对象） | 列表 ajax（/Export/ListView 或 /GroupExport/ListView）+ window.open 下载 |
| 导出数据源 | CouponDbSwitchService.GetExportList/GetExportCount/GetUseDetailList | MP.Service/Info/；ES/Doris 开关路由 |

### MP 发起入口清单（谁创建导出任务）

| ExportTaskType | 发起入口（文件） | 说明 |
|------|------|------|
| CardVoucherInfoList(1) 券详细 | CouponInfoPublic.VoucherDetailExport() | MP.WebSite/ControllerPublic/；双通道分流 |
| ThirdPartyVCode(2) 第三方券 | CardVoucherController（第三方券列表导出） | MP.WebSite/Controllers/ |
| MPPutInCouponList(9) 发券详情 | MPPutInCouponController（后台发券详情导出） | MP.WebSite/Areas/API/Controllers/ |
| PutInChannelList(14) 库存投放渠道 | PutInCouponManageService | MP.Service/Basic/ |
| CouponDonationList(17) 券转赠 | CouponDonationService | MP.Service/Info/ |
| CancelList(13) 撤销核销 | CancellationController | MP.WebSite/Controllers/；执行方待确认（§9） |
| McCardVoucherInfoList(18) 猫管家核销明细 | 本仓库未找到发起入口 | 携带 Email 字段，疑似外部系统写入（待确认，§9） |

### 触发路由 ↔ 类型 ↔ Redis 锁 key 对应（排查锁滞留时用）

| 触发路由（Export/） | ExportTaskType | Redis 锁 key（锁前缀 Coupon_Task_） |
|------|------|------|
| CardVoucherInfoListServiceTask | 1 券详细 | Export_CardVoucherInfoListService |
| McCardVoucherInfoListServiceTask | 18 猫管家核销明细 | Export_MCCardVoucherInfoListService |
| CardVoucherPutInChannelServiceTask | 14 库存投放渠道 | Export_CardVoucherPutInChannelService |
| DeliveryPointListServiceTask | 7 投放点 | Export_DeliveryPointListService |
| MPPutInCouponListServiceTask | 9 发券详情 | Export_MPPutInCouponListService |
| ThirdPartyVCodeServiceTask | 2 第三方券 | Export_ThirdPartyVCodeService |
| CouponDonationExportTask | 17 券转赠 | Export_CouponDonationExportService |

所有发起入口共用同一套前置逻辑：GetByTimeSlot 频控查重 → 组装 UserExportTask → TaskInsert。

## §4 表与字段入口索引

### UserExportTask（MongoDB 集合，实体 Mc.CardVoucher.Entity.Task.UserExportTask；MySQL coupon_ext.userexporttask 为遗留，test 环境已不存在该表，活跃读写全走 Mongo 仓储基类 CardVoucherBaseRepositoryAsync_Mongo）

| 字段 | 类型 | 说明 |
|------|------|------|
| ID | long | 主键（IAutoIncr 自增） |
| UID | long | 后台操作用户 ID |
| GroupID | long | 集团 ID【集团层导出有值】 |
| MallID | long | 商场 ID【商场层导出有值；两者互斥：mallID>0 时 groupID 置 0（SaveUserExport）】 |
| Email | string | 接收邮箱（猫管家导出发邮件用） |
| ExportTaskType | Enum | 导出类型（见 ExportTaskType，19 个枚举值） |
| QueryString | string | 查询条件 JSON（**格式随数据源开关不同而不同，见 §6-1**） |
| DownloadUrl | string | OSS 下载地址（成功后回填，含 ?alias=） |
| Status | Enum | ExportTaskStatus（§2.1） |
| Desc | string | 结果描述 / 失败原因 |
| Count | long | 要导出的数据总量 |
| UniqueID | string | 唯一标识（免登录下载路由 Download/{UniqueID} 使用） |
| CreateTime / ExportInTime / ExportEndTime / ExportTiming | DateTime | 创建 / 开始 / 结束 / 定时导出时间（本地时间 Kind） |

ExportTaskType 全量（code / 名称 / 执行通道）：

| code | 枚举名 | 说明 | 执行通道 |
|------|--------|------|---------|
| 1 | CardVoucherInfoList | 券详细 | ts-couponexport（CardVoucherInfoListService）+ MP 同步通道 |
| 2 | ThirdPartyVCode | 第三方券 | ts-couponexport（ThirdPartyVCodeService） |
| 3 | VoucherChannelList | 渠道领取详细 | 无 IExportService 实现（遗留，待确认） |
| 5 | OfflineCouponList | 猫管家发券 | 遗留 |
| 6 | OfflineDeliveryList | 线下主动发券操作记录 | 遗留 |
| 7 | DeliveryPointList | 导出投放点数据 | ts-couponexport（DeliveryPointListService） |
| 9 | MPPutInCouponList | 导出发券详情数据 | ts-couponexport（MPPutInCouponListService） |
| 10 | CatSendVoucherList | 猫管家发券列表 | 遗留 |
| 11 | OpRecordList | 猫管家券操作列表 | 遗留 |
| 12 | RecordList | 猫管家发券记录列表 | 遗留 |
| 13 | CancelList | 撤销核销记录列表 | MP 创建任务；执行方待确认（§9） |
| 14 | PutInChannelList | 券库存投放渠道记录列表 | ts-couponexport（CardVoucherPutInChannelService） |
| 15/16 | CouponCodeExport_Code/ScanCode | 券码导出（纯券码/可扫码） | 外部 CouponCodeExport 服务（RPC，本仓库仅 Client） |
| 17 | CouponDonationList | 券转赠记录列表 | ts-couponexport（CouponDonationExportService） |
| 18 | McCardVoucherInfoList | 猫管家券核销明细 | ts-couponexport（McCardVoucherInfoListService） |
| 19 | JoinShopExport | 券适用商户 | 券模板域 |

注意：ts-couponexport 的 `IExportService` 实现**只覆盖 7 种类型**（1/2/7/9/14/17/18）；「遗留」指既无 ts-couponexport 实现也无 MP 发起入口（可能由外部系统或已废弃链路消费）。

### 遗留 MySQL 表（coupon_ext 库，仅记录，非活跃）

- couponcodeexporttask：券码导出任务（RuleID/RuleNo/ExportCount/TaskStatus/UserExportTaskID 等）——券码导出为外部服务历史，现走 RPC。
- couponcodeexportdetail：券码导出明细（TaskID/VCode/TraceID/SendState/RetryCount/FailReason）。

### 关联 Mongo 表（写入侧证据）

- SwitchConfig（ES/Doris 开关，`SwitchConfigRepository.GetByName`，默认 ES）。

## §5 流程/组件/任务入口索引

| 组件 | 入口 | 说明 |
|------|------|------|
| TSP 触发回调 | ExportController 各 action | 每路由对应一个 ExportTaskType；HTTP GET/POST 均可 |
| Redis 任务锁 | TaskLockRedis.JobLock(name, 7200, job) | `Coupon_Task_{name}` LockTake，锁内执行后释放；防多实例并发 |
| IExportService 实现链 | ObjectFactory.GetInsByInterface&lt;IExportService&gt;() | 反射收集；HandleTask 对**每条**任务遍历**全部**实现，靠各自 `ExportTaskType !=` 守卫短路 |
| MP 发起端频控 | UserExportTaskService.GetByTimeSlot() → UserExportTaskRepository.SearchByTimeSlot() | 同用户+同类型+同 QueryString 在 N 分钟内（WebConfig.Search_Minute）且状态≠Failure 则拒绝重复导出 |
| 双通道分流阈值 | WebConfig.ES_OneGetMax / ES_CardVoucherInfo_TimingCount | CouponInfoPublic.VoucherDetailExport() 内判断 |
| 定时导出窗口 | CouponBusiness.GetExportTiming() | 超大数据量延迟到低峰定时导出（ExportTiming 字段） |
| 过期文件清理 | DeleteExpFileService.Start() / DelExpFileService.ExpiredFileDelete() + FileExpiredUpdate() | 删服务器 CouponExport/ 目录旧文件 + Mongo 任务标记 Expired（描述「服务器只保留{N}天」） |
| 导出 Excel 生成 | DataTableBusiness.CouponToDataTable()/CouponToDataTableForMc() + Mc.CardVoucher.Entity.Util.ExportExcel() | NPOI 生成 .xls（HostWeb 引 NPOI.*.dll） |
| 敏感数据权限 | AuthCommon.SensitiveDataExportCheck()（CardVoucherInfoListService）；CheckLoginUtil.IsAppointHasPermission(PermissionList.SensitiveDataExport)（MP 同步导出） | 无权限只影响导出列脱敏/拦截 |
| 邮件服务 | SendEmailService.Send()（EMailService/EMailAccount 配置） | 猫管家导出成功/超限均发邮件 |
| 数据字典（下拉） | DataDict_CardVoucher.ExportTypeDict / ExportStatusDict | 下载列表筛选下拉 |

## §6 核心业务规则与隐性约束

1. **【AI 易错点】QueryString 的存储格式随 ES/Doris 开关变化，不是统一 JSON DTO**。Doris 侧：`CouponDbSwitchService.GetSelectWhereJson()` 直接 `SerializeObject(param)` 存 DTO；ES 侧：`couponEsRep.GetSelectWhereJson()` 存 QueryModel。执行端 `CouponDbSwitchService.GetExportList()` 按当前开关反序列化对应格式。后果：**创建任务时与执行时的开关状态不一致（期间切换过 ES↔Doris）会导致反序列化失败或查询条件错乱**——改 QueryString 相关代码必须同时考虑两种格式。
2. **【AI 易错点】两条导出链路的翻页语义完全不同**：券明细导出（CardVoucherInfoListService.OneExport）用 **searchAfterID 游标**（`ID < searchAfterID order by ID desc`，取 `couponList.Min(ID)` 传下一轮）；猫管家导出（McCardVoucherInfoListService.OneExport）用 **pageIndex 页码**（`limit skip,size`）。历史 bug 佐证：f48721e14（Doris searchAfterID 方向写反 `>` 应为 `<`）、8c73312a3（猫管家循环从 `i=0;i<max` 改 `i=1;i<=max`，页码从 0 开始导致首页重复/末页丢失）。改任何一条链路的分页先确认它属于哪种语义。
3. **每类型每次触发只处理 1 条任务**（ExportUnificationService.LIMIT = 1），吞吐依赖 TSP 回调频率；任务超过 5 天未被消费将永远滞留 Queue（UserExportTaskRepository.GetWaitList 的 CreateTime ≥ -5 天过滤，无补捞机制）。
4. **Doris 导出 SELECT 列是显式清单**（CardVoucherInfoRepository_Doris.GetUseDetailList 的 `SELECT id,PlatformType,...`），新增导出字段若只改 DataTable 映射不改 SELECT 清单会静默输出空值——历史 bug ca776bfd8（补 OperatorShopName/OperatorMallName 两列）即此模式。
5. **下载时效双保险**：服务器侧 `DelExpFileService.FileExpiredUpdate()` 按 `ConfigHelper.ExportSaveDays` 将 Success 任务批量改 Expired；免登录下载入口硬编码 `ExportEndTime + 30 天` 过期（DownloadController.DownLoadFile）。两处天数不一致（配置值 vs 硬编码 30），调整保留期时须同时改配置和代码。
6. **登录态下载强制 UID 归属校验**（UserExportTaskRepository.GetByID 按 `ID && UID` 查询），免登录下载无用户校验仅靠 UniqueID 不可猜测性 + 30 天时效——UniqueID 的生成逻辑在仓库内未找到（见 §9），不得当作权限边界使用。
7. **频控以 QueryString 精确匹配为准**（SearchByTimeSlot 按 `x.QueryString == queryString` 全等比较）：查询条件 JSON 键序变化即视为不同条件可绕过频控；且只排除 Failure 状态——上次导出失败的相同条件可立即重试。
8. **MP 同步导出通道不落 Queue**：数据量 ≤ ES_OneGetMax 时在 MP 进程内一次取全量生成 Excel（VoucherDetailExport_ES），任务状态直接从 ExportIn 建档到 Success/Failure（UserExportTaskService.Success/Fail）；此路径不经过 ts-couponexport，排查「下载列表有记录但导出服务无日志」时先确认走的哪条通道。
9. **HostWeb 的 SystemID = ts_coupon_export**（Export.HostWeb/Config/WebConfig.cs），Apollo/日志检索用此标识；导出实现代码在 Mc.CardVoucher.TaskService 项目（7.TaskService 解决方案文件夹），两项目同属 Mc.CardVoucher.MP.sln。
10. 遗留：`Mc.CardVoucher.ExportTask.HostWins`（旧 .NET 4.5 Windows 导出服务）调用的 `ExportUnificationHandle` 已随 .NET 6 升级删除（提交 877cc2b11），服务已失效勿当入口。
11. 导出文件命名规范：分页 .xls 文件名含页码（如「券明细列表 yyyyMMddHHmmss-[i].xls」），zip 为「业务前缀+压缩名」；DownloadUrl 的 `?alias=` 参数决定浏览器下载显示名（即压缩文件名）。文件名中文部分历史上反复调整（7636bfca7 加回中文 / 5d30efc0f 去掉中文 / 6deb1fd85 统一调整），改动文件名逻辑时注意与中台侧解析约定。

## §7 常见易忽略条件与验证路径

1. **导出任务排查（Mongo 查询模板）**：
   ```
   // UserExportTask 集合（MongoDB 主库）
   { ExportTaskType: 18, Status: 1 }                        // 滞留排队的猫管家任务
   { Status: 3, ExportEndTime: { $lt: ISODate("...") } }   // 成功任务按时效排查
   { UID: <后台用户ID>, CreateTime: { $gt: ISODate("...") } } // 按发起人追全链路
   ```
   结合任务表四时间字段（CreateTime→ExportInTime→ExportEndTime/ExportTiming）定位卡在哪一步。
2. **编译验证**：`dotnet build source\Mc.CardVoucher.MP.sln`（含 Export.HostWeb + TaskService + MP.WebSite 全链路项目）；最小编译验证 `dotnet build source\Mc.CardVoucher.Shared\Mc.CardVoucher.Enum\Mc.CardVoucher.Enum.csproj`（约 37s）。
3. **页面入口**：商场层「券导出列表下载」`/Export/List`；集团层 `/GroupExport/List`（复用 Views/Export/List.cshtml，前端按 `CardVoucherExport.IsGroup` 切换 ListView 请求地址）；下载列表筛选下拉即 DataDict_CardVoucher.ExportTypeDict/ExportStatusDict。
4. **触发验证（test 环境）**：对 ts-couponexport 的 `GET/POST /Export/{Xxx}ServiceTask`（如 McCardVoucherInfoListServiceTask）手动触发一次，观察响应「触发完成」后查任务表状态流转；Redis 锁 key 见 §5 对应表（TTL 7200s），连续触发第二次会因锁未释放被跳过（`Loger.GetInstance.LogInfo` 输出「任务 已被锁定，本次无法执行」；执行异常输出「任务执行失败」——两条日志均为 TaskLockRedis.JobLock 内打点，检索 NLog 即可定位卡点）。

## §8 关联文档

- `docs/COUPON_INFO_KNOWLEDGE_BASE.md`（券明细域）：导出查询的数据源与 ES/Doris 切换机制（CouponDbSwitchService、SwitchConfig、Doris/ES 仓储）归该域；本域只消费其查询接口。
- `docs/COUPON_TASK_KNOWLEDGE_BASE.md`（任务域）：TSP 调度中心如何定时回调 ts-couponexport、双层调度机制归该域。
- `docs/COUPON_TEMPLATE_KNOWLEDGE_BASE.md`（券模板域）：券模板导出适用商户（ExportTaskType.JoinShopExport）功能细节。
- `docs/COUPON_VERIFICATION_KNOWLEDGE_BASE.md`（核销域）：猫管家核销明细导出的业务字段语义（VerificationType、OperatorTime 等）来源。
- `docs/OPERATIONS_GUIDE.md`：ts-couponexport 本地启动命令与 Apollo 依赖。

## §9 覆盖度与待补充项

**已确认并写入**（git 弱信号核验结果）：
- 猫管家列值 bug（ca776bfd8）→ §6-4 Doris 显式 SELECT 列清单；分页 bug（8c73312a3）→ §6-2；
- ES 拆分优化 + Doris 查询（507b05a1e、51841ec7b）→ CouponDbSwitchService 双仓储路由已写实；
- sass/中台下载兼容（eb11b5d90）→ 已核验 diff：注释掉「非 mallcoo 域名直接 window.open」分支，统一走 `/Export/DownloadFile?id=`（经 MP 后端代理下载），写入 §3 前端行；
- Doris 分页 bug（f48721e14）→ §6-2；集团层 doris 报错（e4887623a）→ 属券明细域查询细节，本域仅在 §6-2 记联动。

**丢弃信号**：无（全部 git 信号均在代码中找到对应实现）。

**待补充（标「待确认」）**：
- UserExportTask.UniqueID 的生成逻辑：仓库内 `UniqueID =` 赋值仅见于券附属表（CouponBusiness），导出任务的 UniqueID 未见显式赋值（可能由 Mongo 仓储基类/外部中台写入），其安全性依赖待确认。
- ExportTaskType=13（CancelList 撤销核销导出）任务的执行方：MP CancellationController 创建任务，但 ts-couponexport 无对应 IExportService 实现，推测在 MP 进程内或中台侧消费——待用户确认。
- ExportTiming 定时窗口的具体时间规则（CouponBusiness.GetExportTiming 内部逻辑）未展开，涉及低峰导出调度时需补。
- Export.HostWeb 的 Apollo 下发配置项全集（仓库 appsettings.json 近乎空，运行时配置全部 Apollo 下发）待运行验证。
