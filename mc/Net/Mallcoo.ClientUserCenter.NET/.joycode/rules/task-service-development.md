# 任务服务开发规范

## 概述

用户中心包含多个异步任务服务，由tsp调度平台配置化调度或Worker常驻运行。

## 服务列表

| 服务 | 项目 | 类型 | 职责 |
|------|------|------|------|
| ts-usercenter.service | Mc.ClientUser.TaskService.WebApi | WebApi (tsp调度) | 多种异步任务 |
| ts-usercenter-crmevent.service | Mc.ClientUser.CRMEventBusTaskService.WebApi | WebApi (tsp调度) | CRM事件处理 |
| syncopencard.task | Mc.ClientUser.TaskService.Worker | Worker Service | 异步开卡 |
| syncmember.task | Mc.ClientUser.SyncMemberService.Worker | Worker Service | CRM订阅触发 |
| userhangfire.service | Mc.ClientUser.MallCardSNSService.HostApi | WebApi | 会员卡同步任务 |

## ts-usercenter.service (TaskService.WebApi)

### 架构

- WebApi项目，Controllers中包含多个异步任务接口
- 由tsp调度平台定时调用
- 每个Controller对应一种任务类型

### Controller开发模式

```csharp
[Route("[controller]/[action]")]
[ApiController]
public class XxxTaskController : ControllerBase
{
    [HttpPost]
    public async Task<ResponseModel> Execute()
    {
        var result = new ResponseModel();
        try
        {
            // 1. 查询待处理任务
            var repo = RepositoryContainer.Resolve<XxxTaskRepo>();
            var tasks = repo.GetPendingTasks(batchSize: 100);
            
            // 2. 逐个处理
            foreach (var task in tasks)
            {
                try
                {
                    await ProcessTask(task);
                    repo.MarkCompleted(task.Id);
                }
                catch (Exception ex)
                {
                    repo.MarkFailed(task.Id, ex.Message);
                    // 记录日志，继续处理下一个
                }
            }
            
            result.Code = 1;
            result.Message = $"处理完成，共{tasks.Count}条";
        }
        catch (Exception ex)
        {
            result.Code = -1;
            result.Message = ex.Message;
        }
        return result;
    }
}
```

### 关键约定

1. 每个任务接口幂等(可重复调用)
2. 批量处理时单条失败不影响其他
3. 任务状态更新在处理完成后立即执行
4. 必须记录处理日志

## ts-usercenter-crmevent.service (CRMEventBusTaskService.WebApi)

### 职责

处理CRM推送的RabbitMQ事件(CRMEventBusTask表)，根据BusinessType区分业务场景。

### Controller模式

```csharp
[Route("[controller]/[action]")]
[ApiController]
public class XxxEventController : ControllerBase
{
    [HttpPost]
    public ResponseModel Execute()
    {
        // 1. 查询CRMEventBusTask表中对应BusinessType的待处理记录
        // 2. 解析事件数据
        // 3. 执行对应业务逻辑
        // 4. 更新任务状态
    }
}
```

### BusinessType分类

不同的Controller处理不同的BusinessType:
- 会员信息变更
- 积分变更
- 等级变更
- 绑定/解绑事件
- 等

## syncopencard.task (TaskService.Worker)

### 职责

处理AddMember表中的异步开卡记录，与CRM系统交互完成开卡。

### 工作流程

```
1. user.service PostMallCard接口创建User记录
2. 同时插入AddMember表(Status=待处理)
3. syncopencard.task轮询AddMember表
4. 调用CRM系统创建会员
5. 更新AddMember状态和MallCard信息
```

### Worker Service模式

```csharp
public class OpenCardWorker : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingCards();
            }
            catch (Exception ex)
            {
                // 记录日志
            }
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}
```

## syncmember.task (SyncMemberService.Worker)

### 职责

触发CRM2.0和CRM3.0的会员订阅同步。

### Worker模式

与syncopencard.task类似的BackgroundService模式。

## userhangfire.service (MallCardSNSService.HostApi)

### 职责

处理两类任务表:

1. **MallCardUpdateTask** - CRM→用户中心 会员信息同步
   - 从CRM拉取会员信息、积分等
   - 更新到用户中心本地数据

2. **MallCardSNSTask** - 用户中心→第三方平台 会员推送
   - 当用户中心会员变更(等级、积分等)
   - 推送通知到已绑定的第三方平台

## 新增任务开发流程

### 1. 定义任务表实体

```csharp
public class NewTaskEntity
{
    public long Id { get; set; }
    public long MallId { get; set; }
    public int Status { get; set; }        // 0=待处理, 1=处理中, 2=成功, 3=失败
    public int RetryCount { get; set; }
    public string ErrorMessage { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime? ProcessTime { get; set; }
}
```

### 2. 创建Repository

```csharp
public class NewTaskRepo : ClientUserBaseRepository_Mongo<NewTaskEntity, long>
{
    public List<NewTaskEntity> GetPendingTasks(int batchSize)
    {
        var filter = Filter.Eq(x => x.Status, 0)
                   & Filter.Lt(x => x.RetryCount, 5);
        var sort = Sort.Ascending(x => x.CreateTime);
        return FindList(filter, sort, batchSize);
    }

    public void MarkProcessing(long id)
    {
        var filter = Filter.Eq(x => x.Id, id);
        var update = Update.Set(x => x.Status, 1)
                          .Set(x => x.ProcessTime, DateTime.Now);
        UpdateOne(filter, update);
    }

    public void MarkCompleted(long id)
    {
        var filter = Filter.Eq(x => x.Id, id);
        var update = Update.Set(x => x.Status, 2);
        UpdateOne(filter, update);
    }

    public void MarkFailed(long id, string error)
    {
        var filter = Filter.Eq(x => x.Id, id);
        var update = Update.Set(x => x.Status, 3)
                          .Set(x => x.ErrorMessage, error)
                          .Inc(x => x.RetryCount, 1);
        UpdateOne(filter, update);
    }
}
```

### 3. 创建Controller (tsp调度型)

```csharp
[Route("[controller]/[action]")]
[ApiController]
public class NewTaskController : ControllerBase
{
    [HttpPost]
    public ResponseModel Execute()
    {
        var result = new ResponseModel();
        var repo = RepositoryContainer.Resolve<NewTaskRepo>();
        var tasks = repo.GetPendingTasks(100);
        
        int successCount = 0, failCount = 0;
        foreach (var task in tasks)
        {
            repo.MarkProcessing(task.Id);
            try
            {
                // 执行业务逻辑
                ProcessTask(task);
                repo.MarkCompleted(task.Id);
                successCount++;
            }
            catch (Exception ex)
            {
                repo.MarkFailed(task.Id, ex.Message);
                failCount++;
            }
        }
        
        result.Code = 1;
        result.Message = $"处理完成: 成功{successCount}, 失败{failCount}";
        return result;
    }
}
```

## 任务开发注意事项

支付宝3.1 H5首次注册不能只修已有会员入口：`PostMallCard` 仅入队 AddMember，本地开卡成功及 CRM2/CRM3 新增会员回调产生的 MallCardSNSTask 均须保留 H5 意图。使用专用 `AliPayH5OpenID`（缺失/null为普通同步）和原 AuthToken，不改变公共 Act=2、OpenID、SNSType；消费者透传后仅支付宝分支核验生效版本、卡关系及当前 UID 绑定并转新增。普通同步和组件 SPI 不补标记。发布先更新 `userhangfire` 消费端，再更新 `syncopencard`、`ts-usercenter-crmevent` 等生产端；详见 `docs/alipay/3.1/06-3.1升级改动说明.md` 的 H5 兼容段。

生效 31 的支付宝解绑及 `MallCardSNSTask.Act=3` 消费只处理创建时间严格早于任务的正常关系，Primary 读并沿用 UID 保护和已有卡身份条件；同毫秒或后来登记的关系保守跳过。以现有 MallCardSNSID/RefID 固定 CardDelete 目标，远端发送前复核精确关系，不再次按用户选当前卡，不因删卡而重建关系。身份失效的任务跳过，无精确目标的直接删卡失败；3.0 和公共任务投递保持原流程。普通 SNS 的所有 Act=3 任务透传创建时间到可空通知字段 AliPayDeleteTaskCreateTime，支付宝观察者在平台克隆请求内筛选并固定目标；无候选只跳过支付宝分支，继续其他平台广播，不改通用任务卡号或提前结束整个任务。该字段不进入数据库实体。任务日志保留 TaskID/时间，发送日志保留目标/out_serial_no，详细边界见支付宝改动说明。

绑定删卡请求同样透传任务创建时间。单项目 Business 与 Observer 发送前在同 MallID 检查同 BizCardNo 的正常领卡记录，其 AliPayLastOpenAcceptedAt 不早于任务时间且同 MallID/UserID/UID 的绑定正常时，只标删精确旧关系，不远端删卡；保留新关系与迁移证据。单项目绑定任务成功后只清选中的旧 ID，真实远端删除的组内关系由 UNBUND 清理。SPI 接受时间由成功前 CAS、majority、$max 保存；缺时间历史及无任务时间的直接删除不启用同卡保护，重领后新建的真实删除任务仍执行。此保护不提供远端互斥或通知乱序保证。

集团3.1两处删卡消费者使用同一商户/ISV/UID的Redis锁和全组可信领卡接受记录；缺原任务时间拒绝。当前用户重新领取同卡时保留复用的SNS，换用户时只退役精确旧关系，绑定任务成功后的调用方不再重复清理。普通同步、H5 CardOpen和假卡号回写也使用共享锁并固定OP商户；无H5 Token的Act=1不得触发CardOpen。不修改公共绑定和任务投递。启用集团前先更新实际执行这些代码的userhangfire、syncopencard及其他绑定/同步消费宿主，核对所有实例共用Cache_ClientUser及Cache_ClientUser_DB，再开放新入口；完整发布范围见集团实施说明。集团存量升级/补偿/回滚协调未纳入第一阶段，混合版本或迁移中拒绝，不能仅靠本锁宣称支持存量升级。

会员重新实施由`POST /MemberReimplementation/Execute?batchSize=100`周期执行，单批1～100，建议TSP每5秒且并发1。MP和消费者当前不限制执行时间；每次退出调用前检查40秒协作预算和租约，清理批次受事务fence保护。进程中断后租约过期可恢复，失败需人工排查，不无限自动重试。每项操作清理完成后调用现有`UserAuthService.LoginOut`遍历全项目用户；异常和失败返回均计数，完成但退出有失败使用单独状态。详见`docs/member-reimplementation.md`。

独立支付宝补偿入队和已入队消费按当前TaskID/MallCardSNSID唯一索引，附加商场/用户/RefID/目标校验，从Primary读取原升级明细；失败或人工跳过不自动执行，Processing暂缓，远端发送前再复查。扫描按既有limit限量并退避5分钟，消费者仅确认被阻止的旧队列条目，保留迁移证据；人工重推恢复NotProcess后才释放，普通状态自动跳过仍保持补偿能力。此路径同时涉及`ts-usercenter.service`及`userhangfire.service`。

支付宝升级明细执行在本地会员卡复查确认缺失、身份不匹配或正常卡号为空，以及本次OP原始响应明确`40004/CARD_NOT_EXIT`时，通过`AliPayCardUpdateResult.IsPermanentFailure`直接以`Failed`结算。先登记一次真实本地/远端尝试，沿用失败回执、Maintain统计及父任务22收尾，保留原错误和迁移/补偿证据供人工跳过或重推。未知状态、查询异常、网络/无响应及仅错误文字仍按原策略重试；普通卡更新和回滚保持原流程。现有待重试明细在下一次正常执行复核后转失败，不按历史错误日志批量修改记录。

人工跳过升级失败明细沿用Maintain归集，回执`Fail=-1/Skipped=1`不改变成功/已处理数。确认回执前，按明细人工历史的稳定LogID幂等补写项目升级日志，再复核父租约；日志失败保留回执和已应用批次，禁止因FailCount已降为0提前切版本。21/22保持暂停/失败，不自动恢复。回滚的原失败缺卡判定通过`WasUpgradeFailed`兼容人工历史中处置前的失败，仍核验当前卡和迁移/补偿/远端证据，不能把人工跳过作为无需回滚依据。

支付宝升级失败回滚使用`POST /AliPayCardUpgrade/Rollback?limit=100`独立周期，由`AliPayCardRollbackTspService`领取明细，再由`AliPayCardRollbackExecutor`直接调用现有OP CardUpdate；不创建MallCardSNSTask。limit范围1～500，全商场共享扫描/处理额度，45秒为协作式工作预算。父DispatchLease与卡更新租约分别保护轮次和精确关系；40执行、41人工重试、42完成后有限检查晚到卡。启用调度前须完成`docs/alipay/3.1/12-升级失败回滚设计与实现.md`列出的待修与联调验收。

历史升级任务缺少新增回滚字段时，由兼容CAS在正常预留/处理阶段初始化，不能以CLR默认值推断BSON字段存在，也不能覆盖已有预留批次。扫描页预留失败必须记录RollbackLastError并返回周期失败，避免周期持续执行而进度静默停留0/0。

所有指定3.1目标的迁移发送都须先持卡租约保存目标/pending/补偿时间，未传轮次时允许0但不能省略意图；回滚候选和残留核对兼容目标匹配的轮次0关系。升级明细的`AttemptCount`包含本地校验失败，不能视为远端调用次数。新生成明细写入可空`RemoteAttemptCount=0`，进入远端调用前的租约CAS时递增；历史缺失/null保持未知，禁止补零。明确零次且没有迁移、补偿或回滚尝试痕迹的卡记回滚跳过。当前OP原始改卡响应明确`code=40004/sub_code=CARD_NOT_EXIT`时，持卡租约按原快照CAS清理迁移字段及实际模板记录，确认成功才记“卡不存在，无需回滚”；错误文案、超时、缺响应及CAS失败均不能代替该确认。跳过计入独立回滚统计，不改原升级失败记录。

原升级`ProcessState=Fail/Outcome=Failed`、非回滚专用明细且本轮目标匹配时，若当前本地会员卡确实不存在，远端次数未知或零，来源未知或30、实际模板空或合法3.0且没有迁移/补偿字段，按缺卡业务规则自动记回滚跳过。允许已有本地回滚尝试；身份不匹配不算缺卡，明确远端尝试或3.1/迁移迹象仍失败。持卡租约调用父检查回调并复核配置、完整卡快照与本地卡仍不存在后保存结果，不把历史缺字段补零、不调用OP或清理未知模板。已有41任务通过页面重试回滚进入40，周期按此规则正常收尾，不依赖本地脚本。

1. **幂等性**: 任务接口必须支持重复调用
2. **批量限制**: 每次处理设置合理的批量大小(通常100-500)
3. **重试机制**: 失败任务设置最大重试次数(通常3-5次)
4. **状态机**: Status严格按照 待处理→处理中→成功/失败 流转
5. **超时处理**: 长时间处于"处理中"的任务需要有超时重置机制
6. **日志**: 每条任务处理结果必须记录日志
7. **告警**: 失败率异常时需要触发告警
8. **不阻塞**: 单条任务处理异常不能影响批次中其他任务
