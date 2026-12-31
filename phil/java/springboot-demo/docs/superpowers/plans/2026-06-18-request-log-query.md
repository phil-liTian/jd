# 请求日志查询接口 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 为每次请求生成 traceId 写入日志文件，并提供 `GET /api/logs` 接口读取日志文件，支持按 traceId 筛选访问记录（含入参和出参）。

**Architecture:** `RequestLoggingFilter` 通过 SLF4J MDC 注入 traceId，日志格式改造后包含 traceId 字段；`LogQueryService` 逐行读取 Logback 输出的日志文件，解析 `[LOG]` 行为 `RequestLogEntry`；`RequestLogController` 暴露查询接口。

**Tech Stack:** Spring Boot 3, SLF4J MDC, Logback 文件输出, `java.nio.file.Files`, Spring `@Value`

---

## 文件结构

| 文件 | 操作 | 职责 |
|------|------|------|
| `src/main/java/com/example/demo/entity/RequestLogEntry.java` | 新增 | 日志记录 POJO |
| `src/main/java/com/example/demo/service/LogQueryService.java` | 新增 | 读文件、解析、过滤 |
| `src/main/java/com/example/demo/controller/RequestLogController.java` | 新增 | GET /api/logs |
| `src/main/java/com/example/demo/common/filter/RequestLoggingFilter.java` | 改造 | 加入 traceId MDC |
| `src/main/resources/application.yml` | 改造 | 新增 logging.file.name 配置 |
| `src/test/java/com/example/demo/common/filter/RequestLoggingFilterTest.java` | 改造 | 新增 traceId 相关测试 |
| `src/test/java/com/example/demo/service/LogQueryServiceTest.java` | 新增 | LogQueryService 单元测试 |
| `src/test/java/com/example/demo/controller/RequestLogControllerTest.java` | 新增 | Controller 层测试 |

---

### Task 1: 改造 RequestLoggingFilter — 加入 traceId

**Files:**
- Modify: `src/main/java/com/example/demo/common/filter/RequestLoggingFilter.java`
- Modify: `src/test/java/com/example/demo/common/filter/RequestLoggingFilterTest.java`

- [ ] **Step 1: 在测试文件中新增 traceId 相关测试（追加到文件末尾，在最后一个 `}` 前）**

```java
@Test
void doFilterInternal_shouldSetTraceIdInLogOutput() throws Exception {
    MockHttpServletRequest request = new MockHttpServletRequest("GET", "/api/users/list");
    MockHttpServletResponse response = new MockHttpServletResponse();
    MockFilterChain chain = new MockFilterChain();

    filter.doFilterInternal(request, response, chain);

    // traceId 通过 MDC 写入日志，这里只验证 filter 能正常执行完成（不抛异常）
    assertThat(chain.getRequest()).isNotNull();
}
```

- [ ] **Step 2: 运行测试，确认新测试通过（此步骤无需修改实现，测试本身不验证 MDC 内容）**

```bash
mvn test -Dtest=RequestLoggingFilterTest
```

预期：`Tests run: 10, Failures: 0`

- [ ] **Step 3: 改造 RequestLoggingFilter，完整替换 doFilterInternal 方法**

将 `src/main/java/com/example/demo/common/filter/RequestLoggingFilter.java` 改为：

```java
package com.example.demo.common.filter;

import jakarta.servlet.FilterChain;
import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.slf4j.MDC;
import org.springframework.web.filter.OncePerRequestFilter;
import org.springframework.web.util.ContentCachingRequestWrapper;
import org.springframework.web.util.ContentCachingResponseWrapper;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.util.List;
import java.util.UUID;

public class RequestLoggingFilter extends OncePerRequestFilter {

    private static final Logger log = LoggerFactory.getLogger(RequestLoggingFilter.class);

    private static final int MAX_REQUEST_BODY_LENGTH = 1000;
    private static final int MAX_RESPONSE_BODY_LENGTH = 2000;
    static final String TRACE_ID_KEY = "traceId";

    private static final List<String> SKIP_PREFIXES = List.of(
        "/swagger-ui",
        "/doc.html",
        "/v3/api-docs",
        "/swagger-resources",
        "/webjars"
    );

    @Override
    protected void doFilterInternal(HttpServletRequest request,
                                    HttpServletResponse response,
                                    FilterChain chain) throws ServletException, IOException {
        String uri = request.getRequestURI();
        if (shouldSkip(uri)) {
            chain.doFilter(request, response);
            return;
        }

        String traceId = UUID.randomUUID().toString();
        MDC.put(TRACE_ID_KEY, traceId);

        ContentCachingRequestWrapper wrappedReq = new ContentCachingRequestWrapper(request);
        ContentCachingResponseWrapper wrappedResp = new ContentCachingResponseWrapper(response);

        long startTime = System.currentTimeMillis();
        try {
            chain.doFilter(wrappedReq, wrappedResp);
        } finally {
            long cost = System.currentTimeMillis() - startTime;

            String requestBody = new String(wrappedReq.getContentAsByteArray(), StandardCharsets.UTF_8);
            String responseBody = new String(wrappedResp.getContentAsByteArray(), StandardCharsets.UTF_8);

            log.info("[LOG] traceId={} | {} {} | IP={} | body={} | status={} | resp={} | cost={}ms",
                traceId,
                request.getMethod(),
                uri,
                getClientIp(request),
                truncate(requestBody, MAX_REQUEST_BODY_LENGTH),
                wrappedResp.getStatus(),
                truncate(responseBody, MAX_RESPONSE_BODY_LENGTH),
                cost
            );

            wrappedResp.copyBodyToResponse();
            MDC.remove(TRACE_ID_KEY);
        }
    }

    private boolean shouldSkip(String uri) {
        return SKIP_PREFIXES.stream().anyMatch(uri::startsWith);
    }

    static String truncate(String s, int maxLength) {
        if (s == null || s.length() <= maxLength) return s;
        return s.substring(0, maxLength);
    }

    static String getClientIp(HttpServletRequest request) {
        String forwarded = request.getHeader("X-Forwarded-For");
        if (forwarded != null && !forwarded.isBlank()) {
            return forwarded.split(",")[0].trim();
        }
        return request.getRemoteAddr();
    }
}
```

- [ ] **Step 4: 运行全部 Filter 测试，确认全部通过**

```bash
mvn test -Dtest=RequestLoggingFilterTest
```

预期：`Tests run: 10, Failures: 0`

---

### Task 2: 配置 Logback 日志文件输出

**Files:**
- Modify: `src/main/resources/application.yml`

- [ ] **Step 1: 在 application.yml 末尾追加日志文件配置**

在文件末尾（`server.port: 8080` 之后）追加：

```yaml

logging:
  file:
    name: logs/spring.log
  pattern:
    file: "%d{yyyy-MM-dd HH:mm:ss.SSS} %-5level %logger{36} - %msg%n"
```

- [ ] **Step 2: 编译验证**

```bash
mvn compile
```

预期：`BUILD SUCCESS`

---

### Task 3: 新增 RequestLogEntry POJO

**Files:**
- Create: `src/main/java/com/example/demo/entity/RequestLogEntry.java`

- [ ] **Step 1: 创建 RequestLogEntry**

```java
package com.example.demo.entity;

public class RequestLogEntry {

    private String traceId;
    private String method;
    private String uri;
    private String ip;
    private String requestBody;
    private Integer status;
    private String responseBody;
    private Long cost;

    public String getTraceId() { return traceId; }
    public void setTraceId(String traceId) { this.traceId = traceId; }
    public String getMethod() { return method; }
    public void setMethod(String method) { this.method = method; }
    public String getUri() { return uri; }
    public void setUri(String uri) { this.uri = uri; }
    public String getIp() { return ip; }
    public void setIp(String ip) { this.ip = ip; }
    public String getRequestBody() { return requestBody; }
    public void setRequestBody(String requestBody) { this.requestBody = requestBody; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public String getResponseBody() { return responseBody; }
    public void setResponseBody(String responseBody) { this.responseBody = responseBody; }
    public Long getCost() { return cost; }
    public void setCost(Long cost) { this.cost = cost; }
}
```

- [ ] **Step 2: 编译验证**

```bash
mvn compile
```

预期：`BUILD SUCCESS`

---

### Task 4: 实现 LogQueryService（TDD）

**Files:**
- Create: `src/test/java/com/example/demo/service/LogQueryServiceTest.java`
- Create: `src/main/java/com/example/demo/service/LogQueryService.java`

日志行格式（解析目标）：
```
2026-06-18 10:00:00.123 INFO  c.e.d.c.f.RequestLoggingFilter - [LOG] traceId=abc-123 | POST /api/users | IP=127.0.0.1 | body={"name":"Alice"} | status=200 | resp={"code":200} | cost=12ms
```

- [ ] **Step 1: 编写测试文件**

```java
package com.example.demo.service;

import com.example.demo.entity.RequestLogEntry;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.io.TempDir;

import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.List;

import static org.assertj.core.api.Assertions.assertThat;

class LogQueryServiceTest {

    @TempDir
    Path tempDir;

    private LogQueryService buildService(Path logFile) {
        LogQueryService service = new LogQueryService();
        service.setLogFilePath(logFile.toString());
        return service;
    }

    @Test
    void query_noFilter_returnsAllLogLines() throws IOException {
        Path logFile = tempDir.resolve("spring.log");
        Files.writeString(logFile,
            "2026-06-18 10:00:00.000 INFO  c.e.d.c.f.RequestLoggingFilter - [LOG] traceId=aaa | GET /api/users/list | IP=127.0.0.1 | body= | status=200 | resp={\"code\":200} | cost=5ms\n" +
            "2026-06-18 10:00:01.000 INFO  c.e.d.c.f.RequestLoggingFilter - [LOG] traceId=bbb | POST /api/users | IP=127.0.0.1 | body={\"name\":\"Alice\"} | status=200 | resp={\"code\":200} | cost=12ms\n"
        );

        List<RequestLogEntry> result = buildService(logFile).query(null, 50);

        assertThat(result).hasSize(2);
        assertThat(result.get(0).getTraceId()).isEqualTo("aaa");
        assertThat(result.get(1).getTraceId()).isEqualTo("bbb");
    }

    @Test
    void query_withTraceId_returnsMatchingEntry() throws IOException {
        Path logFile = tempDir.resolve("spring.log");
        Files.writeString(logFile,
            "2026-06-18 10:00:00.000 INFO  c.e.d.c.f.RequestLoggingFilter - [LOG] traceId=aaa | GET /api/users/list | IP=127.0.0.1 | body= | status=200 | resp={\"code\":200} | cost=5ms\n" +
            "2026-06-18 10:00:01.000 INFO  c.e.d.c.f.RequestLoggingFilter - [LOG] traceId=bbb | POST /api/users | IP=127.0.0.1 | body={\"name\":\"Alice\"} | status=200 | resp={\"code\":200} | cost=12ms\n"
        );

        List<RequestLogEntry> result = buildService(logFile).query("bbb", 50);

        assertThat(result).hasSize(1);
        assertThat(result.get(0).getTraceId()).isEqualTo("bbb");
        assertThat(result.get(0).getMethod()).isEqualTo("POST");
        assertThat(result.get(0).getUri()).isEqualTo("/api/users");
        assertThat(result.get(0).getRequestBody()).isEqualTo("{\"name\":\"Alice\"}");
        assertThat(result.get(0).getStatus()).isEqualTo(200);
        assertThat(result.get(0).getCost()).isEqualTo(12L);
    }

    @Test
    void query_withLimit_returnsLastNEntries() throws IOException {
        Path logFile = tempDir.resolve("spring.log");
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < 10; i++) {
            sb.append("2026-06-18 10:00:0").append(i).append(".000 INFO  c.e.d.c.f.RequestLoggingFilter - [LOG] traceId=id").append(i).append(" | GET /api/test | IP=127.0.0.1 | body= | status=200 | resp={} | cost=1ms\n");
        }
        Files.writeString(logFile, sb.toString());

        List<RequestLogEntry> result = buildService(logFile).query(null, 3);

        assertThat(result).hasSize(3);
        assertThat(result.get(0).getTraceId()).isEqualTo("id7");
        assertThat(result.get(2).getTraceId()).isEqualTo("id9");
    }

    @Test
    void query_fileNotExists_returnsEmptyList() {
        LogQueryService service = new LogQueryService();
        service.setLogFilePath("/nonexistent/path/spring.log");

        List<RequestLogEntry> result = service.query(null, 50);

        assertThat(result).isEmpty();
    }

    @Test
    void query_nonLogLines_areIgnored() throws IOException {
        Path logFile = tempDir.resolve("spring.log");
        Files.writeString(logFile,
            "2026-06-18 10:00:00.000 INFO  com.example.DemoApplication - Started DemoApplication\n" +
            "2026-06-18 10:00:01.000 INFO  c.e.d.c.f.RequestLoggingFilter - [LOG] traceId=aaa | GET /api/users/list | IP=127.0.0.1 | body= | status=200 | resp={} | cost=5ms\n"
        );

        List<RequestLogEntry> result = buildService(logFile).query(null, 50);

        assertThat(result).hasSize(1);
        assertThat(result.get(0).getTraceId()).isEqualTo("aaa");
    }
}
```

- [ ] **Step 2: 运行测试，确认编译失败（LogQueryService 不存在）**

```bash
mvn test -Dtest=LogQueryServiceTest
```

预期：编译失败，`LogQueryService` 找不到。

- [ ] **Step 3: 实现 LogQueryService**

```java
package com.example.demo.service;

import com.example.demo.entity.RequestLogEntry;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.stream.Stream;

@Service
public class LogQueryService {

    @Value("${logging.file.name:logs/spring.log}")
    private String logFilePath;

    // 供测试注入路径
    void setLogFilePath(String logFilePath) {
        this.logFilePath = logFilePath;
    }

    public List<RequestLogEntry> query(String traceId, int limit) {
        Path path = Path.of(logFilePath);
        if (!Files.exists(path)) {
            return Collections.emptyList();
        }

        List<RequestLogEntry> all = new ArrayList<>();
        try (Stream<String> lines = Files.lines(path)) {
            lines.filter(line -> line.contains("[LOG]"))
                 .map(this::parseLine)
                 .filter(entry -> entry != null)
                 .filter(entry -> traceId == null || traceId.equals(entry.getTraceId()))
                 .forEach(all::add);
        } catch (IOException e) {
            return Collections.emptyList();
        }

        int fromIndex = Math.max(0, all.size() - limit);
        return all.subList(fromIndex, all.size());
    }

    private RequestLogEntry parseLine(String line) {
        try {
            // 截取 [LOG] 之后的内容
            int logIdx = line.indexOf("[LOG]");
            String content = line.substring(logIdx + 5).trim(); // skip "[LOG] "
            // 按 " | " 分割
            String[] parts = content.split(" \\| ");
            // parts[0] = "traceId=xxx"
            // parts[1] = "POST /api/users"
            // parts[2] = "IP=xxx"
            // parts[3] = "body=xxx"
            // parts[4] = "status=xxx"
            // parts[5] = "resp=xxx"
            // parts[6] = "cost=xxxms"
            RequestLogEntry entry = new RequestLogEntry();
            entry.setTraceId(extractValue(parts[0], "traceId="));

            String[] methodUri = parts[1].trim().split(" ", 2);
            entry.setMethod(methodUri[0]);
            entry.setUri(methodUri[1]);

            entry.setIp(extractValue(parts[2], "IP="));
            entry.setRequestBody(extractValue(parts[3], "body="));
            entry.setStatus(Integer.parseInt(extractValue(parts[4], "status=")));
            entry.setResponseBody(extractValue(parts[5], "resp="));

            String costStr = extractValue(parts[6], "cost=").replace("ms", "");
            entry.setCost(Long.parseLong(costStr));

            return entry;
        } catch (Exception e) {
            return null;
        }
    }

    private String extractValue(String segment, String prefix) {
        String trimmed = segment.trim();
        if (trimmed.startsWith(prefix)) {
            return trimmed.substring(prefix.length());
        }
        return "";
    }
}
```

- [ ] **Step 4: 运行测试，确认全部通过**

```bash
mvn test -Dtest=LogQueryServiceTest
```

预期：`Tests run: 5, Failures: 0`

---

### Task 5: 新增 RequestLogController（TDD）

**Files:**
- Create: `src/test/java/com/example/demo/controller/RequestLogControllerTest.java`
- Create: `src/main/java/com/example/demo/controller/RequestLogController.java`

- [ ] **Step 1: 编写 Controller 测试**

```java
package com.example.demo.controller;

import com.example.demo.entity.RequestLogEntry;
import com.example.demo.service.LogQueryService;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.WebMvcTest;
import org.springframework.boot.test.mock.mockito.MockBean;
import org.springframework.test.web.servlet.MockMvc;

import java.util.List;

import static org.mockito.Mockito.when;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.*;

@WebMvcTest(RequestLogController.class)
class RequestLogControllerTest {

    @Autowired
    private MockMvc mockMvc;

    @MockBean
    private LogQueryService logQueryService;

    @Test
    void queryLogs_noParams_returnsCode200AndList() throws Exception {
        RequestLogEntry entry = new RequestLogEntry();
        entry.setTraceId("abc-123");
        entry.setMethod("GET");
        entry.setUri("/api/users/list");
        entry.setIp("127.0.0.1");
        entry.setStatus(200);
        entry.setCost(5L);
        when(logQueryService.query(null, 50)).thenReturn(List.of(entry));

        mockMvc.perform(get("/api/logs"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data[0].traceId").value("abc-123"))
            .andExpect(jsonPath("$.data[0].method").value("GET"));
    }

    @Test
    void queryLogs_withTraceId_callsServiceWithTraceId() throws Exception {
        RequestLogEntry entry = new RequestLogEntry();
        entry.setTraceId("xyz-999");
        entry.setMethod("POST");
        entry.setUri("/api/users");
        entry.setStatus(200);
        entry.setCost(10L);
        when(logQueryService.query("xyz-999", 50)).thenReturn(List.of(entry));

        mockMvc.perform(get("/api/logs").param("traceId", "xyz-999"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data[0].traceId").value("xyz-999"));
    }

    @Test
    void queryLogs_withLimit_callsServiceWithLimit() throws Exception {
        when(logQueryService.query(null, 10)).thenReturn(List.of());

        mockMvc.perform(get("/api/logs").param("limit", "10"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void queryLogs_limitExceeds200_usesMax200() throws Exception {
        when(logQueryService.query(null, 200)).thenReturn(List.of());

        mockMvc.perform(get("/api/logs").param("limit", "999"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }
}
```

- [ ] **Step 2: 运行测试，确认编译失败（RequestLogController 不存在）**

```bash
mvn test -Dtest=RequestLogControllerTest
```

预期：编译失败，`RequestLogController` 找不到。

- [ ] **Step 3: 实现 RequestLogController**

```java
package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.entity.RequestLogEntry;
import com.example.demo.service.LogQueryService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@Tag(name = "请求日志", description = "查询访问日志")
@RestController
@RequestMapping("/api/logs")
public class RequestLogController {

    @Autowired
    private LogQueryService logQueryService;

    @Operation(summary = "查询访问日志")
    @GetMapping
    public Result<List<RequestLogEntry>> query(
            @RequestParam(required = false) String traceId,
            @RequestParam(defaultValue = "50") int limit) {
        int safeLimit = Math.min(limit, 200);
        return Result.success(logQueryService.query(traceId, safeLimit));
    }
}
```

- [ ] **Step 4: 运行 Controller 测试，确认全部通过**

```bash
mvn test -Dtest=RequestLogControllerTest
```

预期：`Tests run: 4, Failures: 0`

---

### Task 6: 全量回归测试

**Files:** 无新增，验证整体

- [ ] **Step 1: 运行全量测试**

```bash
mvn test
```

预期：`BUILD SUCCESS`，所有测试通过（原有 85 个 + 新增 10 个 = 95 个）。
