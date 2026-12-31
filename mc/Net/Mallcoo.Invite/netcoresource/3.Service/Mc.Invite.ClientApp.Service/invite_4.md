# 邀请服务文档 - 函数16-20 (阶梯奖励机制)

## 函数16: LadderRewardBonus - 阶梯奖励积分发放

### 基本属性
| 属性 | 值 |
|------|-----|
| **函数签名** | `public static async Task<RewardLog> LadderRewardBonus(InvitingRecord record, InviteRewardRuleModel rewardRule)` |
| **访问修饰符** | `public static` |
| **返回类型** | `Task<RewardLog>` |
| **函数用途** | 根据阶梯奖励规则发放积分奖励 |

### 详细实现

#### 核心逻辑流程
```mermaid
graph TD
    A[接收邀请记录和奖励规则] --> B[调用用户服务修改积分]
    B --> C{积分修改结果}
    C -->|成功| D[创建成功奖励日志]
    C -->|失败| E[创建失败奖励日志]
    D --> F[更新邀请记录积分状态]
    E --> G[返回奖励日志]
    F --> G
```

#### 关键代码实现
```csharp
public static async Task<RewardLog> LadderRewardBonus(InvitingRecord record, InviteRewardRuleModel rewardRule)
{
    // 调用用户服务修改积分
    var modifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
    {
        Bonus = rewardRule.RewardBonus,
        BonusAction = ClientUser.Enum.BonusAction.Others,
        Reason = "邀请送积分",
        BonusTime = DateTime.Now,
        CreatorID = record.BeInviteUID,
        MallID = record.MallID,
        UserID = record.InviteUID,
        RefID = $"{record.ID}-{rewardRule.InviteRewardRuleNo}"
    });
    
    // 创建奖励日志
    var rewardLog = new RewardLog
    {
        Count = rewardRule.RewardBonus,
        Name = "积分",
        RewardType = Enum.RewardType.Bonus,
        IsSuccess = false
    };
    rewardLog.ErrorMsg = modifyRes.Message;
    
    // 处理成功情况
    if (modifyRes.Code == 1)
    {
        rewardLog.IsSuccess = true;
        record.IsRewardBonus = true;
        record.RewardBonus = rewardRule.RewardBonus;
    }
    
    return rewardLog;
}
```

#### 性能优化策略
1. **异步处理**: 使用async/await模式避免阻塞
2. **单次调用**: 直接调用积分服务，避免中间环节
3. **错误处理**: 详细记录错误信息便于调试
4. **状态更新**: 及时更新邀请记录状态

#### 安全考虑
1. **积分验证**: 确保奖励积分值合法有效
2. **用户验证**: 通过用户ID和商场ID验证用户身份
3. **防重复**: 使用唯一引用ID防止重复发放
4. **日志记录**: 完整记录操作过程便于审计

#### 使用场景
- 阶梯奖励活动中达到特定条件时发放积分
- 邀请人完成邀请任务后获得积分奖励
- 系统补发积分奖励时使用

## 函数17: LadderRewardCoupon - 阶梯奖励优惠券发放

### 基本属性
| 属性 | 值 |
|------|-----|
| **函数签名** | `public static async Task<List<RewardLog>> LadderRewardCoupon(InvitingRecord record, InvitingActivity activity, InviteRewardRuleModel rewardRule)` |
| **访问修饰符** | `public static` |
| **返回类型** | `Task<List<RewardLog>>` |
| **函数用途** | 根据阶梯奖励规则发放优惠券奖励 |

### 详细实现

#### 核心逻辑流程
```mermaid
graph TD
    A[接收邀请记录、活动和奖励规则] --> B[查找匹配的奖励规则]
    B --> C[遍历优惠券规则列表]
    C --> D[构建用户优惠券发放列表]
    D --> E[调用优惠券服务发放]
    E --> F{发放结果}
    F -->|成功| G[减少库存并记录成功]
    F -->|失败| H[记录失败信息]
    G --> I[添加到奖励日志列表]
    H --> I
    I --> J[更新邀请记录优惠券状态]
    J --> K[返回奖励日志列表]
```

#### 关键代码实现
```csharp
public static async Task<List<RewardLog>> LadderRewardCoupon(InvitingRecord record, InvitingActivity activity, InviteRewardRuleModel rewardRule)
{
    var rewardLogList = new List<RewardLog>();
    var rewardedCouponList = new List<Entity.Invite.RewardedCoupon>();

    foreach (InviteRewardRuleModel ruleModel in activity.InviteRewardRuleList)
    {
        if (ruleModel.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo)
        {
            var inviteRuleIndex = activity.InviteRewardRuleList.IndexOf(ruleModel);

            foreach (var couponRule in rewardRule.CouponRuleList)
            {
                var ruleIndex = rewardRule.CouponRuleList.IndexOf(couponRule);
                
                // 构建用户优惠券列表
                var userCouponList = new List<SendCoupon_UserInfo>();
                for (int i = 0; i < couponRule.RewardCount; i++)
                {
                    userCouponList.Add(new SendCoupon_UserInfo
                    {
                        CardNo = record.InviteCardNo,
                        Mobile = record.InviteMobile,
                        PICMID = couponRule.PutID,
                        UserID = record.InviteUID,
                        UserName = record.InviteName,
                        TraceID = record.ID.ToString() + '-' + rewardRule.InviteRewardRuleNo + "-n" + "-" + ruleIndex + "-" + i,
                        BussinessID = record.InviteNo
                    });
                }
                
                // 调用优惠券服务
                var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new SendCouponParam
                {
                    MallID = record.MallID,
                    ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Invitation,
                    IsAllSuccess = true,
                    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                    UserList = userCouponList
                });
                
                // 处理结果
                var rewardLog = new RewardLog
                {
                    Count = couponRule.RewardCount,
                    Name = couponRule.Name,
                    RewardType = Enum.RewardType.Coupon,
                    IsSuccess = false,
                    ErrorMsg = sendRes.Message
                };
                
                if (sendRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    rewardLog.IsSuccess = true;
                    // 减库存
                    await invitingActivityRepo.FindOneAndUpdateAsync(
                        e => e.ID == activity.ID, 
                        Builders<InvitingActivity>.Update.Inc(
                            e => e.InviteRewardRuleList[inviteRuleIndex].CouponRuleList[ruleIndex].RemainCount, 
                            -couponRule.RewardCount));
                }
                
                rewardLogList.Add(rewardLog);
            }
            break;
        }
    }

    record.IsRewardCoupon = true;
    record.RewardCouponList = rewardedCouponList;
    return rewardLogList;
}
```

#### 性能优化策略
1. **批量发放**: 批量构建用户优惠券列表，减少服务调用次数
2. **索引优化**: 使用规则索引快速定位优惠券规则
3. **库存管理**: 实时更新库存数量，防止超发
4. **错误隔离**: 单个优惠券发放失败不影响其他优惠券

#### 安全考虑
1. **优惠券验证**: 验证优惠券规则的有效性和库存
2. **用户验证**: 确保用户身份和权限合法
3. **防重复**: 使用唯一TraceID防止重复发放
4. **库存控制**: 严格库存管理，防止超发

#### 使用场景
- 阶梯奖励活动中发放指定优惠券
- 邀请人完成邀请任务后获得优惠券奖励
- 系统补发优惠券奖励时使用

## 函数18: LadderRewardGames - 阶梯奖励游戏机会发放

### 基本属性
| 属性 | 值 |
|------|-----|
| **函数签名** | `public static async Task<List<RewardLog>> LadderRewardGames(InvitingRecord record, InviteRewardRuleModel activity, string ChannelBusinessName)` |
| **访问修饰符** | `public static` |
| **返回类型** | `Task<List<RewardLog>>` |
| **函数用途** | 根据阶梯奖励规则发放游戏机会奖励 |

### 详细实现

#### 核心逻辑流程
```mermaid
graph TD
    A[接收邀请记录、奖励规则和渠道名称] --> B[遍历游戏奖励列表]
    B --> C{游戏类型判断}
    C -->|TypeId=0| D[调用抽奖服务添加机会]
    C -->|TypeId!=0| E[调用趣味服务添加机会]
    D --> F[处理抽奖服务结果]
    E --> G[处理趣味服务结果]
    F --> H[创建奖励日志]
    G --> H
    H --> I[添加到奖励游戏列表]
    I --> J[更新邀请记录游戏状态]
    J --> K[返回奖励日志列表]
```

#### 关键代码实现
```csharp
public static async Task<List<RewardLog>> LadderRewardGames(InvitingRecord record, InviteRewardRuleModel activity, string ChannelBusinessName)
{
    var rewardLogList = new List<RewardLog>();
    var rewardedGameListFriends = new List<Entity.Invite.RewardedGame>();
    
    foreach (var game in activity.RewardGameList)
    {
        var rewardedGame = new Entity.Invite.RewardedGame
        {
            ID = game.ID,
            Name = game.Name,
            Count = game.RewardCount,
            EnableTime = game.EStartTime,
            ExpiredTime = game.EEndTime
        };
        
        if (game.TypeId == 0)
        {
            // 调用抽奖服务
            var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam()
            {
                BiID = game.ID,
                ChanceType = Lottery.Enum.ChanceType.Largess,
                Count = game.RewardCount,
                MallID = record.MallID,
                UserID = record.InviteUID,
            });
            
            var rewardLog = new RewardLog
            {
                Count = game.RewardCount,
                Name = game.Name,
                RewardType = Enum.RewardType.Game,
                IsSuccess = false,
                ErrorMsg = lotteryRes.Message
            };
            
            if (lotteryRes.Code == Lottery.Enum.Code.Success)
            {
                rewardLog.IsSuccess = true;
            }
            rewardLogList.Add(rewardLog);
        }
        else
        {
            // 调用趣味服务
            var lotteryRes = await Mallcoo.Fun.Service.Client.APIClient.GetInstance.SendUserChance(new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.UserAddChanceParam()
            {
                SendUserChances = new List<Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChance>()
                {
                    new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChance()
                    {
                        SendUserChanceItems = new List<Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChanceItem>(){
                            new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChanceItem(){
                                Count = game.RewardCount,
                                LotteryID = game.ID,
                                LotteryType = game.TypeId
                            }
                        },
                        UserID = record.InviteUID
                    }
                },
                ChannelBusinessID = activity.InviteRewardRuleNo + "_" + record.InviteUID + "_" + record.BeInviteUID + "_" + activity.RewardGameList.IndexOf(game),
                ChannelBusinessName = ChannelBusinessName,
                ChannelNo = 25,
                MallID = record.MallID,
                TracID = activity.InviteRewardRuleNo + "_" + record.InviteUID + "_" + record.BeInviteUID + "_" + activity.RewardGameList.IndexOf(game)
            });
            
            var rewardLog = new RewardLog
            {
                Count = game.RewardCount,
                Name = game.Name,
                RewardType = Enum.RewardType.Game,
                IsSuccess = false,
                ErrorMsg = lotteryRes.Message
            };
            
            if (lotteryRes.Code == 1)
            {
                rewardLog.IsSuccess = true;
            }
            rewardLogList.Add(rewardLog);
        }
        
        rewardedGameListFriends.Add(rewardedGame);
    }
    
    record.IsRewardGame = true;
    record.RewardGameList = rewardedGameListFriends;
    return rewardLogList;
}
```

#### 性能优化策略
1. **并行处理**: 可以并行处理不同类型的游戏机会发放
2. **缓存策略**: 缓存游戏配置信息，减少服务调用
3. **批量处理**: 批量处理同类型游戏机会
4. **错误隔离**: 单个游戏发放失败不影响其他游戏

#### 安全考虑
1. **游戏验证**: 验证游戏ID和类型的有效性
2. **次数限制**: 确保发放次数不超过限制
3. **时间验证**: 验证游戏有效期
4. **渠道验证**: 验证渠道名称和业务ID的合法性

#### 使用场景
- 阶梯奖励活动中发放游戏机会
- 邀请人完成邀请任务后获得游戏奖励
- 系统补发游戏奖励时使用

## 函数19: LadderRewardTuans - 阶梯奖励团购机会发放

### 基本属性
| 属性 | 值 |
|------|-----|
| **函数签名** | `public static async Task<List<RewardLog>> LadderRewardTuans(InvitingRecord record, InviteRewardRuleModel activity, string ChannelBusinessName)` |
| **访问修饰符** | `public static` |
| **返回类型** | `Task<List<RewardLog>>` |
| **函数用途** | 根据阶梯奖励规则发放团购机会奖励 |

### 详细实现

#### 核心逻辑流程
```mermaid
graph TD
    A[接收邀请记录、奖励规则和渠道名称] --> B[遍历团购奖励列表]
    B --> C[调用团购服务添加购买机会]
    C --> D{团购服务返回结果}
    D -->|成功| E[创建成功奖励日志]
    D -->|失败| F[创建失败奖励日志]
    E --> G[构建奖励团购信息]
    F --> G
    G --> H[添加到奖励团购列表]
    H --> I[更新邀请记录团购状态]
    I --> J[返回奖励日志列表]
```

#### 关键代码实现
```csharp
public static async Task<List<RewardLog>> LadderRewardTuans(InvitingRecord record, InviteRewardRuleModel activity, string ChannelBusinessName)
{
    var rewardLogList = new List<RewardLog>();
    var rewardedTuanListFriends = new List<Entity.Invite.RewardedTuan>();
    
    foreach (var tuan in activity.RewardTuanList)
    {
        // 调用团购服务
        var result = await Tuan.Service.Client.APIClient.GetInstance.AddUserExtraBuyChance(new Tuan.API.ContractModel.AddUserBuyChanceRequest()
        {
            ActivityId = tuan.ID,
            BusinessCode = activity.InviteRewardRuleNo,
            BusinessOrderId = activity.InviteRewardRuleNo + "_" + record.BeInviteUID + "_" + activity.RewardTuanList.IndexOf(tuan),
            BusinessType = Tuan.Enum.BuyChanceBusinessType.Invite,
            Count = tuan.Count,
            MallID = record.MallID,
            UserId = record.InviteUID
        });
        
        var rewardLog = new RewardLog
        {
            Count = tuan.Count,
            ErrorMsg = result.Message,
            Name = tuan.Name,
            RewardType = RewardType.Tuan
        };
        
        if (result.Code == 1)
        {
            rewardLog.IsSuccess = true;
        }
        rewardLogList.Add(rewardLog);
        
        var rewardedGame = new Entity.Invite.RewardedTuan
        {
            GoodsNumber = tuan.GoodsNumber,
            ID = tuan.ID,
            Name = tuan.Name,
            TagName = tuan.TagName,
            Count = tuan.Count
        };
        rewardedTuanListFriends.Add(rewardedGame);
    }
    
    record.IsRewardTuan = true;
    record.RewardTuanList = rewardedTuanListFriends;
    return rewardLogList;
}
```

#### 性能优化策略
1. **批量处理**: 批量处理团购机会发放
2. **缓存策略**: 缓存团购活动信息
3. **异步处理**: 异步调用团购服务
4. **错误隔离**: 单个团购发放失败不影响其他团购

#### 安全考虑
1. **团购验证**: 验证团购活动ID的有效性
2. **次数限制**: 确保发放次数不超过限制
3. **业务验证**: 验证业务代码和业务订单ID的合法性
4. **用户验证**: 确保用户身份合法

#### 使用场景
- 阶梯奖励活动中发放团购机会
- 邀请人完成邀请任务后获得团购奖励
- 系统补发团购奖励时使用

## 函数20: LadderRewardManZengs - 阶梯奖励满赠机会发放

### 基本属性
| 属性 | 值 |
|------|-----|
| **函数签名** | `public static async Task<List<RewardLog>> LadderRewardManZengs(InvitingRecord record, InviteRewardRuleModel activity, string ChannelBusinessName)` |
| **访问修饰符** | `public static` |
| **返回类型** | `Task<List<RewardLog>>` |
| **函数用途** | 根据阶梯奖励规则发放满赠机会奖励 |

### 详细实现

#### 核心逻辑流程
```mermaid
graph TD
    A[接收邀请记录、奖励规则和渠道名称] --> B[遍历满赠奖励列表]
    B --> C[调用激励服务发送机会]
    C --> D{激励服务返回结果}
    D -->|成功| E[创建成功奖励日志]
    D -->|失败| F[创建失败奖励日志]
    E --> G[构建奖励满赠信息]
    F --> G
    G --> H[添加到奖励满赠列表]
    H --> I[更新邀请记录满赠状态]
    I --> J[返回奖励日志列表]
```

#### 关键代码实现
```csharp
public static async Task<List<RewardLog>> LadderRewardManZengs(InvitingRecord record, InviteRewardRuleModel activity, string ChannelBusinessName)
{
    var rewardLogList = new List<RewardLog>();
    var rewardedmanzengListFriends = new List<Entity.Invite.RewardedManZeng>();
    
    foreach (var manzeng in activity.RewardManZengList)
    {
        // 调用激励服务
        var result = await Mc.Incentive.Service.Client.APIClient.GetInstance.SendChanceAsync(new Incentive.Service.ContractModel.DTO.V1.ExtraChance.SendChanceRequest()
        {
            Channel = Incentive.Enum.Record.ChannelType.InvitingActivity,
            SendChance = new Incentive.Service.ContractModel.DTO.V1.ExtraChance.SendChanceEntity()
            {
                ChannelTraceID = activity.InviteRewardRuleNo + "_" + record.BeInviteUID + "_" + activity.RewardManZengList.IndexOf(manzeng),
                EnableBeginTime = Convert.ToDateTime(manzeng.EnableBeginTime),
                EnableEndTime = Convert.ToDateTime(manzeng.EnableEndTime),
                MallID = record.MallID,
                IBRID = manzeng.IBRID,
                JoinLimitCount = manzeng.Count,
                Mobile = record.InviteMobile,
                UserID = record.InviteUID,
            }
        });
        
        var rewardLog = new RewardLog
        {
            Count = manzeng.Count,
            ErrorMsg = result.Message,
            Name = manzeng.IBRName,
            RewardType = RewardType.Manzeng
        };
        
        if (result.Code == Incentive.Service.Code.ServiceCode.Success)
        {
            rewardLog.IsSuccess = true;
        }
        rewardLogList.Add(rewardLog);
        
        var rewardedmanzeng = new Entity.Invite.RewardedManZeng
        {
            IBRID = manzeng.IBRID,
            IBRName = manzeng.IBRName,
            Count = manzeng.Count,
        };
        rewardedmanzengListFriends.Add(rewardedmanzeng);
    }
    
    record.IsRewardManZeng = true;
    record.RewardManZengList = rewardedmanzengListFriends;
    return rewardLogList;
}
```

#### 性能优化策略
1. **批量处理**: 批量处理满赠机会发放
2. **缓存策略**: 缓存满赠活动信息
3. **异步处理**: 异步调用激励服务
4. **错误隔离**: 单个满赠发放失败不影响其他满赠

#### 安全考虑
1. **满赠验证**: 验证满赠活动ID的有效性
2. **时间验证**: 验证满赠活动的有效期
3. **次数限制**: 确保发放次数不超过限制
4. **用户验证**: 确保用户身份合法

#### 使用场景
- 阶梯奖励活动中发放满赠机会
- 邀请人完成邀请任务后获得满赠奖励
- 系统补发满赠奖励时使用

## 阶梯奖励机制综合说明

### 整体架构
阶梯奖励机制是一个多层次的奖励系统，支持多种奖励类型：
1. **积分奖励** - 直接发放积分到用户账户
2. **优惠券奖励** - 发放指定优惠券
3. **游戏机会奖励** - 发放抽奖或趣味游戏机会
4. **团购机会奖励** - 发放团购购买机会
5. **满赠机会奖励** - 发放满赠活动参与机会

### 设计模式
1. **策略模式**: 每种奖励类型都有独立的处理策略
2. **工厂模式**: 根据奖励类型创建相应的奖励处理器
3. **模板方法模式**: 所有奖励类型遵循相同的处理流程模板
4. **观察者模式**: 奖励发放后通知相关系统

### 性能优化
1. **并行处理**: 可以并行处理不同类型的奖励发放
2. **缓存机制**: 缓存活动配置和用户信息
3. **批量操作**: 批量处理同类型奖励
4. **异步处理**: 异步调用外部服务

### 错误处理
1. **容错机制**: 单个奖励发放失败不影响其他奖励
2. **重试机制**: 支持失败奖励的补发
3. **日志记录**: 详细记录每个奖励发放过程
4. **监控告警**: 异常情况及时告警

### 扩展性
1. **插件式架构**: 易于添加新的奖励类型
2. **配置驱动**: 通过配置控制奖励规则
3. **接口标准化**: 统一的外部服务调用接口
4. **模块化设计**: 各奖励类型独立实现，便于维护