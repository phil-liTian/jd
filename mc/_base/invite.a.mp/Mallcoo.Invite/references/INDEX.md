---
Document version: 2.0
Last updated: 2025-01-24
Maintainer: System
Dependency documents:
  - docs/file-classification-and-splitting-optimized.md
  - docs/quick-reference.md
  - docs/verification-checklist.md
Change history:
  - 2025-01-24: Initial optimization
---

# 转换规则索引

本索引提供多种导航路径，帮助您快速找到所需的转换规则。

---

## 📁 按文件类型索引

### 1. Controller（控制器）转换规则
**文件**: `controller-conversion.md`

核心内容:
- Controller 类级别注解映射
- HTTP 方法注解映射
- 参数绑定转换
- 依赖注入转换
- 返回类型转换
- C端/后台/内部服务 API 特殊规则

---

### 2. Entity（实体）转换规则
**文件**: `entity-conversion.md`

核心内容:
- Entity 类声明
- 属性映射
- 关系映射
- 数据库约束

---

### 3. Repository（仓储）转换规则
**文件**: `repository-conversion.md`

核心内容:
- Repository 接口定义
- 方法命名约定
- Async to Sync 转换
- 自定义查询

**迁移流程**: `repository-migration-workflow.md`

核心内容:
- MongoDB 配置创建步骤
- Repository 基类创建步骤
- Entity 对应 Repository 创建步骤
- 配置检查清单

---

### 4. Service（服务）转换规则
**文件**: `service-conversion.md`

核心内容:
- Service 类声明
- Async to Sync 转换
- 事务管理
- 返回类型转换

---

### 5. DTO（数据传输对象）转换规则
**文件**: `dto-conversion.md`

核心内容:
- DTO 类声明
- JSON 序列化属性
- 验证属性
- 不可变模式

---

### 6. Enum（枚举）转换规则
**文件**: `enum-conversion.md`

核心内容:
- Enum 声明语法
- Enum 值命名
- Enum 方法
- 在 DTO/Entity 中的使用

---

### 7. Service Client（服务客户端）转换规则
**文件**: `service-client-conversion.md`

核心内容:
- HTTP 客户端配置
- 请求/响应处理
- 身份验证
- 错误处理

---

### 8. Common（通用）转换规则
**文件**: `common-conversion.md`（如果存在）

核心内容:
- 通用 C# 模式到 Java
- 工具方法转换
- 扩展方法
- LINQ 到 Streams API

---

## 🎯 按转换主题索引

### 主题 1: 类型映射
**快速参考**: `../docs/quick-reference.md`

| C# 类型 | Java 类型 | 说明 |
|---------|-----------|------|
| `int` | `int` | 整数字段 |
| `string` | `String` | 字符串字段 |
| `bool` | `boolean` | 布尔字段 |
| `DateTime` | `LocalDateTime` | 日期时间 |
| `List<T>` | `List<T>` | 集合 |
| `Task<T>` | `T` | 返回类型（async 已移除） |
| `decimal` | `BigDecimal` | 金额（必须使用） |

---

### 主题 2: 注解映射
**快速参考**: `../docs/quick-reference.md`

| C# 属性 | Java 注解 | 用途 |
|---------|----------|------|
| `[ApiController]` | `@RestController` | API 控制器 |
| `[Route("path")]` | `@RequestMapping("path/")` | 基础路由 |
| `[HttpPost]` | `@PostMapping` | POST 端点 |
| `[HttpGet]` | `@GetMapping` | GET 端点 |
| `[Key]` | `@Id` | 主键 |
| `[Required]` | `@NotNull` / `@NotBlank` | 验证 |
| `[BsonElement]` | `@Field` | MongoDB 字段 |
| `[JsonPropertyName]` | `@JsonProperty` | JSON 映射 |

---

### 主题 3: 命名约定
**快速参考**: `../docs/quick-reference.md`

| C# | Java | 说明 |
|-----|------|------|
| `UserService` | `UserService` | 类名保持 PascalCase |
| `GetUserById` | `getUserById` | 方法名改为 camelCase |
| `private readonly IService _service;` | `@Autowired private IService service;` | 字段注入 |

---

### 主题 4: 大文件拆分策略
**文件**: `file-classification-and-splitting-optimized.md`

| 拆分策略 | 适用场景 | 触发条件 | 说明 |
|---------|---------|---------|------|
| **策略1：按class名称** | 文件包含多个public class | 类数量 > 3 | 每个类一个批次，按行数排序均匀分配 |
| **策略2：按方法名** | 单个类包含大量方法 | 方法数量 > 20 | 按方法前缀分组（5-10个方法/批） |
| **策略3：按行号** | 单个类包含大量连续代码 | 行数 > 1000 | 固定100-150行/批，保留5-10行重叠 |

**选择优先级**：策略1 > 策略2 > 策略3

**3条硬性规则**（满足任一即必须拆分）：
| 检测项 | 阈值 | 说明 |
|--------|------|------|
| 文件行数 | > 1000 行 | 单文件总行数 |
| 类数量 | > 3 个 | public class 数量 |
| 方法数量 | > 20 个 | 单类方法数量 |

---

### 主题 5: Async-to-Sync 转换
**文件**: controller, service, repository 规则

| C# | Java |
|-----|------|
| `async Task<T> MethodName()` | `T methodName()` |
| `await _repo.FindByIdAsync(id)` | `_repo.findById(id)` |
| 方法名 `GetUserAsync` | 方法名 `getUser` |

---

### 主题 6: 依赖注入
**文件**: controller, service, service-client 规则

| C# | Java |
|-----|------|
| `private readonly IService _service;` | `@Autowired private IService service;` |
| `public Controller(IService s) { _service = s; }` | `@Autowired private IService service;` |

---

## 🔍 按常见问题索引

### 问题 1: Entity vs DTO 识别
**解决方案**: `../docs/file-identification-decision-tree.md`

| 特征 | Entity | DTO |
|------|--------|-----|
| 有数据库注解 | ✅ | ❌ |
| 纯数据传输 | ❌ | ✅ |

### 问题 2: Enum 使用
**解决方案**: `enum-conversion.md`

- DTO/Entity 中使用 `Integer` 类型
- 枚举值保持 PascalCase
- 实现 `CommonEnum` 接口

### 问题 3: JSON 序列化
**解决方案**: `dto-conversion.md`

| C# | Java |
|-----|------|
| `[JsonPropertyName("x")]` | `@JsonProperty("x")` |
| `[JsonIgnore]` | `@JsonIgnore` |

### 问题 4: Async 转换
**解决方案**: 所有特定文件规则

1. 移除 `async` 关键字
2. `Task<T>` → `T`
3. 移除 `await`
4. 移除 `Async` 后缀

---

## 📚 快速参考链接

### 核心文档
- **类型映射**: `../docs/quick-reference.md`
- **命名约定**: `../docs/quick-reference.md`
- **文件识别**: `../docs/file-identification-decision-tree.md`

### 转换规则（按文件类型）
1. [controller-conversion.md](controller-conversion.md) - Controller 转换规则
2. [entity-conversion.md](entity-conversion.md) - Entity 转换规则
3. [repository-conversion.md](repository-conversion.md) - Repository 转换规则
4. [service-conversion.md](service-conversion.md) - Service 转换规则
5. [dto-conversion.md](dto-conversion.md) - DTO 转换规则
6. [enum-conversion.md](enum-conversion.md) - Enum 转换规则
7. [service-client-conversion.md](service-client-conversion.md) - Service Client 转换规则

### 架构文档
- [module-type-mapping.md](module-type-mapping.md) 🆕 - .NET项目类型→Java模块类型映射（基于mc-demo模板）
- [architecture-mapping.md](architecture-mapping.md) - 原.NET模块→Java模块对应关系
- [file-classification-and-splitting-optimized.md](file-classification-and-splitting-optimized.md) - 文件类型自动识别与大文件拆分规则（批次均匀分配、临时文件管理）

### 辅助文档
- **常见陷阱 & 快速修复**: `../docs/common-traps-quick-fix.md`
- **验证检查清单**: `../docs/verification-checklist.md`

---

## 📝 文档版本

所有转换规则遵循 `net2java_2` 规范。优化后更加简洁高效。

**优化总结**:
- 合并 3 个 Controller 文件 → 1 个文件
- 精简所有转换规则文件，减少 ~70% 内容
- 保留所有核心规则
- 提高查找效率

---

**文档维护：** 本索引提供快速导航到所有转换规则。
