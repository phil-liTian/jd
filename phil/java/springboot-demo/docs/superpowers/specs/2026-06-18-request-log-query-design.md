# 请求日志查询接口设计文档

**日期**: 2026-06-18  
**状态**: 已确认

## 目标

在现有 `RequestLoggingFilter` 的基础上：
1. 为每次请求生成唯一 `traceId`，写入日志
2. 新增 `GET /api/logs` 接口，读取日志文件，支持按 `traceId` 筛选，返回访问记录列表

不引入数据库，日志仍写文件。

## 改造内容

### RequestLoggingFilter（已有文件改造）

- 在 `doFilterInternal` 开头生成 `traceId = UUID.randomUUID().toString()`
- 通过 `MDC.put("traceId", traceId)` 注入 MDC，在 `finally` 中 `MDC.remove("traceId")`
- 日志格式改为：

```
[LOG] traceId=<uuid> | POST /api/users | IP=127.0.0.1 | body={...} | status=200 | resp={...} | cost=12ms
```

### application.yml（改造）

新增日志文件输出配置：

```yaml
logging:
  file:
    name: logs/spring.log
  pattern:
    file: "%d{yyyy-MM-dd HH:mm:ss} %-5level %logger{36} - %msg%n"
```

## 新增文件

```
src/main/java/com/example/demo/
  entity/
    RequestLogEntry.java          # 日志记录 POJO
  service/
    LogQueryService.java          # 读文件、解析、过滤
  controller/
    RequestLogController.java     # GET /api/logs
```

## 数据结构

### RequestLogEntry

| 字段 | 类型 | 说明 |
|------|------|------|
| traceId | String | 请求唯一标识 |
| method | String | HTTP 方法 |
| uri | String | 请求路径 |
| ip | String | 客户端 IP |
| requestBody | String | 请求体（可能被截断） |
| status | Integer | HTTP 状态码 |
| responseBody | String | 响应体（可能被截断） |
| cost | Long | 耗时（ms） |

## 接口

```
GET /api/logs?traceId={traceId}&limit={limit}
```

| 参数 | 类型 | 必填 | 默认值 | 说明 |
|------|------|------|--------|------|
| traceId | String | 否 | — | 精确匹配，返回对应记录 |
| limit | Integer | 否 | 50 | 最大 200，返回最近 N 条 |

响应：`Result<List<RequestLogEntry>>`

## 数据流

```
GET /api/logs?traceId=xxx&limit=50
    → RequestLogController.query(traceId, limit)
    → LogQueryService.query(traceId, limit)
        → 从 application.yml 读取 logging.file.name（默认 logs/spring.log）
        → 逐行读取文件，过滤含 [LOG] 前缀的行
        → 解析各字段（正则或 split("|")）
        → 按 traceId 过滤（traceId 不为空时）
        → 取最后 limit 条（文件从头到尾，取尾部 N 条）
    → List<RequestLogEntry>
    → Result.success(list)
```

## 日志解析规则

日志行格式：
```
<timestamp> INFO  c.e.d.c.f.RequestLoggingFilter - [LOG] traceId=<uuid> | <METHOD> <URI> | IP=<ip> | body=<body> | status=<status> | resp=<resp> | cost=<n>ms
```

解析步骤：
1. 过滤含 `[LOG]` 的行
2. 截取 `[LOG]` 之后的内容
3. 按 ` | ` 分割为若干段
4. 逐段解析 `key=value` 格式

`traceId` 在第一段，格式为 `traceId=<uuid>`。

## 不在范围内

- 日志分页（cursor-based）
- 按时间范围查询
- 日志删除
- 写数据库
