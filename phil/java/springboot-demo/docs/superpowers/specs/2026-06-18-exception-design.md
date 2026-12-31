# 全局异常 & 自定义业务异常 设计文档

**日期**：2026-06-18  
**状态**：待实现

## 目标

在现有 `GlobalExceptionHandler` 基础上增强异常处理体系：
1. 新建 `BusinessException` 和 `ResourceNotFoundException` 自定义异常类
2. 扩展 `GlobalExceptionHandler`，对 5 类常见异常做精细处理（含 404 接口不存在）
3. 将 `UserServiceImpl` 中的裸 `RuntimeException` 替换为语义明确的 `ResourceNotFoundException`

## 文件结构

| 操作 | 路径 |
|------|------|
| 新建 | `src/main/java/com/example/demo/common/exception/BusinessException.java` |
| 新建 | `src/main/java/com/example/demo/common/exception/ResourceNotFoundException.java` |
| 修改 | `src/main/java/com/example/demo/common/GlobalExceptionHandler.java` |
| 修改 | `src/main/java/com/example/demo/service/impl/UserServiceImpl.java` |
| 修改 | `src/main/resources/application.yml` |

## 异常类设计

### BusinessException（通用业务异常基类）

```java
package com.example.demo.common.exception;

public class BusinessException extends RuntimeException {
    private final int code;

    public BusinessException(int code, String message) {
        super(message);
        this.code = code;
    }

    public int getCode() {
        return code;
    }
}
```

### ResourceNotFoundException（资源不存在）

```java
package com.example.demo.common.exception;

public class ResourceNotFoundException extends BusinessException {
    public ResourceNotFoundException(String message) {
        super(404, message);
    }
}
```

## GlobalExceptionHandler 扩展

处理器优先级（从精确到兜底）：

| 优先级 | 异常类型 | 触发场景 | 返回 code | 返回 message |
|--------|---------|---------|----------|-------------|
| 1 | `ResourceNotFoundException` | 查询不存在的资源 | 404 | 异常 message |
| 2 | `BusinessException` | 通用业务错误 | 异常自带 code | 异常 message |
| 3 | `NoHandlerFoundException` | 请求了不存在的接口路径 | 404 | "接口不存在: {path}" |
| 4 | `HttpRequestMethodNotSupportedException` | 方法不匹配（POST → GET 接口） | 405 | "不支持的请求方法: {method}" |
| 5 | `MethodArgumentNotValidException` | `@Valid` 参数校验失败 | 400 | 第一条字段校验错误信息 |
| 6 | `Exception`（保留兜底） | 其他未知异常 | 500 | "服务器内部错误" |

> 注：原有的 `RuntimeException` 处理器删除——`BusinessException` 继承自 `RuntimeException`，已被精确处理器覆盖；裸 `RuntimeException` 场景改由兜底 `Exception` 捕获并返回 500，强制要求业务代码使用具名异常。

## application.yml 配置变更

```yaml
spring:
  mvc:
    throw-exception-if-no-handler-found: true  # 404 抛出异常而非转发 /error
  web:
    resources:
      add-mappings: false  # 禁用静态资源映射，避免覆盖 404 行为
```

## UserServiceImpl 变更

将所有 `new RuntimeException("用户不存在...")` 替换为 `new ResourceNotFoundException("用户不存在，id: " + id)`。

## 约束

- 不引入任何新的第三方依赖
- 现有测试（`UserServiceTest`、`UserControllerTest`）需同步更新异常类型断言
