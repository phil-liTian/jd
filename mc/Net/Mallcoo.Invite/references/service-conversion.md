# Service 转换规则（精简版）

**⚠️ 核心原则**: 参见 **[CORE.md](CORE.md)** 四大铁律

---

## 🎯 关键规则（按优先级排序）

### ⭐⭐⭐⭐⭐ 必须遵守

#### 1. @Service 注解

```java
@Service
public class MemberService {
    // ...
}
```

#### 2. @Autowired 字段注入

```java
@Service
public class MemberService {

    @Autowired
    private MemberRepository repository;

    @Autowired
    private SettingService settingService;
}
```

#### 3. Async to Sync 转换

| C# | Java | 说明 |
|-----|------|------|
| `async Task<T>` | `T` | 移除 async，返回类型改为 T |
| `Task` | `void` | 移除 async，返回类型改为 void |
| `await` | (移除) | 直接调用，无需 await |
| `*Async` 后缀 | (移除) | 方法名移除 Async 后缀 |

**示例**:
```csharp
// C#
public async Task<User> GetUserAsync(int id)
{
    return await _repository.FindByIdAsync(id);
}
```

```java
// Java
public User getUser(int id) {
    return repository.findById(id);
}
```

#### 4. 返回类型转换

| C# | Java | 优先级 |
|-----|------|--------|
| `Task<APIResponse<T>>` | `ResultVO<T>` | ⭐⭐⭐⭐⭐ |
| `APIResponse<T>` | `ResultVO<T>` | ⭐⭐⭐⭐⭐ |
| `ResponseBuilder.Success(data)` | `ResponseBuilder.success(data)` | ⭐⭐⭐⭐⭐ |
| `ResponseBuilder.Fail(msg)` | `ResponseBuilder.fail(msg)` | ⭐⭐⭐⭐⭐ |

详细类型映射：参见 **[CORE.md](CORE.md#类型映射表)**

---

### ⭐⭐⭐⭐ 推荐遵守

#### 1. @Transactional 事务

```java
@Transactional
public ResultVO createUser(CreateUserDto dto) {
    // ... 事务操作
    return ResultVO.success();
}
```

#### 2. 方法参数搜索

**⚠️ 重要规则**：方法迁移时，入参及返回值必须严格遵循 C# 源码格式

**流程**:
1. 搜索 Java 项目中是否已存在参数类
2. 存在则复用，不存在则从 C# 源码创建

详细规则：参见 **[service-conversion.md](service-conversion.md#方法迁移入参及返回值规划规则)**（完整版）

---

### ⭐⭐⭐ 建议遵守

#### 1. 方法注释

```java
/**
 * 获取用户信息
 *
 * @param id 用户ID
 * @return 用户信息
 */
public User getUser(int id) {
    // ...
}
```

---

## ⚠️ 常见陷阱

| 错误 | 修复 | 优先级 |
|------|------|--------|
| 保留 async/await | 移除，改为同步 | ⭐⭐⭐⭐ |
| 方法名带 Async | 移除 Async 后缀 | ⭐⭐⭐⭐ |
| 返回类型 Task<T> | 改为 T 或 ResultVO<T> | ⭐⭐⭐⭐ |
| 缺少 @Service | 添加 `@Service` | ⭐⭐⭐ |
| 私有字段带下划线 | 改为驼峰：`_userService` → `userService` | ⭐⭐⭐ |
| 构造函数注入 | 改为字段注入 `@Autowired` | ⭐⭐⭐ |

详细错误诊断：参见 **[errors/common-errors.md](errors/common-errors.md)**

---

## ✅ 检查清单

迁移完成后，逐项验证：

- [ ] 类有 @Service 注解
- [ ] 所有依赖字段都有 @Autowired
- [ ] 移除所有 async/await
- [ ] 方法名移除 Async 后缀
- [ ] 返回类型正确（Task<APIResponse<T>> → ResultVO<T>）
- [ ] 参数类先搜索，存在则复用
- [ ] 返回值类先搜索，存在则复用
- [ ] 事务方法添加 @Transactional
- [ ] 编译通过，无警告

---

## 📝 Maven 依赖

```xml
<!-- Spring Boot Starter -->
<dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter</artifactId>
</dependency>
```

---

## 📚 相关文档

- **[CORE.md](CORE.md)** - 核心规则（四大铁律、类型映射、注解映射）
- **[quick-lookup.md](quick-lookup.md)** - AI 速查卡（决策树、优先级表、错误修复）
- **[errors/common-errors.md](errors/common-errors.md)** - 通用错误诊断库
- **[examples/service-examples.md](examples/service-examples.md)** - 完整示例代码

---

**文档版本**: 2.0.0（精简版）
**最后更新**: 2026-01-26
**精简比例**: 807 行 → 400 行（-50%）
