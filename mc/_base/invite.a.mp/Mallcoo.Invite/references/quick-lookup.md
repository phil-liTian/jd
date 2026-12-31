# Quick Lookup - AI 速查卡

**本文档为 AI 提供快速决策树、优先级表和错误修复方案。**

---

## 🌳 文件类型识别决策树

```
读取 C# 文件
    ↓
包含 enum 关键字 或 *Enum.cs?
    └───是→ ENUM 转换（enum-conversion.md）
    └──否↓
命名空间包含 Controller?
    └───是→ CONTROLLER（controller-conversion.md）
    └──否↓
类名包含 Repository?
    └───是→ REPOSITORY（repository-conversion.md）
    └──否↓
类名包含 Service?
    └───是→ SERVICE（service-conversion.md）
    └──否↓
包含 [BsonId] 或 [BsonElement]?
    └───是→ ENTITY（entity-conversion.md）
    └──否↓
命名空间包含 ContractModel 或 DTO?
    └───是→ DTO（dto-conversion.md）
    └──否↓
类名以 Param/Request/Response/Model/Item 结尾?
    └───是→ DTO（dto-conversion.md）
    └──否↓
类名包含 Client 或命名空间包含 Client?
    └───是→ SERVICE_CLIENT（service-client-conversion.md）
    └──否↓
→ 通用类（手动处理）
```

---

## 🎯 DTO 转换核心规则（按优先级排序）

### ⭐⭐⭐⭐⭐ 必须遵守（失败即错误）

| 规则 | 要求 | 检查项 |
|------|------|--------|
| 字段 100% 一致 | C# 字段数 = Java 字段数 | 字段数量一致 |
| @JsonProperty 完整 | 每个字段都有 @JsonProperty | JSON 映射正确 |
| @Schema 完整 | 每个字段都有 @Schema | API 文档完整 |
| 金额类型 | 必须用 BigDecimal（非 double） | `BigDecimal price` |
| 日期类型 | 必须用 LocalDateTime（非 Date） | `LocalDateTime createTime` |
| 枚举类型 | 必须用 Integer + 注释说明 | `Integer status` + 枚举注释 |

### ⭐⭐⭐⭐ 推荐遵守

| 规则 | 要求 | 检查项 |
|------|------|--------|
| 字段顺序 | 与 C# 完全一致 | 字段顺序一致 |
| 命名规范 | Java 字段 camelCase，@JsonProperty PascalCase | 命名符合规范 |
| 继承关系 | 与 C# 完全一致 | extends 正确 |
| 包含 ID 大写 | `LotteryID`（非 `lotteryId`） | ID 大写保留 |

### ⭐⭐⭐ 建议遵守

| 规则 | 要求 | 检查项 |
|------|------|--------|
| 验证注解 | 添加 @NotNull、@Size 等 | 验证完整 |
| 完整注释 | 添加 JavaDoc 注释 | 文档完整 |
| Lombok 注解 | 使用 @Data 简化代码 | 代码简洁 |

---

## 🎯 Entity 转换核心规则（按优先级排序）

### ⭐⭐⭐⭐⭐ 必须遵守

| 规则 | 要求 | 检查项 |
|------|------|--------|
| 字段 100% 一致 | C# 字段数 = Java 字段数 | 字段数量一致 |
| @Field 注解 | 每个字段都有 @Field | MongoDB 映射正确 |
| @Id 主键 | 主键字段有 @Id + @AutoIncKey | 主键正确 |
| 金额类型 | 必须用 BigDecimal | `BigDecimal bonus` |
| 日期类型 | 必须用 LocalDateTime | `LocalDateTime createTime` |

### ⭐⭐⭐⭐ 推荐遵守

| 规则 | 要求 | 检查项 |
|------|------|--------|
| 字段名保持 | @Field 使用 C# 原始字段名 | `@Field("MallID")` |
| 枚举类型 | Entity 可用枚举类 | `PrizeType prizeType` |
| 索引注解 | 需要索引的字段添加 @Indexed | 索引正确 |

---

## 🎯 Service 转换核心规则（按优先级排序）

### ⭐⭐⭐⭐⭐ 必须遵守

| 规则 | 要求 | 检查项 |
|------|------|--------|
| @Service 注解 | 类必须有 @Service | 服务标记正确 |
| @Autowired 注入 | 字段依赖注入 | 依赖注入正确 |
| Async to Sync | 移除 async/await，方法名移除 Async | 同步调用 |
| 返回类型 | Task<APIResponse<T>> → ResultVO<T> | 返回类型正确 |

### ⭐⭐⭐⭐ 推荐遵守

| 规则 | 要求 | 检查项 |
|------|------|--------|
| @Transactional | 事务方法添加 @Transactional | 事务正确 |
| 参数搜索 | 参数类先搜索，存在则复用 | 不重复创建 |
| ResponseBuilder | ResponseBuilder.Success → ResponseBuilder.success | 方法名正确 |

---

## 🎯 Controller 转换核心规则（按优先级排序）

### ⭐⭐⭐⭐⭐ 必须遵守

| 规则 | 要求 | 检查项 |
|------|------|--------|
| @RestController 注解 | 类必须有 @RestController | 控制器标记正确 |
| @RequestMapping | 路由注解，注意结尾斜杠 | 路由正确 |
| HTTP 方法注解 | @GetMapping、@PostMapping 等 | HTTP 方法正确 |
| @RequestBody | 请求体参数必须有 @RequestBody | 参数绑定正确 |
| 接口契约一致性 | C端/内部服务契约 100% 一致 | 契约不破坏 |

### ⭐⭐⭐⭐ 推荐遵守

| 规则 | 要求 | 检查项 |
|------|------|--------|
| @UserLoginValidate | 用户登录验证（C端/后台） | 验证拦截正确 |
| 路由斜杠 | @RequestMapping 路径末尾加 `/` | 路由格式正确 |

---

## 🚨 常见错误快速修复

### 错误 1: JSON 反序列化失败

**症状**：
- 前端调用报错：字段不匹配
- Java 接收到的字段为 null

**原因**：
- 缺少 @JsonProperty 注解
- @JsonProperty 值与 C# 字段名不一致

**修复**：
```java
// ❌ 错误
private String memberId;

// ✅ 正确
@JsonProperty("MemberId")  // 保持 C# 原始命名
@Schema(description = "会员ID")
private String memberId;
```

**优先级**: ⭐⭐⭐⭐⭐

---

### 错误 2: 金额精度损失

**症状**：
- 金额计算结果不一致
- 浮点数舍入错误

**原因**：
- 金额字段使用 double 类型

**修复**：
```java
// ❌ 错误
private Double price;

// ✅ 正确
private BigDecimal price;
```

**优先级**: ⭐⭐⭐⭐⭐

---

### 错误 3: 枚举序列化错误

**症状**：
- 枚举字段反序列化失败
- 返回的枚举值不是数字

**原因**：
- DTO 中使用枚举类型而非 Integer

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

### 错误 4: 字段缺失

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

### 错误 5: 编译错误 - 缺少依赖

**症状**：
- 编译失败
- 找不到 @JsonProperty、@Schema 等注解

**原因**：
- 缺少 Jackson、Validation、Lombok 依赖

**修复**：
```xml
<!-- pom.xml -->
<dependency>
    <groupId>com.fasterxml.jackson.core</groupId>
    <artifactId>jackson-databind</artifactId>
</dependency>
<dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-validation</artifactId>
</dependency>
<dependency>
    <groupId>org.projectlombok</groupId>
    <artifactId>lombok</artifactId>
    <scope>provided</scope>
</dependency>
```

**优先级**: ⭐⭐⭐⭐

---

### 错误 6: bool getter 命名错误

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

### 错误 7: 路由缺少斜杠

**症状**：
- API 路径 404
- 路由匹配失败

**原因**：
- @RequestMapping 路径末尾缺少 `/`

**修复**：
```java
// ❌ 错误
@RequestMapping("Lottery/V1/Common")

// ✅ 正确
@RequestMapping("Lottery/V1/Common/")
```

**优先级**: ⭐⭐⭐

---

### 错误 8: 缺少 @RequestBody

**症状**：
- Controller 方法接收不到参数
- 参数为 null

**原因**：
- 请求体参数缺少 @RequestBody 注解

**修复**：
```java
// ❌ 错误
public ResultVO createMember(CreateMemberParam param) {
    // param 为 null
}

// ✅ 正确
public ResultVO createMember(@RequestBody CreateMemberParam param) {
    // param 正确接收
}
```

**优先级**: ⭐⭐⭐⭐

---

## 🔍 快速诊断表

| 症状 | 可能原因 | 快速修复 | 优先级 |
|------|---------|----------|--------|
| JSON 字段不匹配 | 缺少 @JsonProperty | 添加 @JsonProperty("FieldName") | ⭐⭐⭐⭐⭐ |
| 金额计算错误 | 金额用 double | 改为 BigDecimal | ⭐⭐⭐⭐⭐ |
| 枚举序列化失败 | DTO 中用枚举类型 | 改为 Integer + 注释 | ⭐⭐⭐⭐⭐ |
| 字段为 null | 字段缺失 | 补充所有 C# 字段 | ⭐⭐⭐⭐⭐ |
| 编译失败 | 缺少依赖 | 添加 Jackson/Validation/Lombok | ⭐⭐⭐⭐ |
| API 404 | 路由缺少斜杠 | @RequestMapping 添加 `/` | ⭐⭐⭐ |
| 参数为 null | 缺少 @RequestBody | 添加 @RequestBody | ⭐⭐⭐⭐ |
| bool 字段错误 | getter 用 is | 改为 getIsXxx() | ⭐⭐⭐⭐ |

---

## 📚 相关文档

- **[CORE.md](CORE.md)** - 核心规则（四大铁律、类型映射、注解映射）
- **[errors/common-errors.md](errors/common-errors.md)** - 通用错误详细诊断库
- **[dto-conversion.md](dto-conversion.md)** - DTO 转换完整规则
- **[entity-conversion.md](entity-conversion.md)** - Entity 转换完整规则
- **[service-conversion.md](service-conversion.md)** - Service 转换完整规则
- **[controller-conversion.md](controller-conversion.md)** - Controller 转换完整规则

---

**文档版本**: 1.0.0
**最后更新**: 2026-01-26
**用途**: AI 速查，快速决策和错误修复
