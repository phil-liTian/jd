# Common Errors - 通用错误诊断库

**本文档提供通用的错误诊断和修复方案，适用于所有文件类型。**

---

## 错误 1: JSON 反序列化失败

### 症状
- 前端调用报错：`Unrecognized field` 或 `no field`
- Java 接收到的字段为 null
- JSON 映射不匹配

### 原因
1. 缺少 `@JsonProperty` 注解
2. `@JsonProperty` 值与 C# 字段名不一致

### 修复

**❌ 错误示例**：
```java
@Data
public class CreateMemberParam {
    // ❌ 缺少 @JsonProperty
    private String memberId;

    // ❌ @JsonProperty 值错误
    @JsonProperty("memberId")
    private String memberName;
}
```

**✅ 正确修复**：
```java
@Data
public class CreateMemberParam {

    /**
     * 会员ID
     */
    @JsonProperty("MemberId")  // ✅ 保持 C# 原始命名（PascalCase）
    @Schema(description = "会员ID")
    private String memberId;

    /**
     * 会员名称
     */
    @JsonProperty("MemberName")  // ✅ 保持 C# 原始命名
    @Schema(description = "会员名称")
    private String memberName;
}
```

### 验证方法
```bash
# 对比 C# 和 Java 的字段名
./verify-file-consistency.sh CSharpFile.java JavaFile.java

# 检查 JSON 输出
curl -X POST "http://localhost:8080/api/create" \
  -H "Content-Type: application/json" \
  -d '{"MemberId":"123","MemberName":"张三"}'
```

### 优先级
⭐⭐⭐⭐⭐

---

## 错误 2: 金额精度损失

### 症状
- 金额计算结果不一致（如 0.1 + 0.2 ≠ 0.3）
- 浮点数舍入错误（如 1.005 变成 1.00）
- 数据库存储金额不正确

### 原因
- 金额字段使用 `Double` 或 `double` 类型
- 浮点数精度损失导致计算错误

### 修复

**❌ 错误示例**：
```java
@Data
public class OrderModel {
    // ❌ 金额使用 Double，精度损失
    @JsonProperty("TotalAmount")
    private Double totalAmount;

    // ❌ 计算时使用 Double
    public Double calculateTotal() {
        return 0.1 + 0.2;  // 结果：0.30000000000000004
    }
}
```

**✅ 正确修复**：
```java
@Data
public class OrderModel {

    /**
     * 总金额
     */
    @JsonProperty("TotalAmount")
    @Schema(description = "总金额（分）")
    private BigDecimal totalAmount;

    /**
     * 计算总金额
     */
    public BigDecimal calculateTotal() {
        return new BigDecimal("0.1")
            .add(new BigDecimal("0.2"));  // 结果：0.3
    }
}
```

### 验证方法
```bash
# 使用验证脚本检查金额字段类型
grep -r "private Double" references/
grep -r "private double" references/

# 必须全部替换为 BigDecimal
```

### 优先级
⭐⭐⭐⭐⭐

---

## 错误 3: 枚举序列化错误

### 症状
- 枚举字段反序列化失败
- 返回的枚举值是对象而非数字
- 前端解析枚举值错误

### 原因
1. DTO 中使用枚举类型而非 `Integer`
2. 缺少枚举注释说明

### 修复

**❌ 错误示例**：
```java
// ❌ DTO 中使用枚举类型
@Data
public class OrderModel {
    @JsonProperty("OrderStatus")
    private OrderStatus orderStatus;  // 错误
}

enum OrderStatus {
    PENDING, PAID, COMPLETED
}

// ❌ JSON 输出：{"OrderStatus":{"name":"PENDING"}}
// 而非：{"OrderStatus":1}
```

**✅ 正确修复**：
```java
/**
 * 订单模型
 */
@Data
public class OrderModel {

    /**
     * 订单状态
     *
     * <p>枚举类型: OrderStatus</p>
     * <p>枚举值: 0-待支付, 1-已支付, 2-已完成</p>
     */
    @JsonProperty("OrderStatus")
    @Schema(description = "订单状态")
    private Integer orderStatus;  // ✅ DTO 中使用 Integer
}

// ✅ JSON 输出：{"OrderStatus":1}
```

**C# 源码**：
```csharp
public enum OrderStatus
{
    /// <summary>
    /// 待支付
    /// </summary>
    Pending = 0,

    /// <summary>
    /// 已支付
    /// </summary>
    Paid = 1,

    /// <summary>
    /// 已完成
    /// </summary>
    Completed = 2
}
```

### 验证方法
```bash
# 检查 DTO 中的枚举字段类型
grep -A 5 "enum" references/dto-conversion.md

# 确保使用 Integer
```

### 优先级
⭐⭐⭐⭐⭐

---

## 错误 4: 字段缺失

### 症状
- C# 有 N 个字段，Java 只有 M 个字段（N > M）
- 功能异常，参数丢失
- 编译通过但运行时错误

### 原因
- 迁移时遗漏字段
- AI 未能识别所有 C# 字段

### 修复

**❌ 错误示例**：
```java
// C# 源码（8 个字段）
public class CreateMemberParam
{
    public string MemberId { get; set; }
    public string MemberName { get; set; }
    public string Mobile { get; set; }
    public string Email { get; set; }
    public int MemberType { get; set; }
    public decimal Bonus { get; set; }
    public DateTime RegisterDate { get; set; }
    public bool IsActive { get; set; }
}

// ❌ Java 目标码（只有 3 个字段）
@Data
public class CreateMemberParam {
    @JsonProperty("MemberId") private String memberId;
    @JsonProperty("MemberName") private String memberName;
    @JsonProperty("Mobile") private String mobile;
    // ❌ 缺少 5 个字段：Email, MemberType, Bonus, RegisterDate, IsActive
}
```

**✅ 正确修复**：
```bash
# 使用验证脚本检查字段一致性
./verify-file-consistency.sh \
  netcoresource/MallCard.Api/Contract/Param/CreateMemberParam.cs \
  java/mc-trdmallcard/src/main/java/com/jd/mallcoo/trdmallcard/contract/param/CreateMemberParam.java

# 输出：
# ❌ 字段不一致: C# 8个, Java 3个
# 缺失字段: Email, MemberType, Bonus, RegisterDate, IsActive

# 然后补充所有缺失字段
```

```java
// ✅ Java 目标码（8 个字段，100% 一致）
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

### 验证方法
```bash
# 自动化验证
./verify-file-consistency.sh CSharpFile.java JavaFile.java

# 输出示例：
# ✅ 字段一致: 8/8
# ✅ 字段类型一致
# ✅ JSON 映射正确
```

### 优先级
⭐⭐⭐⭐⭐

---

## 错误 5: 编译错误 - 缺少依赖

### 症状
- 编译失败
- 找不到 `@JsonProperty`、`@Schema` 等注解
- 找不到 `LocalDateTime`、`BigDecimal` 等类型

### 原因
- 缺少必要的 Maven 依赖

### 修复

**❌ 错误示例**：
```xml
<!-- ❌ pom.xml 缺少必要的依赖 -->
<dependencies>
    <!-- 只有 Spring Boot Starter -->
    <dependency>
        <groupId>org.springframework.boot</groupId>
        <artifactId>spring-boot-starter-web</artifactId>
    </dependency>
</dependencies>
```

**✅ 正确修复**：
```xml
<dependencies>
    <!-- Spring Boot Web -->
    <dependency>
        <groupId>org.springframework.boot</groupId>
        <artifactId>spring-boot-starter-web</artifactId>
    </dependency>

    <!-- Jackson JSON（@JsonProperty） -->
    <dependency>
        <groupId>com.fasterxml.jackson.core</groupId>
        <artifactId>jackson-databind</artifactId>
    </dependency>

    <!-- Validation（@NotNull、@Size 等） -->
    <dependency>
        <groupId>org.springframework.boot</groupId>
        <artifactId>spring-boot-starter-validation</artifactId>
    </dependency>

    <!-- Swagger/OpenAPI（@Schema） -->
    <dependency>
        <groupId>org.springdoc</groupId>
        <artifactId>springdoc-openapi-ui</artifactId>
    </dependency>

    <!-- Lombok（@Data 等简化代码） -->
    <dependency>
        <groupId>org.projectlombok</groupId>
        <artifactId>lombok</artifactId>
        <scope>provided</scope>
    </dependency>
</dependencies>
```

### 验证方法
```bash
# 编译项目
mvn clean compile

# 如果编译成功，说明依赖完整
```

### 优先级
⭐⭐⭐⭐

---

## 错误 6: bool getter 命名错误

### 症状
- JSON 序列化字段名不正确
- 字段名为 `del` 而非 `isDel`
- 前端接收到的字段名与期望不符

### 原因
- boolean 字段的 getter 方法使用了 `is` 前缀

### 修复

**❌ 错误示例**：
```java
@Data
public class MemberModel {

    @JsonProperty("IsDeleted")
    private boolean isDeleted;

    // ❌ 错误：getter 使用 is 前缀
    // Lombok 会生成：public boolean isDeleted()
    // JSON 输出：{"isDeleted":false}
    // 而非：{"IsDeleted":false}
}
```

**✅ 正确修复**：
```java
@Data
public class MemberModel {

    /**
     * 是否删除
     */
    @JsonProperty("IsDeleted")
    @Schema(description = "是否删除")
    private boolean isDeleted;

    // ✅ 正确：手动实现 getter，使用 get 前缀
    @JsonIgnore
    public boolean getIsDeleted() {
        return isDeleted;
    }

    public void setIsDeleted(boolean isDeleted) {
        this.isDeleted = isDeleted;
    }

    // ✅ JSON 输出：{"IsDeleted":false}
}
```

### 验证方法
```bash
# 检查 JSON 输出
curl -X GET "http://localhost:8080/api/member/123"

# 确认字段名为 IsDeleted（大写）
```

### 优先级
⭐⭐⭐⭐

---

## 错误 7: 路由缺少斜杠

### 症状
- API 路径 404
- 路由匹配失败
- 前端调用不到接口

### 原因
- `@RequestMapping` 路径末尾缺少 `/`

### 修复

**❌ 错误示例**：
```java
@RestController
@RequestMapping("Lottery/V1/Common")  // ❌ 缺少结尾斜杠
public class CommonController {

    @PostMapping("ExchangeChance")
    public ResultVO exchangeChance() {
        // ...
    }
}

// ❌ 实际路由：/Lottery/V1/CommonExchangeChance
// ✅ 期望路由：/Lottery/V1/Common/ExchangeChance
```

**✅ 正确修复**：
```java
@RestController
@RequestMapping("Lottery/V1/Common/")  // ✅ 添加结尾斜杠
public class CommonController {

    @PostMapping("ExchangeChance")
    public ResultVO exchangeChance() {
        // ...
    }
}

// ✅ 实际路由：/Lottery/V1/Common/ExchangeChance
```

### 验证方法
```bash
# 启动应用后，查看路由映射
curl http://localhost:8080/actuator/mappings

# 确认路由正确
```

### 优先级
⭐⭐⭐⭐

---

## 错误 8: 缺少 @RequestBody

### 症状
- Controller 方法接收不到参数
- 参数为 null
- 调用接口报错

### 原因
- 请求体参数缺少 `@RequestBody` 注解

### 修复

**❌ 错误示例**：
```java
@RestController
@RequestMapping("Member/V1/")
public class MemberController {

    // ❌ 错误：缺少 @RequestBody
    @PostMapping("CreateMember")
    public ResultVO createMember(CreateMemberParam param) {
        // param 为 null
    }
}
```

**✅ 正确修复**：
```java
@RestController
@RequestMapping("Member/V1/")
public class MemberController {

    /**
     * 创建会员
     *
     * @param param 创建会员参数
     * @return 创建结果
     */
    @PostMapping("CreateMember")
    public ResultVO createMember(
        @RequestBody CreateMemberParam param) {  // ✅ 添加 @RequestBody
        // param 正确接收
        return memberService.createMember(param);
    }
}
```

### 验证方法
```bash
# 测试接口调用
curl -X POST "http://localhost:8080/Member/V1/CreateMember" \
  -H "Content-Type: application/json" \
  -d '{"MemberId":"123","MemberName":"张三"}'

# 确认参数正确接收
```

### 优先级
⭐⭐⭐⭐

---

## 错误 9: DateTime 使用错误

### 症状
- 日期时间格式不正确
- 时区处理错误
- 编译错误

### 原因
- 使用 `Date` 或 `Date` 类型
- 应该使用 `LocalDateTime`

### 修复

**❌ 错误示例**：
```java
@Data
public class OrderModel {

    // ❌ 错误：使用 Date
    @JsonProperty("CreateTime")
    private Date createTime;

    // ❌ 错误：使用 Date（java.util.Date）
    @JsonProperty("UpdateTime")
    private java.util.Date updateTime;
}
```

**✅ 正确修复**：
```java
import java.time.LocalDateTime;

@Data
public class OrderModel {

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;  // ✅ 使用 LocalDateTime

    /**
     * 更新时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "更新时间")
    private LocalDateTime updateTime;  // ✅ 使用 LocalDateTime
}
```

### 验证方法
```bash
# 检查日期类型
grep -r "private Date" references/
grep -r "private java.util.Date" references/

# 必须全部替换为 LocalDateTime
```

### 优先级
⭐⭐⭐⭐⭐

---

## 错误 10: 继承关系错误

### 症状
- 子类缺少父类字段
- 方法调用失败
- 编译错误

### 原因
- Java 类没有继承正确的父类

### 修复

**❌ 错误示例**：
```java
// C# 源码
public class BaseParam {
    public string MemberId { get; set; }
}

public class MemberInfoParam : BaseParam {
    public string MemberName { get; set; }
}

// ❌ Java 目标码：继承关系错误
@Data
public class MemberInfoParam {
    @JsonProperty("memberId") private String memberId;
    @JsonProperty("memberName") private String memberName;
    // ❌ 没有继承 BaseParam
}
```

**✅ 正确修复**：
```java
// ✅ Java 目标码：继承关系正确
@Data
@EqualsAndHashCode(callSuper = true)
public class MemberInfoParam extends BaseParam {

    /**
     * 会员名称
     */
    @JsonProperty("memberName")
    @Schema(description = "会员名称")
    private String memberName;

    // ✅ 继承 BaseParam，自动包含 memberId 字段
}

@Data
public abstract class BaseParam {

    /**
     * 会员ID
     */
    @JsonProperty("memberId")
    @Schema(description = "会员ID")
    private String memberId;
}
```

### 验证方法
```bash
# 检查继承关系
grep -r "extends" references/

# 确保继承关系与 C# 一致
```

### 优先级
⭐⭐⭐⭐⭐

---

## 📊 错误统计表

| 错误 | 频率 | 优先级 | 修复难度 |
|------|------|--------|----------|
| JSON 反序列化失败 | 高 | ⭐⭐⭐⭐⭐ | 低 |
| 金额精度损失 | 高 | ⭐⭐⭐⭐⭐ | 低 |
| 枚举序列化错误 | 高 | ⭐⭐⭐⭐⭐ | 低 |
| 字段缺失 | 中 | ⭐⭐⭐⭐⭐ | 低 |
| 缺少依赖 | 中 | ⭐⭐⭐⭐ | 低 |
| bool getter 错误 | 中 | ⭐⭐⭐⭐ | 低 |
| 路由缺少斜杠 | 中 | ⭐⭐⭐⭐ | 低 |
| 缺少 @RequestBody | 中 | ⭐⭐⭐⭐ | 低 |
| DateTime 使用错误 | 低 | ⭐⭐⭐⭐⭐ | 低 |
| 继承关系错误 | 低 | ⭐⭐⭐⭐⭐ | 低 |

---

## 📚 相关文档

- **[CORE.md](../CORE.md)** - 核心规则（四大铁律、类型映射、注解映射）
- **[quick-lookup.md](../quick-lookup.md)** - AI 速查卡（决策树、错误修复）
- **[consistency-verification.md](../../docs/consistency-verification.md)** - 一致性校验规则

---

**文档版本**: 1.0.0
**最后更新**: 2026-01-26
**用途**: 通用错误诊断和快速修复
