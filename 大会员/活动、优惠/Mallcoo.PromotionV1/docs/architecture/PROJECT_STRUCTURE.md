# 项目结构文档

## 项目概述

本文档记录 Mallcoo.PromotionV1 项目的整体架构和模块结构，帮助开发者快速定位需要修改的代码位置。

**最后更新时间：** 2026-06-18

---

## 目录结构

```
Mallcoo.PromotionV1/
├── source-net6/                          # 源代码目录
│   ├── Mc.MallPromotion.ClientApp.sln    # 主解决方案文件
│   │
│   ├── Mc.MallPromotion.ClientApp/       # 主应用项目目录
│   │   │
│   │   ├── Mc.Mall.ClientApp.ActivityEntity/     # 实体层 (MongoDB实体)
│   │   │   ├── Promotion.cs                      # 活动实体
│   │   │   ├── PromotionOrder.cs                 # 活动订单实体
│   │   │   ├── PromotionSign.cs                  # 活动报名实体
│   │   │   └── ActPromotion.cs                   # 活动扩展实体
│   │   │
│   │   ├── Mc.Mall.ClientApp.Repository/         # 数据访问层
│   │   │   ├── PromotionRepo.cs                  # 活动仓储
│   │   │   ├── PromotionOrderRepo.cs             # 订单仓储
│   │   │   ├── PromotionSignRepo.cs              # 报名仓储
│   │   │   ├── PromotionSessionRepo.cs           # 场次仓储
│   │   │   ├── BasicDictRepo.cs                  # 基础字典仓储
│   │   │   └── [其他仓储文件...]
│   │   │
│   │   ├── Mc.Mall.ClientApp.Service/            # 服务层 (业务逻辑)
│   │   │   ├── ActivityService.cs                # 活动服务 (核心业务)
│   │   │   ├── PromotionService.cs               # 优惠服务
│   │   │   ├── PromotionSignService.cs           # 报名服务
│   │   │   ├── ActivityOrderService.cs           # 订单服务
│   │   │   ├── ActivityRemindService.cs          # 提醒服务
│   │   │   ├── ActivityPreferentialService.cs    # 优惠服务
│   │   │   ├── MallService.cs                    # 商场服务
│   │   │   ├── ShopService.cs                    # 店铺服务
│   │   │   ├── CacheUtil/                        # 缓存工具
│   │   │   │   ├── HuiLocalCache.cs              # 本地缓存
│   │   │   │   └── InMemDataCache.cs             # 内存缓存
│   │   │   ├── Extensions/                       # 扩展方法
│   │   │   │   └── ServiceCollectionExtensions.cs
│   │   │   └── [其他服务文件...]
│   │   │
│   │   ├── Mc.Mall.ClientApp.Service.ContractModel/  # 契约模型层 (DTOs)
│   │   │   ├── ResponseModel.cs                     # 响应模型基类
│   │   │   ├── Activity/                            # 活动相关模型
│   │   │   │   ├── ActivityModel.cs                # 活动模型
│   │   │   │   ├── ActivitySessionModel.cs         # 场次模型
│   │   │   │   └── ActivityInfoConfirmModel.cs     # 确认信息模型
│   │   │   └── [其他模型文件...]
│   │   │
│   │   ├── Mc.Mall.ClientApp.Business/          # 业务逻辑层 (定制业务)
│   │   │   ├── ServiceCollectionExtensions.cs   # 服务注册扩展
│   │   │   └── Restaurant/                      # 餐饮业务
│   │   │       └── RestaurantBus/              # 排队业务
│   │   │
│   │   ├── Mc.Mall.ClientApp.API.HostCore/     # API 层 (RESTful API)
│   │   │   ├── Controllers/                     # API 控制器
│   │   │   │   ├── ActivityController.cs       # 活动API (核心)
│   │   │   │   ├── PromotionController.cs      # 优惠API
│   │   │   │   ├── OrderController.cs          # 订单API
│   │   │   │   ├── ShopController.cs           # 店铺API
│   │   │   │   ├── CommonController.cs         # 公共API
│   │   │   │   └── BaseApiController.cs        # API基类
│   │   │   ├── appsettings.json                # 配置文件
│   │   │   └── appsettings.{env}.json          # 环境配置
│   │   │
│   │   └── Mc.Mall.ClientApp.WebSite/          # Web 层 (MVC网站)
│   │       ├── Controllers/                    # MVC 控制器
│   │       │   ├── ActivityController.cs       # 活动页面控制器
│   │       │   ├── PromotionController.cs      # 优惠页面控制器
│   │       │   ├── HomeController.cs           # 首页控制器
│   │       │   └── BaseController.cs           # MVC基类
│   │       ├── App_Start/                      # 启动配置
│   │       │   └── ServiceConfig.cs            # 服务配置
│   │       ├── Middleware/                     # 中间件
│   │       │   └── MpVerifyMiddleware.cs       # 微信公众号验证
│   │       ├── Filters/                        # 过滤器
│   │       ├── Util/                           # 工具类
│   │       │   └── WebConfig.cs                # Web配置
│   │       └── Program.cs                      # 程序入口
│   │
│   └── Mc.MallPromotion.ClientApp.Shared/      # 共享项目
│       └── Mc.Mall.ClientApp.BaseRepository/   # 基础仓储
│           ├── MallBaseRepository_Mongo.cs     # MongoDB基础仓储
│           ├── MallSPBaseRepository_Mongo.cs   # MongoDB存储过程仓储
│           ├── DBConfigHelp.cs                 # 数据库配置
│           └── ConfigRepository_Mongo.cs       # 配置仓储
│
└── docs/                                        # 文档目录
    ├── architecture/                            # 架构文档
    │   └── PROJECT_STRUCTURE.md                # 项目结构文档 (本文件)
    ├── change-records/                          # 变更记录
    │   └── CHANGELOG_TEMPLATE.md               # 变更模板
    └── module-index/                            # 模块索引
        ├── ACTIVITY_MODULE.md                  # 活动模块索引
        ├── PROMOTION_MODULE.md                 # 优惠模块索引
        ├── ORDER_MODULE.md                     # 订单模块索引
        └── PAYMENT_MODULE.md                   # 支付模块索引
```

---

## 架构层次说明

### 1. 实体层 (ActivityEntity)

**职责：** 定义数据库实体，映射 MongoDB 集合

**关键文件：**
- `ActPromotion.cs` - 活动主实体
- `PromotionOrder.cs` - 活动订单实体
- `PromotionSign.cs` - 活动报名实体

**修改场景：**
- 新增数据库字段
- 修改实体属性
- 添加新实体

---

### 2. 数据访问层 (Repository)

**职责：** 封装数据库操作，提供 CRUD 接口

**关键文件：**
- `PromotionRepo.cs` - 活动查询、列表获取
- `PromotionSignRepo.cs` - 报名记录管理
- `PromotionOrderRepo.cs` - 订单管理
- `PromotionSessionRepo.cs` - 场次管理

**修改场景：**
- 新增查询方法
- 修改数据库查询逻辑
- 添加新的数据过滤条件

---

### 3. 服务层 (Service)

**职责：** 实现核心业务逻辑，协调多个仓储

**关键文件：**
- `ActivityService.cs` - 活动核心业务（查询、报名、场次选择）
- `PromotionSignService.cs` - 报名业务逻辑
- `ActivityOrderService.cs` - 订单业务逻辑
- `ActivityRemindService.cs` - 提醒业务逻辑

**修改场景：**
- 新增业务逻辑
- 修改业务规则
- 调整业务流程
- 添加缓存策略

---

### 4. 契约模型层 (Service.ContractModel)

**职责：** 定义 API 请求/响应模型 (DTOs)

**关键文件：**
- `ResponseModel.cs` - 统一响应模型
- `Activity/ActivityModel.cs` - 活动详情模型
- `Activity/ActivitySessionModel.cs` - 场次模型

**修改场景：**
- 新增 API 接口
- 修改接口参数
- 调整返回数据结构

---

### 5. API 层 (API.HostCore)

**职责：** 提供 RESTful API 接口，处理 HTTP 请求

**关键文件：**
- `ActivityController.cs` - 活动相关 API
  - `GetActivityInfo` - 获取活动详情
  - `GetSignUpInfo` - 获取报名信息
  - `SignUp` - 活动报名
  - `GetSignList` - 报名记录列表
  - `GetChoiseSessionList` - 获取可选场次

**修改场景：**
- 新增 API 接口
- 修改接口逻辑
- 添加权限验证
- 调整响应格式

---

### 6. Web 层 (WebSite)

**职责：** 提供 MVC 页面，处理页面请求

**关键文件：**
- `ActivityController.cs` - 活动页面控制器
- `PromotionController.cs` - 优惠页面控制器
- `Program.cs` - 应用启动配置

**修改场景：**
- 新增页面
- 修改页面路由
- 调整页面跳转逻辑

---

## 核心业务流程

### 活动报名流程

```
用户请求报名
    ↓
API: ActivityController.SignUp()
    ↓
Service: ActivityService.ActivitySignUp()
    ↓
验证: 检查活动状态、场次、名额
    ↓
Repository: 
  - PromotionRepo (获取活动信息)
  - PromotionSessionRepo (检查场次)
  - PromotionSignRepo (创建报名记录)
    ↓
创建订单: PromotionOrderRepo
    ↓
返回结果: ActivitySubmitSignInfoResponse
```

### 活动查询流程

```
用户查询活动详情
    ↓
API: ActivityController.GetActivityInfo()
    ↓
Service: ActivityService.GetActivityDetail()
    ↓
缓存: HuiLocalCache<Promotion>
    ↓
Repository: PromotionRepo.GetAsync()
    ↓
关联查询:
  - PromotionSessionRepo (场次信息)
  - PromotionSignRepo (报名状态)
    ↓
数据转换: GetData() 方法
    ↓
返回结果: ActivityResponse
```

---

## 技术栈

- **框架：** .NET 6
- **数据库：** MongoDB
- **缓存：** Redis + 本地内存缓存
- **依赖注入：** Microsoft.Extensions.DependencyInjection
- **RPC通信：** Raven.Rpc.HttpProtocol
- **消息队列：** RabbitMQ (Raven.Message.RabbitMQ)

---

## 如何使用本文档

### 修改需求时

1. **确定修改范围**
   - 阅读 [模块索引](../module-index/) 找到相关模块
   - 查看架构层次说明确定修改层级

2. **定位修改位置**
   - 查看目录结构找到对应文件
   - 阅读关键文件说明理解文件职责

3. **记录变更**
   - 在 [change-records](../change-records/) 创建变更记录
   - 更新相关模块索引

### 添加新功能时

1. **确定功能层级**
   - 实体层：添加数据库实体
   - 仓储层：添加数据访问方法
   - 服务层：添加业务逻辑
   - API层：添加接口
   - 模型层：添加请求/响应模型

2. **遵循命名规范**
   - 实体：名词（如 `ActivitySign`）
   - 仓储：实体名 + Repo（如 `ActivitySignRepo`）
   - 服务：功能名 + Service（如 `ActivitySignService`）
   - 控制器：功能名 + Controller（如 `ActivityController`）

---

## 相关文档

- [AGENTS.md](../../AGENTS.md) - 开发规范指南
- [变更记录模板](../change-records/CHANGELOG_TEMPLATE.md)
- [活动模块索引](../module-index/ACTIVITY_MODULE.md)
- [优惠模块索引](../module-index/PROMOTION_MODULE.md)
- [订单模块索引](../module-index/ORDER_MODULE.md)

---

## 维护说明

- 本文档应随项目结构变化及时更新
- 每次重大修改后更新"最后更新时间"
- 新增模块时在相应章节添加说明
