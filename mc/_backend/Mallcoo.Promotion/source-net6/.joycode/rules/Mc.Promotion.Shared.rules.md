# Mc.Promotion.Shared - 共享库项目规则

## 项目概述
Mc.Promotion.Shared是营销活动的共享库项目，包含系统中各个项目共享的代码，如基础仓储、通用代码、服务契约模型等。

## 项目结构
```
Mc.Promotion.Shared/
├── Mc.Promotion.BaseRepository/       # 基础仓储层
├── Mc.Promotion.Code/                # 通用代码和枚举
└── Mc.Promotion.Service.ContractModel/ # 服务契约模型
```

## 核心内容

### 1. 基础仓储 (Mc.Promotion.BaseRepository/)

#### 功能
- 提供通用的数据访问接口
- 实现基础的CRUD操作
- 提供查询构建器
- 支持事务管理
- 支持多种数据库

#### 主要类
- BaseRepository - 基础仓储类
- RepositoryContainer - 仓储容器，用于依赖注入
- IRepository - 仓储接口
- IDbContext - 数据库上下文接口

#### 使用规范
- 所有具体的Repository应继承自BaseRepository或实现IRepository
- 使用RepositoryContainer注册和获取仓储实例
- 基础仓储提供通用的增删改查方法
- 复杂查询在具体Repository中实现

### 2. 通用代码 (Mc.Promotion.Code/)

#### 功能
- 定义系统中使用的枚举类型
- 定义常量
- 提供通用工具方法
- 定义配置项

#### 主要内容
- 活动状态枚举（ActivityStatus）
- 订单状态枚举（OrderStatus）
- 促销类型枚举（PromotionType）
- 支付状态枚举（PaymentStatus）
- 退款状态枚举（RefundStatus）
- 其他业务相关的枚举

#### 使用规范
- 枚举使用PascalCase命名
- 枚举值使用PascalCase命名
- 为枚举值添加Description特性
- 常量使用const或static readonly
- 工具方法应为静态方法

### 3. 服务契约模型 (Mc.Promotion.Service.ContractModel/)

#### 功能
- 定义服务间调用的契约模型
- 包含请求和响应模型
- 定义数据传输对象（DTO）
- 定义接口契约

#### 主要目录结构
```
Mc.Promotion.Service.ContractModel/
├── Activity/                          # 活动相关模型
├── Promotion/                         # 促销相关模型
├── CouponConsume/                     # 优惠券消费模型
└── Model/                             # 通用模型
```

#### 主要模型
- 活动模型（ActivityModel、PromotionModel）
- 订单模型（PromotionOrderModel）
- 商场模型（MallInfoModel）
- 优惠券模型（CouponModel）
- 响应模型（ResponseModel）

#### 使用规范
- 使用DataAnnotations进行数据验证
- 模型使用PascalCase命名
- JSON属性使用JsonProperty特性指定
- 敏感字段使用JsonIgnore排除
- 请求模型以Request或Input结尾
- 响应模型以Response或Output结尾

## 开发规范

### 命名规范
- 类名使用PascalCase
- 方法名使用PascalCase
- 属性名使用PascalCase
- 私有字段使用_camelCase
- 常量使用UPPER_CASE

### 代码组织
- 相关的类放在同一个命名空间下
- 按功能模块组织代码
- 接口和实现分离
- 使用partial类分割大型类

### 依赖管理
- 共享库不应依赖其他业务项目
- 只依赖基础的.NET框架库
- 使用NuGet管理第三方依赖
- 避免循环依赖

### 版本控制
- 重大变更需要升级主版本号
- 新增功能升级次版本号
- Bug修复升级修订版本号
- 保持向后兼容性

### 文档规范
- 公共API需要XML注释
- 复杂逻辑需要代码注释
- 使用///进行文档注释
- 说明参数、返回值、异常

### 性能考虑
- 避免在共享库中使用静态状态
- 避免在共享库中进行IO操作
- 使用延迟加载优化性能
- 考虑线程安全问题

## 常见使用场景

### 使用基础仓储
```csharp
// 注册仓储
RepositoryContainer.Register<IActivityRepo, ActivityRepo>();

// 获取仓储
var repo = RepositoryContainer.Resolve<IActivityRepo>();
```

### 使用枚举
```csharp
public enum ActivityStatus
{
    [Description("未开始")]
    NotStarted = 0,
    
    [Description("进行中")]
    InProgress = 1,
    
    [Description("已结束")]
    Ended = 2
}
```

### 使用契约模型
```csharp
public class ActivityRequest
{
    [Required]
    public string ActivityId { get; set; }
    
    public string ActivityName { get; set; }
}
```

## 注意事项
1. 共享库的变更会影响所有引用它的项目
2. 重大变更需要通知所有相关团队
3. 避免在共享库中实现业务逻辑
4. 共享库应该保持稳定和可靠
5. 严格控制共享库的依赖
6. 及时更新共享库的文档
7. 进行充分的单元测试
8. 保持API的向后兼容性

## 技术栈
- .NET 6.0
- Entity Framework Core
- DataAnnotations
- Newtonsoft.Json
- System.ComponentModel.Annotations

## 与其他项目的关系
- Mc.Promotion.MP - 使用基础仓储和契约模型
- Mc.Promotion.MPAPI - 使用基础仓储和契约模型
- Mc.Promotion.Service - 使用基础仓储和契约模型
- Mc.Promotion.Task - 使用基础仓储和契约模型
- Mc.Promotion.Repository - 继承基础仓储

## 共享库设计原则
1. 单一职责 - 每个类只做一件事
2. 开闭原则 - 对扩展开放，对修改关闭
3. 依赖倒置 - 依赖抽象而非具体实现
4. 接口隔离 - 使用小而专的接口
5. 最小依赖 - 只依赖必要的组件