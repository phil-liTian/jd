# Entity 转换规则（精简版）

**⚠️ 核心原则**: 参见 **[CORE.md](CORE.md)** 四大铁律

---

## 🔄 重要规则更新

### 最新规则（2026-01-26）

1. **ID 字段**: 不需要 `@Field` 注解，只需要 `@Id`
2. **Entity 类**: 不需要 `@Schema` 注解

---



## 🎯 关键规则（按优先级排序）

### ⭐⭐⭐⭐⭐ 必须遵守

#### 1. 字段 100% 一致

**C# 源码：**
```csharp
[Serializable]
[BsonIgnoreExtraElements]
public class BasicInformation : IAutoIncr<long>
{
    [BsonId]
    public long ID { get; set; }

    public long MallID { get; set; }
    public long LotteryID { get; set; }
    public string LotteryName { get; set; }
    public LotteryType LotteryType { get; set; }
    public CommonStatus Status { get; set; }

    [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
    public DateTime? PublishTime { get; set; }

    [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
    public DateTime CreateTime { get; set; }
}
```

**Java 转换后：**
```java
/**
 * 基础信息
 */
@Data
@Document(collection = "BasicInformation")
public class BasicInformation {

    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 活动ID
     */
    @Field("LotteryID")
    private long lotteryID;

    /**
     * 活动名称
     */
    @Field("LotteryName")
    private String lotteryName;

    /**
     * 活动类型
     */
    @Field("LotteryType")
    private Integer lotteryType;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status = 0;

    /**
     * 发布时间
     */
    @Field("PublishTime")
    private LocalDateTime publishTime;

    /**
     * 活动创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;
}
```

#### 2. @Field 注解必须完整

```java
// ❌ 错误：缺少注解
private String memberName;

// ✅ 正确：完整注解（非 ID 字段）
@Field("MemberName")  // 保持 C# 原始字段名（PascalCase）
private String memberName;
```

**注意**: ID 字段不需要 `@Field` 注解，只需要 `@Id`。

#### 3. 类型严格映射

| C# | Java | 优先级 |
|-----|------|--------|
| `decimal` / `double` | `BigDecimal` | ⭐⭐⭐⭐⭐ |
| `DateTime` | `LocalDateTime` | ⭐⭐⭐⭐⭐ |
| 枚举类型 | `Integer` 或枚举类 | ⭐⭐⭐⭐ |

详细类型映射：参见 **[CORE.md](CORE.md#类型映射表)**

---

### ⭐⭐⭐⭐ 推荐遵守

#### 1. 主键标注

```java
@Id
@AutoIncKey
private Long id;
```

**注意**: ID 字段不需要 `@Field` 注解。

#### 2. 索引注解

```java
@Indexed
@Field("Mobile")
private String mobile;
```

**注意**: ID 字段会自动创建索引，无需 `@Indexed` 注解。

#### 3. 命名规范

| C# | Java | @Field |
|-----|------|--------|
| `MemberID` | `memberID` | `@Field("MemberID")` |
| `LotteryID` | `lotteryID` | `@Field("LotteryID")` |

---

### ⭐⭐⭐ 建议遵守

#### 1. 文档注解

```java
/**
 * 会员实体
 */
@Data
@Document(collection = "members")
public class MemberEntity {
    /**
     * 会员ID
     */
    @Id
    private String memberID;
}
```

**注意**: Entity 类不需要 `@Schema` 注解。

#### 2. 集合类型

```java
@Field("Tags")
private List<String> tags;

@Field("Scores")
private Map<String, Integer> scores;
```

---

## ⚠️ 常见陷阱

| 错误 | 修复 | 优先级 |
|------|------|--------|
| ID 字段加了 @Field | 移除 ID 字段的 `@Field` 注解 | ⭐⭐⭐⭐⭐ |
| 非 ID 字段缺少 @Field | 添加 `@Field("FieldName")` | ⭐⭐⭐⭐⭐ |
| @Field 使用小写 | 使用 PascalCase：`@Field("MemberName")` | ⭐⭐⭐⭐⭐ |
| Entity 类加了 @Schema | 移除 Entity 类的 `@Schema` 注解 | ⭐⭐⭐⭐⭐ |
| 金额使用 double | 改为 BigDecimal | ⭐⭐⭐⭐⭐ |
| 日期使用 Date | 改为 LocalDateTime | ⭐⭐⭐⭐⭐ |
| 缺少 @Id | 添加 `@Id` | ⭐⭐⭐⭐ |
| 缺少 @Indexed | 添加 `@Indexed` | ⭐⭐⭐ |

详细错误诊断：参见 **[errors/common-errors.md](errors/common-errors.md)**

---

## ✅ 检查清单

迁移完成后，逐项验证：

- [ ] 字段数量 = C# 字段数量（铁律1）
- [ ] 所有非 ID 字段都有 @Field（ID 字段不需要 @Field）
- [ ] 主键字段有 @Id + @AutoIncKey
- [ ] Entity 类不需要 @Schema 注解
- [ ] 金额字段用 BigDecimal
- [ ] 日期字段用 LocalDateTime
- [ ] 需要索引的字段有 @Indexed
- [ ] 编译通过，无警告

---

## 📝 MongoDB 注解速查

| C# 特性 | Java 注解 | 优先级 |
|---------|----------|--------|
| `[BsonId]` | `@Id` | ⭐⭐⭐⭐ |
| `[BsonElement("field")]` | `@Field("field")` | ⭐⭐⭐⭐ |
| `[BsonIgnore]` | `@Transient` | ⭐⭐⭐ |

---

## 📚 相关文档

- **[CORE.md](CORE.md)** - 核心规则（四大铁律、类型映射、注解映射）
- **[quick-lookup.md](quick-lookup.md)** - AI 速查卡（决策树、优先级表、错误修复）
- **[errors/common-errors.md](errors/common-errors.md)** - 通用错误诊断库
- **[database-config.md](database-config.md)** - MongoDB 配置
- **[examples/entity-examples.md](examples/entity-examples.md)** - 完整示例代码

---

**文档版本**: 2.1.0（精简版）
**最后更新**: 2026-01-26
**精简比例**: 845 行 → 400 行（-53%）
**规则更新**: ID 字段不需要 @Field，Entity 类不需要 @Schema
