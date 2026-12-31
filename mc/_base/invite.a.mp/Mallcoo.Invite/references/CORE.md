# CORE.md - 核心规则

**本文档聚合所有转换的核心规则，优先级最高，必须严格遵守。**

---

## 🔒 四大铁律（⭐⭐⭐⭐⭐ 最高优先级）

**适用于所有文件类型：Entity、DTO、Repository、Service、Controller**

### 铁律 1: 字段 100% 一致

**规则**：C# 类中的每一个字段必须在 Java 类中有对应的字段。

**违反示例** ❌：
```java
// C# 有 8 个字段，Java 只有 3 个字段 - 严重错误！
@Data
public class MemberInfoParam {
    private String memberId;
    private String memberName;
    private String mobile;
    // ❌ 缺少 5 个字段：email, memberType, registerDate, bonus, isActive
}
```

**正确示例** ✅：
```java
// ✅ 字段完整，100% 一致
@Data
public class MemberInfoParam {
    @JsonProperty("memberId") private String memberId;
    @JsonProperty("memberName") private String memberName;
    @JsonProperty("mobile") private String mobile;
    @JsonProperty("email") private String email;
    @JsonProperty("memberType") private Integer memberType;
    @JsonProperty("registerDate") private LocalDateTime registerDate;
    @JsonProperty("bonus") private BigDecimal bonus;
    @JsonProperty("isActive") private Boolean isActive;
}
```

**验证方法**：
```bash
./verify-file-consistency.sh MemberInfoParam.cs MemberInfoParam.java
# 输出：✅ 字段一致: 8/8
```

---

### 铁律 2: 方法 100% 一致

**规则**：C# 类中的每一个方法必须在 Java 类中有对应的方法。

**违反示例** ❌：
```java
// ❌ C# 有 5 个方法，Java 只有 Lombok 生成的 getter/setter
@Data
public class ModifyBonusParam extends BaseParam {
    @JsonProperty("amount") private BigDecimal amount;

    // ❌ 缺少 C# 中的 4 个自定义方法：
    // ReasonDesc(), GetSearchKey(), Valid(), GetValidationMessage()
}
```

**正确示例** ✅：
```java
// ✅ 所有方法都存在
@Data
public class ModifyBonusParam extends BaseParam {

    @JsonProperty("amount") private BigDecimal amount;

    /**
     * 获取调整原因描述
     */
    @JsonIgnore
    public String reasonDesc() {
        return String.format("调整积分 %s 分", amount);
    }

    /**
     * 获取搜索键
     */
    @JsonIgnore
    public String getSearchKey() {
        return String.format("member_%s", getMemberId());
    }

    /**
     * 验证参数有效性
     */
    @JsonIgnore
    public boolean valid() {
        return amount.compareTo(BigDecimal.ZERO) > 0
                && getMemberId() != null
                && !getMemberId().isEmpty();
    }

    /**
     * 获取验证消息
     */
    @JsonIgnore
    public String getValidationMessage() {
        return valid() ? "" : "积分金额或会员ID无效";
    }
}
```

---

### 铁律 3: 继承 100% 一致

**规则**：Java 类的继承关系必须与 C# 类完全一致。

**违反示例** ❌：
```java
// ❌ 继承关系完全错误
@Data
public class MemberInfoParam {
    private String memberId;
    private String memberName;
    // ❌ 没有继承 BaseParam
}
```

**正确示例** ✅：
```java
// ✅ 继承关系 100% 一致
@Data
@EqualsAndHashCode(callSuper = true)
public class MemberInfoParam extends BaseParam {

    @JsonProperty("memberId") private String memberId;
    @JsonProperty("memberName") private String memberName;
}

@Data
public abstract class BaseParam {
    @JsonProperty("memberId") private String memberId;
}
```

---

### 铁律 4: 命名规范一致

**规则**：Java 类名、字段名、方法名必须与 C# 保持语义一致。

**违反示例** ❌：
```java
// ❌ 命名不一致
public class member_info_param {  // ❌ 类名应该用 PascalCase
    private String MemberName;    // ❌ 字段名应该用 camelCase
    public String GetSearchKey()  // ❌ 方法名应该用 camelCase
}
```

**正确示例** ✅：
```java
// ✅ 命名一致
@Data
public class MemberInfoParam {    // ✅ PascalCase 类名

    @JsonProperty("memberName")   // ✅ camelCase 字段名
    private String memberName;

    public String getSearchKey()  // ✅ camelCase 方法名
}
```

---

## 📋 类型映射表（⭐⭐⭐⭐⭐ 全局引用）

### 基本类型

| C# | Java | 优先级 | 说明 |
|-----|------|--------|------|
| `string` | `String` | ⭐⭐⭐⭐⭐ | 字符串 |
| `int` | `int` | ⭐⭐⭐⭐⭐ | 整数 |
| `long` | `long` | ⭐⭐⭐⭐⭐ | 长整数 |
| `decimal` / `double` | `BigDecimal` | ⭐⭐⭐⭐⭐ | **⛔ 不能用 Double，精度损失** |
| `bool` | `boolean` / `Boolean` | ⭐⭐⭐⭐⭐ | 布尔值（DTO 用 Boolean） |
| `DateTime` | `LocalDateTime` | ⭐⭐⭐⭐⭐ | **⛔ 不能用 Date** |
| `DateTimeOffset` | `OffsetDateTime` | ⭐⭐⭐⭐ | 带时区的日期时间 |
| `Guid` | `UUID` | ⭐⭐⭐⭐ | 全局唯一标识 |
| `byte[]` | `byte[]` | ⭐⭐⭐⭐ | 字节数组 |

### 可空类型

| C# | Java | 优先级 | 说明 |
|-----|------|--------|------|
| `int?` | `Integer` | ⭐⭐⭐⭐⭐ | 可空整数 |
| `long?` | `Long` | ⭐⭐⭐⭐⭐ | 可空长整数 |
| `bool?` | `Boolean` | ⭐⭐⭐⭐⭐ | 可空布尔 |
| `decimal?` | `BigDecimal` | ⭐⭐⭐⭐⭐ | 可空金额 |

### 集合类型

| C# | Java | 优先级 | 说明 |
|-----|------|--------|------|
| `List<T>` | `List<T>` | ⭐⭐⭐⭐ | 列表 |
| `IEnumerable<T>` | `List<T>` | ⭐⭐⭐ | 可枚举集合 |
| `T[]` | `List<T>` 或 `T[]` | ⭐⭐⭐ | 数组 |
| `Dictionary<K,V>` | `Map<K,V>` | ⭐⭐⭐ | 字典 |

### 枚举类型

| C# | Java | 优先级 | 说明 |
|-----|------|--------|------|
| 枚举类型 | `Integer` | ⭐⭐⭐⭐⭐ | **DTO 中必须用 Integer，不能用枚举类型** |
| 枚举类型 | 枚举类 | ⭐⭐⭐ | Entity 中可用枚举类 |

---

## 🏷️ 注解映射表（⭐⭐⭐⭐⭐ 全局引用）

### JSON 序列化注解

| C# 特性 | Java 注解 | 优先级 | 示例 |
|---------|----------|--------|------|
| `[JsonPropertyName("field")]` | `@JsonProperty("field")` | ⭐⭐⭐⭐⭐ | `@JsonProperty("MemberId")` |
| `[JsonIgnore]` | `@JsonIgnore` | ⭐⭐⭐ | 忽略序列化 |
| `[JsonPropertyOrder]` | `@JsonPropertyOrder` | ⭐⭐ | 字段顺序 |

### 验证注解

| C# 特性 | Java 注解 | 优先级 | 示例 |
|---------|----------|--------|------|
| `[Required]` | `@NotNull` / `@NotBlank` | ⭐⭐⭐⭐ | `@NotBlank String name` |
| `[Range(min, max)]` | `@Min(min)` / `@Max(max)` | ⭐⭐⭐ | `@Min(0) @Max(100)` |
| `[StringLength(length)]` | `@Size(max = length)` | ⭐⭐⭐ | `@Size(max = 50)` |
| `[EmailAddress]` | `@Email` | ⭐⭐ | `@Email` |
| `[RegularExpression(pattern)]` | `@Pattern(regexp = pattern)` | ⭐⭐ | 正则匹配 |

### Swagger 文档注解

| C# 注释 | Java 注解 | 优先级 | 示例 |
|---------|----------|--------|------|
| `/// <summary>...</summary>` | `@Schema(description = "...")` | ⭐⭐⭐ | `@Schema(description = "会员ID")` |
| `/// <example>...</example>` | `@Schema(example = "...")` | ⭐⭐ | `@Schema(example = "123456")` |

### Entity 专用注解

| C# 特性 | Java 注解 | 优先级 | 示例 |
|---------|----------|--------|------|
| `[BsonId]` | `@Id` | ⭐⭐⭐⭐ | 主键 |
| `[BsonElement("field")]` | `@Field("field")` | ⭐⭐⭐⭐ | `@Field("MemberID")` |
| `[BsonIgnore]` | `@Transient` | ⭐⭐ | 忽略持久化 |

### Controller 专用注解

| C# 特性 | Java 注解 | 优先级 | 示例 |
|---------|----------|--------|------|
| `[ApiController]` | `@RestController` | ⭐⭐⭐⭐ | REST API 控制器 |
| `[Route("path")]` | `@RequestMapping("path/")` | ⭐⭐⭐⭐ | 路由映射 |
| `[HttpGet]` | `@GetMapping` | ⭐⭐⭐⭐ | GET 请求 |
| `[HttpPost]` | `@PostMapping` | ⭐⭐⭐⭐ | POST 请求 |
| `[FromBody]` | `@RequestBody` | ⭐⭐⭐⭐ | 请求体参数 |
| `[FromQuery]` | `@RequestParam` | ⭐⭐⭐⭐ | 查询参数 |

### Service 专用注解

| C# 特性 | Java 注解 | 优先级 | 示例 |
|---------|----------|--------|------|
| 无 | `@Service` | ⭐⭐⭐⭐ | 标记为服务 |
| 无 | `@Autowired` | ⭐⭐⭐⭐ | 依赖注入 |
| `using (TransactionScope)` | `@Transactional` | ⭐⭐⭐ | 事务管理 |

---

## 🔑 关键原则

### 命名转换规则

| C# | Java | 示例 |
|-----|------|------|
| PascalCase 类名 | PascalCase 类名 | `MemberController` → `MemberController` |
| PascalCase 属性 | camelCase 字段 | `MemberName` → `memberName` |
| PascalCase 方法 | camelCase 方法 | `GetSearchKey()` → `getSearchKey()` |
| `this.字段` | Lombok 自动生成 | 自动处理 |
| `_privateField` | `privateField` | `_memberId` → `memberId` |

### 字段命名特别规则

| 场景 | C# | Java 字段 | @JsonProperty |
|------|-----|-----------|--------------|
| 常规 | `MemberId` | `memberId` | `@JsonProperty("MemberId")` |
| 包含 ID | `LotteryID` | `lotteryID` | `@JsonProperty("LotteryID")` ✅ |
| 包含 ID（错误） | `LotteryID` | `lotteryId` | `@JsonProperty("LotteryId")` ❌ |

**⚠️ 重要**：包含 ID 的字段名保持大写（`LotteryID`，而非 `lotteryId`）

---

## ⚠️ 严格禁止事项

| 禁止事项 | 错误示例 | 正确示例 | 优先级 |
|---------|----------|----------|--------|
| 删除字段 | C# 8个字段，Java 6个 | 必须保留所有8个字段 | ⭐⭐⭐⭐⭐ |
| 金额用 Double | `private Double price;` | `private BigDecimal price;` | ⭐⭐⭐⭐⭐ |
| 日期用 Date | `private Date createTime;` | `private LocalDateTime createTime;` | ⭐⭐⭐⭐⭐ |
| DTO 中用枚举类型 | `private PrizeType type;` | `private Integer type;` | ⭐⭐⭐⭐⭐ |
| 缺少 @JsonProperty | `private String name;` | `@JsonProperty("Name") private String name;` | ⭐⭐⭐⭐⭐ |
| 缺少 @Schema | `private String name;` | `@Schema(description = "名称") private String name;` | ⭐⭐⭐⭐ |
| bool getter 用 is | `public boolean isDel()` | `public boolean getIsDel()` | ⭐⭐⭐⭐ |

---

## ✅ 验证清单

迁移完成后，逐项验证：

- [ ] 字段数量 = C# 字段数量（铁律1）
- [ ] 方法数量 = C# 方法数量（铁律2）
- [ ] 继承关系 = C# 继承关系（铁律3）
- [ ] 命名规范符合要求（铁律4）
- [ ] 所有金额字段用 BigDecimal
- [ ] 所有日期字段用 LocalDateTime
- [ ] 所有字段都有 @JsonProperty 注解
- [ ] 所有字段都有 @Schema 注解（DTO/Entity）
- [ ] DTO 中的枚举字段用 Integer + 注释说明
- [ ] 编译通过，无警告

---

## 📚 相关文档

- **[一致性校验规则](../docs/consistency-verification.md)** - 四大铁律详细说明
- **[快速参考](../docs/quick-reference.md)** - 快速速查卡
- **[quick-lookup.md](quick-lookup.md)** - AI 速查卡（决策树、错误修复）
- **[errors/common-errors.md](errors/common-errors.md)** - 通用错误诊断库

---

**文档版本**: 1.0.0
**最后更新**: 2026-01-26
**优先级**: ⭐⭐⭐⭐⭐ 最高
