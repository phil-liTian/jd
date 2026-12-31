# Mc.Promotion.Entity - 实体层项目规则

## 项目概述
Mc.Promotion.Entity是营销活动的实体层项目，定义了系统中使用的所有数据实体类、枚举类型等，是整个系统的数据模型基础。

## 项目结构
```
Mc.Promotion.Entity/
└── Mc.Promotion.ActivityEntity/       # 活动相关实体
```

## 核心内容

### 实体类分类

#### 1. 活动实体 (ActivityEntity)
- 活动信息实体（Activity）
- 活动场次实体（ActivitySession）
- 活动订单实体（PromotionOrder）
- 活动报名实体（PromotionSign）
- 活动退款订单实体（PromotionRefundOrder）
- 活动任务实体（PromotionTask）

#### 2. 促销实体
- 促销活动实体（Promotion）
- 促销分类实体（PromotionCategory）
- 促销用户领取记录实体（PromotionUserReceiveRecord）
- 优惠券权利设置实体（CouponRightsSet）

#### 3. 商场实体
- 商场信息实体（Mall）
- 商场配置实体（MallConfig）
- 商户列表实体（Merchant）

#### 4. 基础实体
- 操作日志实体（MallBase_OPLog）
- 基础字典实体（BasicDict）
- 自增ID实体（AutoIncremented）

#### 5. 活动汇相关实体
- 活动周期场次实体（ActivityCycleSession）
- 活动周期限制实体（ActCycleLimit）
- 活动周期限制使用记录实体（ActCycleLimitUseRecord）
- 活动周期限制统计实体（ActCyclePersionLimitStatistics）
- 活动通知实体（ActivityNotice）
- 活动提醒实体（ActivityRemind）

## 开发规范

### 实体类规范
- 实体类使用PascalCase命名
- 属性使用PascalCase命名
- 主键命名为Id或{EntityName}Id
- 使用DataAnnotations进行数据验证
- 使用特性标记数据库映射（如[Key]、[Column]、[Table]等）

### 实体属性规范
- 使用可空类型表示可选字段
- 使用枚举类型表示有限集合
- 使用string类型存储大文本
- 使用DateTime类型存储日期时间
- 使用decimal类型存储金额

### 枚举类型规范
- 枚举使用PascalCase命名
- 枚举值使用PascalCase命名
- 为枚举值添加Description特性
- 枚举命名应包含完整含义

### 关系定义规范
- 使用导航属性定义实体关系
- 一对一关系使用单个导航属性
- 一对多关系使用集合导航属性
- 多对多关系使用中间实体

### 数据库映射规范
- 使用[Table]特性指定表名
- 使用[Column]特性指定列名
- 使用[Key]特性指定主键
- 使用[ForeignKey]特性指定外键
- 使用[Index]特性创建索引
- 使用[NotMapped]特性排除不需要映射的属性

### 序列化规范
- 使用[JsonIgnore]特性排除敏感属性
- 使用[JsonProperty]特性指定JSON属性名
- 使用[IgnoreDataMember]特性排除不需要序列化的属性

### 验证特性规范
- 使用[Required]标记必填字段
- 使用[StringLength]限制字符串长度
- 使用[Range]限制数值范围
- 使用[RegularExpression]进行正则验证
- 使用[EmailAddress]验证邮箱格式

## 常见实体示例

### 活动实体
```csharp
[Table("Activity")]
public class Activity
{
    [Key]
    public string Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; }
    
    public ActivityStatus Status { get; set; }
    
    public DateTime StartTime { get; set; }
    
    public DateTime EndTime { get; set; }
}
```

### 订单实体
```csharp
[Table("PromotionOrder")]
public class PromotionOrder
{
    [Key]
    public string OrderId { get; set; }
    
    [Required]
    public string ActivityId { get; set; }
    
    [ForeignKey("ActivityId")]
    public Activity Activity { get; set; }
    
    public OrderStatus Status { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
}
```

## 注意事项
1. 实体类不应包含业务逻辑
2. 实体类应该是轻量级的，只包含属性
3. 避免在实体中使用复杂类型
4. 注意日期时间的时区问题
5. 金额字段使用decimal类型，避免使用double
6. 字符串字段指定合适的长度限制
7. 为常用查询字段添加索引
8. 注意外键关系的级联删除配置
9. 敏感字段使用[JsonIgnore]排除序列化

## 技术栈
- .NET 6.0
- Entity Framework Core（可选）
- DataAnnotations（数据验证）
- System.ComponentModel.DataAnnotations.Schema（数据库映射）

## 与其他项目的关系
- Mc.Promotion.MP - 使用实体进行数据绑定和查询
- Mc.Promotion.MPAPI - 使用实体进行数据传输
- Mc.Promotion.Service - 使用实体进行业务处理
- Mc.Promotion.Task - 使用实体进行后台任务处理
- Mc.Promotion.Repository - 使用实体进行数据持久化