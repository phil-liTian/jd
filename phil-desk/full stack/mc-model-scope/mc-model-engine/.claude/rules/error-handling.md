# Error Handling

## 响应结构（全模块统一）

所有模块（mp / service / task）的 Service 方法返回**原始领域对象**（查询返回数据、写操作返回 `void`），失败 `throw new BizException(...)`；**Service 层禁止 import 或返回 `BizResult`/`BizResultUtil`**。Controller 只需 `BizResultUtil.success(...)` 包裹返回值——**禁止 try/catch `BizException`**，各模块的 `GlobalExceptionHandler`（`@RestControllerAdvice`，覆盖本模块 controller 包）已统一把 `BizException` 转 `BizResult.fail(code, msg)`、把未知异常转通用错误。

```java
// Service — 返回原始对象，失败抛异常
public InferenceResponse infer(String capabilityCode, InferenceRequest request) {
    validationService.validate(request);                       // 失败抛 BizException
    Long capabilityId = capabilityIdResolver.resolveId(code);  // 失败抛 BizException
    ...
    return response;                                            // 成功直接返回领域对象
}

// Controller — 只包 success，异常交给 GlobalExceptionHandler
@PostMapping("receipt")
public BizResult<InferenceResponse> receipt(@RequestBody @Valid InferenceRequest request) {
    return BizResultUtil.success(inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_RECEIPT, request));
}
```

> Why：Service 返回 `BizResult` 会让编排层充斥 `if (!isSuccess) return propagateFail(x)` 转换样板，职责泄漏到 Service；异常机制天然支持错误传播，Controller 边界一处转换即可。Controller 再 try/catch 是重复 `GlobalExceptionHandler` 已做的事。
>
> **业务失败抛 `BizException` 不属于"用异常控制流程"**——后者指用 try/catch 做条件分支（如 `parseInt` 失败当 false），两者语义不同。
>
> **前提**：各模块 `GlobalExceptionHandler` 的 `basePackages` 必须覆盖本模块 controller 包（service 模块 = `com.jd.mallcoo.service.controller`，task = `com.jd.mallcoo.task.controller`，mp = `com.jd.mallcoo.controller`），否则 `BizException` 会变成 500。

## BizResultUtil 常用方法

```java
BizResultUtil.success(data)                    // 成功带数据
BizResultUtil.success()                        // 成功无数据
BizResultUtil.fail("消息")                     // 失败带消息
BizResultUtil.fail(CodeEnum.XXX)               // 失败用枚举码
BizResultUtil.fail(CodeEnum.XXX, data)         // 失败带数据（客户端展示）
BizResultUtil.isSuccess(result)                // 判断是否成功
BizResultUtil.checkData(result, "msg")         // 取数据，失败抛异常
```

## CodeEnum 码段

| 范围 | 类型 |
|------|------|
| 1 | 成功 |
| 2-999 | 系统错误 |
| 400-499 | 客户端错误 |
| 1001-4999 | 业务错误 |
| 6000+ | 外部服务错误 |

新增错误码加到 `mc-model-engine-common/.../common/enums/CodeEnum.java`，不硬编码数字。

## 入参校验

Request DTO 用 JSR-303 注解，Controller 加 `@Validated`：
```java
public class PlanSaveRequest extends BaseRequest {
    @NotNull(message = "方案名称不能为空") private String name;
}
```

## 外部服务调用（ResultVO）

`ResultVO` 用公共字段，**没有 getter**：
```java
// ✅ 正确
ResultVO<SomeResponse> result = api.call(request);
if (result == null || result.code != 1) {
    log.error("调用失败, result={}", result);
    // 失败统一抛异常，Controller 边界由 GlobalExceptionHandler 转换
    throw new BizException(CodeEnum.XXX.getCode(), "...");
}
SomeResponse data = result.data;

// ❌ 错误
result.getCode()  // ResultVO 无 getter
```

## 跨层 DTO 映射

用 MapStruct，不手写 set：
```java
@Mapper
public interface FooMapping {
    FooMapping INSTANCE = Mappers.getMapper(FooMapping.class);
    FooDto toDto(Foo entity);
}
```

## ❌ 禁止

- Service 方法 return null（失败统一 `throw new BizException(...)`）
- **任何模块 Service 层出现 `BizResult`/`BizResultUtil`**（仅 Controller 边界可用）
- **Controller try/catch `BizException` 自行转 `BizResult`**——交给 `GlobalExceptionHandler` 兜底
- 用异常做条件分支控制业务流程（业务失败抛 `BizException` 不在此列）
- 空 catch（用 `TryUtil.runQuietly`）
- 硬编码错误消息字符串（用 CodeEnum）
- **校验抛异常省略大括号简写**：`if (cond) { throw new BizException(CodeEnum.XXX); }` 必须保留 `{ }`，不得写成 `if (cond) throw new BizException(...);`（即便单语句，与阿里巴巴"if/for/while 必须用大括号"一致）
