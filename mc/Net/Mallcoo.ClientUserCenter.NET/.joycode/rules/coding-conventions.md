# 编码规范

## 命名规范

### C# 命名

| 类别 | 规范 | 示例 |
|------|------|------|
| 命名空间 | PascalCase, 以Mc.ClientUser开头 | `Mc.ClientUser.Service`, `Mc.ClientUser.Business` |
| 类名 | PascalCase | `MallCardService`, `UserBusiness` |
| Controller | `{Feature}Controller` | `UserController`, `BonusController` |
| Repository | `{Entity}Repo` 或 `{Entity}Repository` | `MallCardRepo`, `UserRepo` |
| ES Repository | `{Entity}Repo_ES` | `MallCardRepo_ES`, `UserRepo_ES` |
| Business | `{Feature}Business` | `UserBusiness`, `MemberBusiness` |
| Service(静态类) | `{Feature}Service` | `UserService`, `BonusService` |
| 实体类 | PascalCase名词 | `MallCard`, `AddMember`, `UserSNSInfo` |
| Filter/Attribute | `{Name}Attribute` | `CheckLoginAttribute`, `GlobalConfigAttribute` |
| 契约模型 | `{Name}CModel` / `{Name}Request` / `{Name}Response` | `MallCardSettingCModel` |
| 缓存类 | `{Name}Cache` / `{Name}CacheBase` | `UserTokenCache`, `BlowMallCache` |
| 枚举 | PascalCase | `MallCardStatus`, `BonusType` |
| 接口 | I前缀 + PascalCase | `IAuthorize`, `IContractModel` |
| 私有字段 | camelCase (无前缀) | `userRepo`, `mallCardCache` |
| 方法 | PascalCase | `GetUserInfo`, `PostMallCard` |
| 参数 | camelCase | `mallId`, `userId`, `pageIndex` |
| 常量 | PascalCase | `MaxRetryCount`, `DefaultPageSize` |

### 文件命名

| 类别 | 规范 | 示例 |
|------|------|------|
| C#文件 | 与类名一致 | `UserController.cs`, `MallCardRepo.cs` |
| 视图文件 | PascalCase | `UserList.cshtml`, `UserListView.cshtml` |
| JS文件 | 小写+连字符或小驼峰 | `userlist.js`, `mallcard-edit.js` |
| CSS文件 | 小写+连字符 | `style-mp.css`, `style-metronic.css` |

## 代码组织规范

### Controller规范

```csharp
[Route("[controller]/[action]")]
[ApiController]
public class XxxController : BaseApiController
{
    [HttpPost]
    public ResponseModel<XxxResponse> ActionName([FromBody] XxxRequest request)
    {
        // 1. 参数校验
        // 2. 调用Service/Business层
        // 3. 返回响应
    }
}
```

- 所有API接口使用 `[HttpPost]`
- 路由模式: `[Route("[controller]/[action]")]`
- Controller中不写业务逻辑，只做参数校验和调用转发
- 复杂Controller使用 `partial class` 拆分到多个文件

### Service层规范(Service项目)

```csharp
public static class XxxService
{
    public static ResponseModel<TData> MethodName(RequestModel<TRequest> request)
    {
        var result = new ResponseModel<TData>();
        try
        {
            // 业务逻辑
            result.Code = CodeEnum.Success.GetValue();
            result.Data = data;
        }
        catch (Exception ex)
        {
            result.Code = CodeEnum.SystemError.GetValue();
            result.Message = ex.Message;
        }
        return result;
    }
}
```

- Service层是**静态类+静态方法**
- 业务错误通过ResponseModel的Code返回，不抛异常
- 只有系统异常才catch并设置错误码

### Business层规范

```csharp
public class XxxBusiness
{
    public XxxResult DoSomething(XxxParam param)
    {
        var repo = RepositoryContainer.Resolve<XxxRepo>();
        // 业务逻辑
    }
}
```

- Business类是普通类，通过DI注册为Singleton
- 内部通过 `RepositoryContainer.Resolve<T>()` 获取Repository

### Repository规范

```csharp
public class XxxRepo : ClientUserBaseRepository_Mongo<XxxEntity, long>
{
    public XxxEntity GetById(long id)
    {
        var filter = Filter.Eq(x => x.Id, id);
        return FindOne(filter);
    }
}
```

- 继承对应的Base类
- MongoDB操作使用强类型FilterDefinition
- 自动注册(通过RepositoryContainer扫描)

## 依赖注入规范

| 生命周期 | 适用类型 |
|----------|----------|
| Singleton | Repository, Business, Cache, MQ |
| Scoped | ES Repository (`*Repo_ES`) |
| Static | Service层(静态类) |

### 注册方式

```csharp
// Repository - 自动扫描注册
services.AddRepositoryContainer();

// Business - 手动注册
services.TryAddSingleton<XxxBusiness>();

// ES Repository - Scoped注册
services.TryAddScoped<XxxRepo_ES>();

// Service Client - 静态初始化
Mc.ClientUser.Service.Client.APIClient.Init(rpcHttpClient);
```

## 响应模型规范

### Service层响应

```csharp
// 有数据返回
ResponseModel<TData> { Code = 1, Data = data, Message = "" }

// 无数据返回(操作结果)
ResponseModel { Code = 1, Message = "操作成功" }

// 错误
ResponseModel { Code = -1, Message = "错误描述" }
```

- Code = 1 表示成功
- Code = -1 或其他非1值表示失败

### WebApi层响应(EnvelopeResult)

```csharp
var result = EnvelopeResult<T>.Empty();
result.WithOK();                              // 成功
result.With(CodeEnum.ParamsError);            // 错误
result.With(response.Code, response.Message); // 透传
```

### MP层响应

```csharp
JsonResult(new { success = true, msg = "操作成功!", data = obj });
JsonResult(new { success = false, msg = "操作失败!", data = obj });
```

## 异常处理规范

1. Service层: 业务错误通过Code返回，不抛异常
2. Controller层: 通过全局ExceptionFilter捕获
3. 特定异常类型:
   - `UserTokenErrorException` - Token无效
   - `BlowMallError` - 商场配置错误
   - `FormatException` - 参数格式错误
   - `ArgumentException` - 参数无效
4. 禁止吞掉异常，必须记录日志

## 日志规范

- 使用NLog，JSON结构化输出
- 环境变量: `MC_APP_NAME`, `MC_POD_IP`, `MC_POD_HOST_IP`, `MC_POD_NAME`
- 业务日志通过 `Mallcoo.BzLog.RMQ.RabbitMQClient` 发送到RabbitMQ
- 关键业务操作必须记录traceId

## 序列化规范

### JSON (Newtonsoft.Json)
- 属性名: PascalCase (DefaultContractResolver)
- 空值处理: NullValueHandling.Ignore
- 日期格式: `yyyy-MM-dd HH:mm:ss` 或 `yyyy/MM/dd HH:mm:ss`
- 自定义转换器: `CustomNumbericDefaultValueConverter` (null/空字符串转默认数值)

### MsgPack
- 用于服务间RPC通信
- 用于Redis缓存序列化

## 认证授权规范

| 项目 | 认证方式 | 标记 |
|------|----------|------|
| WebApi (API) | UserToken (请求头) | `[CheckUserToken]` |
| MP (后台) | Session/Cookie登录 | `[CheckLogin]` + IAuthorize |
| Service Host | RequestModel.Header.Token | GlobalConfigAttribute提取 |

## 代码风格要求

1. 不添加不必要的注释
2. 方法体保持简短，复杂逻辑拆分为私有方法
3. 使用 `var` 进行类型推断
4. 字符串拼接使用 `$""` 插值或StringBuilder
5. 集合操作优先使用LINQ
6. 异步方法后缀加 `Async` (如有)
7. 保持与周围代码风格一致
