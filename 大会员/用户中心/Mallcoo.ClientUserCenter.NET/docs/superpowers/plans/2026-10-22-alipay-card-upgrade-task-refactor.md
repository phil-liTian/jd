# 支付宝会员卡升级任务重构实施计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 将3.0升级3.1改成开始有限初始化、按源ID有界生成明细、TSP按明细ID幂等处理、可恢复统计和版本切换。

**Architecture:** 复用既有任务/明细集合和TSP SDK。任务专用Store组织强类型Mongo仓储操作，Service编排调用Store和公共卡迁移能力；MP只管理任务，不依赖Service实现。卡关系持久模板和补偿标记覆盖晚到旧卡。

**Tech Stack:** .NET 6、MongoDB.Driver、自定义Repository、Mc.HF.Staging.Client、HTTP RPC、jQuery/Bootstrap、xUnit。

## Global Constraints

- 设计依据 `docs/superpowers/specs/2026-10-22-alipay-card-upgrade-task-refactor-design.md`；用户2026-10-22已确认。
- 源表统一过滤 `MallID == task.MallID && SNSType == Mc.Mall.Enum.SNSType.AliPay && Status == Mc.Mall.Enum.Status.Normal`。
- 默认B=100，合法1～500，单次全部商場合计交付尝试不超过B；H=2×B，在途达到H不扫新源、不生成、不推送；低于H按完整批量，不按H减在途缩小。
- 未推送U严格大于B时只补推已有明细；发送失败到期项优先；退避和未归集凭据不能被重推绕过。
- Dequeue不做积压统计，不扫描全局锁，不逐卡Count。周期保持运行，恢复和统计独立限量。
- ProcessState使用既有枚举4/1/2/3，IsLocked表示交付；旧0/1/2/3显式转换，禁止直接强转。
- 不引入框架、Worker、MP→Service实现或反向ThirdPartAgentOnline→Service引用；保留配置保存和开卡入口放行修复。
- 使用单文档CAS、租约token和明细统计凭据，配置切换确认后才标记父任务完成。
- 固定历史SourceUpperID，Count是预估；完成后TotalCount=GeneratedCount；晚到旧卡独立Pending补偿。
- 所有新列表/查询有显式limit；Mongo索引和旧数据转换通过离线脚本，不在启动创建。
- 在当前既有支付宝功能分支实施；保留用户已有改动。独立协作者写入范围互斥；不推送或发布。

## 文件与接口边界

### 任务实体和Store（Task 1）

修改 `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCardUpgradeTask.cs` 和 `AliPayCardUpgradeDetail.cs`，新增同目录 `AliPayCardUpgradeStatistics.cs`。旧字段保留只供模型1读/离线转换，模型2逻辑只写新字段；TaskModelVersion默认1，新建任务由MP显式写2。所有统计使用long。

父任务增加：TaskModelVersion、IsActive、Initialized、TargetTemplateID、SourceUpperID、SourceBoundaryCaptured、SourceBatch（List<MallCardSNS>，最多500条）、ScanCursor、PushCursor、ScanCompleted、InitialTotalCount、GeneratedCount、PushedCount、ProcessedCount、SkippedCount、FailureAttemptCount、DispatchLease、LeaseExpiresAt、LeaseVersion、NextDispatchTime、NextMaintenanceTime、StatisticsBatch。

2026-10-23恢复补充：父RetryBatchID、RetryBatch（List<long>，最多200条不同明细ID），明细LastRetryBatchID；Config新增UpgradeLeaseVersion（long，新轮次0），同轮配置按父LeaseVersion fence拒绝较新holder之后的旧写。

明细增加：ProcessState默认NotProcess、IsLocked、TargetTemplateID、FirstDeliveredAt、DeliveryWaitExpiresAt、PushLease/ExpiresAt、ProcessLease/ExpiresAt、LeaseVersion、ReceiptSequence、NextRetryTime、AttemptCount、PushAttemptCount、LastPushError、Outcome、StatisticsPending、PendingStatistics。统计凭据每项有ID（明细ID:序号）、Sequence和Generated/Pushed/Success/Skipped/Fail/Retry/FailureAttempt增量；父批次有ID、Applied和一批凭据。

新增 `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPay/IAliPayCardUpgradeStore.cs`、`AliPayCardUpgradeStore.cs`（允许按统计/查询分partial文件）、`AliPayCardUpgradeSourceRepo.cs`。Store使用既有Repo，返回主库结果，不依赖Service模型。接口如下（实体全部在Mc.ClientUser.Entity.AliPay）：

```csharp
Task<List<AliPayCardUpgradeTask>> GetDispatchAsync(DateTime now, int limit);
Task<List<AliPayCardUpgradeTask>> GetMaintenanceAsync(DateTime now, int limit);
Task<AliPayCardUpgradeTask> GetTaskAsync(long id);
Task<AliPayCardUpgradeDetail> GetDetailAsync(long id);
Task<AliPayCardUpgradeTask> AcquireTaskAsync(long id, string token, DateTime now, DateTime expiresAt);
Task<AliPayCardUpgradeTask> AcquireCompensationRoundAsync(long id, string token, DateTime now, DateTime expiresAt);
Task<bool> RenewTaskAsync(long id, string token, DateTime now, DateTime expiresAt);
Task ReleaseTaskAsync(long id, string token, DateTime now);
Task<long> GetSourceUpperAsync(long mallId);
Task<bool> CaptureSourceBoundaryAsync(long taskId, string token, long upperId, DateTime now);
Task<long> CountSourceAsync(long mallId, long upperId);
Task<List<MallCardSNS>> GetSourcePageAsync(long mallId, long afterId, long upperId, int limit);
Task<bool> ReserveSourceBatchAsync(long taskId, string token, long afterId, List<MallCardSNS> page, DateTime now);
Task<bool> InitializeAsync(long taskId, string token, long upperId, long initialCount, string targetTemplateId, DateTime now);
Task<bool> SaveScanAsync(long taskId, string token, long oldCursor, long newCursor, bool completed, DateTime now);
Task<AliPayCardUpgradeBacklog> GetBacklogAsync(long taskId, int batchLimit, DateTime now);
Task<List<AliPayCardUpgradeDetail>> GetUnsentAsync(long taskId, DateTime now, int limit);
Task<AliPayCardUpgradeDetail> CreateDetailAsync(AliPayCardUpgradeTask task, MallCardSNS card, DateTime now);
Task<AliPayCardUpgradeDetail> AcquirePushAsync(long id, string token, DateTime now, DateTime expiresAt);
Task<bool> EnqueueSuccessAsync(AliPayCardUpgradeDetail detail, string token, DateTime now);
Task<bool> EnqueueFailAsync(AliPayCardUpgradeDetail detail, string token, string error, DateTime now);
Task<AliPayCardUpgradeDetail> DequeueAsync(long id, string token, DateTime now, DateTime expiresAt);
Task<AliPayCardUpgradeDetail> BeginAttemptAsync(long id, string token, DateTime now);
Task<bool> SettleAsync(AliPayCardUpgradeDetail detail, string token, string outcome, string error, DateTime now);
Task<bool> UnDequeueAsync(AliPayCardUpgradeDetail detail, string token, string error, DateTime nextRetryTime, DateTime now);
Task<int> RecoverAsync(long taskId, string token, DateTime now, int limit, Func<Task<bool>> canContinue);
Task<List<AliPayCardUpgradeDetail>> GetStatisticsAsync(long taskId, int limit);
Task<bool> PrepareStatisticsAsync(long taskId, string token, AliPayCardUpgradeStatisticsBatch batch, DateTime now);
Task<bool> ApplyStatisticsAsync(long taskId, string token, string batchId, DateTime now);
Task<bool> AcknowledgeStatisticsAsync(AliPayCardUpgradeStatisticsBatch batch, string token, int limit, DateTime now);
Task<bool> ClearStatisticsAsync(long taskId, string token, string batchId, DateTime now);
Task<bool> AdvancePushCursorAsync(long taskId, string token, int limit, DateTime now);
Task<bool> ReserveRetryBatchAsync(long taskId, string token, List<long> detailIds, DateTime now);
Task<bool> RetryReservedDetailAsync(long taskId, string token, long detailId, DateTime now);
Task<bool> ClearRetryBatchAsync(long taskId, string token, DateTime now);
Task<bool> HasPendingAsync(long taskId);
Task<bool> FinalizeTotalAsync(long taskId, string token, DateTime now);
Task<bool> SetTaskStatusAsync(long taskId, string token, int status, int step, string error, DateTime now);
Task<bool> SynchronizeConfigAsync(AliPayCardUpgradeTask task, int targetStatus, bool switchVersion, DateTime now);
```

Backlog字段：Unsent、InFlight（int，阈值截断）。Settle outcome仅Success/Skipped/Retry/Failed：Retry产生业务失败+重试凭据并回4/false，Failed回3/true；成功/跳过2/true。BeginAttempt在取得卡关系租约、准备执行OP后调用，计数不由单纯领取增加。UnDequeue用于暂停/卡忙释放，不消耗业务重试。投递成功和有效快速回调都能首次确认交付，但后来的发送结果不得回退状态；ReceiptSequence CAS避免丢凭据。

### 公共迁移（Task 4）

现有 `MallCardSNS` 增加AppliedTemplateID/RequiredTemplateID/SourceVersion/Pending、MigrationTaskID、卡更新token/期限/版本。新增Business的 `AliPayCardMigrationBusiness.cs`，面向Service提供：

```csharp
Task<ResponseModel> ExecuteAsync(long mallId, long userId, long snsId,
    string refId, string targetTemplateId, Func<Task> beforeRemote);
Task<ResponseModel> CompensateAsync(int limit);
```

返回Code=1成功（Message=Skipped表示源卡已删除），Code=2卡关系忙（释放明细，不消耗次数），其他失败。精确身份、共享卡租约、实时数据、绝对值CardUpdate；beforeRemote在真实远端执行前调用。晚到补偿使用既有MallCardSNSTask；可直接扩展消费者支付宝分支使其走公共迁移，不引入反向依赖。`AliPayProjectFormSynchronizer`新增 `PrepareUpgradeAsync(long mallId,long taskId,string templateId)`，只接受关联轮次状态12/20/21/22的30配置与唯一31目标，组包沿用SyncAsync，不能早切版本。

补偿执行AcquireCompensationRoundAsync取得同父DispatchLease，重新核对round/config/精确目标并在真实OP前续租检查，覆盖OP及本地确认后释放；运营取消须等待该父lease，不仅检查历史detail。

### TSP编排（Task 2，主代理）

重写 `source/Mc.ClientUser.Service/Mc.ClientUser.Service/TaskService/AliPayCardUpgradeTspService.cs`，新增任务专用Operations/Dispatcher接口使真实SDK和OP在测试中可替换。Controller默认100，Enqueue、Maintain、Compensate分别配置独立POST周期及预算，合法limit为1～500；Maintain仅恢复、统计和收尾，晚到Pending由新增 `/AliPayCardUpgrade/Compensate?limit=100` 补偿，必须配置第三个周期。所有方法只消费上述Store契约；父独占租约覆盖整批决策、持久化、统计及收尾，远端调用续租，旧token不写回。

初始化在Count前先父CAS持久SourceUpperID和SourceBoundaryCaptured=true，Count超时只重试固定上界。生成前先父CAS预留SourceBatch身份，新holder先恢复预留页；每页最多500条，可靠落明细后才推进连续游标并清除身份，非空不确认扫描结束或收尾。统计每轮最多100条明细、100份凭据；恢复旧Applied批次遇到更小limit时，每周期最多Ack当前limit份，保留Applied及batch直到全部确认，不重新Apply或提前Clear。离线脚本运行中任务置SourceBoundaryCaptured=true，未初始化置false，并显式初始化SourceBatch=[]。

生成明细先Insert取得自动ID，随后EnsureGenerated对seq0单文档CAS修复Generated凭据并置序号1；若中断，由SourceBatch预留页恢复或有限GetUnsent修复。推送领取/Dequeue均有seq0屏障，不宣称生成凭据与初次Insert同次原子提交。

Finish进入步骤5前必须成功按当前父LeaseVersion fence同步本轮配置30/20，同步失败不Prepare或进入步骤5。恢复已有步骤5先核对配置：本轮已31/30直接补齐父完成、不重Prepare；仍30/21等旧状态先成功同步30/20，再准备表单并继续切换。对应新增测试由最终验证者执行，本计划不代勾RED/GREEN。

离线新增基线：RetryBatch=[]/RetryBatchID=null、明细LastRetryBatchID=null、Config.UpgradeLeaseVersion=Long0；未知非空RetryBatch/批次ID/明细标记或非零/异常fence拒绝。配置fence读后变化和最终父发布前出现RetryBatch由CAS拒绝。Maintain有界恢复预留批次：RetryReservedDetailAsync按LastRetryBatchID同批幂等，归集后ClearRetryBatchAsync同次父CAS清batch并将22恢复20，helper重读sync，21保持暂停；非空批次阻止取消/最终总量/收尾。

### MP管理（Task 3）

修改 `source/Mc.ClientUser.MP/Mc.ClientUser.MP.Business/AliPay/AliPayCardUpgradeMpBusiness.cs`、`source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/DevConfigController.cs`、`Views/DevConfig/AliPayCardUpgradeDetail.cshtml`、`AliPayCardUpgradeListView.cshtml`。Add写模型2并关联Config.UpgradeTaskID；Start只准入/目标固定/改状态，初始化由限量周期执行。移除全量GenerateDetails；手动重试使用明细结果凭据，失败22恢复20、暂停21维持；取消检查本轮调度与执行租约并保留远端已更新事实。

## 2026-10-23勾选依据

本轮本地实现、回归及任务重构5站点Release构建已完成，含最终MP增量，文档冻结。勾选以当前源码、实际日志和最终复审为依据，汇总见[验证记录](../../alipay/3.1/07-升级任务重构验证记录.md)。初始RED不满足目标失败证据的条目保留未勾并记录原因；Store真实Mongo行为证据P2及Mongo/SDK/OP环境验收仍待，不因本地完成而勾选。

## Task 1: 任务模型、CAS仓储和可恢复统计

- [x] 在Service.Tests新增 `AliPay/AliPayCardUpgradeStoreTests.cs`，验证实体默认未处理4、旧数字转换、序列凭据、第一交付只记一次。通过Mongo强类型Filter/Update BSON渲染验证商场/平台/Normal/上下界及CAS更新，无外部Mongo网络；此证据不证明真实Mongo故障/竞态行为，仍须环境验收。
- [ ] 运行 `dotnet test source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj --no-restore --filter FullyQualifiedName~AliPayCardUpgradeStore --verbosity quiet -m:1`，确认缺少新接口/字段造成预期失败。
- [x] 实现实体、Store/SourceRepo和上述接口；Repo查询显式limit。统计Prepare→Apply→Ack→Clear恢复当前batch后再处理新batch；终态和凭据单文档CAS。
- [x] Store测试纳入主代理最新Service完整200/200及build9退出0/零错误；`/tmp/alipay-upgrade-task1-report.md`保留初始RED被上游编译阻断的说明，最终GREEN记入验证记录，不将初始失败改写为有效RED。
- [x] 独立评审该任务diff，已有 `/tmp/alipay-upgrade-task1-rereview.md`：原父租约封口P1及LastPushError失败优先排序P2静态闭环，仍保留1项生产Store真实Mongo行为证据P2待环境验收，不因200/200而清除该限制。

## Task 2: 有界调度、TSP明细回调及收尾

- [x] 新增Service.Tests `AliPay/AliPayCardUpgradeTspServiceTests.cs`，FakeStore/Operations/Dispatcher记录源查询、推送、更新调用。案例：B100/U150/C80只补推100；C199发送100；C200源查询和推送0；重复回调只执行一次；配置切换失败父任务不完成；统计批次重入只Apply一次。
- [ ] 跑 `dotnet test source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj --no-restore --filter FullyQualifiedName~AliPayCardUpgradeTspService --verbosity quiet -m:1` 确认RED。
- [x] 实现Enqueue先旧明细后有限源扫描、连续双游标、真实SDK逐项确认、未知结果保留恢复、回调先领取再执行业务、退避/最终失败、本地确认后向TSP响应；Maintain限量恢复和统计；收尾先成功sync本轮30/20 fence、准备表单、CAS步骤5、配置31/30成功确认、再父30；已有31/30直接补父完成。
- [x] 参数0/501失败；默认100；源查询为空才结束扫描，积压跳过不推进；初始化与Count只在周期有限阶段。
- [x] Service最新完整测试200/200通过（主代理build9后），保存实际测试及最终只读评审：`/tmp/alipay-upgrade-task2-test-report.md`、`/tmp/alipay-upgrade-task2-final-review.md`；R1/R2及Retry helper范围无新增生产P1/P2，复审与最新测试时间边界分别记入验证记录。

## Task 3: MP有限开始与运营进度

- [x] MP.WebSite.Tests新增 `AliPay/AliPayCardUpgradeStartTests.cs` 用注入任务操作测试开始不枚举源、恢复不改上界、重推22恢复/21保持、切换步骤拒绝控制。
- [ ] 运行 `dotnet test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/Mc.ClientUser.MP.WebSite.Tests.csproj --no-restore --filter FullyQualifiedName~AliPayCardUpgrade --verbosity quiet -m:1`确认RED。
- [x] 改开始/Add/重推/取消；详情显示预估/确定总数、生成/首次交付/处理/成功/跳过/失败、两个游标和更新时间。模型1只读提示迁移，不让新处理器消费旧状态。
- [x] MP最新测试38/38通过，交付报告 `/tmp/alipay-upgrade-task3-report.md`；Sartre冻结最终复审原4P1/2P2 remaining0。末次pager的Debug测试项目构建、重测及本轮Release结果分别记录。
- [x] 主代理完成MP完整Release快照：退出码0、0错误、耗时00:07:06.34；日志 `/tmp/alipay-upgrade-release-mp.log`，不证明Repo后续补丁已包含在该产物中。
- [x] 主代理在Service、TSP、SNS、Worker串行Release后完成最终MP增量Release确认最新Repo，session33713退出0；日志 `/tmp/alipay-upgrade-release-mp-final.log`已核对0错误、333个警告、耗时00:00:49.58。
- [x] 主代理完成末次pager的MP Debug测试项目重建0错误及重测38/38（失败0、跳过0）；日志更新时间2026-10-23 10:03:18及10:03:45（北京时间），路径与hash快照见验证记录。
- [x] 主代理独立Node VM加载实际MP JS并使用jQuery/HTTP替身验证分页5/5：正确mall/task、25份升级日志第二页、25份配置日志第二页及文档数header、独立页码、第一页不可前翻；未启动真实浏览器。

## Task 4: 明确模板路由、精确卡身份及晚到补偿

- [x] Service.Tests新增 `AliPay/AliPayCardMigrationTests.cs` 验证30准备31模板仍开旧模板、显式迁移只更新指定SNSID/RefID、已迁移卡日常更新不降版本、源注销跳过、忙租约不调用OP、持久Pending先于SNS消息；既有Form测试增加30升级准备表单准入。
- [ ] 跑 `dotnet test source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj --no-restore --filter 'FullyQualifiedName~AliPayCardMigration|FullyQualifiedName~AliPayProjectForm' --verbosity quiet -m:1`确认RED。
- [x] 按公共接口实施Business/ThirdPartAgentOnline、MallCardSNS实体仓储、关系写入及SNS消费者；实际模板依成功的开卡组包确认；卡关系租约token写回防旧结果；补偿有界且复用SNS队列。
- [x] Task4既有实现及此前外来轮次认领/退避修复已纳入build8后的Service198/198；交付报告 `/tmp/alipay-upgrade-task4-report.md`，受影响五站点已按实际路径核对。此为历史验证，不覆盖最新Applied=T/Required=null精确清理修复。
- [x] Lagrange修复已Applied=T但Required=null的低ID关系反复占额度问题，采用最小精确清理并补回归测试；补丁冻结且Lovelace静态复审关闭，主代理build9退出0/0错误，最新Service200/200（失败0、跳过0）已核验，不沿用build8的198/198认定新修复通过；真实Mongo/OP环境验收仍待。
- [x] 原Task4 review由Lovelace最终只读核对并冻结归档：`/tmp/alipay-upgrade-task4-rereview.md`最后补记原6项remaining0，原项P1/P2为0；复审未运行测试，不代替build9新GREEN或真实Mongo/OP验收。保留有效父lease互斥、失租后已发OP不可撤回与Applied事实保存的明确边界。

## Task 5: 兼容脚本、发布清单与全流程验证

- [x] 新增 `docs/alipay/3.1/scripts/alipay-upgrade-v2-migration.js`：显式商场/任务参数、dryRun默认true、分批读写、模型1终态只读、0→4/false、1→4/true、2→2/true、3→3/true，按真实明细重建游标/计数，未完成执行保守回待处理；停止旧调度/在途确认写在使用说明。
- [x] 更新 `docs/alipay/3.1/alipay-card-upgrade-indexes.md` 提供有界查询/租约/统计/唯一索引，Pending恢复索引带Status；更新升级改动说明和 `source/tests/README.md`。
- [x] 主代理串行取得Util100/100、最新Service200/200、MP38/38、Integration5/5；日志与各次时间边界记入 `docs/alipay/3.1/07-升级任务重构验证记录.md`。Util于2026-10-23重跑100/100；MP末次pager Debug重建后38/38已重测；Service为build9后最新结果，包含Task4最后补丁，200/200已覆盖旧198/198日志。
- [x] 主代理完成user.service HostWeb Release：session95272退出0，日志 `/tmp/alipay-upgrade-release-service.log`已核对0错误、443个警告、耗时00:05:00.74；主代理确认包含Task4最终Repo补丁。
- [x] 主代理完成ts-usercenter.service TSP Release：session83128退出0，日志 `/tmp/alipay-upgrade-release-tsp.log`已核对0错误、7个警告、耗时00:00:04.73。
- [x] 主代理完成userhangfire.service SNS Release：退出0，日志 `/tmp/alipay-upgrade-release-sns.log`已核对0错误、7个警告、耗时00:00:04.32。
- [x] 主代理完成syncopencard.task Worker Release：退出0，日志 `/tmp/alipay-upgrade-release-worker.log`已核对0错误、6个警告、耗时00:00:23.55。
- [x] 完成本轮任务重构5站点Release `user.mp / user.service / ts-usercenter.service / userhangfire.service / syncopencard.task`及最终MP增量确认，最新五站点均退出0/0错误；主代理日志hash与汇总 `/tmp/alipay-upgrade-final-release-evidence.json`已核对。user.api历史支付宝功能不属于当前未提交任务重构范围，完整3.0→3.1功能发布仍按原功能清单核对。
- [x] Service编排替身已覆盖推送确认前崩溃、重复回调、统计各阶段中断、配置切换后父更新失败；最新主Service完整200/200，记录实际结果及真实Mongo/SDK/OP限制。
- [x] Task1～5原任务范围diff独立评审已完成，原生产发现按对应复审记录静态闭环；Task1仍保留Store真实Mongo行为证据P2，Mongo/SDK/OP联调仍待环境验收，不笼统声明全部P1/P2归零。仅交付可审查代码和脚本，不执行线上迁移或发布，暂不commit/push。

## 2026-10-23 review修复验证补充

- [ ] 在隔离Mongo环境执行真实Store的seq0修复、SourceBatch预留及Prepare/Apply/部分Ack/Clear跨文档中断恢复，补齐Task1复审保留的行为证据P2；本地Filter/Update rendering和编排替身不代替该验收。
- [ ] 核对Config.UpgradeLeaseVersion long字段与所有配置写入fence；阻塞旧Pause配置写，推进新holder恢复/收尾后释放旧写，确认不能覆盖较新fence。
- [x] RetryBatch<=200先父CAS预留，逐条提交/响应中断后Maintain恢复同批且不重复Fail=-1，预算缩小时分周期；归集后才Clear，取消/收尾等待。
- [x] 现有补偿替身测试核对有效父lease期间Cancel不能开始（最新Service完整200/200），实际OP前续租/复核，确认Applied事实并释放；不回滚远端。
- [ ] 环境验证父续租失效且已发送OP长时间阻塞：远端不可撤回，后续Applied成功事实保留；取消不是远端回滚。
- [x] 单父45秒deadline耗尽不再启动新阶段；Recover异步查询后与每项写前检查token/lease及canContinue。
- [x] 本轮离线脚本实际41/41及输出已保存，不引用此前已绿代替新修复；本地回归与最新五Release按实际证据勾选，无有效RED及环境验收仍未勾。

## 计划自查

- 设计第1～7节由Task1/2/3覆盖；第8～9节由Task1/2覆盖；第10节由Task4覆盖；第11节由Task3覆盖；第12～13节由Task5及各任务测试覆盖。
- 实体/Store签名统一，模型2处理不读取旧Status/LockState；普通SNS消费者兼容新字段缺失。
- 用户当前批准设计和实现；子任务评审由协作者执行，主代理持续完成本地TSP关键路径，不额外等待执行方式选择。
