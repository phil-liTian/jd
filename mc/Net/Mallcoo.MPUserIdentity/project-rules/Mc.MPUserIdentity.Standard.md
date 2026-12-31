# Mc.MPUserIdentity.Standard 项目规则

## 项目概述
标准化组件库，提供跨平台的认证客户端组件，支持.NET Standard。

## 核心职责
- 提供.NET Standard版本的认证客户端
- 支持跨平台应用集成
- 提供MVC和WebApi的认证过滤器
- 提供统一的认证API客户端

## 主要文件结构
```
Mc.MPUserIdentity.AuthService.Client/
├── AuthAPIClient.cs - 认证API客户端
├── WebSiteAuth.cs - 网站认证
├── HttpContextData.cs - HTTP上下文数据
└── HttpContextExtensions.cs - HTTP上下文扩展

Mc.MPUserIdentity.AuthService.Client.Mvc/
├── CheckTokenAttribute.cs - MVC令牌检查过滤器
├── InnerAuth.cs - 内部认证
├── JsonDataResult.cs - JSON数据结果
└── HttpContextExtension.cs - HTTP上下文扩展

Mc.MPUserIdentity.Web.Test/
├── Controllers/ - 测试控制器
├── Views/ - 测试视图
├── wwwroot/ - 静态资源
└── appsettings.json - 应用配置
```

## 开发规范
1. 遵循.NET Standard规范
2. 兼容.NET Framework和.NET Core
3. 使用异步编程模式
4. API设计保持简洁
5. 提供完整的XML文档注释

## MVC过滤器使用
```csharp
// 在Controller或Action上使用
[CheckToken]
public class MyController : Controller
{
    // 访问令牌会自动验证
}

// 忽略商城检查
[IgnoreCheckMall]
public class NoCheckMallController : Controller
{
    // 不检查商城权限
}
```

## 认证流程
1. 应用引用AuthService.Client.Mvc
2. 配置认证服务地址
3. 在Controller或Action上添加CheckToken特性
4. 过滤器自动验证令牌有效性
5. 验证失败返回401未授权

## 配置要求
1. 配置AuthService地址
2. 配置Redis连接（如需缓存）
3. 配置超时时间
4. 配置重试策略
5. 配置日志级别

## 依赖关系
- 使用HttpClient进行HTTP调用
- 依赖System.Text.Json进行JSON序列化
- 可被.NET Framework和.NET Core项目引用

## 注意事项
- 保持API向后兼容
- 处理网络异常和超时
- 令牌刷新机制要完善
- 线程安全考虑
- 内存泄漏预防