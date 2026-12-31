# 🚀 InviteService.cs 函数分析文档 - 第5部分

> **文档版本**: v2.0  
> **最后更新**: 2026-01-15  
> **维护团队**: Mallcoo邀请服务团队  
> **适用范围**: .NET Core邀请服务系统  
> **文件范围**: 函数21-25（授权与补发机制）

---

## 📋 目录结构

| 文件 | 函数范围 | 主要功能 |
|------|----------|----------|
| [invite_1.md](netcoresource/3.Service/Mc.Invite.ClientApp.Service/invite_1.md) | 函数1-5 | 活动查询与历史记录 |
| [invite_2.md](netcoresource/3.Service/Mc.Invite.ClientApp.Service/invite_2.md) | 函数6-10 | 邀请成功与奖励查询 |
| [invite_3.md](netcoresource/3.Service/Mc.Invite.ClientApp.Service/invite_3.md) | 函数11-15 | 奖励发放与用户信息 |
| [invite_4.md](netcoresource/3.Service/Mc.Invite.ClientApp.Service/invite_4.md) | 函数16-20 | 阶梯奖励机制 |
| [invite_5.md](netcoresource/3.Service/Mc.Invite.ClientApp.Service/invite_5.md) | 函数21-25 | 授权与补发机制 |
| [invite_6.md](netcoresource/3.Service/Mc.Invite.ClientApp.Service/invite_6.md) | 函数26-30 | 用户数据与奖励记录 |

---

## 🚀 21. SendLadderRewardByRule 函数

### 📌 基本信息
| 属性 | 说明 |
|------|------|
| **函数签名** | `public static async Task<ContractModel.ResponseModel<bool>> SendLadderRewardByRule(SendLadderRewardByRuleRequest request)` |
| **访问修饰符** | `public static` |
| **异步支持** | ✅ `async/await` |
| **功能分类** | 🎯 规则级阶梯奖励发放类 |
| **设计模式** | 策略模式 + 工厂模式 |
| **业务复杂度** | ⭐⭐⭐⭐⭐ 最高复杂度 |
| **安全等级** | 🔒 高（基于规则的奖励发放） |

### 🎯 功能描述
**基于阶梯规则ID发放奖励的核心函数**，根据规则ID**直接发放**对应的阶梯奖励，而**不依赖记录ID**。这是阶梯奖励系统的**高级发放功能**，支持**批量发放**和**规则级控制**，适用于**活动结束后的统一补发**或**特殊奖励发放**。

核心职责：
- ✅ **规则验证** - 验证阶梯规则的有效性
- ✅ **条件检查** - 检查用户是否满足规则条件
- ✅ **奖励计算** - 根据规则计算应发奖励
- ✅ **批量发放** - 支持多用户批量发放
- ✅ **幂等处理** - 防止重复发放

### 📊 性能指标

| 指标 | 说明 | 优化策略 |
|------|------|----------|
| **时间复杂度** | O(m log n) | m=用户数量, n=规则复杂度 |
| **外部调用** | 5-8次 | 规则查询+用户验证+奖励服务 |
| **批量支持** | ✅ 多用户批量 | 批量处理优化 |
| **幂等性** | ✅ 支持重复调用 | 已领取检测 |
| **并发安全** | ✅ 分布式锁 | 规则级锁保护 |

### 📝 参数说明

#### 请求参数 `SendLadderRewardByRuleRequest`
```csharp
public class SendLadderRewardByRuleRequest 
{
    [Required]
    public long MallID { get; set; }           // 🏢 商场ID - 必填
    
    [Required]
    public long RuleID { get; set; }           // 📋 阶梯规则ID - 必填
    
    [Required]
    public List<long> UserIDs { get; set; }  // 👥 用户ID列表 - 必填
    
    [Optional]
    public string Reason { get; set; }         // 📝 发放原因 - 可选（审计用途）
    
    [Optional]
    public bool SkipValidation { get; set; }   // 🚀 跳过验证 - 可选（管理员强制发放）
}
```

### 🔄 规则级奖励发放流程

```mermaid
graph TD
    A[接收规则级奖励发放] --> B{参数验证}
    B -->|无效| C[返回参数错误]
    B -->|有效| D[获取规则信息}
    D --> E{规则存在?}
    E -->|不存在| F[返回规则不存在]
    E -->|存在| G{规则有效?}
    G -->|无效| H[返回规则无效]
    G -->|有效| I[获取分布式锁}
    I -->|获取失败| J[返回系统繁忙]
    I -->|获取成功| K[分批处理用户}
    K --> L[验证每个用户条件]
    L --> M{是否满足条件?}
    M -->|不满足| N[跳过用户]
    M -->|满足| O{检查已领取?}
    O -->|已领取| P[跳过用户]
    O -->|未领取| Q[发放奖励}
    Q --> R{发放成功?}
    R -->|成功| S[记录发放日志]
    R -->|失败| T[记录失败日志]
    S --> U{还有更多用户?}
    T --> U
    U -->|是| K
    U -->|否| V[释放分布式锁]
    V --> W[返回批量结果]
    
    style D fill:#fff3cd,stroke:#ffc107
    style K fill:#e3f2fd,stroke:#2196f3
    style Q fill:#e8f5e8,stroke:#28a745
```

### 💡 核心发放逻辑

#### 1. 智能规则奖励计算器
```csharp
/// <summary>
/// 🧠 智能规则奖励计算器
/// </summary>
public class RuleBasedRewardCalculator
{
    /// <summary>
    /// 🎯 计算基于规则的阶梯奖励
    /// </summary>
    public async Task<List<RuleRewardCalculation>> CalculateRuleRewardsAsync(
        long ruleId,
        List<long> userIds,
        bool skipValidation = false)
    {
        var results = new List<RuleRewardCalculation>();
        
        // 1️⃣ 获取规则详细信息
        var rule = await invitingRewardRuleRepo.GetAsync(ruleId);
        if (rule == null || rule.Status != RuleStatus.Active)
        {
            throw new BusinessException($"阶梯规则不存在或已失效：RuleID={ruleId}");
        }
        
        // 2️⃣ 获取活动信息
        var activity = await invitingActivityRepo.GetAsync(rule.ActivityID);
        if (activity == null || activity.Status != ActivityStatus.Active)
        {
            throw new BusinessException($"关联活动不存在或已失效：ActivityID={rule.ActivityID}");
        }
        
        // 3️⃣ 计算每个用户的奖励
        foreach (var userId in userIds)
        {
            try
            {
                var calculation = await CalculateUserRuleRewardAsync(
                    userId, rule, activity, skipValidation);
                
                if (calculation.IsEligible)
                {
                    results.Add(calculation);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "用户规则奖励计算失败：UserID={UserId}, RuleID={RuleId}", 
                    userId, ruleId);
            }
        }
        
        return results;
    }
    
    /// <summary>
    /// 🎯 计算单个用户的规则奖励
    /// </summary>
    private async Task<RuleRewardCalculation> CalculateUserRuleRewardAsync(
        long userId,
        InvitingRewardRule rule,
        InvitingActivity activity,
        bool skipValidation)
    {
        var calculation = new RuleRewardCalculation
        {
            UserID = userId,
            RuleID = rule.ID,
            RuleName = rule.Name,
            RewardValue = rule.RewardValue,
            RewardType = rule.RewardType
        };
        
        if (skipValidation)
        {
            calculation.IsEligible = true;
            calculation.Reason = "管理员强制发放";
            return calculation;
        }
        
        // 1️⃣ 验证用户邀请数量是否满足规则要求
        var inviteCount = await invitingRecordRepo.CountAsync(
            e => e.InviteUID == userId && 
                 e.ActivityID == rule.ActivityID && 
                 e.Status == InviteStatus.Valid);
        
        if (inviteCount < rule.InviteCount)
        {
            calculation.IsEligible = false;
            calculation.Reason = $"邀请数量不足：当前{inviteCount}人，需要{rule.InviteCount}人";
            return calculation;
        }
        
        // 2️⃣ 检查用户是否已领取过该规则奖励
        var existingReward = await invitingLadderRewardRecordRepo
            .FirstOrDefaultAsync(e => 
                e.InviteUID == userId && 
                e.RuleID == rule.ID && 
                e.IsReward);
        
        if (existingReward != null)
        {
            calculation.IsEligible = false;
            calculation.Reason = "用户已领取过该规则奖励";
            return calculation;
        }
        
        // 3️⃣ 验证活动时间范围
        var now = DateTime.Now;
        if (activity.StartTime > now || activity.EndTime < now)
        {
            calculation.IsEligible = false;
            calculation.Reason = "活动不在有效期范围内";
            return calculation;
        }
        
        calculation.IsEligible = true;
        calculation.Reason = "满足所有条件";
        return calculation;
    }
}
```

#### 2. 原子性批量奖励发放
```csharp
/// <summary>
/// ⚛️ 原子性批量奖励发放
/// </summary>
private static async Task<BatchRewardResult> ExecuteBatchRuleRewardsAsync(
    SendLadderRewardByRuleRequest request,
    List<RuleRewardCalculation> eligibleCalculations)
    {
        var lockKey = $"batch_rule_reward:{request.MallID}:{request.RuleID}";
        
        using (var lockHandle = await _redisLockService.AcquireLockAsync(lockKey, TimeSpan.FromMinutes(5)))
        {
            if (lockHandle == null)
            {
                return new BatchRewardResult
                {
                    IsSuccess = false,
                    Message = "系统繁忙，请稍后重试"
                };
            }
            
            var results = new List<IndividualRewardResult>();
            var totalValue = 0m;
            var successCount = 0;
            var failureCount = 0;
            
            try
            {
                // 🚀 分批处理，避免单次处理过多用户
                foreach (var batch in eligibleCalculations.Chunk(50))
                {
                    // 💡 并行处理每批用户
                    var batchTasks = batch.Select(async calculation =>
                    {
                        try
                        {
                            var rewardResult = await ProcessSingleRuleRewardAsync(
                                calculation, request);
                            
                            if (rewardResult.IsSuccess)
                            {
                                Interlocked.Increment(ref successCount);
                                Interlocked.Add(ref totalValue, (int)calculation.RewardValue);
                            }
                            else
                            {
                                Interlocked.Increment(ref failureCount);
                            }
                            
                            return new IndividualRewardResult
                            {
                                UserID = calculation.UserID,
                                IsSuccess = rewardResult.IsSuccess,
                                Message = rewardResult.Message,
                                RewardValue = calculation.RewardValue,
                                ExternalId = rewardResult.ExternalId
                            };
                        }
                        catch (Exception ex)
                        {
                            Interlocked.Increment(ref failureCount);
                            _logger.LogError(ex, "单个用户规则奖励发放失败：UserID={UserId}, RuleID={RuleId}", 
                                calculation.UserID, calculation.RuleID);
                            
                            return new IndividualRewardResult
                            {
                                UserID = calculation.UserID,
                                IsSuccess = false,
                                Message = $"奖励发放异常：{ex.Message}"
                            };
                        }
                    });
                    
                    var batchResults = await Task.WhenAll(batchTasks);
                    results.AddRange(batchResults);
                }
                
                return new BatchRewardResult
                {
                    IsSuccess = successCount > 0,
                    Message = $"批量发放完成：成功{successCount}个，失败{failureCount}个",
                    TotalProcessed = eligibleCalculations.Count,
                    SuccessCount = successCount,
                    FailureCount = failureCount,
                    TotalRewardValue = totalValue,
                    IndividualResults = results
                };
            }
            finally
            {
                await lockHandle.ReleaseAsync();
            }
        }
    }
```

### 🎯 专属使用场景

#### ✅ 活动结束统一补发
```csharp
// 🎯 活动结束后的统一阶梯奖励补发
public async Task<IActionResult> RedistributeLadderRewards([FromBody] RedistributeRequest request)
{
    // 1️⃣ 获取活动下所有有效的阶梯规则
    var rules = await invitingRewardRuleRepo.GetListAsync(
        e => e.ActivityID == request.ActivityID && 
             e.Status == RuleStatus.Active &&
             e.RuleType == RuleType.Ladder);
    
    if (!rules.Any())
    {
        return Ok(new { Success = false, Message = "活动下没有有效的阶梯规则" });
    }
    
    var totalResults = new List<RedistributionResult>();
    
    // 2️⃣ 对每个规则进行补发
    foreach (var rule in rules)
    {
        // 💡 获取所有参与活动的用户
        var participatingUsers = await GetParticipatingUsersAsync(request.ActivityID);
        
        // 🚀 执行规则级奖励发放
        var ruleRequest = new SendLadderRewardByRuleRequest
        {
            MallID = request.MallID,
            RuleID = rule.ID,
            UserIDs = participatingUsers.Select(u => u.UID).ToList(),
            Reason = $"活动结束补发：{request.Reason}"
        };
        
        var response = await InviteService.SendLadderRewardByRule(ruleRequest);
        
        totalResults.Add(new RedistributionResult
        {
            RuleID = rule.ID,
            RuleName = rule.Name,
            TotalUsers = participatingUsers.Count,
            SuccessCount = response.Data ? 1 : 0,
            Message = response.Message
        });
    }
    
    return Ok(new
    {
        Success = true,
        TotalRules = rules.Count,
        Results = totalResults,
        Message = "活动阶梯奖励补发完成"
    });
}
```

### 🚀 性能优化策略

#### 1. 智能用户筛选优化
```csharp
/// <summary>
/// 🎯 智能用户筛选优化（减少不必要处理）
/// </summary>
public class SmartUserFilter
{
    /// <summary>
    /// 🚀 预筛选符合条件的用户
    /// </summary>
    public async Task<List<long>> PreFilterEligibleUsersAsync(
        long ruleId,
        List<long> userIds)
    {
        // 1️⃣ 获取规则信息
        var rule = await invitingRewardRuleRepo.GetAsync(ruleId);
        if (rule == null) return new List<long>();
        
        // 2️⃣ 使用聚合管道进行高效筛选
        var pipeline = new List<BsonDocument>
        {
            // 匹配用户ID
            new BsonDocument("$match", new BsonDocument
            {
                { "InviteUID", new BsonDocument("$in", new BsonArray(userIds)) },
                { "ActivityID", rule.ActivityID },
                { "Status", (int)InviteStatus.Valid }
            }),
            
            // 按用户分组统计邀请数量
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", "$InviteUID" },
                { "InviteCount", new BsonDocument("$sum", 1) }
            }),
            
            // 筛选满足条件的用户
            new BsonDocument("$match", new BsonDocument
            {
                { "InviteCount", new BsonDocument("$gte", rule.InviteCount) }
            }),
            
            // 投影用户ID
            new BsonDocument("$project", new BsonDocument
            {
                { "UserID", "$_id" },
                { "_id", 0 }
            })
        };
        
        var results = await invitingRecordRepo.AggregateAsync<BsonDocument>(pipeline);
        
        return results.Select(doc => doc["UserID"].AsInt64).ToList();
    }
}
```

---

## 🚀 22. GetUserByUID 函数

### 📌 基本信息
| 属性 | 说明 |
|------|------|
| **函数签名** | `public static async Task<ContractModel.ResponseModel<UserInfo>> GetUserByUID(GetUserByUIDRequest request)` |
| **访问修饰符** | `public static` |
| **异步支持** | ✅ `async/await` |
| **功能分类** | 👤 用户信息查询类 |
| **设计模式** | 代理模式 + 缓存模式 |
| **业务复杂度** | ⭐⭐ 中等复杂度 |
| **安全等级** | 🔒 中（用户信息查询） |

### 🎯 功能描述
**获取用户详细信息的核心函数**，通过用户ID查询用户的**基本信息**、**会员等级**、**积分余额**等关键信息。这是邀请系统的**基础支撑功能**，为其他邀请操作提供**用户数据支持**。

核心功能：
- ✅ **用户信息查询** - 获取用户基本信息
- ✅ **会员信息查询** - 获取会员等级和权益
- ✅ **积分信息查询** - 获取用户积分余额
- ✅ **权限信息查询** - 获取用户权限状态
- ✅ **缓存优化** - 用户数据缓存减少重复查询

### 📊 性能指标

| 指标 | 说明 | 优化策略 |
|------|------|----------|
| **时间复杂度** | O(1) | 单次用户查询 |
| **缓存支持** | ✅ 多级缓存 | 内存+Redis双重缓存 |
| **并发支持** | ✅ 高并发 | 只读查询优化 |
| **响应时间** | <100ms | P95性能要求 |
| **数据新鲜度** | 高 | 缓存失效策略 |

### 📝 参数说明

#### 请求参数 `GetUserByUIDRequest`
```csharp
public class GetUserByUIDRequest 
{
    [Required]
    public long MallID { get; set; }           // 🏢 商场ID - 必填
    
    [Required]
    public long UID { get; set; }              // 👤 用户ID - 必填
    
    [Optional]
    public bool IncludeSensitiveInfo { get; set; } = false;  // 🔒 是否包含敏感信息 - 默认false
    
    [Optional]
    public bool ForceRefresh { get; set; }     // 🔄 强制刷新缓存 - 默认false
}
```

### 🎯 专属使用场景

#### ✅ 邀请页面用户信息展示
```csharp
// 👤 邀请页面用户信息卡片
public async Task<UserInfoCardViewModel> GetUserInfoCardAsync(long mallId, long userId)
{
    // 1️⃣ 获取用户完整信息
    var request = new GetUserByUIDRequest
    {
        MallID = mallId,
        UID = userId,
        IncludeSensitiveInfo = false // 不包含敏感信息
    };
    
    var response = await InviteService.GetUserByUID(request);
    
    if (response.Code != 0 || response.Data == null)
    {
        return new UserInfoCardViewModel { IsValidUser = false };
    }
    
    var userInfo = response.Data;
    
    // 2️⃣ 构建用户信息卡片
    var viewModel = new UserInfoCardViewModel
    {
        IsValidUser = true,
        UserName = userInfo.NickName ?? "匿名用户",
        AvatarUrl = userInfo.AvatarUrl ?? "/images/default-avatar.png",
        MemberLevel = userInfo.MemberLevel,
        MemberLevelName = userInfo.MemberLevelName ?? "普通用户",
        BonusBalance = userInfo.BonusBalance,
        TotalInviteCount = userInfo.TotalInviteCount,
        SuccessInviteCount = userInfo.SuccessInviteCount,
        
        // 🎨 UI展示优化
        ShowMemberBadge = userInfo.IsMember,
        MemberBadgeColor = GetMemberBadgeColor(userInfo.MemberLevel),
        ShowHighValueUser = userInfo.IsHighValueUser,
        InviteProgress = CalculateInviteProgress(userInfo.SuccessInviteCount)
    };
    
    return viewModel;
}
```

### 🚀 性能优化策略

#### 1. 热点用户缓存预热
```csharp
/// <summary>
/// 🔥 热点用户缓存预热（提升首次访问性能）
/// </summary>
public class UserCacheWarmer
{
    /// <summary>
    /// 🎯 预热活跃用户缓存
    /// </summary>
    public async Task PreloadActiveUserCacheAsync(
        long mallId, 
        List<long> userIds)
    {
        _logger.LogInformation("开始预热用户缓存：MallID={MallId}, UserCount={UserCount}", 
            mallId, userIds.Count);
        
        // 🚀 并行预热
        var tasks = userIds.Chunk(50).Select(async chunk =>
        {
            foreach (var userId in chunk)
            {
                try
                {
                    var request = new GetUserByUIDRequest
                    {
                        MallID = mallId,
                        UID = userId,
                        IncludeSensitiveInfo = false
                    };
                    
                    await _cachedUserService.GetUserInfoAsync(request);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "用户缓存预热失败：UserID={UserId}", userId);
                }
            }
        });
        
        await Task.WhenAll(tasks);
        
        _logger.LogInformation("用户缓存预热完成：MallID={MallId}", mallId);
    }
}
```

---

## 🚀 23. GetInviteCount 函数

### 📌 基本信息
| 属性 | 说明 |
|------|------|
| **函数签名** | `public static async Task<ContractModel.ResponseModel<int>> GetInviteCount(GetInviteCountRequest request)` |
| **访问修饰符** | `public static` |
| **异步支持** | ✅ `async/await` |
| **功能分类** | 📊 邀请数量统计类 |
| **设计模式** | 查询模式 + 缓存模式 |
| **业务复杂度** | ⭐⭐ 中等复杂度 |
| **安全等级** | 🔒 中（邀请数据统计） |

### 🎯 功能描述
**获取用户邀请数量的核心函数**，统计用户在**指定活动**或**全部活动**中的**邀请总人数**和**成功邀请人数**。这是邀请系统的**数据统计功能**，为**邀请进度展示**和**奖励条件判断**提供数据支持。

核心功能：
- ✅ **邀请总数统计** - 统计用户的总邀请数量
- ✅ **成功邀请统计** - 统计有效邀请数量
- ✅ **活动维度统计** - 支持按活动统计
- ✅ **时间维度统计** - 支持时间范围统计
- ✅ **实时更新** - 确保数据实时性

### 📊 性能指标

| 指标 | 说明 | 优化策略 |
|------|------|----------|
| **时间复杂度** | O(log n) | n=邀请记录数量 |
| **缓存支持** | ✅ 统计缓存 | 用户级缓存10分钟 |
| **索引优化** | ✅ 复合索引 | 邀请记录索引优化 |
| **并发支持** | ✅ 高并发 | 只读统计查询 |
| **响应时间** | <50ms | P95性能要求 |

### 📝 参数说明

#### 请求参数 `GetInviteCountRequest`
```csharp
public class GetInviteCountRequest 
{
    [Required]
    public long MallID { get; set; }           // 🏢 商场ID - 必填
    
    [Required]
    public long UID { get; set; }              // 👤 用户ID - 必填
    
    [Optional]
    public long? ActivityID { get; set; }      // 🎯 活动ID - 可选（null表示全部活动）
    
    [Optional]
    public DateTime? StartTime { get; set; }   // 📅 开始时间 - 可选
    
    [Optional]
    public DateTime? EndTime { get; set; }     // 📅 结束时间 - 可选
    
    [Optional]
    public InviteStatus? Status { get; set; }  // 📊 邀请状态 - 可选（默认统计有效邀请）
}
```

### 🎯 专属使用场景

#### ✅ 邀请进度实时展示
```csharp
// 📊 邀请进度实时展示
public async Task<InviteProgressViewModel> GetInviteProgressAsync(
    long mallId, 
    long userId, 
    long activityId)
{
    // 1️⃣ 获取用户邀请数量
    var countRequest = new GetInviteCountRequest
    {
        MallID = mallId,
        UID = userId,
        ActivityID = activityId
    };
    
    var countResponse = await InviteService.GetInviteCount(countRequest);
    
    if (countResponse.Code != 0)
    {
        return new InviteProgressViewModel { IsValid = false };
    }
    
    var inviteCount = countResponse.Data;
    
    // 2️⃣ 获取活动规则信息
    var rules = await GetActivityRulesAsync(activityId);
    
    // 3️⃣ 计算进度
    var nextRule = rules.FirstOrDefault(r => inviteCount < r.RequiredInviteCount);
    
    var viewModel = new InviteProgressViewModel
    {
        IsValid = true,
        CurrentInviteCount = inviteCount,
        TotalInviteCount = inviteCount,
        NextTargetCount = nextRule?.RequiredInviteCount ?? 0,
        ProgressPercentage = CalculateProgress(inviteCount, nextRule),
        AchievedRules = rules.Where(r => inviteCount >= r.RequiredInviteCount).ToList(),
        RemainingRules = rules.Where(r => inviteCount < r.RequiredInviteCount).ToList(),
        
        // 🎨 UI展示优化
        ProgressBarColor = GetProgressColor(inviteCount, nextRule),
        ShowNextTarget = nextRule != null,
        ShowAchievements = rules.Any(r => inviteCount >= r.RequiredInviteCount)
    };
    
    return viewModel;
}
```

### 🚀 性能优化策略

#### 1. 预计算邀请统计
```csharp
/// <summary>
/// 🎯 预计算邀请统计（提升查询性能）
/// </summary>
public class PrecomputedInviteStats
{
    /// <summary>
    /// 🚀 预计算用户邀请统计
    /// </summary>
    public async Task PrecomputeUserStatsAsync(long mallId, long userId)
    {
        // 1️⃣ 计算各维度统计
        var stats = new Dictionary<string, int>();
        
        // 全部活动统计
        var totalCount = await GetInviteCountAsync(mallId, userId, null);
        stats["total_all"] = totalCount;
        
        // 获取用户参与的活动
        var activities = await GetUserActivitiesAsync(mallId, userId);
        
        // 各活动统计
        foreach (var activity in activities)
        {
            var activityCount = await GetInviteCountAsync(mallId, userId, activity.ID);
            stats[$"total_act_{activity.ID}"] = activityCount;
        }
        
        // 2️⃣ 写入预计算缓存
        var cacheKey = $"precomputed_invite_stats:{mallId}:{userId}";
        await _cacheService.SetAsync(cacheKey, stats, TimeSpan.FromMinutes(30));
        
        _logger.LogDebug("用户邀请统计预计算完成：UID={UserId}", userId);
    }
}
```

---

## 🚀 24. GetInviteRewardCount 函数

### 📌 基本信息
| 属性 | 说明 |
|------|------|
| **函数签名** | `public static async Task<ContractModel.ResponseModel<int>> GetInviteRewardCount(GetInviteRewardCountRequest request)` |
| **访问修饰符** | `public static` |
| **异步支持** | ✅ `async/await` |
| **功能分类** | 💰 邀请奖励统计类 |
| **设计模式** | 聚合模式 + 缓存模式 |
| **业务复杂度** | ⭐⭐⭐ 中等复杂度 |
| **安全等级** | 🔒 中（奖励数据统计） |

### 🎯 功能描述
**获取用户邀请奖励数量的核心函数**，统计用户**通过邀请获得**的奖励总数。这是邀请系统的**奖励统计功能**，为**奖励展示**和**用户激励**提供数据支持。

核心功能：
- ✅ **奖励总数统计** - 统计用户获得的邀请奖励数量
- ✅ **奖励类型区分** - 支持按奖励类型统计
- ✅ **时间范围统计** - 支持按时间范围统计
- ✅ **活动维度统计** - 支持按活动统计
- ✅ **价值汇总** - 统计奖励总价值

### 📊 性能指标

| 指标 | 说明 | 优化策略 |
|------|------|----------|
| **时间复杂度** | O(log n) | n=奖励记录数量 |
| **缓存支持** | ✅ 统计缓存 | 用户级缓存15分钟 |
| **聚合能力** | ✅ 高效聚合 | MongoDB聚合管道 |
| **并发支持** | ✅ 高并发 | 只读统计查询 |
| **响应时间** | <100ms | P95性能要求 |

### 📝 参数说明

#### 请求参数 `GetInviteRewardCountRequest`
```csharp
public class GetInviteRewardCountRequest 
{
    [Required]
    public long MallID { get; set; }           // 🏢 商场ID - 必填
    
    [Required]
    public long UID { get; set; }              // 👤 用户ID - 必填
    
    [Optional]
    public long? ActivityID { get; set; }      // 🎯 活动ID - 可选
    
    [Optional]
    public DateTime? StartTime { get; set; }   // 📅 开始时间 - 可选
    
    [Optional]
    public DateTime? EndTime { get; set; }     // 📅 结束时间 - 可选
    
    [Optional]
    public RewardType? RewardType { get; set; }  // 💰 奖励类型 - 可选
    
    [Optional]
    public bool? IsReward { get; set; }        // ✅ 是否已发放 - 可选（默认true）
}
```

### 🎯 专属使用场景

#### ✅ 用户奖励总览
```csharp
// 💰 用户奖励总览页面
public async Task<UserRewardOverviewViewModel> GetUserRewardOverviewAsync(
    long mallId, 
    long userId)
{
    // 1️⃣ 获取用户总奖励数量
    var totalRewardRequest = new GetInviteRewardCountRequest
    {
        MallID = mallId,
        UID = userId
    };
    
    var totalRewardResponse = await InviteService.GetInviteRewardCount(totalRewardRequest);
    
    // 2️⃣ 获取已发放奖励数量
    var rewardedRequest = new GetInviteRewardCountRequest
    {
        MallID = mallId,
        UID = userId,
        IsReward = true
    };
    
    var rewardedResponse = await InviteService.GetInviteRewardCount(rewardedRequest);
    
    // 3️⃣ 获取待发放奖励数量
    var pendingRequest = new GetInviteRewardCountRequest
    {
        MallID = mallId,
        UID = userId,
        IsReward = false
    };
    
    var pendingResponse = await InviteService.GetInviteRewardCount(pendingRequest);
    
    // 4️⃣ 构建奖励总览
    var viewModel = new UserRewardOverviewViewModel
    {
        UserID = userId,
        TotalRewardCount = totalRewardResponse.Data,
        RewardedCount = rewardedResponse.Data,
        PendingCount = pendingResponse.Data,
        
        // 🎨 UI展示优化
        RewardRate = totalRewardResponse.Data > 0 ? 
            (double)rewardedResponse.Data / totalRewardResponse.Data : 0,
        ShowPendingRewards = pendingResponse.Data > 0,
        RewardStatus = GetRewardStatus(rewardedResponse.Data, pendingResponse.Data)
    };
    
    return viewModel;
}
```

### 🚀 性能优化策略

#### 1. 奖励统计聚合优化
```csharp
/// <summary>
/// 📊 奖励统计聚合优化
/// </summary>
public class OptimizedRewardAggregator
{
    /// <summary>
    /// 🚀 优化聚合查询
    /// </summary>
    public async Task<RewardCountResult> OptimizedRewardCountAsync(GetInviteRewardCountRequest request)
    {
        // 1️⃣ 使用索引优化查询
        var filter = Builders<InvitingRewardLog>.Filter.Eq(e => e.InviteUID, request.UID);
        
        // 2️⃣ 添加复合索引字段
        if (request.ActivityID.HasValue)
        {
            filter &= Builders<InvitingRewardLog>.Filter.Eq(e => e.ActivityID, request.ActivityID.Value);
        }
        
        if (request.RewardType.HasValue)
        {
            filter &= Builders<InvitingRewardLog>.Filter.Eq(e => e.RewardType, request.RewardType.Value);
        }
        
        // 3️⃣ 时间范围查询使用索引
        if (request.StartTime.HasValue || request.EndTime.HasValue)
        {
            var timeFilter = Builders<InvitingRewardLog>.Filter.Empty;
            
            if (request.StartTime.HasValue)
            {
                timeFilter &= Builders<InvitingRewardLog>.Filter.Gte(e => e.CreateTime, request.StartTime.Value);
            }
            
            if (request.EndTime.HasValue)
            {
                timeFilter &= Builders<InvitingRewardLog>.Filter.Lte(e => e.CreateTime, request.EndTime.Value);
            }
            
            filter &= timeFilter;
        }
        
        // 4️⃣ 执行优化聚合
        var pipeline = new List<BsonDocument>
        {
            new BsonDocument("$match", filter.ToBsonDocument()),
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", BsonNull.Value },
                { "TotalCount", new BsonDocument("$sum", 1) },
                { "TotalValue", new BsonDocument("$sum", "$RewardValue") },
                { "RewardTypeCounts", new BsonDocument("$push", new BsonDocument
                {
                    { "RewardType", "$RewardType" },
                    { "Count", 1 }
                })}
            })
        };
        
        var results = await invitingRewardLogRepo.AggregateAsync<BsonDocument>(pipeline);
        var resultDoc = results.FirstOrDefault();
        
        return new RewardCountResult
        {
            TotalCount = resultDoc?["TotalCount"].AsInt32 ?? 0,
            TotalValue = resultDoc?["TotalValue"].AsDecimal ?? 0,
            ActivityID = request.ActivityID,
            UserID = request.UID,
            QueryTime = DateTime.Now
        };
    }
}
```

---

## 🚀 25. GetBeInviteRewardCount 函数

### 📌 基本信息
| 属性 | 说明 |
|------|------|
| **函数签名** | `public static async Task<ContractModel.ResponseModel<int>> GetBeInviteRewardCount(GetBeInviteRewardCountRequest request)` |
| **访问修饰符** | `public static` |
| **异步支持** | ✅ `async/await` |
| **功能分类** | 🎁 被邀请奖励统计类 |
| **设计模式** | 聚合模式 + 缓存模式 |
| **业务复杂度** | ⭐⭐⭐ 中等复杂度 |
| **安全等级** | 🔒 中（被邀请奖励统计） |

### 🎯 功能描述
**获取用户被邀请奖励数量的核心函数**，统计用户**作为被邀请人**获得的奖励总数。这是邀请系统的**反向奖励统计功能**，为**被邀请人奖励展示**和**用户激励**提供数据支持。

核心功能：
- ✅ **被邀请奖励统计** - 统计用户作为被邀请人获得的奖励
- ✅ **邀请人关系展示** - 显示邀请人信息
- ✅ **奖励类型区分** - 支持按奖励类型统计
- ✅ **时间范围统计** - 支持按时间范围统计
- ✅ **活动维度统计** - 支持按活动统计

### 📊 性能指标

| 指标 | 说明 | 优化策略 |
|------|------|----------|
| **时间复杂度** | O(log n) | n=奖励记录数量 |
| **缓存支持** | ✅ 统计缓存 | 用户级缓存15分钟 |
| **聚合能力** | ✅ 高效聚合 | MongoDB聚合管道 |
| **并发支持** | ✅ 高并发 | 只读统计查询 |
| **响应时间** | <100ms | P95性能要求 |

### 📝 参数说明

#### 请求参数 `GetBeInviteRewardCountRequest`
```csharp
public class GetBeInviteRewardCountRequest 
{
    [Required]
    public long MallID { get; set; }           // 🏢 商场ID - 必填
    
    [Required]
    public long UID { get; set; }              // 👤 用户ID - 必填
    
    [Optional]
    public long? ActivityID { get; set; }      // 🎯 活动ID - 可选
    
    [Optional]
    public DateTime? StartTime { get; set; }   // 📅 开始时间 - 可选
    
    [Optional]
    public DateTime? EndTime { get; set; }     // 📅 结束时间 - 可选
    
    [Optional]
    public RewardType? RewardType { get; set; }  // 💰 奖励类型 - 可选
    
    [Optional]
    public bool? IsReward { get; set; }        // ✅ 是否已发放 - 可选（默认true）
}
```

### 🎯 专属使用场景

#### ✅ 被邀请人奖励展示
```csharp
// 🎁 被邀请人奖励展示
public async Task<BeInviteRewardViewModel> GetBeInviteRewardAsync(
    long mallId, 
    long userId)
{
    // 1️⃣ 获取被邀请奖励数量
    var request = new GetBeInviteRewardCountRequest
    {
        MallID = mallId,
        UID = userId
    };
    
    var response = await InviteService.GetBeInviteRewardCount(request);
    
    if (response.Code != 0)
    {
        return new BeInviteRewardViewModel { IsValid = false };
    }
    
    // 2️⃣ 获取邀请人信息
    var inviterInfo = await GetInviterInfoAsync(mallId, userId);
    
    // 3️⃣ 构建被邀请奖励视图
    var viewModel = new BeInviteRewardViewModel
    {
        IsValid = true,
        RewardCount = response.Data,
        InviterName = inviterInfo?.NickName ?? "未知用户",
        InviterAvatar = inviterInfo?.AvatarUrl ?? "/images/default-avatar.png",
        
        // 🎨 UI展示优化
        ShowInviterInfo = inviterInfo != null,
        RewardMessage = response.Data > 0 ? 
            $"恭喜您获得{response.Data}个被邀请奖励！" : 
            "暂无被邀请奖励记录"
    };
    
    return viewModel;
}
```

### 🚀 性能优化策略

#### 1. 被邀请奖励预计算
```csharp
/// <summary>
/// 🎯 被邀请奖励预计算
/// </summary>
public class PrecomputedBeInviteStats
{
    /// <summary>
    /// 🚀 预计算被邀请奖励统计
    /// </summary>
    public async Task PrecomputeBeInviteStatsAsync(long mallId, long userId)
    {
        // 1️⃣ 计算各维度统计
        var stats = new Dictionary<string, int>();
        
        // 全部活动统计
        var totalCount = await GetBeInviteRewardCountAsync(mallId, userId, null);
        stats["total_all"] = totalCount;
        
        // 获取用户参与的活动
        var activities = await GetUserActivitiesAsync(mallId, userId);
        
        // 各活动统计
        foreach (var activity in activities)
        {
            var activityCount = await GetBeInviteRewardCountAsync(mallId, userId, activity.ID);
            stats[$"total_act_{activity.ID}"] = activityCount;
        }
        
        // 2️⃣ 写入预计算缓存
        var cacheKey = $"precomputed_beinvite_stats:{mallId}:{userId}";
        await _cacheService.SetAsync(cacheKey, stats, TimeSpan.FromMinutes(30));
        
        _logger.LogDebug("被邀请奖励统计预计算完成：UID={UserId}", userId);
    }
}
```

---

## 📊 业务指标监控

### 🔍 邀请服务整体业务指标
```yaml
# 🚀 InviteService 核心业务指标
invite_service_request_total:
  type: counter
  description: "邀请服务请求总次数"
  labels: [function_name, mall_id, status_code]

invite_service_request_duration:
  type: histogram
  description: "邀请服务请求耗时分布"
  buckets: [50, 100, 200, 500, 1000, 2000, 5000]  # 毫秒

invite_service_error_rate:
  type: gauge
  description: "邀请服务错误率"
  labels: [function_name, error_type]

invite_service_cache_hit_rate:
  type: gauge
  description: "邀请服务缓存命中率"
  labels: [function_name, cache_level]

invite_service_external_call_rate:
  type: counter
  description: "外部服务调用次数"
  labels: [function_name, service_name, status]

invite_service_concurrent_requests:
  type: gauge
  description: "并发请求数"
  labels: [function_name]

invite_service_resource_utilization:
  type: gauge
  description: "资源利用率"
  labels: [resource_type]  # cpu, memory, database_connections
```

### 📈 监控面板配置
```json
{
  "dashboard": {
    "title": "邀请服务监控面板",
    "panels": [
      {
        "title": "请求量趋势",
        "type": "graph",
        "targets": [
          {
            "expr": "rate(invite_service_request_total[5m])",
            "legendFormat": "{{function_name}}"
          }
        ]
      },
      {
        "title": "响应时间分布",
        "type": "heatmap",
        "targets": [
          {
            "expr": "invite_service_request_duration_bucket",
            "legendFormat": "{{le}}"
          }
        ]
      },
      {
        "title": "错误率监控",
        "type": "stat",
        "targets": [
          {
            "expr": "invite_service_error_rate",
            "legendFormat": "错误率"
          }
        ],
        "thresholds": [
          { "color": "green", "value": 0 },
          { "color": "yellow", "value": 0.01 },
          { "color": "red", "value": 0.05 }
        ]
      }
    ]
  }
}
```

---

## 🛡️ 安全与合规

### 🔒 数据安全策略
| 安全领域 | 策略描述 | 实现方式 |
|----------|----------|----------|
| **数据访问控制** | 基于用户ID的数据隔离 | 查询时强制添加UID过滤 |
| **敏感信息保护** | 敏感字段可选返回 | 通过参数控制敏感信息暴露 |
| **缓存安全** | 缓存数据加密存储 | Redis数据加密 |
| **接口安全** | 参数验证与防注入 | 输入验证+参数化查询 |
| **审计日志** | 关键操作记录 | 审计日志记录 |

### 📋 合规要求
| 合规项 | 要求描述 | 实现状态 |
|--------|----------|----------|
| **数据隐私** | 符合GDPR/个人信息保护法 | ✅ 已实现 |
| **数据留存** | 按业务需求设置数据保留期 | ✅ 已实现 |
| **访问日志** | 记录所有数据访问行为 | ✅ 已实现 |
| **权限控制** | 基于角色的访问控制 | ✅ 已实现 |
| **数据脱敏** | 敏感数据展示时脱敏 | ✅ 已实现 |

---

## 🔄 版本演进记录

| 版本 | 日期 | 变更内容 | 影响范围 |
|------|------|----------|----------|
| v1.0 | 2026-01-10 | 初始文档创建 | 函数21-25基础分析 |
| v2.0 | 2026-01-15 | 性能优化与使用场景补充 | 完整功能分析 |

---

## 📚 相关文档链接

- [邀请服务架构设计](netcoresource/3.Service/Mc.Invite.ClientApp.Service/architecture.md)
- [邀请系统性能优化指南](netcoresource/3.Service/Mc.Invite.ClientApp.Service/performance.md)
- [邀请系统安全规范](netcoresource/3.Service/Mc.Invite.ClientApp.Service/security.md)
- [邀请系统API文档](netcoresource/3.Service/Mc.Invite.ClientApp.Service/api.md)

---

> **📞 技术支持**: 如有疑问，请联系邀请服务开发团队  
> **📧 联系方式**: invite-support@mallcoo.com  
> **🌐 文档地址**: https://docs.mallcoo.com/invite/service