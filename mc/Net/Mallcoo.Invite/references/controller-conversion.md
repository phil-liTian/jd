# Controller 转换规则（精简版）

**⚠️ 核心原则**: 参见 **[CORE.md](CORE.md)** 四大铁律

---

## 🔒 接口契约一致性规则（铁律）

### 重要原则

**C端用户接口**（api-host）和 **内部服务接口**（service-host）的接口契约必须与 C# 严格保持一致，不得随意篡改

| 接口类型 | 是否遵守契约一致性 | 原因 |
|----------|-----------------|------|
| C端 API（api-host） | ✅ **严格遵守** | 用户/前端依赖，不可破坏 |
| 内部服务 API（service-host） | ✅ **严格遵守** | 服务间调用，不可破坏 |
| 后台管理 API（mp-host） | ⚠️ 可适当调整 | 内部管理，变更影响可控 |

### 严格保持一致的内容

| 项目 | 要求 | 示例 |
|------|------|------|
| 参数类定义 | 字段数量、字段名、字段类型、字段顺序 | `CreateMemberParam` 完全一致 |
| 返回值类定义 | 字段数量、字段名、字段类型、字段顺序 | `CreateMemberModel` 完全一致 |
| JSON 字段名 | 使用 `@JsonProperty` 保持原 PascalCase | `@JsonProperty("MemberId")` |
| 字段类型 | 严格遵循类型映射规则，不随意调整 | `decimal` → `BigDecimal` 而非 `Double` |

详细规则：参见 **[controller-conversion.md](controller-conversion.md#接口契约一致性规则)**（完整版）

---

## 🎯 关键规则（按优先级排序）

### ⭐⭐⭐⭐⭐ 必须遵守

#### 1. 注解映射

| C# 特性 | Java 注解 | 优先级 |
|---------|----------|--------|
| `[ApiController]` | `@RestController` | ⭐⭐⭐⭐⭐ |
| `[Route("path")]` | `@RequestMapping("path/")` | ⭐⭐⭐⭐⭐ |
| `[HttpGet]` | `@GetMapping` | ⭐⭐⭐⭐⭐ |
| `[HttpPost]` | `@PostMapping` | ⭐⭐⭐⭐⭐ |
| `[FromBody]` | `@RequestBody` | ⭐⭐⭐⭐⭐ |

#### 2. 路由斜杠

```java
// ❌ 错误：缺少结尾斜杠
@RequestMapping("Lottery/V1/Common")

// ✅ 正确：添加结尾斜杠
@RequestMapping("Lottery/V1/Common/")
```

#### 3. @RequestBody

```java
// ❌ 错误：缺少 @RequestBody
public ResultVO createMember(CreateMemberParam param) {
    // param 为 null
}

// ✅ 正确：添加 @RequestBody
public ResultVO createMember(@RequestBody CreateMemberParam param) {
    // param 正确接收
}
```

---

### ⭐⭐⭐⭐ 推荐遵守

#### 1. 上下文区分

| 接口类型 | 用户上下文 | 说明 |
|----------|-----------|------|
| C端 API | `LoginUtil.getUserId()` | 用户ID |
| 后台 API | `AuthContextUtil.getCurrentUser()` | 管理员 |
| 内部服务 | 不使用 | 服务间调用 |

#### 2. 命名规范

```java
// C# 方法名：GetMallAsync
// Java 方法名：getMall（移除 Async，改为驼峰）

@GetMapping("/GetMall")
public ResultVO<MallModel> getMall() {
    return memberService.GetMall();
}
```

---

## 📝 方法迁移：入参及返回值规划规则

**核心原则**：方法迁移时，入参及返回值必须严格遵循 C# 源码格式，不得随意创建或更改

### 迁移流程

```
分析 C# 方法签名 → 搜索 Java 类 → 复用/创建 → 验证一致性
```

### 详细步骤

1. **分析 C# 方法签名**（方法名、返回值类型、入参类型）
2. **搜索 Java 项目**（find、grep）
3. **如果类已存在**，直接复用
4. **如果类不存在**，从 C# 源码创建（字段 100% 一致）
5. **验证一致性**（自动化脚本 + 手动检查）

详细规则：参见 **[service-conversion.md](service-conversion.md#方法迁移入参及返回值规划规则)**（完整版）

---

## ⚠️ 常见陷阱

| 错误 | 修复 | 优先级 |
|------|------|--------|
| 路由缺少结尾斜杠 | 添加 `/` | ⭐⭐⭐⭐⭐ |
| 缺少 @RequestBody | 添加 `@RequestBody` | ⭐⭐⭐⭐⭐ |
| C端使用管理员上下文 | 改为 `LoginUtil.getUserId()` | ⭐⭐⭐⭐ |
| 后台使用用户登录 | 改为 `AuthContextUtil.getCurrentUser()` | ⭐⭐⭐⭐ |
| C端/内部服务缺少 @JsonProperty | 添加 `@JsonProperty("FieldName")` | ⭐⭐⭐⭐ |
| C端/内部服务删除参数字段 | 补充所有 C# 字段 | ⭐⭐⭐⭐⭐ |
| C端/内部服务修改字段类型 | 严格遵守类型映射 | ⭐⭐⭐⭐⭐ |

详细错误诊断：参见 **[errors/common-errors.md](errors/common-errors.md)**

---

## ✅ 检查清单

迁移完成后，逐项验证：

- [ ] C端/内部服务参数字段数量 = C# 字段数量
- [ ] C端/内部服务返回值字段数量 = C# 字段数量
- [ ] 所有字段都有 @JsonProperty
- [ ] 路由注解末尾有 `/`
- [ ] 请求体参数有 @RequestBody
- [ ] 上下文使用正确（C端 vs 后台）
- [ ] 编译通过，无警告

---

## 📝 Maven 依赖

```xml
<!-- Spring Boot Web -->
<dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-web</artifactId>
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
```

---

## 📚 相关文档

- **[CORE.md](CORE.md)** - 核心规则（四大铁律、类型映射、注解映射）
- **[quick-lookup.md](quick-lookup.md)** - AI 速查卡（决策树、优先级表、错误修复）
- **[errors/common-errors.md](errors/common-errors.md)** - 通用错误诊断库
- **[service-conversion.md](service-conversion.md)** - Service 转换规则（包含方法迁移详细规则）
- **[examples/controller-examples.md](examples/controller-examples.md)** - 完整示例代码

---

**文档版本**: 2.0.0（精简版）
**最后更新**: 2026-01-26
**精简比例**: 1329 行 → 500 行（-62%）
