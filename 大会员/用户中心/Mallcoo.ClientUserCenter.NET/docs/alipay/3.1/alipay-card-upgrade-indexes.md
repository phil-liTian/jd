# AliPayCardUpgrade 模型2索引与离线兼容手册

完整索引汇总（含近期后台查询、SPI、配置日志与消费连接）见 [11-数据库索引完整清单.md](11-数据库索引完整清单.md)。本手册保留模型 1 离线转换和历史兼容操作；当前索引范围以完整清单为准。

2026-10-23兼容性补充，依据任务/明细实体、`AliPayCardUpgradeStore`、`AliPayCardUpgradeSourceRepo`、`MallCardSNSRepo` 和补偿业务实际查询。库为 `SP_UserCenter`；实体 `[BsonId] ID` 的存储字段是 `_id`。支付宝 `SNSType=6`、有效关系 `Status=1`，不要用实体属性名 `ID` 建索引。索引由人工上线步骤创建，应用启动及兼容脚本均不创建索引。

## 1. 创建前检查

停止升级旧生成、入队、锁恢复、收尾调度及控制操作，关闭新升级和补偿入口。停止接收旧回调之前，先让目标任务已发送、排队、重试中的 TSP 作业及已领取/正在调用 OP 的执行排空；同时核对 TSP 平台作业和应用实例，不能以 Mongo 锁到期或等待固定30分钟替代确认。保留停调度、排空、备份和任务清单的运维证据，再停用回调消费者。迁移全过程维持该隔离状态。

核查集合命名、现有 `getIndexes()`、`TaskID + MallCardSNSID` 重复、同商场非终态任务重复，以及任务/明细所属商场。重复数据需人工处理；不能用删除成功明细的方式让唯一索引通过。终态是 `Completed=30`、`Canceled=90`；`31` 是卡版本，不是取消状态。

配套索引脚本供运维审查，本文未执行。唯一索引已有等价定义时保留原索引，不再以另一个名字创建；同名异定义且无法复用时需先比较并制定替换步骤。模型1终态不回填活跃标记；迁移脚本拒绝同商场其他非终态任务，部分唯一索引只约束明确启用的模型2任务。

## 2. 当前索引范围

当前定义统一见 [11-数据库索引完整清单.md](11-数据库索引完整清单.md)，配套脚本为 [scripts/alipay31-indexes.js](scripts/alipay31-indexes.js)。2026-11-02 已收敛为 23 个目标定义；本手册不再保留另一套建索引命令，以免重复创建旧的长索引、列表组合及离线专用索引。

普通索引可复用选项兼容且具有相同完整前缀的已有索引；唯一约束要求键和部分过滤条件一致。已有模型 1 索引保留供历史查询，不为停用的旧调度新增。离线转换使用本次保留的任务明细 ID 页索引、源关系唯一索引和源卡 ID 页索引，不默认新增离线任务/商场组合。

`MallCardSNSTask` 和 `MallCardDistributeRecord` 都使用 **MongoDB_UserCenter_Consume**，数据库名仍是 **SP_UserCenter**；其余清单表在主连接，不能只看库名判断实例。

任务、明细及卡关系租约的领取、续租、写回均以 `_id` 精确 CAS 为主。`RetryBatchID/RetryBatch`、`LastRetryBatchID` 和配置 `UpgradeLeaseVersion` 不单建索引。等待回调和执行超时复用处理状态索引，发送租约有效/超时分支保留截止时间索引；整体 OR 查询仍须按下一节验收。

日期查询使用 BSON Date，`[BsonDateTimeOptions(Kind = DateTimeKind.Local)]` 只控制反序列化后的时间表示。mongosh 使用 `new Date()` 或明确时区的日期值，不手动加 8 小时；验收覆盖 null/缺字段、到期和未来日期。

## 3. 执行计划验收（环境执行）

仅使用已批准商场/任务、真实分页参数，对 Store 的调度、维护、未推送、积压 OR、到期恢复 OR、统计、源页和补偿候选原样执行 `explain("executionStats")`。以下为限定任务的待推送例子，字符串 ID 须替换后运行：

```javascript
const mallId = NumberLong("10001");
const taskId = NumberLong("12345");
const now = new Date();
db.AliPayCardUpgradeDetail.find({
  TaskID: taskId, ProcessState: 4, IsLocked: false, LastPushError: { $ne: null },
  $and: [
    { $or: [{ NextRetryTime: null }, { NextRetryTime: { $lte: now } }] },
    { $or: [{ PushLease: null }, { PushLeaseExpiresAt: { $lte: now } }] },
    { $or: [{ StatisticsPending: { $ne: true } }, { Outcome: { $ne: "Retry" } }] }
  ]
}).sort({ _id: 1 }).limit(100).maxTimeMS(30000).explain("executionStats");
db.MallCardSNS.find({ MallID: mallId, SNSType: 6, Status: 1,
  _id: { $gt: NumberLong("0"), $lte: NumberLong("99999") }
}).sort({ _id: 1 }).limit(100).maxTimeMS(30000).explain("executionStats");
```

普通待推送分支用 `LastPushError: null` 和当前剩余limit另验。记录 `nReturned/totalKeysExamined/totalDocsExamined`、所选索引、SORT/COLLSCAN 及耗时；覆盖无候选、大量未来退避、在途门槛200、稀疏Pending和大统计积压。查询返回有 limit 不等于数据库扫描有界，若扫描量随整表规模增长，应调整索引/查询后再启用。离线 fake harness 无法提供真实执行计划，本次未连接 MongoDB。

### 入队吞吐与恢复边界（2026-11-26）

`EnqueueAsync(limit)` 的 `limit=1..5000` 是整次请求共享的交付尝试上限，默认100；所有商场共用45秒协作预算。每个父任务优先取待投递明细，不足时重放旧 `SourceBatch` 或读取新源页，最多补充本次剩余额度的源数据；准备后调用现有TSP批量SDK，不再固定拆50条或逐条8路并发。既有在途积压门槛仍按 `2*limit` 判断。

明细生成按批次验证父租约和预留身份，批量查重；复用仓储 `CreateIncIDAsync(count)` 一次分配整批ID，新明细及Generated回执一起插入。批量领取以父任务、明细ID及原待投递条件更新，再从Primary读取本次实际领取记录。成功、失败分别BulkWrite，各条仍保留原租约、处理状态及回执序号CAS，确认计数以实际匹配数为准，不覆盖快速消费结果。未知或冲突的TSP结果保留推送租约，沿用Maintain超时恢复。

父租约改为批次阶段检查，并保留30秒心跳，消费和维护使用的公共租约行为不变。批量生成部分失败时不推进本页扫描游标，保留源预留及已插入明细，下次批量查重续跑；只接受全部源记录已有明细后推进该页。领取或确认部分中断沿用现有超时恢复、唯一键及统计回执。预算耗尽不启动新阶段；已经发送的批次允许完成结果确认，失租停止后续操作。传入limit是上限，时间预算、积压门槛或可领取数量不足时不会保证投满。旧预留批次可按调小后的limit分次恢复，不丢弃剩余身份。调小limit后，如果旧批仍在途且达到新的2*limit门槛，会暂缓投递，待消费后自动继续。

入队参数越界直接返回业务错误，不静默截断；默认仍为100。入队源页、预留、生成、领取、确认及推送游标支持5000；Maintain总额度也支持1..5000，Compensate/Rollback及离线转换batchSize保持1..500。

当前实际引用的 `Mc.HF.Staging.Client 3.6.4` 中，`SendBatchWithParallelAsync` 默认按 `min(Environment.ProcessorCount, 10)` 并发逐条发送；扩大limit不改变发送并发，也不构成一个5000条的大HTTP请求。更大批次会增加源预留文档、批量写入、内存和发送耗时；45秒是阶段间协作预算，已启动SDK发送不会在45秒强行取消，未知结果仍等原租约超时恢复。`limit=5000`时在途门槛升至10000（投递前检查，并非投递后总在途的硬上限）。Maintain默认额度仍为100，需单独配置周期和limit，不能仅扩大Enqueue；统计仍为异步归集，需关注待归集量、数据库耗时及调用方超时。离线序列化验证覆盖5000条常见卡号/UID格式，不能代替真实环境容量压测。

发布站点为 `ts-usercenter`（`Mc.ClientUser.TaskService.WebApi`）。没有新增配置、字段或索引；Dequeue、人工操作和回滚业务规则保持原流程。真实吞吐及数据库压力须在目标环境结合原索引执行计划、每次交付数量与耗时验收，离线测试不代表性能实测。

### Maintain统计吞吐与恢复边界（2026-11-26）

`POST /AliPayCardUpgrade/Maintain?limit=5000`：limit为全调用、全商场共享的维护额度，范围1..5000，默认100；额度包含恢复操作及统计回执，不是会员人数。仍保留45秒协作预算、父租约与30秒心跳。源扫描完成不等于统计完成；无待归集回执且预留批次清空后才确认TotalCount，并按原条件结束任务。

统计快照仍最多100张回执，避免大父文档和改变历史恢复格式。同一父任务在剩余额度内连续归集小批次，不再每次周期仅新建一批；时间耗尽、失锁、无回执或旧批次尚未确认时停止。过期锁恢复单次仍最多500条，剩余额度可继续统计；恢复与统计共用额度。Enqueue与Maintain仍共用父租约，调大limit会延长单轮持锁时间；不得用并发调用同一父任务代替额度控制。

普通回执按明细ID合并精确回执ID的$pull，单批BulkWrite；持租约批量清理数组为空的StatisticsPending，再一次Primary查询复核所有批次所属明细及原回执，确认后才清父StatisticsBatch。新增查询按最多100个_id取记录，复用主键索引；选取待归集明细仍需核查原统计索引。父计数与Applied标记仍同文档CAS写入；批量部分成功、结果未知或清标记失败保留Applied批次，下次按仍存在的回执恢复，不重复加计数，不删除并发新增的回执。调小limit时只确认额度内仍未确认的回执，旧批次未清空不重建。

人工跳过回执保留原逐条日志投影和确认流程：稳定LogID幂等写入日志后复核父租约，失败保留回执及Applied批次。无需数据库迁移、新字段或新增索引，发布ts-usercenter即可；已有周期默认参数不会自动扩大，需要修改Maintain调度limit。离线验证覆盖批量部分失败、并发追加、旧批次恢复、调小额度、跨商场共享额度、失锁/超时及同轮收尾；真实吞吐与索引执行计划需线上验证。

## 4. 模型1离线转换

脚本为 [`scripts/alipay-upgrade-v2-migration.js`](scripts/alipay-upgrade-v2-migration.js)，只处理显式 `mallId/taskId`。不批量自动选商场、不执行 OP、不投递 TSP、不改源卡、模板、日志或其他任务；写入范围仅目标父任务、所属明细、该商场的唯一配置关联。配置保留版本30/原状态，不由离线脚本切31。

在已经选定 `SP_UserCenter` 的 mongosh 中先预览：

```javascript
globalThis.alipayUpgradeMigration = {
  mallId: "10001", taskId: "12345", dryRun: true,
  batchSize: 100, maxPages: 20, maxTimeMs: 30000
};
load("docs/alipay/3.1/scripts/alipay-upgrade-v2-migration.js");
```

mallId/taskId 必须是正十进制字符串；JS number 即使看似安全也拒绝。读取 BSON Int32/Long 不经浮点转换；写入统计、游标、序号和重试字段均为 `NumberLong`，枚举为 `NumberInt`，时间为 BSON Date。字符串日期及负数/溢出计数拒绝。`dryRun` 默认 true，必须是真正布尔值。`batchSize=1..500`、`maxPages=1..1000`、`maxTimeMs=1..300000`；每次限定页数和时间，每页显式 limit，查询/写入另有超时。单次预算覆盖验证、转换、计数、源页和推送游标页，不是每阶段各给一份预算。

人工确认第1节所有前提后，才可以设置写入参数：

```javascript
globalThis.alipayUpgradeMigration = {
  mallId: "10001", taskId: "12345", dryRun: false,
  oldSchedulerStopped: true, inflightDrained: true,
  batchSize: 100, maxPages: 20, maxTimeMs: 30000
};
load("docs/alipay/3.1/scripts/alipay-upgrade-v2-migration.js");
```

两个确认值是运维人工断言，脚本不会调用平台自动证明排空。预览必须完成到 `DRY_RUN_READY`，出现 `DRY_RUN_INCOMPLETE` 时从原状态重跑并增加预算，预览不持久化任何 checkpoint。大任务正式转换可以逐次相同参数续跑；`INCOMPLETE` 不是成功，父任务仍为模型1。消费者必须继续停用，直到输出 `COMPLETE` 并验收。Mongo写入采用 majority；超时或 CAS 不匹配须检查主库实际事实再续跑，不能假定写入必然失败。

| 旧明细 Status | 显式基础转换 | 排空后的最终转换 |
| --- | --- | --- |
| 0 Pending | 4 / false | 4 / false |
| 1 Locked | 4 / true | 4 / false，保留首次交付，重投相同明细ID |
| 2 Succeeded | 2 / true | 2 / true，保留成功 |
| 3 Failed | 3 / true | 3 / true，保留失败，人工重推后才能恢复 |

`LockState` 只接受0/1，不能拿旧Status=1直接作为通用Processing=1。模型1中额外出现的Processing=1也仅在旧0/1下保守回4/false；若旧终态与Processing冲突，拒绝。未知父状态、明细状态、模型版本、其他轮次统计、异常身份、重复明细、跨商场明细、配置归属/状态不一致、已切31及多目标模板均拒绝；终态30/90和已经为模型2的任务无条件只读，不提供强制终态转换开关。状态10/11/12仅在无历史明细时转换，保持 `Initialized=false/ScanCompleted=false`，之后按新开始规则准入。

模型1的RetryBatch只接受缺字段、null或空数组，RetryBatchID只接受缺字段或null；非空/非数组、任何批次ID及明细LastRetryBatchID均拒绝，不能丢弃未知reservation。配置UpgradeLeaseVersion只接受缺字段或精确整数0，null、字符串、负数及非零版本拒绝；已有模型2和终态仍只读，不清它们的批次或fence。

## 5. 中断、计数和游标

父任务 `_UpgradeV2Migration` 保存 `Validate → Convert → Count → Scan → Push → Ready` 阶段、页游标、固定明细上界、源上界及实际累计计数。单文档Revision CAS检查点在页面处理成功后保存；每次续跑沿用同一范围和固定目标。源上界在首次转换时由当前有效支付宝关系和既有明细最大SNSID取较大值，以保留已删除源卡的历史明细；旧任务没有原始历史上界，不能宣称重建的是当初开始瞬间快照。新源落库在已冻结上界之后交给Pending补偿，兼容脚本不扩张上界。

完整Validate先读所有限定旧明细，再开始写明细。每条转换与 `_UpgradeV2Converted` 标记同文档写入；中途失败重跑已转换条目只核对，不重复重置。目标/状态/范围漂移拒绝，新明细超过固定上界拒绝。计数页与累计检查点一起持久化，因此重复读取尚未确认页不会重复累计。源页检查当前有效关系是否已经生成明细：遇到首个缺口后停止推进连续 `ScanCursor`；没有缺口才设置扫描完成。`PushCursor` 按SNSID连续首次交付推进，遇到未交付或超过扫描游标即停，不采用旧 `Checkpoint` 或最大成功ID。

`GeneratedCount` 为实际明细条数；`PushedCount` 为有首次交付事实的明细条数；`ProcessedCount=SuccessCount+FailCount`，旧成功中无法可靠区分历史跳过，统一保留成功、`SkippedCount=0`。首次交付从旧Status1/2/3、已重试或终态时间等持久事实推导，时间优先使用现有Date；缺失时使用固定迁移开始Date，不伪造OP执行时间。当前失败按旧3重建；累计Retry按明细旧RetryCount求和，FailureAttempt为Retry之和加当前最终失败数，只代表可恢复的旧记录口径。旧未记录的执行/人工重试历史无法恢复，不应冒充精确累计远端次数。退避时间保留，运行中的未知执行不额外计一次尝试。

旧父计数不作为基准，扫描预估按当前有效源重算；扫描完整后 `TotalCount=GeneratedCount`。运行中20/21/22转换后 `SourceBoundaryCaptured=true`；未初始化10/11/12为false。`SourceBatch=[]`、`RetryBatch=[]/RetryBatchID=null` 显式初始化，历史明细 `LastRetryBatchID=null`；模型1如果已有非空预留源页则拒绝，不能丢掉未知批次。新处理器先CAS保存SourceUpperID与SourceBoundaryCaptured，再Count；Count超时后重试仍用固定上界，不重新捕获。初始化未完成不得凭缺省0认为完成。

新处理器在生成明细前，父CAS预留最多5000个 `MallCardSNS` 身份到SourceBatch；新holder先恢复已预留页，不能重扫后把已失效源关系遗漏。已落明细确认后CAS推进游标并清除页中已完成身份；SourceBatch非空不能确认扫描结束或收尾。旧holder晚插入只能落在已预留身份范围，唯一键使重复插入成为duplicate，防止完成之后出现新历史明细；SourceBatch是父单文档字段，不另建数组索引。

新明细先Insert取得自动ID，后EnsureGenerated按ReceiptSequence=0单文档CAS写入Generated凭据并置序号1/StatisticsPending=true；插入与生成凭据不是同次原子操作。两次写之间崩溃，由预留页恢复的CreateDetail或有限GetUnsent修复；推送领取和Dequeue要求序号>0，seq0不能交付/执行。离线脚本已直接重建历史基线，转换明细序号1且无待归集Generated凭据，后续从序号2记新事件，不再次补计历史生成数。

已转换明细以 `ReceiptSequence=NumberLong("1")`、空PendingStatistics作为已纳入基线，避免Store再次生成Generated凭据；之后的新凭据从序号2开始。模型1若带未知待归集凭据或父StatisticsBatch，拒绝，不清空未识别统计。新统计批次最多100条明细/100张凭据；恢复旧Applied批次时如果当前limit缩小，每次Ack最多limit张尚未确认凭据，保留Applied和未清Batch跨周期继续，不能重复Apply或未Ack完提前Clear。

人工重推先父CAS预留 `RetryBatchID` 和最多200条不同失败明细ID，再由 `RetryReservedDetailAsync(taskId,token,detailId,now)` 写待推送、同文档Fail=-1凭据及LastRetryBatchID。同批重入看到LastRetryBatchID匹配则不重复减失败数；新的holder沿用原批次恢复未完成项。已预留身份在统计归集完前保留，`ClearRetryBatchAsync` 核对每项本批标记与空凭据后，在同一次父CAS中清批次并将22恢复20；21保持暂停。Maintain helper重读父状态后同步配置。取消、最终总量和收尾不能越过未清批次；不得人工直接清数组，或以过期父lease认定reservation已完成。

补偿执行通过 `AcquireCompensationRoundAsync` 与历史调度/运营控制共享父DispatchLease，领取后重新核对round/config/精确卡目标，远端调用前再检查并续租；该父lease覆盖OP及本地确认，finally释放，卡关系本身仍使用共享卡更新lease。暂停/取消遇到本轮父lease未结束时不能返回已取消；已经完成的历史30任务仍可为晚到Pending取得补偿父lease，不重开历史扫描。周期配置仍为Enqueue/Maintain/Compensate三个独立入口。

所有明细转换并验证、计数和双游标完成后，先CAS关联本商场配置的 `UpgradeTaskID` 并写 `UpgradeLeaseVersion=NumberLong("0")`，最后单次父CAS写入 `TaskModelVersion=2` 和全部基线并清除父检查点。配置CAS包含读取时的fence值/缺字段，父检查点及最终发布CAS保留RetryBatch空/缺字段和无BatchID条件；读后出现更高fence或未知RetryBatch时失败并保留事实，不能清零覆盖。配置关联后父写失败仍保持模型1和Ready，重跑可继续；绝不提前发布模型2。正式完成后重复执行只读。迁移内部标记由 `[BsonIgnoreExtraElements]` 忽略，保留供审计；本脚本不做跨任务清理。

恢复必须使用相同脚本版本，保持唯一离线操作者及停用状态。无法解释的状态漂移、身份错误、不同目标或未知统计须人工核对备份，不删检查点强行跳过。脚本不是跨集合事务；完成前不可重新开放任何旧/新处理器。按任务验收BSON类型、计数、游标、无待处理迁移页、空RetryBatch/无RetryBatchID、明细无LastRetryBatchID、父LeaseVersion与配置UpgradeLeaseVersion均Long0及配置轮次，再依发布手册启用新入口。模型2既有非零fence不可用此脚本回填为0；上线先确认所有配置写入者均加载fence逻辑。离线转换不会回滚已成功的远端卡。

## 菜单与权限配置

需在权限系统配置 `DevConfig` 权限点，并在用户管理后台菜单挂「研发配置」→ `/DevConfig/Index`。应用代码不自动写菜单库。
