# 全局日志拦截器设计文档

**日期**: 2026-06-18  
**状态**: 已确认

## 目标

为所有 HTTP 接口添加统一请求/响应日志记录，覆盖：请求基本信息、请求参数与 Body、响应内容、接口耗时。文档类路径（Knife4j/Swagger）排除在外。

## 实现技术

`OncePerRequestFilter` + `ContentCachingRequestWrapper` + `ContentCachingResponseWrapper`

使用 Spring 内置的缓存包装器，使响应体可在 Filter 层被读取，无需额外依赖。

## 新增文件

```
src/main/java/com/example/demo/
  common/
    filter/
      RequestLoggingFilter.java   # 核心 Filter 逻辑
  config/
    WebConfig.java                # 注册 Filter，配置排除路径
```

## 数据流

```
HTTP Request
    ↓
RequestLoggingFilter.doFilterInternal()
    ├─ shouldSkip(uri) → true？直接 chain.doFilter() 放行
    ├─ 包装：ContentCachingRequestWrapper + ContentCachingResponseWrapper
    ├─ 记录 startTime = System.currentTimeMillis()
    ├─ chain.doFilter(wrappedReq, wrappedResp)   ← 业务逻辑
    └─ 业务执行后：
        ├─ cost = currentTime - startTime
        ├─ requestBody  = wrappedReq.getContentAsByteArray()
        ├─ responseBody = wrappedResp.getContentAsByteArray()
        ├─ wrappedResp.copyBodyToResponse()      ← 必须：把缓存内容写回原始响应流
        └─ log.info("[LOG] {} {} | IP={} | body={} | status={} | resp={} | cost={}ms")
```

## 日志格式

单行结构化日志，便于 grep：

```
[LOG] POST /api/users | IP=127.0.0.1 | body={"name":"Alice"} | status=200 | resp={"code":0,"message":"ok","data":{...}} | cost=12ms
```

字段说明：
- `IP`：`X-Forwarded-For` 优先，否则 `request.getRemoteAddr()`
- `body`：请求体截断到 1000 字符，防止超大 Body 撑爆日志
- `resp`：响应体截断到 2000 字符
- `status`：HTTP 状态码

## 排除路径

以下路径命中时直接放行，不记录日志：

```java
private static final List<String> SKIP_PREFIXES = List.of(
    "/swagger-ui",
    "/doc.html",
    "/v3/api-docs",
    "/swagger-resources",
    "/webjars"
);
```

## Filter 注册

`WebConfig.java` 实现 `WebMvcConfigurer`，通过 `FilterRegistrationBean` 注册 `RequestLoggingFilter`，order 设为最低优先级（`Ordered.LOWEST_PRECEDENCE`），确保在其他安全/认证 Filter 之后执行。

## 截断常量（可调）

| 常量 | 默认值 | 说明 |
|------|--------|------|
| `MAX_REQUEST_BODY_LENGTH` | 1000 | 请求体最大记录字符数 |
| `MAX_RESPONSE_BODY_LENGTH` | 2000 | 响应体最大记录字符数 |

## 不在范围内

- 日志脱敏（密码字段 mask）
- 按接口粒度开关
- 异步日志写入
- 链路追踪 traceId 注入
