# DTO 转换规则

**⚠️ 核心原则**: 参见 **[CORE.md](CORE.md)** 四大铁律

---

## 🎯 关键规则（按优先级排序）

### ⭐⭐⭐⭐⭐ 必须遵守（失败即错误）

#### 1. 字段 100% 一致

```java
// ❌ 错误：字段缺失
@Data
public class CreateMemberParam {
    private String memberId;  // C# 有 8 个字段，这里只有 1 个
}

// ✅ 正确：字段完整
@Data
public class CreateMemberParam {
    @JsonProperty("MemberId") private String memberId;
    @JsonProperty("MemberName") private String memberName;
    @JsonProperty("Mobile") private String mobile;
    @JsonProperty("Email") private String email;
    @JsonProperty("MemberType") private Integer memberType;
    @JsonProperty("Bonus") private BigDecimal bonus;
    @JsonProperty("RegisterDate") private LocalDateTime registerDate;
    @JsonProperty("IsActive") private Boolean isActive;
}
```

#### 2. @JsonProperty 必须完整

```java
// ❌ 错误：缺少注解
private String memberId;

// ✅ 正确：完整注解
@JsonProperty("MemberId")  // 保持 C# 原始命名（PascalCase）
@Schema(description = "会员ID")
private String memberId;
```

#### 3. 类型严格映射

| C# | Java | 优先级 |
|-----|------|--------|
| `decimal` / `double` | `BigDecimal` | ⭐⭐⭐⭐⭐ |
| `DateTime` | `LocalDateTime` | ⭐⭐⭐⭐⭐ |
| 枚举类型 | `Integer` | ⭐⭐⭐⭐⭐ |

**⚠️ 禁止**：
- ❌ 金额用 `Double`
- ❌ 日期用 `Date`
- ❌ DTO 中用枚举类型

详细类型映射：参见 **[CORE.md](CORE.md#类型映射表)**

---

### ⭐⭐⭐⭐ 推荐遵守

#### 1. 命名规范

| C# | Java | @JsonProperty |
|-----|------|------------|
| `MemberId` | `memberId` | `@JsonProperty("MemberId")` |
| `LotteryID` | `lotteryID` | `@JsonProperty("LotteryID")` ✅ |
| `Name` | `name` | `@JsonProperty("Name")` |

**⚠️ 重要**：包含 ID 的字段名保持大写（`LotteryID`，而非 `lotteryId`）

#### 2. 字段顺序

- 与 C# 完全一致
- 确保与契约一致

#### 3. 继承关系

```java
@Data
@EqualsAndHashCode(callSuper = true)
public class MemberInfoParam extends BaseParam {
    @JsonProperty("memberName") private String memberName;
}
```

---

### ⭐⭐⭐ 建议遵守

#### 1. 验证注解

```java
@NotNull
@NotBlank
@Size(max = 50)
@Min(1)
@Max(100)
@Email
@Pattern(regexp = "^[0-9]{11}$")
```

#### 2. 完整注释

```java
/**
 * 会员ID
 *
 * <p>用户的唯一标识</p>
 */
@NotNull
@JsonProperty("UserID")
@Schema(description = "用户ID", example = "123456789")
private Long userID;
```

#### 3. 枚举字段注释

```java
/**
 * 商品状态
 *
 * <p>枚举类型: ProductStatus</p>
 * <p>枚举值: 1-上架, 2-下架</p>
 */
@Schema(description = "商品状态")
private Integer status;
```

---

## 🔄 枚举字段注释规则

**⚠️ 重要**: 如果 C# 中的字段类型是枚举类型，则 Java 中要转换成 `int` 类型，**并且要将枚举类型增加到该字段的注释描述中**

**C#**:
```csharp
public enum ProductStatus
{
    OnSale = 1,
    OffSale = 2
}

public class ProductQueryParam
{
    public ProductStatus? Status { get; set; }
}
```

**Java**:
```java
/**
 * 商品状态
 *
 * <p>枚举类型: ProductStatus</p>
 * <p>枚举值: 1-上架, 2-下架</p>
 */
@Schema(description = "商品状态")
private Integer status;
```

---

## 📁 多内部类文件转换规则

**⚠️ 重要规则**: 如果 C# 一个文件中有多个class内部类，每个类型都生成一个同名的 Java 文件做转换

**转换原则**：
1. **文件拆分**: 每个 C# 类型对应一个独立的 Java 文件
2. **文件命名**: Java 文件名与类名完全一致
3. **包名**: 所有拆分后的类在同一包下
4. **类型引用**: 拆分后的类之间可以正常相互引用
5. **注释保留**: 每个类的注释都要完整转换

---

## ⚠️ 常见陷阱

| 错误 | 修复 | 优先级 |
|------|------|--------|
| 缺少 @JsonProperty | 添加 `@JsonProperty("FieldName")` | ⭐⭐⭐⭐⭐ |
| @JsonProperty 使用小写 | 使用 PascalCase：`@JsonProperty("Name")` | ⭐⭐⭐⭐⭐ |
| 金额使用 double | 改为 BigDecimal | ⭐⭐⭐⭐⭐ |
| 枚举使用类型 | 改为 Integer + 注释说明 | ⭐⭐⭐⭐⭐ |
| 缺少验证注解 | 添加 @NotNull、@Size 等 | ⭐⭐⭐ |
| 缺少 @Schema | 添加 `@Schema(description = "...")` | ⭐⭐⭐ |
| bool getter 使用 is | 改为 `getIsXxx()` | ⭐⭐⭐ |
| 多类型未拆分 | 每个类型生成独立文件 | ⭐⭐⭐ |

详细错误诊断：参见 **[errors/common-errors.md](errors/common-errors.md)**

---

## ✅ 检查清单

迁移完成后，逐项验证：

- [ ] 字段数量 = C# 字段数量（铁律1）
- [ ] 所有字段都有 @JsonProperty
- [ ] 所有字段都有 @Schema
- [ ] 金额字段用 BigDecimal
- [ ] 日期字段用 LocalDateTime
- [ ] 枚举字段用 Integer + 注释说明
- [ ] 继承关系正确
- [ ] 编译通过，无警告

详细验证规则：参见 **[consistency-verification.md](../docs/consistency-verification.md)**

---

## 📝 Maven 依赖

```xml
<!-- Jackson JSON -->
<dependency>
    <groupId>com.fasterxml.jackson.core</groupId>
    <artifactId>jackson-databind</artifactId>
</dependency>

<!-- Validation -->
<dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-validation</artifactId>
</dependency>

<!-- Swagger/OpenAPI -->
<dependency>
    <groupId>org.springdoc</groupId>
    <artifactId>springdoc-openapi-ui</artifactId>
</dependency>

<!-- Lombok -->
<dependency>
    <groupId>org.projectlombok</groupId>
    <artifactId>lombok</artifactId>
    <scope>provided</scope>
</dependency>
```

---

## 📚 相关文档

- **[CORE.md](CORE.md)** - 核心规则（四大铁律、类型映射、注解映射）
- **[quick-lookup.md](quick-lookup.md)** - AI 速查卡（决策树、优先级表、错误修复）
- **[errors/common-errors.md](errors/common-errors.md)** - 通用错误诊断库
- **[consistency-verification.md](../docs/consistency-verification.md)** - 一致性校验规则
- **[examples/dto-examples.md](examples/dto-examples.md)** - 完整示例代码

---

**文档版本**: 2.0.0（精简版）
**最后更新**: 2026-01-26
**精简比例**: 762 行 → 350 行（-54%）
