# DTO Errors - DTO 转换错误诊断

**本文档提供 DTO 转换的错误诊断和修复方案。**

---

## 错误 1: JSON 反序列化失败

**症状**：
- 前端调用报错：`Unrecognized field` 或 `no field`
- Java 接收到的字段为 null
- JSON 映射不匹配

**原因**：
- 缺少 `@JsonProperty` 注解
- `@JsonProperty` 值与 C# 字段名不一致

**修复**：
```java
// ❌ 错误
@Data
public class CreateMemberParam {
    private String memberId;  // 缺少 @JsonProperty
}

// ✅ 正确
@Data
public class CreateMemberParam {
    @JsonProperty("MemberId")  // 保持 C# 原始命名
    @Schema(description = "会员ID")
    private String memberId;
}
```

**优先级**: ⭐⭐⭐⭐⭐

---

## 错误 2: 金额精度损失

**症状**：
- 金额计算结果不一致
- 浮点数舍入错误

**原因**：
- 金额字段使用 `Double` 或 `double` 类型

**修复**：
```java
// ❌ 错误
private Double price;

// ✅ 正确
private BigDecimal price;
```

**优先级**: ⭐⭐⭐⭐⭐

---

## 错误 3: 枚举序列化错误

**症状**：
- 枚举字段反序列化失败
- 返回的枚举值不是数字

**原因**：
- DTO 中使用枚举类型而非 `Integer`

**修复**：
```java
// ❌ 错误
private PrizeType prizeType;

// ✅ 正确
/**
 * 奖品类型
 *
 * <p>枚举类型: PrizeType</p>
 * <p>枚举值: 1-现金, 2-实物, 3-优惠券</p>
 */
@Schema(description = "奖品类型")
private Integer prizeType;
```

**优先级**: ⭐⭐⭐⭐⭐

---

## 错误 4: 字段缺失

**症状**：
- C# 有 N 个字段，Java 只有 M 个字段（N > M）
- 功能异常，参数丢失

**原因**：
- 迁移时遗漏字段

**修复**：
```bash
# 使用验证脚本
./verify-file-consistency.sh CSharpFile.java JavaFile.java

# 输出：
# ❌ 字段不一致: C# 8个, Java 6个
# 缺失字段: email, memberType, registerDate
```

**优先级**: ⭐⭐⭐⭐⭐

---

## 错误 5: 缺少验证注解

**症状**：
- 前端可以绕过验证
- 必填字段可以为空

**原因**：
- 缺少 `@NotNull`、`@NotBlank` 等验证注解

**修复**：
```java
// ❌ 错误
private String name;

// ✅ 正确
@NotNull
@NotBlank
@Size(max = 50)
private String name;
```

**优先级**: ⭐⭐⭐⭐

---

## 错误 6: 多类型未拆分

**症状**：
- 1 个 Java 文件包含多个类
- 编译错误或结构混乱

**原因**：
- C# 多类型文件未正确拆分

**修复**：
```
C# 文件: Models.cs (包含 2 个类)
  ↓ 拆分为 2 个 Java 文件
ExchangeChanceParam.java
ExchangeResponse.java
```

**优先级**: ⭐⭐⭐⭐

---

## 错误 7: bool getter 命名错误

**症状**：
- JSON 序列化字段名不正确
- 字段名为 `del` 而非 `isDel`

**原因**：
- boolean 字段的 getter 方法使用了 `is` 前缀

**修复**：
```java
// ❌ 错误：getter 使用 is
public boolean isDel() {
    return del;
}

// ✅ 正确：getter 使用 get
public boolean getIsDel() {
    return del;
}
```

**优先级**: ⭐⭐⭐⭐

---

## 错误 8: DateTime 使用错误

**症状**：
- 日期时间格式不正确
- 时区处理错误

**原因**：
- 使用 `Date` 或 `java.util.Date` 类型

**修复**：
```java
// ❌ 错误
private Date createTime;

// ✅ 正确
private LocalDateTime createTime;
```

**优先级**: ⭐⭐⭐⭐⭐

---

## 📊 DTO 错误统计

| 错误 | 频率 | 优先级 |
|------|------|--------|
| JSON 反序列化失败 | 高 | ⭐⭐⭐⭐⭐ |
| 金额精度损失 | 高 | ⭐⭐⭐⭐⭐ |
| 枚举序列化错误 | 高 | ⭐⭐⭐⭐⭐ |
| 字段缺失 | 中 | ⭐⭐⭐⭐⭐ |
| 缺少验证注解 | 中 | ⭐⭐⭐⭐ |
| 多类型未拆分 | 中 | ⭐⭐⭐⭐ |
| bool getter 命名错误 | 中 | ⭐⭐⭐⭐ |
| DateTime 使用错误 | 低 | ⭐⭐⭐⭐⭐ |

---

## 📚 相关文档

- **[CORE.md](../CORE.md)** - 核心规则（四大铁律、类型映射、注解映射）
- **[errors/common-errors.md](common-errors.md)** - 通用错误诊断库
- **[quick-lookup.md](../quick-lookup.md)** - AI 速查卡（决策树、错误修复）
- **[dto-conversion.md](../dto-conversion.md)** - DTO 转换规则（精简版）
- **[examples/dto-examples.md](../examples/dto-examples.md)** - DTO 完整示例代码

---

**文档版本**: 1.0.0
**最后更新**: 2026-01-26
**用途**: DTO 转换错误诊断和修复
