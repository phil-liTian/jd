# InviteService.cs 函数文档 (26-30) | 用户数据与奖励记录

## 26. GetInviteStatistics | 获取邀请统计数据

### 功能概述
获取指定用户的邀请统计数据，包括邀请总人数、成功邀请人数、获得奖励次数等关键指标。此函数为邀请活动的参与者提供个人表现概览。

### 技术规格
- **函数签名**: `public static async Task<InviteStatisticsResponse> GetInviteStatistics(InviteStatisticsRequest request)`
- **访问修饰符**: public static
- **异步支持**: 完全支持 async/await 模式
- **返回类型**: InviteStatisticsResponse
- **请求类型**: InviteStatisticsRequest

### 核心实现逻辑
```csharp
// 主要查询逻辑
var totalInviteCount = await invitingRecordRepo.CountAsync(
    e => e.MallID == request.MallID && 
         e.InviteUID == request.UID && 
         e.ActivityID == request.ActivityID);

var successInviteCount = await invitingRecordRepo.CountAsync(
    e => e.MallID == request.MallID && 
         e.InviteUID == request.UID && 
         e.ActivityID == request.ActivityID && 
         e.Status == InviteStatus.Success);

var rewardCount = await invitingRewardLogRepo.CountAsync(
    e => e.MallID == request.MallID && 
         e.InviteUID == request.UID && 
         e.ActivityID == request.ActivityID && 
         e.IsReward);
```

### 性能优化策略
1. **索引优化**: 在 MallID、InviteUID、ActivityID 字段上建立复合索引
2. **查询优化**: 使用 CountAsync 而非查询所有记录后计数
3. **缓存策略**: 对频繁访问的统计数据实施 Redis 缓存
4. **读写分离**: 使用 ReadPreference.PrimaryPreferred 平衡读写负载

### 错误处理机制
- 参数验证：检查 MallID、UID、ActivityID 的有效性
- 空值处理：处理活动不存在的情况
- 异常捕获：捕获 MongoDB 查询异常并返回友好错误信息

### 安全考虑
- 用户权限验证：确保用户只能查询自己的统计数据
- 数据脱敏：不返回敏感用户信息
- 防刷机制：限制查询频率防止恶意调用

### 使用场景示例
```csharp
// 用户查看个人邀请统计
var request = new InviteStatisticsRequest
{
    MallID = 123456,
    UID = 789012,
    ActivityID = 345678
};

var response = await InviteService.GetInviteStatistics(request);
if (response.Code == 1)
{
    Console.WriteLine($"总邀请人数: {response.Data.TotalInviteCount}");
    Console.WriteLine($"成功邀请: {response.Data.SuccessInviteCount}");
    Console.WriteLine($"获得奖励: {response.Data.RewardCount}次");
}
```

## 27. GetUserAndMallCard | 获取用户信息及卡数据

### 功能概述
获取用户的详细信息和会员卡数据，包括用户基本信息（头像、昵称、手机号等）和会员卡的详细信息（卡级别、积分、消费总额等）。

### 技术规格
- **函数签名**: `public static async Task<GetUserAndMallCardResponse> GetUserAndMallCard(CommonRequest request)`
- **访问修饰符**: public static
- **异步支持**: 完全支持 async/await 模式
- **返回类型**: GetUserAndMallCardResponse
- **请求类型**: CommonRequest

### 核心实现逻辑
```csharp
// 查询用户信息
var userReq = new UserGetRequest() { MallID = request.MallID, UID = request.UID };
var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userReq);

// 查询会员卡信息
var mallCardReq = new MallCardGetRequest() { 
    MallID = request.MallID, 
    UserID = request.UID, 
    ISRealBonus = request.ISRealBonus 
};
var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
```

### 性能优化策略
1. **并行查询**: 使用 Task.WhenAll 并行获取用户信息和卡信息
2. **数据聚合**: 一次性返回完整数据，减少客户端多次请求
3. **缓存优化**: 对用户信息和卡信息实施分级缓存策略
4. **字段选择**: 只返回必要的字段，减少数据传输量

### 错误处理机制
- 服务降级：当用户信息或卡信息任一查询失败时，返回部分可用数据
- 超时处理：设置合理的超时时间，避免长时间等待
- 异常包装：将底层服务异常转换为统一的错误码和消息

### 安全考虑
- 权限验证：确保用户只能查询自己的信息
- 数据脱敏：对敏感信息（如手机号）进行脱敏处理
- 访问控制：基于用户角色限制数据访问范围

### 使用场景示例
```csharp
// 用户进入邀请活动页面时获取个人信息
var request = new CommonRequest
{
    MallID = 123456,
    UID = 789012,
    ISRealBonus = true
};

var response = await InviteService.GetUserAndMallCard(request);
if (response.Code == 1)
{
    Console.WriteLine($"用户名: {response.Data.UserName}");
    Console.WriteLine($"卡级别: {response.Data.CardLevel}");
    Console.WriteLine($"总积分: {response.Data.TotalBonus}");
    Console.WriteLine($"卡号: {response.Data.CardNo}");
}
```

## 28. GetInvitedUser | 获取被邀请用户信息

### 功能概述
获取被邀请用户的详细信息和会员卡状态，主要用于邀请活动中的邀请人查看被邀请人的基本信息和会员状态。

### 技术规格
- **函数签名**: `public static async Task<InvitedUserResponse> GetInvitedUser(InvitedUserRequest request)`
- **访问修饰符**: public static
- **异步支持**: 完全支持 async/await 模式
- **返回类型**: InvitedUserResponse
- **请求类型**: InvitedUserRequest

### 核心实现逻辑
```csharp
// 查询邀请人卡信息
var inviteCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(
    new MallCardGetRequest
    {
        MallID = request.MallID,
        UserID = request.InvitedUID
    });

// 查询邀请人用户信息
var inviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(
    new UserGetRequest
    {
        MallID = request.MallID,
        UID = request.InvitedUID
    });
```

### 性能优化策略
1. **并行处理**: 同时查询用户信息和卡信息
2. **数据缓存**: 缓存用户基本信息，减少重复查询
3. **连接复用**: 复用 HTTP 连接，减少连接建立开销
4. **字段精简**: 只返回必要的用户信息字段

### 错误处理机制
- 分级错误处理：分别处理用户信息和卡信息查询失败的情况
- 默认值处理：当某些字段为空时提供合理的默认值
- 异常日志：记录查询异常，便于问题排查

### 安全考虑
- 隐私保护：不返回敏感个人信息
- 访问控制：验证用户是否有权限查看被邀请人信息
- 数据验证：验证被邀请人ID的有效性

### 使用场景示例
```csharp
// 邀请人查看被邀请人信息
var request = new InvitedUserRequest
{
    MallID = 123456,
    InvitedUID = 789012
};

var response = await InviteService.GetInvitedUser(request);
if (response.Code == 1)
{
    Console.WriteLine($"被邀请人: {response.Data.UserName}");
    Console.WriteLine($"头像: {response.Data.Avatar}");
    Console.WriteLine($"昵称: {response.Data.NickName}");
}
```

## 29. GetActivityAndInvitedUser | 获取活动及被邀请用户信息

### 功能概述
获取当前有效的邀请活动信息以及被邀请用户的详细信息，用于邀请活动页面的初始化展示。

### 技术规格
- **函数签名**: `public static async Task<ActivityInvitedUserResponse> GetActivityAndInvitedUser(InvitedUserRequest request)`
- **访问修饰符**: public static
- **异步支持**: 完全支持 async/await 模式
- **返回类型**: ActivityInvitedUserResponse
- **请求类型**: InvitedUserRequest

### 核心实现逻辑
```csharp
// 查询当前有效活动
var filter = Builders<InvitingActivity>.Filter.Where(e => 
    e.MallID == request.MallID && 
    e.Status == Enum.InviteStatus.OnLine && 
    e.StartTime <= DateTime.Now && 
    e.EndTime > DateTime.Now);

// 根据活动类型筛选
if (request.ActivityType.HasValue && request.ActivityType.Value == InviteActivityType.StudentInvite)
{
    filter = Builders<InvitingActivity>.Filter.And(filter, 
        Builders<InvitingActivity>.Filter.Where(e => e.ActivityType == InviteActivityType.StudentInvite));
}
else
{
    filter = Builders<InvitingActivity>.Filter.And(filter, 
        Builders<InvitingActivity>.Filter.Where(e => e.ActivityType != InviteActivityType.StudentInvite));
}

var activity = await invitingActivityRepo.GetAsync(filter);
```

### 性能优化策略
1. **复合查询**: 一次查询获取活动信息和用户信息
2. **索引优化**: 在活动时间字段上建立索引，加速有效活动查询
3. **缓存策略**: 缓存活动信息，减少数据库查询
4. **预加载**: 预加载活动相关的配置信息

### 错误处理机制
- 活动不存在处理：当无有效活动时返回友好的提示信息
- 服务降级：当部分服务不可用时，返回可用数据
- 超时控制：设置合理的查询超时时间

### 安全考虑
- 活动状态验证：确保只返回上线状态的活动
- 时间验证：验证活动是否在有效时间范围内
- 权限验证：验证用户是否有权限参与该活动

### 使用场景示例
```csharp
// 用户进入邀请活动页面时获取活动信息和个人信息
var request = new InvitedUserRequest
{
    MallID = 123456,
    InvitedUID = 789012,
    ActivityType = InviteActivityType.NormalInvite
};

var response = await InviteService.GetActivityAndInvitedUser(request);
if (response.Code == 1)
{
    Console.WriteLine($"活动名称: {response.Data.Activity.Name}");
    Console.WriteLine($"活动时间: {response.Data.Activity.StartTime} - {response.Data.Activity.EndTime}");
    Console.WriteLine($"用户名称: {response.Data.User.UserName}");
    Console.WriteLine($"微信二维码: {response.Data.WeiXinQrCode}");
}
```

## 30. GetInvitedUserName | 获取被邀请用户名称

### 功能概述
获取被邀请用户的名称信息，主要用于消息通知和展示场景，是一个轻量级的用户信息查询接口。

### 技术规格
- **函数签名**: `public static async Task<ContractModel.ResponseModel<string>> GetInvitedUserName(InvitedUserNameRequest request)`
- **访问修饰符**: public static
- **异步支持**: 完全支持 async/await 模式
- **返回类型**: ContractModel.ResponseModel<string>
- **请求类型**: InvitedUserNameRequest

### 核心实现逻辑
```csharp
// 查询用户信息
var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(
    new UserGetRequest()
    {
        MallID = request.MallID,
        UID = request.InvitedUID
    });

// 优先返回用户名，如果用户名为空则返回昵称
if (userInfo.Code == 1)
{
    var userName = userInfo.Data.UserName;
    if (string.IsNullOrEmpty(userName))
    {
        userName = userInfo.Data.NickName;
    }
    return new ContractModel.ResponseModel<string>
    {
        Code = 1,
        Data = userName
    };
}
```

### 性能优化策略
1. **轻量级查询**: 只查询必要的用户名称字段
2. **缓存优化**: 缓存用户名称信息，减少重复查询
3. **快速失败**: 当用户信息不存在时快速返回错误
4. **连接复用**: 复用 HTTP 连接，减少连接建立开销

### 错误处理机制
- 空值处理：当用户名为空时使用昵称作为备选
- 异常捕获：捕获用户信息查询异常
- 默认值：当用户信息和昵称都不可用时提供默认名称

### 安全考虑
- 最小权限：只获取用户的名称信息，不泄露其他敏感信息
- 输入验证：验证用户ID的有效性
- 访问控制：确保调用者有权限获取该用户信息

### 使用场景示例
```csharp
// 在消息通知中获取用户名称
var request = new InvitedUserNameRequest
{
    MallID = 123456,
    InvitedUID = 789012
};

var response = await InviteService.GetInvitedUserName(request);
if (response.Code == 1)
{
    Console.WriteLine($"用户名称: {response.Data}");
    // 用于消息通知: "张三邀请您参与活动"
}
```

---

## 性能优化总结

### 26-30 函数性能特点
1. **数据聚合查询**: 多个函数需要同时查询用户信息和卡信息，采用并行查询策略
2. **缓存策略**: 对用户基本信息实施分级缓存，减少重复查询
3. **索引优化**: 在关键查询字段上建立复合索引，提高查询效率
4. **连接复用**: 复用 HTTP 连接，减少连接建立和销毁的开销

### 推荐优化实践
1. **Redis 缓存**: 对用户信息和卡信息实施 Redis 缓存，设置合理的过期时间
2. **数据库索引**: 在 MallID、UID、ActivityID 等字段上建立复合索引
3. **查询优化**: 使用投影查询只返回必要字段，减少数据传输量
4. **批量操作**: 对于批量用户查询，使用批量接口减少网络往返

## 安全最佳实践

### 数据保护
1. **权限验证**: 所有函数都需要验证用户权限，确保用户只能访问自己的数据
2. **数据脱敏**: 对手机号等敏感信息进行脱敏处理
3. **输入验证**: 严格验证所有输入参数的有效性

### 访问控制
1. **用户认证**: 确保调用者已通过身份认证
2. **角色验证**: 基于用户角色限制数据访问范围
3. **频率限制**: 实施调用频率限制，防止恶意调用

## 错误处理策略

### 异常分类
1. **业务异常**: 活动不存在、用户不存在等业务逻辑异常
2. **系统异常**: 数据库连接失败、服务调用超时等系统异常
3. **参数异常**: 参数格式错误、必填参数缺失等输入异常

### 处理机制
1. **分级处理**: 根据异常类型采取不同的处理策略
2. **友好提示**: 向用户返回友好的错误信息
3. **日志记录**: 详细记录异常信息，便于问题排查
4. **监控告警**: 对系统异常实施监控告警机制

## 监控与运维

### 关键指标
1. **响应时间**: 监控各函数的平均响应时间
2. **成功率**: 监控各函数的成功率
3. **错误率**: 监控各类异常的发生频率
4. **资源使用**: 监控数据库连接、内存使用等资源指标

### 告警策略
1. **性能告警**: 当响应时间超过阈值时触发告警
2. **错误告警**: 当错误率超过阈值时触发告警
3. **容量告警**: 当资源使用接近上限时触发告警

## 扩展建议

### 功能增强
1. **批量查询**: 增加批量获取用户统计数据的接口
2. **数据导出**: 提供邀请数据的导出功能
3. **实时统计**: 实现邀请数据的实时统计和展示
4. **排行榜**: 增加邀请排行榜功能，提高用户参与度

### 架构优化
1. **微服务拆分**: 将用户数据和奖励记录拆分为独立微服务
2. **事件驱动**: 使用消息队列实现异步数据更新
3. **读写分离**: 实施读写分离，提高系统吞吐量
4. **分库分表**: 当数据量增大时考虑分库分表策略