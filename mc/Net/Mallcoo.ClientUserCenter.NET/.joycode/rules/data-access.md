# 数据库与数据访问规范

## 主存储: MongoDB

### 连接配置

```
ConfigurationManager.AppSettings["MongoDB_UserCenter"]  // 主库
ConfigurationManager.AppSettings["MongoDB_Consume"]     // 消费库
ConfigurationManager.AppSettings["MongoDB_MallSP"]      // 商场库
```

### Repository基类

| 基类 | 连接数据库 | 用途 |
|------|-----------|------|
| `ClientUserBaseRepository_Mongo<TEntity, TKey>` | SP_UserCenter | 用户中心主库 |
| `ClientUserConsumeBaseRepository_Mongo<TEntity, TKey>` | Consume | 消费库 |
| `MallSPBaseRepository_Mongo<TEntity, TKey>` | MallSP | 商场库 |

所有Repository继承自 `MallCoo.Framework.MongoDB.MongoBaseRepository<TEntity, TKey>`。

### Repository实现规范

```csharp
public class UserRepo : ClientUserBaseRepository_Mongo<UserEntity, long>
{
    public UserEntity GetByMobile(string mobile, long mallId)
    {
        var filter = Filter.Eq(x => x.Mobile, mobile)
                   & Filter.Eq(x => x.MallId, mallId)
                   & Filter.Eq(x => x.Status, 1);
        return FindOne(filter);
    }

    public List<UserEntity> GetPageList(int pageIndex, int pageSize, 
        FilterDefinition<UserEntity> filter, out long totalCount)
    {
        var sort = Sort.Descending(x => x.CreateTime);
        return FindPageList(filter, sort, pageIndex, pageSize, out totalCount);
    }

    public bool UpdateUserInfo(long userId, string name, string mobile)
    {
        var filter = Filter.Eq(x => x.Id, userId);
        var update = Update.Set(x => x.Name, name)
                          .Set(x => x.Mobile, mobile)
                          .Set(x => x.UpdateTime, DateTime.Now);
        return UpdateOne(filter, update);
    }
}
```

### 关键约定

1. **Filter**: 使用强类型 `Filter.Eq()`, `Filter.Gt()`, `Filter.In()` 等，不使用字符串
2. **Sort**: 使用 `Sort.Descending()`, `Sort.Ascending()`
3. **Update**: 使用 `Update.Set()`, `Update.Inc()`, `Update.Push()` 等
4. **ID生成**: 使用 `MongoSequence` 自增ID
5. **分页**: 使用 `FindPageList(filter, sort, pageIndex, pageSize, out totalCount)`
6. **不使用Entity Framework Core或Dapper**

### Repository自动注册

通过 `RepositoryContainerExtensions.AddRepositoryContainer()` 扫描程序集，自动注册后缀为以下的类:
- `Rep`, `Repo`, `RepoV2`, `RepoAsync`
- `Repo_ES`, `Repository`, `RepositoryAsync`
- `Reader`, `ReaderAsync`

所有Repository注册为 **Singleton**。

### Repository获取

```csharp
var userRepo = RepositoryContainer.Resolve<UserRepo>();
```

## 搜索: Elasticsearch

### 连接配置

```
ConfigurationManager.AppSettings["ESDB_MP"]  // ES连接字符串
```

### ES Repository基类

```csharp
public class ClientUserBaseRepository_ES<TEntity, TKey> 
    : NESTReaderRepositoryAsync<TEntity, TKey>
```

继承自 `NEST.Repository.NESTReaderRepositoryAsync`。

### ES Repository规范

```csharp
public class UserRepo_ES : ClientUserBaseRepository_ES<UserEntity_ES, long>
{
    public async Task<ISearchResponse<UserEntity_ES>> SearchUsers(
        string keyword, long mallId, int pageIndex, int pageSize)
    {
        var searchDescriptor = new SearchDescriptor<UserEntity_ES>()
            .Query(q => q.Bool(b => b
                .Must(
                    m => m.Term(t => t.Field(f => f.MallId).Value(mallId)),
                    m => m.MultiMatch(mm => mm
                        .Fields(f => f.Field(ff => ff.Name).Field(ff => ff.Mobile))
                        .Query(keyword))
                )))
            .From((pageIndex - 1) * pageSize)
            .Size(pageSize)
            .Sort(s => s.Descending(d => d.CreateTime));
        
        return await SearchAsync(searchDescriptor);
    }
}
```

### 关键约定

1. ES Repository注册为 **Scoped**
2. 主要用于MP后台的搜索查询(读操作)
3. 不通过ES写入数据
4. 使用NEST强类型查询DSL

## 缓存: Redis

### 连接配置

```
ConfigurationManager.AppSettings["Cache_ClientUser"]  // Redis连接字符串
```

### 缓存基类

```csharp
public class CacheBase
{
    protected static RedisCacheClient CacheClient { get; }
    // 序列化方式: MsgPack
}
```

### 缓存实现规范

```csharp
public class UserTokenCache : CacheBase
{
    private static string GetKey(string token) => $"UC:UserToken:{token}";

    public static UserTokenInfo Get(string token)
    {
        return CacheClient.Get<UserTokenInfo>(GetKey(token));
    }

    public static void Set(string token, UserTokenInfo info, TimeSpan expiry)
    {
        CacheClient.Set(GetKey(token), info, expiry);
    }

    public static void Remove(string token)
    {
        CacheClient.Remove(GetKey(token));
    }
}
```

### 关键约定

1. Key命名: `{业务前缀}:{功能}:{标识}` (如 `UC:UserToken:xxx`)
2. 序列化: MsgPack (`Raven.Serializer.SerializerType.MsgPackCli`)
3. 缓存类使用静态方法
4. 过期时间由调用方指定

### 风控中心专用Redis

风控中心使用独立的 Redis 配置（`Cache_RiskCenter` / `Cache_RiskCenter_DB`），与业务缓存 `Cache_ClientUser` 分离：

```csharp
// 风控中心Redis缓存（位于 Mc.ClientUser.API.Business/Cache/）
public class RiskCenterCacheBase : RedisCacheClient
{
    // 读 Cache_RiskCenter / Cache_RiskCenter_DB 配置
}

public class RiskCenterCacheHelper : RiskCenterCacheBase
{
    public Task<TimeSpan?> GetKeyTimeToLiveAsync(string key);
}

// WebApi项目中调用的封装类
public class RiskCenterCache
{
    // Key格式: riskcenter:bizlock:user_{mallId}_{mobile}
    // TTL: 10分钟
    public Task<bool> SetAsync(long mallId, string mobile, RiskContext context);
    public Task<RiskContext> GetAsync(long mallId, string mobile);
    public Task<bool> RemoveAsync(long mallId, string mobile);
}
```

**关键约定：**
1. Key 格式：`riskcenter:bizlock:user_{mallId}_{mobile}`（必须含 mallId，与Java一致）
2. TTL：10分钟；已有key时读取剩余TTL复用（不续期，与Java `bucket.remainTimeToLive()` 一致）
3. **序列化方式：JSON string**（`Newtonsoft.Json.JsonConvert`），不用 MsgPack（因 `RiskContext` 含 `Dictionary<string,int>` 复杂对象，MsgPack 序列化会失败）
4. `verifyModeDic` 合并逻辑：已有context时，保留旧的其他scene的verifyMode，不覆盖
5. `RiskContext` 定义在 `Mc.ClientUser.API.ContractModel.RiskCenter.Model`（跨项目共享）

## 消息队列: RabbitMQ

### 连接配置

```
ConfigurationManager.AppSettings["RabbitMQ_Data"]  // RabbitMQ连接字符串
```

### 发送消息

```csharp
MQClient.Instance.Publish(
    exchange: "event_exchange",
    routingKey: "routing.key",
    message: messageObject
);
```

### 关键约定

1. 使用 `Raven.Message.RabbitMQ` 库
2. 序列化: Newtonsoft.Json
3. Exchange: `event_exchange` (topic类型)
4. 单例模式: `MQClient.Instance`

### 风控中心专用MQ

风控中心使用独立的 Exchange `mbp.riskcenter.topic`，通过 `MQClientRiskCenter` 单例发布：

```csharp
// 风控中心MQ发布（独立客户端，不与 MQClientTopic 共用连接）
RiskCenterMQPublisher.Publish(payload);
// 实际调用: MQClientRiskCenter.Instance.mqClient.Publish<string>(
//     JsonConvert.SerializeObject(payload, NullValueHandling.Ignore),
//     "mbp.riskcenter.RISK_DISPOSAL_RESULT",
//     "mbp.riskcenter.topic")
```

**关键约定：**
1. Exchange 必须在 `MQClientRiskCenter` 构造函数中预先注册（`Raven.Message.RabbitMQ` 要求）
2. RoutingKey 固定为 `mbp.riskcenter.RISK_DISPOSAL_RESULT`
3. 序列化使用 `NullValueHandling.Ignore`（null字段不序列化）
4. 异常 `catch { Console.WriteLine(ex); }` 吞掉，不影响主业务
5. MQ payload 包含字段：`BusinessId`、`Category`(BLOCKED/VERIFY/ALLOWED)、`Method`、`LossAmount`、`DispositionTime`、`VerificationResult`(PASS/FAIL)

## 重要数据表(MongoDB Collection)

支付宝3.1返回/发送的会员等级名称通过 `MemberCardConfigRepo.GetNormalTitleAsync` 从Primary读取：同时限定本次MallID、会员 `CardTypeID` 和正常状态，只投影 `Title`。`MallCard.CardTitle` 是可能过期的冗余字段，不作为3.1真实卡名称来源；缺失或空名称不回退默认等级。尚无真实卡时才查询本商场正常默认等级，同样使用Primary。SPI、H5及目标31的改卡/迁移/回写共用规则，不回填存量卡，详见开卡文档§4.2。

`MemberReimplementationTask`保存会员重新实施上界、阶段、计数、用户游标、租约和操作历史；Guid字符串主键，`MallID`唯一部分索引`Active:true`保证同项目互斥。清理表与任务通过同一client/session事务提交变更与进度，Snapshot/Primary/majority，不支持事务时失败停止；失败状态单独CAS更新，不能用旧快照覆盖可能已提交的清理进度。用户表使用现有`UserRepo`的`MongoDB_UserCenter_Consume`连接，按MallID及ID游标全状态限量读取ID/Token，退出Token不落任务或日志。数据范围及索引见`docs/member-reimplementation.md`。

支付宝失败明细人工跳过在现有`AliPayCardUpgradeDetail.ManualOperations`保存操作ID、预分配日志ID、回执ID、服务器身份、时间、原因、前后状态和原错误。使用同一MongoDB client/session的事务，将父token/LeaseVersion/状态/阶段/批次CAS与`ManualOperationRevision`真实递增、配置fence CAS、明细状态/历史/统计回执CAS一起提交；Snapshot读取、Primary、majority提交。任何CAS失配均抛出事务内错误并整体回滚，驱动事务重试保留同一操作及日志ID；不吞驱动瞬态异常，也不回退到独立更新。目标MongoDB必须支持事务；不引入新集合。历史缺少Revision通过`$inc`初始化，零回执/租约版本显式兼容缺字段，空历史与回执兼容缺失/null/空数组。

人工跳过沿用`ProcessState.Success/Outcome=Skipped`，回执仅`Fail=-1/Skipped=1`，已处理和成功数不变。首版只允许无历史的失败明细；CAS保证重复请求不覆盖已有历史，不改原错误、远端次数、模板及迁移/补偿/回滚证据。Maintain先以人工历史稳定LogID对现有`AliPayCardUpgradeLog`做majority `$setOnInsert`幂等upsert，成功并复核父租约后才pull对应回执。日志失败保留回执和批次供后续恢复；日志ID冲突不得覆盖已有记录。该事务模式用于人工跳过及3.1项目模板ID手工关联，既有其他升级流程仍按原协调规则处理。

`DevConfigAccount` 保存研发工具普通账号授权，`ID` 直接使用既有 MP 用户 ID（实现 `IEntity<long>`，不使用自增序列）。账号名称为快照，工具授权绑定 ID，账号改名或名称复用不会转移普通授权。集合保存工具列表、启用状态、Revision、添加人及时间，Changes 嵌入前后工具和状态、操作人及时间。配置管理员不写入该集合。

研发授权读取必须使用 Primary，写入使用 majority；新增通过唯一 `_id` 拒绝重复，修改以 ID + Revision CAS，在一次 MongoDB 更新中写工具和状态、递增 Revision 并 Push 历史，避免权限与记录分离。列表投影排除 Changes，并多读一条判断下一页。详情读取历史；新增集合无需额外索引即可使用主键授权查询。

支付宝生效模板查询先从主库读取 `AliPayCRMConfig.CardVersion`。无配置、字段缺失/0或30时，按卡样ID读取 `CardVersion` 为30或缺失、`IsDeleted` 为false或缺失的等级模板；只有31才读取项目模板，项目模板缺失时不回落旧等级模板。`UpgradeStatus` 和已存在的项目模板均不能替代生效版本。升级准备中的模板保存、后台展示与检查使用 `GetAliPayProjectTemplateAsync`，独立于生效模板查询。

支付宝升级失败回滚在现有`AliPayCardUpgradeTask`、`AliPayCardUpgradeDetail`保存独立Rollback字段和结果，不增加新集合，不覆盖原升级计数或回执。卡回退使用精确MallID/UserID/SNSID/RefID、卡租约及原Applied/迁移快照CAS；仅远端改卡成功且本地确认成功才写成功，不以本地改模板模拟降级。历史BSON缺少新增字段时，零游标/零状态/零尝试数CAS显式允许字段缺失，空预留兼容缺失/null/空数组，租约上限比较兼容未初始化字段；非零游标、已有预留与更高租约版本仍严格保护。取消清理的迁移证据保留及重加互斥尚待完善，见回滚设计文档的上线前待办。

支付宝 3.1 图片上传事实直接保存在 `AliPayCRMConfig`：背景图和商场 Logo 各有 `Uploaded*ImageUrl/Id/Hash/Time`。URL 保留猫酷来源，Hash 为内容 SHA256；字段是最近一次成功上传快照，独立于正式背景 `UnifiedBackgroundImage`。预上传按 ID、商场、版本、升级状态、修改时间及已读取的上传 ID 做 CAS，仅更新上传字段与修改时间，不修改正式配置或升级任务状态。

支付宝 3.1 开卡 SPI 的首次请求、已有会员及有效幂等重试统一直接调用既有 `UserBusniess.BindUserAndUserSNSInfo`，以本次 UID 传入既有 `notDelOpenID` 参数保护当前卡，不修改公共方法及其关联维护、绑定事件、Token 清理和第三方卡任务投递；SPI 不提供 3.0 开卡 AuthToken，但任务先执行删卡再校验开卡 Token，冲突时仍可能删除旧卡及清理支付宝授权商场组关联。新会员必填校验在绑定之前，后续开卡失败不回滚已完成的绑定。不得以商场、用户、渠道下存在任意 UID 代替本次 UID 的绑定。已有记录先核对原 OpenID 及可读取原用户的项目；原用户有效且手机号相同保留原领卡记录；从 Primary 确认正常本地卡缺失且无同商场/用户/手机号的正常 Processing AddMember 时，重新校验模板、必填、黑名单并调用公共 PostMallCard，历史 Success 任务不阻止恢复。缺卡且假卡已回写时，在提交前按记录身份、RefID、UpdateTime、接受时间快照 CAS、majority 清除 ExternalCardRewritten；处理中重试同样清理历史标记，不重复提交。保持原归属、RefID、CreateTime、IsNewMember 和接受时间，成功再由既有 $max 确认；详见开卡文档§5.2。原用户不存在、已删除、已注销或相同支付宝 UID 更换手机号时参照 3.0 按本次手机号查找或创建用户，校验当前模板、黑名单、目标用户/会员卡冻结及新会员必填后绑定并开卡，不恢复原用户或修改旧手机号；当前手机号对应的未删除用户若已注销则直接拒绝。沿用同 MallID+SNSType+MsgID 的唯一领卡记录，以原身份、RefID、UpdateTime、接受时间快照 CAS、majority 更新 UserID/RefID/IsNewMember，UserID_Bac 保留首次归属，重置 ExternalCardRewritten 和接受时间；CAS 失败复核当前记录，不返回旧手机号用户结果。成功时间保存后清理同 MallID、同 UID、同 BizCardNo、其他用户且创建早于接受时间的正常本地 MallCardSNS；不远端删同号卡、不删除当前 UserSNSInfo，不跨 MallID；有效重试继续清理，允许中断后恢复。返回成功前从 Primary 确认本次 UID 的正常关联。

生效 31 时，第三方绑定/解绑及普通 SNS 删卡消费从 Primary 选择 `CreateTime` 严格早于任务的正常关系，保留 UID 保护及已有精确身份约束，任务创建后的关系与同毫秒关系保守跳过。沿用现有 `MallCardSNSID/RefID` 固定目标，发送前复核并直接组包精确卡号，身份失效不得改选当前卡或修复关系；无目标的直接 3.1 删卡请求失败，原关系失效的任务跳过。UNBUND 清理生效 31 的绑定前按授权商场组、用户及 UID 检查正常卡；有其它卡则保留，正常卡的 OpenID 缺失视为 UID 未知并保守保留，无卡以绑定身份及更新时间快照更新。普通 SNS 任务仅在通知契约透传可空 AliPayDeleteTaskCreateTime，支付宝观察者在独立克隆请求内选卡，无候选仍继续其他平台广播。保留旧关系迁移/租约证据，不修改公共投递及 3.0 业务流程；时间边界及跨文档/远端并发限制见 `docs/alipay/3.1/06-3.1升级改动说明.md`。

3.1 SPI 在返回成功前核对同 MallID、记录 UserID、记录 OpenID 对应的正常支付宝 UserSNSInfo，并以记录 ID/MallID/UserID/MsgID/OpenID/正常状态 CAS、majority 写入 MallCardDistributeRecord.AliPayLastOpenAcceptedAt；使用 $max 保证时间不倒退，保存失败不返回成功，首次成功及有效重试均记录；同手机号重试不改变原 RefID，换手机号按上述归属更新。单项目两处旧卡删除入口直接使用相同逻辑：任务时间已知、同 MallID 正常领卡记录 MsgID 等于旧关系 RefID、接受时间不早于任务且记录 UID 绑定有效时，仅按精确旧 SNSID 标删本地关系，不调用 CardDelete、不清本次绑定。单项目绑定任务成功后也只清精确旧 ID，真实远端删除的组内关系由既有 UNBUND 通知清理。其它 MallID 同号不据此认定同商户；历史记录无接受时间不补写保护，重领后创建的真实删除任务仍执行。

集团3.1范围由正常已激活集团授权的 MallInfos 确定，逐商场验证相同商户/ISV/项目模板、生效31及无在途升级，最多100商场、每批4个验证。会员复用取授权范围、ProjectConfig/User.ProjectType 与会员池的交集，不以 GroupID 或相同模板代替授权。MallCardDistributeRecord 增加可空 AliPayAuthAppID/AliPayISVAppID/AliPayTemplateID，MallCardSNS 增加可空前两项；接受时间 CAS 同时保存身份，不补写历史接受时间。通知使用消费库索引 `{SNSType:1,MsgID:1,OpenID:1,Status:1}` 限量读取101条后筛身份；正常SNS及领卡记录的原唯一索引仍是上线前置，见索引清单。

集团卡共用现有 CacheBase 的 `UC:AliPayGroupCard:{ISV}:{Auth}:{UID}:lock`，2分钟租期、每20秒续租，同调用链同key可重入；关键写入和远端前复核，失锁或续租异常返回重试。SPI成功接受、H5重领、SNS恢复、普通改卡与回写、两处删卡和通知共用锁；公共绑定和已发出的远端请求不构成原子事务。所有宿主必须共享 Cache_ClientUser/Cache_ClientUser_DB。历史卡身份空值只可在已验证授权、模板及必要远端查询后兼容，不能凭同号跨商户。

首次取锁返回false使用专用`AliPayGroupCardBusyException`。仅普通/集团小程序登录及`GetMallCardStatusV2`显式启用`deferWhenBusy`，恢复暂缓时记录日志并返回null，登录继续原Token和风控流程，状态返回会员存在但支付宝卡尚未就绪。失锁、Redis异常及身份/模板冲突仍失败；普通写任务、详情和其他恢复入口默认严格取锁，禁止全局吞异常或缩短租期。

集团H5显式受理`ALI_H5:`只对该专用争锁异常间隔250ms重取，最多9次、累计等待2秒；持续占锁返回失败，不伪造受理完成。无既有回执且本商场已有正常SNS和本地会员时，持锁查询远端：Present须在Primary复查整组SNS身份/时间快照、当前会员和UID绑定及持锁状态后，保存完成回执并复用，不退役或重复入队；Unknown/CardNumberOnly保留原关系并重试，明确Missing才沿用旧快照退役。已有未完成回执继续原快照，不改选新关系。此增量仅在Service受理端，不改变公共绑定投递、消费者或单项目语义；环境验收见集团说明§8.8。

集团恢复须当前会员和UID绑定有效，源SNS在合法池内、同User/UID/模板且无迁移或有效更新租约，远端查询确认Present，保存前重查源关系仍正常及两端绑定，majority幂等保存，不伪造领卡记录或首次渠道。H5显式重领保存并重放同一组旧关系快照，CAS退役，不改选后来新卡。旧删卡任务按全组可信接受记录及正常绑定保护；同User/UID重领保留复用SNS，换归属才清精确旧关系；MemberOpenManage集团分支不得再按成功结果二次清理。真实删除固定商户，成功后清旧共享引用，失败仅远端原始40004/CARD_NOT_EXIT允许收敛。UNBUND校验商户/ISV/模板/UID/商场及非空、不晚于当前时间的原始Process_Time；无更新接受且所有目标关系严格早于事件时，明确Missing或SignatureVerified=true且查询CardNumberOnly才可清组内引用。CardNumberOnly表示成功查询匹配卡号、非空模板无冲突但无schema_url，不代表全局已删除；Present须有schema_url，查询模板可缺失。有新接受但远端状态未确认须重试；同用户UID仍有正常卡或未知UID卡时保留绑定，否则按身份/更新时间CAS清绑定。并发限制和第二阶段边界见 `docs/alipay/3.1/15-集团版本支持差异分析与整改建议.md`。

| 集合名 | 用途 | 关键字段 |
|--------|------|----------|
| User | 用户主表 | MallId, Mobile, Name, Status |
| MallCard | 会员卡 | MallId, UserId, CardNo, Grade |
| AddMember | 异步开卡任务 | MallId, UserId, Status |
| MallCardUpdateTask | CRM同步任务 | MallId, TaskType, Status |
| MallCardSNSTask | 第三方推送任务 | MallId, TaskType, Status |
| CRMEventBusTask | CRM事件任务 | BusinessType, Status |
| UserSNSInfo | 用户社交信息 | MallId, UserId, OpenId |
| BonusRecord | 积分记录 | MallId, UserId, Bonus, Type |

3.1 项目模板 ID 手工关联只写当前 MallID/AliPay/31/MemberCardConfigID=0/IsDeleted=false 的 `MemberCardConfigSNS`，允许跨商场 RefID 相同。配置身份、原版本/状态/任务/fence/UpdateTime CAS真实更新时间，与项目唯一记录读取、插入或原RefID CAS、字段变更日志在同一 Snapshot/Primary/majority 事务提交；日志失败亦整体回滚。准备阶段先取得既有父控制租约，事务以token/LeaseVersion/空目标/状态CAS及ManualOperationRevision真实递增保护，更换12同时将父与配置退11；已完成31任务需无有效租约且父CAS真实写入。零升级字段兼容历史缺失；不降级跨文档独立写入，不修改生效版本、冻结目标、旧卡关系或远端模板。
