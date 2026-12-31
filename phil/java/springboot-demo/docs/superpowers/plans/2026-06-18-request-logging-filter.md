# 全局日志拦截器 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 新增 `RequestLoggingFilter`，对所有非文档接口记录请求方法、URL、IP、请求体、响应体和耗时，输出单行结构化日志。

**Architecture:** `OncePerRequestFilter` 用 `ContentCachingRequestWrapper` 和 `ContentCachingResponseWrapper` 包装请求/响应，使响应体在 Filter 层可读；`WebConfig` 通过 `FilterRegistrationBean` 注册该 Filter。文档类路径（Swagger/Knife4j）直接放行，不记录日志。

**Tech Stack:** Spring Boot 3, Jakarta Servlet, `ContentCachingRequestWrapper/ResponseWrapper`（spring-web 内置，无额外依赖）

---

### Task 1: 编写 RequestLoggingFilter 的单元测试

**Files:**
- Create: `src/test/java/com/example/demo/common/filter/RequestLoggingFilterTest.java`

- [ ] **Step 1: 创建测试文件**

```java
package com.example.demo.common.filter;

import jakarta.servlet.FilterChain;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.mock.web.MockHttpServletRequest;
import org.springframework.mock.web.MockHttpServletResponse;
import org.springframework.mock.web.MockFilterChain;

import static org.assertj.core.api.Assertions.assertThat;

class RequestLoggingFilterTest {

    private RequestLoggingFilter filter;

    @BeforeEach
    void setUp() {
        filter = new RequestLoggingFilter();
    }

    @Test
    void normalRequest_shouldPassThrough() throws Exception {
        MockHttpServletRequest request = new MockHttpServletRequest("GET", "/api/users/list");
        MockHttpServletResponse response = new MockHttpServletResponse();
        MockFilterChain chain = new MockFilterChain();

        filter.doFilterInternal(request, response, chain);

        assertThat(chain.getRequest()).isNotNull();
    }

    @Test
    void swaggerRequest_shouldSkipLogging() throws Exception {
        MockHttpServletRequest request = new MockHttpServletRequest("GET", "/doc.html");
        MockHttpServletResponse response = new MockHttpServletResponse();
        MockFilterChain chain = new MockFilterChain();

        filter.doFilterInternal(request, response, chain);

        assertThat(chain.getRequest()).isNotNull();
    }

    @Test
    void v3ApiDocsRequest_shouldSkipLogging() throws Exception {
        MockHttpServletRequest request = new MockHttpServletRequest("GET", "/v3/api-docs/swagger-config");
        MockHttpServletResponse response = new MockHttpServletResponse();
        MockFilterChain chain = new MockFilterChain();

        filter.doFilterInternal(request, response, chain);

        assertThat(chain.getRequest()).isNotNull();
    }

    @Test
    void truncate_shouldLimitLongBody() {
        String longStr = "a".repeat(3000);
        String result = RequestLoggingFilter.truncate(longStr, 1000);
        assertThat(result).hasSize(1000);
    }

    @Test
    void truncate_shouldNotModifyShortBody() {
        String shortStr = "hello";
        String result = RequestLoggingFilter.truncate(shortStr, 1000);
        assertThat(result).isEqualTo("hello");
    }

    @Test
    void getClientIp_shouldPreferXForwardedFor() {
        MockHttpServletRequest request = new MockHttpServletRequest();
        request.addHeader("X-Forwarded-For", "10.0.0.1");
        request.setRemoteAddr("127.0.0.1");

        String ip = RequestLoggingFilter.getClientIp(request);
        assertThat(ip).isEqualTo("10.0.0.1");
    }

    @Test
    void getClientIp_shouldFallbackToRemoteAddr() {
        MockHttpServletRequest request = new MockHttpServletRequest();
        request.setRemoteAddr("192.168.1.1");

        String ip = RequestLoggingFilter.getClientIp(request);
        assertThat(ip).isEqualTo("192.168.1.1");
    }
}
```

- [ ] **Step 2: 运行测试，确认编译报错（类不存在）**

```bash
mvn test -Dtest=RequestLoggingFilterTest
```

预期输出：编译失败，`RequestLoggingFilter` 找不到。

---

### Task 2: 实现 RequestLoggingFilter

**Files:**
- Create: `src/main/java/com/example/demo/common/filter/RequestLoggingFilter.java`

- [ ] **Step 1: 创建 Filter 实现**

```java
package com.example.demo.common.filter;

import jakarta.servlet.FilterChain;
import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.web.filter.OncePerRequestFilter;
import org.springframework.web.util.ContentCachingRequestWrapper;
import org.springframework.web.util.ContentCachingResponseWrapper;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.util.List;

public class RequestLoggingFilter extends OncePerRequestFilter {

    private static final Logger log = LoggerFactory.getLogger(RequestLoggingFilter.class);

    private static final int MAX_REQUEST_BODY_LENGTH = 1000;
    private static final int MAX_RESPONSE_BODY_LENGTH = 2000;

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

        ContentCachingRequestWrapper wrappedReq = new ContentCachingRequestWrapper(request);
        ContentCachingResponseWrapper wrappedResp = new ContentCachingResponseWrapper(response);

        long startTime = System.currentTimeMillis();
        try {
            chain.doFilter(wrappedReq, wrappedResp);
        } finally {
            long cost = System.currentTimeMillis() - startTime;

            String requestBody = new String(wrappedReq.getContentAsByteArray(), StandardCharsets.UTF_8);
            String responseBody = new String(wrappedResp.getContentAsByteArray(), StandardCharsets.UTF_8);

            log.info("[LOG] {} {} | IP={} | body={} | status={} | resp={} | cost={}ms",
                request.getMethod(),
                uri,
                getClientIp(request),
                truncate(requestBody, MAX_REQUEST_BODY_LENGTH),
                wrappedResp.getStatus(),
                truncate(responseBody, MAX_RESPONSE_BODY_LENGTH),
                cost
            );

            wrappedResp.copyBodyToResponse();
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

- [ ] **Step 2: 运行测试，确认全部通过**

```bash
mvn test -Dtest=RequestLoggingFilterTest
```

预期输出：`Tests run: 7, Failures: 0, Errors: 0`

---

### Task 3: 注册 Filter（WebConfig）

**Files:**
- Create: `src/main/java/com/example/demo/config/WebConfig.java`

- [ ] **Step 1: 创建 WebConfig**

```java
package com.example.demo.config;

import com.example.demo.common.filter.RequestLoggingFilter;
import org.springframework.boot.web.servlet.FilterRegistrationBean;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.core.Ordered;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;

@Configuration
public class WebConfig implements WebMvcConfigurer {

    @Bean
    public FilterRegistrationBean<RequestLoggingFilter> requestLoggingFilterRegistration() {
        FilterRegistrationBean<RequestLoggingFilter> bean = new FilterRegistrationBean<>();
        bean.setFilter(new RequestLoggingFilter());
        bean.addUrlPatterns("/*");
        bean.setOrder(Ordered.LOWEST_PRECEDENCE);
        return bean;
    }
}
```

- [ ] **Step 2: 编译验证**

```bash
mvn compile
```

预期输出：`BUILD SUCCESS`

---

### Task 4: 集成验证（启动 + 手动测试日志输出）

**Files:**
- 无新文件，验证已有接口的日志输出

- [ ] **Step 1: 启动应用**

```bash
mvn spring-boot:run
```

预期：应用在 8080 端口启动成功。

- [ ] **Step 2: 发送请求，观察控制台日志**

```bash
curl -s -X POST http://localhost:8080/api/users \
  -H "Content-Type: application/json" \
  -d '{"username":"testuser","email":"t@example.com","age":25}'
```

预期控制台出现类似输出：
```
[LOG] POST /api/users | IP=127.0.0.1 | body={"username":"testuser",...} | status=200 | resp={"code":200,...} | cost=XXms
```

- [ ] **Step 3: 访问 Knife4j 文档页面，确认无日志输出**

```bash
curl -s http://localhost:8080/doc.html -o /dev/null -w "%{http_code}"
```

控制台**不应**出现 `[LOG]` 日志行（Knife4j 路径被跳过）。

- [ ] **Step 4: 运行全部测试，确认无回归**

```bash
mvn test
```

预期：`BUILD SUCCESS`，所有原有测试通过。
