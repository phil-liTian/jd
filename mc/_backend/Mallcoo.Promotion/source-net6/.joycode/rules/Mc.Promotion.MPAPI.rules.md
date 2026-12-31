# Mc.Promotion.MPAPI - 移动端API项目规则

## 项目概述
Mc.Promotion.MPAPI是营销活动的移动端API服务，提供RESTful接口供移动端APP或小程序调用，用于查询活动信息、参与活动、订单处理等功能。

## 项目结构
```
Mc.Promotion.MPAPI/
├── Mc.Promotion.MPAPI.ContractModel/  # API契约模型（请求/响应模型）
├── Mc.Promotion.MPAPI.HostCore/       # API宿主（ASP.NET Core Web API）
├── Mc.Promotion.MPAPI.Repository/     # 数据访问层
└── Mc.Promotion.MPAPI.Service/        # 服务层
```

## 核心功能模块

### 1. 活动服务 (Service/ActivityService.cs)
- 活动列表查询
- 活动详情查询
- 活动报名
- 活动签到

### 2. 活动场次服务 (Service/ActivitySessionService.cs)
- 场次列表查询
- 场次详情查询
- 场次报名
- 场次名额查询

### 3. 活动订单服务 (Service/ActivityOrderService.cs)
- 订单创建
- 订单查询
- 订单状态更新
- 订单取消

### 4. 活动签到服务 (Service/ActivitySignService.cs)
- 签到验证
- 签到记录查询
- 签到二维码生成

### 5. 自定义活动服务 (Service/ActCustomizedService.cs)
- 自定义活动处理
- 活动个性化配置

## 开发规范

### API接口规范
- 使用ASP.NET Core Web API框架
- 使用RESTful风格设计API
- 所有API返回统一的Response_Model包装
- 使用Newtonsoft.Json进行JSON序列化
- 启用Swagger文档（使用OpenAPI）

### Controller规范
- 使用[Route]特性定义路由
- 使用[HttpGet]、[HttpPost]等HTTP方法特性
- 使用参数验证特性（如[Required]）
- 返回统一的API响应格式

### Service规范
- Service类位于Mc.Promotion.MPAPI.Service目录
- 使用依赖注入获取Repository实例
- 业务逻辑处理在Service层
- 返回ContractModel中定义的模型

### ContractModel规范
- Request_Model目录存放请求模型
- Response_Model目录存放响应模型
- Model目录存放通用模型
- 所有模型应使用DataAnnotations进行验证

### Repository规范
- Repository位于Mc.Promotion.MPAPI.Repository目录
- 继承自基础仓储接口
- 使用RepositoryContainer注入

## 配置管理
- 使用appsettings.json进行配置
- 支持多环境配置（Development、Test、Product）
- 配置通过IOptions模式注入

## 认证与授权
- 使用Raven.RPC.Tracing进行链路追踪
- 启用TracingFilter进行请求追踪
- 用户信息通过Mallcoo.MP框架获取

## API响应格式
```csharp
{
  "code": 200,
  "message": "success",
  "data": { ... }
}
```

## 数据访问
- 使用Mc.Promotion.MPAPI.Repository进行数据访问
- 可能使用MongoDB或其他数据库
- 使用缓存优化查询性能

## 日志记录
- 使用NLog进行日志记录
- 配置文件：NLog.config
- 记录API请求、响应、异常等

## 注意事项
1. 所有API需要处理异常并返回友好的错误信息
2. 敏感数据不要直接返回
3. 接口需要做好参数验证
4. 使用Swagger文档方便前端对接
5. 注意跨域配置

## 技术栈
- ASP.NET Core 6.0 Web API
- Swagger/OpenAPI（API文档）
- Raven.RPC（RPC框架）
- NLog（日志）
- Newtonsoft.Json（JSON序列化）