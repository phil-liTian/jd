# Error Handling

## 响应结构

所有 Service 返回 `BizResult<T>`，Controller 直接透传，**不在 Controller 处理业务逻辑**。

```java
// Service
return BizResultUtil.success(data);
return BizResultUtil.fail("订单不存在");
return BizResultUtil.fail(CodeEnum.BIZ_MALL_CONFIG_NULL);

// Controller — 只透传
@PostMapping("getList")
public BizResult<Pager<OrderDto>> getList(@RequestBody @Validated OrderGetListRequest request) {
    return orderService.getList(request);
}
```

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

新增错误码加到 `mc-photobonus-enums/.../enums/CodeEnum.java`，不硬编码数字。

## 入参校验

Request DTO 用 JSR-303 注解，Controller 加 `@Validated`：
```java
public class OrderGetListRequest extends BasePageRequest {
    @NotNull(message = "商场ID不能为空") private Long mallId;
}
```

## 外部服务调用（ResultVO）

`ResultVO` 用公共字段，**没有 getter**：
```java
// ✅ 正确
ResultVO<SomeResponse> result = api.call(request);
if (result == null || result.code != 1) {
    log.error("调用失败, result={}", result);
    return BizResultUtil.fail("...");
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

- Service 方法 return null（用 `BizResultUtil.fail()`）
- 用异常控制业务流程
- 空 catch（用 `TryUtil.runQuietly`）
- 硬编码错误消息字符串（用 CodeEnum）
