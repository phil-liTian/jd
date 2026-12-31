# Service Errors - Service 转换错误诊断

**本文档提供 Service 转换的错误诊断和修复方案。**

---

## 错误 1: 保留 async/await

**症状**：
- 代码中仍有 `async` 关键字
- 编译错误：`cannot find symbol async`

**原因**：
- 未移除 C# 的异步关键字

**修复**：
```csharp
// C#
public async Task<User> GetUserAsync(int id)
{
    return await _repository.FindByIdAsync(id);
}
```

```java
// ❌ 错误
public async ResultVO<User> getUser(int id) {
    return repository.findById(id);
}

// ✅ 正确
public ResultVO<User> getUser(int id) {
    return repository.findById(id);
}
```

**优先级**: ⭐⭐⭐⭐⭐

---

## 错误 2: 方法名带 Async 后缀

**症状**：
- 方法名不符合 Java 命名规范
- 命名不清晰

**原因**：
- 未移除 C# 方法的 `Async` 后缀

**修复**：
```csharp
// C#
public async Task<User> GetUserAsync(int id)
{
    return await _repository.FindByIdAsync(id);
}
```

```java
// ❌ 错误
public ResultVO<User> getUserAsync(int id) {
    return repository.findById(id);
}

// ✅ 正确
public ResultVO<User> getUser(int id) {
    return repository.findById(id);
}
```

**优先级**: ⭐⭐⭐⭐

---

## 错误 3: 返回类型错误

**症状**：
- 返回类型不正确
- 调用方无法正确接收结果

**原因**：
- 未正确转换 `Task<APIResponse<T>>` 到 `ResultVO<T>`

**修复**：
```csharp
// C#
public async Task<APIResponse<User>> GetUserAsync(int id)
{
    var user = await _repository.FindByIdAsync(id);
    return ResponseBuilder.Success(user);
}
```

```java
// ❌ 错误
public ResultVO<User> getUser(int id) {
    return repository.findById(id);
}

// ✅ 正确
public ResultVO<User> getUser(int id) {
    User user = repository.findById(id);
    return ResultVO.success(user);
}
```

**优先级**: ⭐⭐⭐⭐⭐

---

## 错误 4: 缺少 @Service 注解

**症状**：
- Spring 无法识别该类为 Service
- 依赖注入失败

**原因**：
- 类缺少 `@Service` 注解

**修复**：
```java
// ❌ 错误
public class MemberService {
    @Autowired
    private MemberRepository repository;
}

// ✅ 正确
@Service
public class MemberService {
    @Autowired
    private MemberRepository repository;
}
```

**优先级**: ⭐⭐⭐⭐

---

## 错误 5: 私有字段带下划线

**症状**：
- 字段名不符合 Java 命名规范
- Lombok 生成的 getter/setter 不正确

**原因**：
- 保留了 C# 的下划线前缀

**修复**：
```csharp
// C#
public class MemberService : BaseService
{
    private readonly IMemberService _memberService;
    
    public MemberService(IMemberService memberService)
    {
        _memberService = memberService;
    }
}
```

```java
// ❌ 错误
@Service
public class MemberService {
    @Autowired
    private IMemberService _memberService;  // ❌ 保留下划线
}

// ✅ 正确
@Service
public class MemberService {
    @Autowired
    private IMemberService memberService;  // ✅ 移除下划线
}
```

**优先级**: ⭐⭐⭐

---

## 错误 6: 方法参数规划错误

**症状**：
- 参数类创建重复
- 未复用已存在的参数类

**原因**：
- 未搜索 Java 项目中是否已存在参数类

**修复**：
```bash
# 1. 先搜索 Java 项目中是否存在
find java/mc-trdmallcard -name "*CreateMemberParam.java"

# 2. 如果存在，查看位置并复用
# api-contract/param/CreateMemberParam.java

# 3. 如果不存在，从 C# 源码创建
# 放置在 contract 模块的 param 包下
```

**优先级**: ⭐⭐⭐⭐

---

## 错误 7: ResponseBuilder 方法名错误

**症状**：
- 编译错误：找不到方法
- 方法名不符合 Java 规范

**原因**：
- 未正确转换 `ResponseBuilder.Success` 到 `ResponseBuilder.success`

**修复**：
```csharp
// C#
return ResponseBuilder.Success(data);
return ResponseBuilder.Fail(message);
return ResponseBuilder.Fail(code, message);
```

```java
// ❌ 错误
return ResponseBuilder.Success(data);
return ResponseBuilder.Fail(message);

// ✅ 正确
return ResponseBuilder.success(data);
return ResponseBuilder.fail(message);
return ResponseBuilder.fail(code, message);
```

**优先级**: ⭐⭐⭐⭐

---

## 📊 Service 错误统计

| 错误 | 频率 | 优先级 |
|------|------|--------|
| 保留 async/await | 高 | ⭐⭐⭐⭐⭐ |
| 方法名带 Async | 高 | ⭐⭐⭐⭐ |
| 返回类型错误 | 高 | ⭐⭐⭐⭐⭐ |
| 缺少 @Service | 中 | ⭐⭐⭐⭐ |
| 私有字段带下划线 | 中 | ⭐⭐⭐ |
| 方法参数规划错误 | 中 | ⭐⭐⭐⭐ |
| ResponseBuilder 方法名错误 | 中 | ⭐⭐⭐⭐ |

---

## 📚 相关文档

- **[CORE.md](../CORE.md)** - 核心规则（四大铁律、类型映射、注解映射）
- **[errors/common-errors.md](common-errors.md)** - 通用错误诊断库
- **[quick-lookup.md](../quick-lookup.md)** - AI 速查卡（决策树、优先级表、错误修复）
- **[service-conversion.md](../service-conversion.md)** - Service 转换规则（精简版）

---

**文档版本**: 1.0.0
**最后更新**: 2026-01-26
**用途**: Service 转换错误诊断和修复
