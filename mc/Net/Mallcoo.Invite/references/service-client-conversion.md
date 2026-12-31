# 服务客户端转换规则 (C# → Java)

## 1. 概述

本文档定义了将 C# 客户端代码转换为 Java 客户端代码的详细规则和最佳实践。

### 1.1 两种客户端类型的区别

**重要**: 在转换客户端代码前，必须先识别是哪种类型的客户端：

| 场景 | C# 实现 | Java 实现 | 适用章节 |
|------|---------|-----------|---------|
| **内部 RPC 微服务调用** | `Raven.Rpc.HttpProtocol.RpcHttpClient` | `RetrofitClient` | 第 2-7 节 |
| **外部 HTTP API 调用** | `System.Net.Http.HttpClient` | `OkHttpClient` | 第 8 节 |

### 1.2 如何识别客户端类型

#### 内部 RPC 客户端特征：
```csharp
// 使用 Raven.Rpc.HttpProtocol 框架
using Raven.Rpc.HttpProtocol;

var userClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(AppSettings.Key("ServiceDomain_UserCenter"));
userClient.RegistTracing(AppSettings.Key("SystemID"), AppSettings.Key("SystemName"));
Mc.ClientUser.Service.Client.APIClient.Init(userClient);

// 调用内部微服务
var result = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(param);
```

#### 外部 HTTP 客户端特征：
```csharp
// 使用标准 System.Net.Http
using System.Net.Http;

// 在 Startup.cs 中注册
services.AddHttpClient<ExternalServiceClient>();

// 或直接注入 HttpClient
public class ExternalService
{
    private readonly HttpClient _httpClient;

    public ExternalService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://api.external.com/");
    }

    // 调用外部 API
    var response = await _httpClient.GetAsync("https://api.external.com/api/v1/users");
}
```

### 1.3 转换决策流程

```
开始分析 C# 客户端代码
    │
    ├─ 是否使用 Raven.Rpc.HttpProtocol.RpcHttpClient?
    │   ├─ 是 → 内部 RPC 微服务 → 第 2-7 节（RetrofitClient）
    │   └─ 否 → 是否使用 System.Net.Http.HttpClient?
    │       ├─ 是 → 外部 HTTP API → 第 8 节（OkHttpClient）
    │       └─ 否 → 其他框架 → 需要单独分析
```

---

## 2. 内部 RPC 客户端转换规则（RetrofitClient）

**适用场景**: 调用内部微服务，使用 Raven.Rpc.HttpProtocol 框架

### 2.1 客户端初始化转换

#### C# 客户端初始化模式

**C# 源码：**
```csharp
// Startup.cs 中的典型初始化
var userClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(AppSettings.Key("ServiceDomain_UserCenter"));
// 可能不存在这个注册
userClient.RegistTracing(AppSettings.Key("SystemID"), AppSettings.Key("SystemName"), AppSettings.Key("Environment"));
Mc.ClientUser.Service.Client.APIClient.Init(userClient);
```

**转换规则：**

#### Java 客户端初始化模式

**Java 目标：**
```java
@RetrofitClient(baseUrl = "${user.service.url:http://user.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
@ConditionalClientOnProperty(name="user.service.url")
public interface UserClient {}
```

#### 客户端包结构

| C# 结构 | Java 结构 | 规则 |
|---------|-----------|------|
| `Mc.ClientUser.Service.Client.APIClient` | `UserClient` | 简化接口名，移除层级 |
| 相关 DTO 类 | `client/user/dto` 包 | 所有 DTO 统一放在 dto 包下 |
| 客户端工具类 | `client/user` 包 | 所有客户端统一放在 client 包下 |

**目录结构规范：**
统一放在java项目的common或者util对应的module下
```
client-package/
├── [ServiceName]
|   |──[ServiceName]Client.java          # 客户端接口
|   ├── dto/                              # DTO 包
|   │   ├── request/                     # 请求对象
|   │   └── response/                    # 响应对象
```

### 2.2 注解转换规则

#### 核心注解映射

| C# 特性 | Java 注解 | 说明 |
|---------|-----------|------|
| - | `@RetrofitClient(baseUrl = "...")` | 替代 RpcHttpClient 的 baseUrl 配置 |
| - | `@Intercept(handler = TraceInterceptor.class)` | 替代 RegistTracing 调用 |
| - | `@ConditionalClientOnProperty(name="...")` | 替代条件性客户端初始化 |

#### @ConditionalClientOnProperty 注解

**注解定义：**
```java
/**
 * @author : penghaiqing3
 * @date : 2024/7/26 16:11
 * @desc : 接口客户端baseurl不存在不注册
 */
@Target({ElementType.TYPE, ElementType.METHOD})
@Retention(RetentionPolicy.RUNTIME)
@Conditional(ConditionOnProperty.class)
public @interface ConditionalClientOnProperty {
    String name();
}
```

**条件类定义：**
```java
/**
 * @author : penghaiqing3
 * @date : 2024/7/26 16:12
 * @desc : 配置不存在则忽略Bean的初始化
 */
public class ConditionOnProperty implements Condition {
    @Override
    public boolean matches(ConditionContext context, AnnotatedTypeMetadata metadata) {
        try {
            Environment env = context.getBeanFactory().getBean(Environment.class);
            String propertyName = (String) metadata
                    .getAnnotationAttributes(ConditionalClientOnProperty.class.getName())
                    .get("name");
            String actualValue = env.getProperty(propertyName);
            return StringUtils.isNotBlank(actualValue);
        } catch (BeansException e) {
            return true;
        }
    }
}
```

#### RetrofitClient 配置

**标准配置模板：**
```java
@RetrofitClient(
    baseUrl = "${user.service.url:http://user.service.mallcoo.cn/}"
)
@Intercept(handler = TraceInterceptor.class)
@ConditionalClientOnProperty(name = "user.service.url")
public interface UserClient {
    // API 方法定义
}
```

### 2.3 API 方法转换

#### 方法声明转换规则

| C# 方法调用 | Java 方法定义 | 转换规则 |
|-------------|---------------|----------|
| `ModifyVipBonusAsync(bonusParam)` | `ModifyVipBonus(@Body BonusPostRequest request)` | 异步转同步，参数包装 |
| - | `@POST("Bonus/ModifyVipBonus")` | 映射 HTTP 方法和路径 |

#### 完整方法转换示例

**C# 原始调用：**
```csharp
var userBonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusParam);
```

**Java 接口定义：**
```java
/**
 * 增减积分
 * @param request 积分修改请求
 * @return 修改结果
 */
@POST("Bonus/ModifyVipBonus")
UserBaseResponse<BonusPostModel> ModifyVipBonus(@Body BonusPostRequest request);
```

#### HTTP 方法映射

| C# 调用模式 | Java HTTP 注解 | 示例 |
|-------------|----------------|------|
| 同步调用 | `@POST` | `@POST("Bonus/ModifyVipBonus")` |
| 异步调用 | 同上，方法内部处理异步 | `CompletableFuture<Response>` |
| 查询参数 | `@GET` + `@Query` | `@GET("User/GetUser")` |
| 路径参数 | `@GET` + `@Path` | `@GET("User/{id}")` |

### 2.4 请求和响应对象

#### DTO 转换规则

| C# 对象 | Java 对象 | 规则 |
|---------|-----------|------|
| `BonusPostRequest` | `BonusPostRequest.java` | 保持类名一致 |
| `BonusPostModel` | `BonusPostModel.java` | 保持类名一致 |
| `UserBaseResponse<T>` | `ResultVO<T>` | 使用统一的响应包装 |

#### 包结构

**C# 模式：**
```
Mc.ClientUser.Service.Client.Model.BonusPostRequest
```

**Java 模式：**
```
com.jd.mallcoo.fun.api.core.client.user.dto.request.BonusPostRequest
```

#### 请求对象示例

**Java 请求对象：**
```java
package com.jd.mallcoo.fun.api.core.client.user.dto.request;

/**
 * 积分修改请求对象
 */
@Data
@Accessors(chain = true)
public class BonusPostRequest {
    /** 用户ID */
    private Long userId;
    /** 积分变化量 */
    private Integer bonusChange;
    /** 业务类型 */
    private String businessType;
    /** 备注 */
    private String remark;
}
```

#### 响应对象示例

**Java 响应对象：**
```java
package com.jd.mallcoo.fun.api.core.client.user.dto.response;

/**
 * 积分修改响应模型
 */
@Data
@Accessors(chain = true)
public class BonusPostModel {
    /** 操作结果 */
    private Boolean success;
    /** 用户当前积分 */
    private Integer currentBonus;
    /** 变化明细 */
    private String changeDetail;
}
```

### 2.5 配置转换

#### C# 配置模式

**C# 配置：**
```csharp
AppSettings.Key("ServiceDomain_UserCenter")
AppSettings.Key("SystemID")
AppSettings.Key("SystemName")
AppSettings.Key("Environment")
```

#### Java 配置模式

**Java 配置：**
```properties
# application.properties
user.service.url=${SERVICE_DOMAIN_USER_CENTER:http://user.service.mallcoo.cn/}

spring.profiles.active=${ENVIRONMENT:dev}
```

#### 配置属性映射

| C# 配置键 | Java 配置属性 | 说明 |
|-----------|--------------|------|
| `ServiceDomain_UserCenter` | `user.service.url` | 服务域名配置 |
| `SystemID` | 不需要 | 系统ID配置 |
| `SystemName` | 不需要 | 系统名称配置 |
| `Environment` | `spring.profiles.active` | 环境配置 |

### 2.6 特殊处理

#### 条件性客户端注册

**配置不存在时的处理：**
- C#：不会创建客户端实例
- Java：通过 `@ConditionalClientOnProperty` 注解实现条件性注册

**使用示例：**
```java
@ConditionalClientOnProperty(name = "user.service.url")
public interface UserClient {
    // 仅当 user.service.url 配置存在时才注册此客户端
}
```

#### 拦截器配置

**C# 拦截器：**
```csharp
userClient.RegistTracing(AppSettings.Key("SystemID"), AppSettings.Key("SystemName"), AppSettings.Key("Environment"));
```

**Java 拦截器：**
```java
@Intercept(handler = TraceInterceptor.class)
public interface UserClient {
    // 通过 TraceInterceptor 统一处理链路追踪
}
```

#### 错误处理

**C# 错误处理：**
```csharp
try {
    var result = await apiClient.ModifyVipBonusAsync(bonusParam);
}
catch (Exception ex) {
    // 统一异常处理
}
```

**Java 错误处理：**
```java
// 自定义错误解码器
@Component
public class CustomErrorDecoder implements ErrorDecoder {
    @Override
    public Exception decode(String methodKey, Response response) {
        // 统一异常处理逻辑
        return new ServiceException("API调用失败");
    }
}
```

---

## 3. 通用 HTTP 客户端转换 (HttpClient → OkHttpClient)

### 3.1 适用场景

当 C# 使用标准 `System.Net.Http.HttpClient` 调用外部接口（非 RPC 微服务），应转换为 Java 的 `OkHttpClient`。

**区别**:
| 场景 | C# | Java | 说明 |
|------|----|------|------|
| RPC 微服务调用 | `Raven.Rpc.HttpProtocol.RpcHttpClient` | RetrofitClient | 本章第2节 |
| 通用 HTTP 调用 | `System.Net.Http.HttpClient` | OkHttpClient | 本节 |

---

### 3.2 C# HttpClient 初始化模式

**C# 源码：**
```csharp
// 在 Startup.cs 或 Service 中
services.AddHttpClient<ExternalServiceClient>(client =>
{
    client.BaseAddress = new Uri("https://api.external-service.com/");
    client.Timeout = TimeSpan.FromSeconds(30);
});
```

---

**Java 目标：**
```java
package com.jd.mallcoo.trdmallcard.common.http;

import okhttp3.OkHttpClient;
import okhttp3.Request;
import okhttp3.Response;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import java.util.concurrent.TimeUnit;

/**
 * HTTP 客户端配置
 */
@Configuration
@ConfigurationProperties(prefix = "external.service")
public class OkHttpClientConfig {

    /** 服务地址 */
    private String baseUrl = "https://api.external-service.com/";

    /** 连接超时（秒） */
    private int connectTimeout = 10;

    /** 读取超时（秒） */
    private int readTimeout = 30;

    /** 写入超时（秒） */
    private int writeTimeout = 30;

    @Bean
    public OkHttpClient okHttpClient() {
        return new OkHttpClient.Builder()
                .connectTimeout(connectTimeout, TimeUnit.SECONDS)
                .readTimeout(readTimeout, TimeUnit.SECONDS)
                .writeTimeout(writeTimeout, TimeUnit.SECONDS)
                .build();
    }
}
```

---

### 3.3 Java OkHttpClient 初始化模式

**C# 源码：**
```csharp
// 在 Startup.cs 或 Service 中
services.AddHttpClient<ExternalServiceClient>(client =>
{
    client.BaseAddress = new Uri("https://api.external-service.com/");
    client.Timeout = TimeSpan.FromSeconds(30);
});
```

**Java 目标：**
```java
package com.jd.mallcoo.trdmallcard.common.http;

import lombok.Data;
import okhttp3.OkHttpClient;
import okhttp3.Request;
import okhttp3.Response;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * HTTP 客户端配置
 * @author : penghaiqing3
 * @date : 2024/7/26 16:11
 * @desc : HTTP 客户端简化配置
 */
@Data
@Configuration
public class OkHttpClientConfig {

    /** 服务地址 */
    private String baseUrl = "https://api.external-service.com/";

    /** 连接超时（秒） */
    private int connectTimeout = 10;

    /** 读取超时（秒） */
    private int readTimeout = 30;

    /** 写入超时（秒） */
    private int writeTimeout = 30;

    @Bean
    public OkHttpClient okHttpClient() {
        return new OkHttpClient.Builder()
                 .connectTimeout(connectTimeout, TimeUnit.SECONDS)
                 .readTimeout(readTimeout, TimeUnit.SECONDS)
                 .writeTimeout(writeTimeout, TimeUnit.SECONDS)
                 .build();
    }
}
```

### 3.4 统一 OkHttpClient 客户端

**简化原则**：
- ✅ 所有 HTTP 客户端共用一个 OkHttpClient 单例
- ✅ 配置统一在 `OkHttpClientConfig` 类
- ✅ 不需要为每个服务创建单独的配置类
- ✅ 简化包结构，避免重复代码

**使用方式**：
```java
@Autowired
private final OkHttpClient okHttpClient;

public class ExternalUserService {

    @Autowired
    public ExternalUserService(OkHttpClient okHttpClient) {
        this.okHttpClient = okHttpClient;
    }

    // 直接使用共享的 OkHttpClient
    public UserDto getUser(Long userId) throws IOException {
        Request request = new Request.Builder()
                .url(okHttpClientConfig.getBaseUrl() + "/api/v1/users/" + userId)
                .get()
                .build();

        return executeRequest(request, UserDto.class);
    }
}
```

---

### 3.4 HTTP 方法转换规则

#### GET 请求

**C# 源码：**
```csharp
var response = await _httpClient.GetAsync($"/api/v1/users/{userId}");
var content = await response.Content.ReadAsStringAsync();
var user = JsonSerializer.Deserialize<UserDto>(content);
```

**Java 目标：**
```java
import okhttp3.OkHttpClient;
import okhttp3.Request;
import okhttp3.Response;

public UserDto getUser(Long userId) throws IOException {
    Request request = new Request.Builder()
            .url(config.getBaseUrl() + "/api/v1/users/" + userId)
            .get()
            .build();

    try (Response response = okHttpClient.newCall(request).execute()) {
        if (!response.isSuccessful()) {
            throw new IOException("Unexpected code " + response);
        }
        String responseBody = response.body().string();
        return objectMapper.readValue(responseBody, UserDto.class);
    }
}
```

#### POST 请求

**C# 源码：**
```csharp
var requestBody = new
{
    name = "John Doe",
    email = "john@example.com"
};
var json = JsonSerializer.Serialize(requestBody);
var content = new StringContent(json, Encoding.UTF8, "application/json");

var response = await _httpClient.PostAsync("/api/v1/users", content);
var result = await response.Content.ReadAsStringAsync();
```

**Java 目标：**
```java
import okhttp3.MediaType;
import okhttp3.RequestBody;
import okhttp3.Request;

public void createUser(UserCreateDto userDto) throws IOException {
    MediaType JSON = MediaType.parse("application/json; charset=utf-8");
    RequestBody body = RequestBody.create(
            objectMapper.writeValueAsString(userDto),
            JSON
    );

    Request request = new Request.Builder()
            .url(config.getBaseUrl() + "/api/v1/users")
            .post(body)
            .build();

    try (Response response = okHttpClient.newCall(request).execute()) {
        if (!response.isSuccessful()) {
            throw new IOException("Unexpected code " + response);
        }
    }
}
```

#### PUT 请求

**C# 源码：**
```csharp
var requestBody = new { name = "Updated Name" };
var json = JsonSerializer.Serialize(requestBody);
var content = new StringContent(json, Encoding.UTF8, "application/json");

var response = await _httpClient.PutAsync($"/api/v1/users/{userId}", content);
```

**Java 目标：**
```java
public void updateUser(Long userId, UserUpdateDto userDto) throws IOException {
    MediaType JSON = MediaType.parse("application/json; charset=utf-8");
    RequestBody body = RequestBody.create(
            objectMapper.writeValueAsString(userDto),
            JSON
    );

    Request request = new Request.Builder()
            .url(config.getBaseUrl() + "/api/v1/users/" + userId)
            .put(body)
            .build();

    try (Response response = okHttpClient.newCall(request).execute()) {
        if (!response.isSuccessful()) {
            throw new IOException("Unexpected code " + response);
        }
    }
}
```

#### DELETE 请求

**C# 源码：**
```csharp
var response = await _httpClient.DeleteAsync($"/api/v1/users/{userId}");
```

**Java 目标：**
```java
public void deleteUser(Long userId) throws IOException {
    Request request = new Request.Builder()
            .url(config.getBaseUrl() + "/api/v1/users/" + userId)
            .delete()
            .build();

    try (Response response = okHttpClient.newCall(request).execute()) {
        if (!response.isSuccessful()) {
            throw new IOException("Unexpected code " + response);
        }
    }
}
```

---

### 3.5 请求头处理

**C# 源码：**
```csharp
_httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
_httpClient.DefaultRequestHeaders.Add("X-Custom-Header", "value");
_httpClient.DefaultRequestHeaders.Add("User-Agent", "MyApp/1.0");
```

**Java 目标（通过拦截器）：**
```java
import okhttp3.Interceptor;

@Bean
public OkHttpClient okHttpClient() {
    return new OkHttpClient.Builder()
            .addInterceptor(new HeaderInterceptor())
            .build();
}

public static class HeaderInterceptor implements Interceptor {
    @Override
    public Response intercept(Chain chain) throws IOException {
        Request original = chain.request();
        Request request = original.newBuilder()
                .header("Authorization", "Bearer " + getAuthToken())
                .header("X-Custom-Header", "value")
                .header("User-Agent", "MyApp/1.0")
                .method(original.method(), original.body())
                .build();
        return chain.proceed(request);
    }

    private String getAuthToken() {
        // 获取认证令牌
        return "your-auth-token";
    }
}
```

---

### 3.6 查询参数处理

**C# 源码：**
```csharp
var query = new Dictionary<string, string>
{
    { "page", "1" },
    { "size", "20" },
    { "status", "active" }
};

var url = QueryHelpers.AddQueryString("/api/v1/users", query);
var response = await _httpClient.GetAsync(url);
```

**Java 目标：**
```java
import okhttp3.HttpUrl;

public List<UserDto> getUsers(int page, int size, String status) throws IOException {
    HttpUrl url = HttpUrl.parse(config.getBaseUrl() + "/api/v1/users").newBuilder()
            .addQueryParameter("page", String.valueOf(page))
            .addQueryParameter("size", String.valueOf(size))
            .addQueryParameter("status", status)
            .build();

    Request request = new Request.Builder()
            .url(url)
            .get()
            .build();

    try (Response response = okHttpClient.newCall(request).execute()) {
        // 处理响应...
    }
}
```

---

### 3.7 异常处理

**C# 源码：**
```csharp
try
{
    var response = await _httpClient.GetAsync(url);
    response.EnsureSuccessStatusCode();
    var content = await response.Content.ReadAsStringAsync();
}
catch (HttpRequestException ex)
{
    // HTTP 请求异常
    logger.LogError(ex, "HTTP request failed");
    throw;
}
catch (JsonException ex)
{
    // JSON 反序列化异常
    logger.LogError(ex, "JSON deserialization failed");
    throw;
}
```

**Java 目标：**
```java
try {
    Request request = new Request.Builder()
            .url(url)
            .build();

    try (Response response = okHttpClient.newCall(request).execute()) {
        if (!response.isSuccessful()) {
            throw new ExternalServiceException(
                    "HTTP error: " + response.code(),
                    response.code(),
                    response.body().string()
            );
        }
        return objectMapper.readValue(response.body().string(), UserDto.class);
    }
} catch (IOException ex) {
    log.error("HTTP request failed", ex);
    throw new ExternalServiceException("Request failed", ex);
}
```

---

### 3.8 超时配置

**C# 源码：**
```csharp
services.AddHttpClient<ExternalServiceClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
});
```

**Java 目标：**
```java
@Bean
public OkHttpClient okHttpClient() {
    return new OkHttpClient.Builder()
            .connectTimeout(10, TimeUnit.SECONDS)   // 连接超时
            .readTimeout(30, TimeUnit.SECONDS)      // 读取超时
            .writeTimeout(30, TimeUnit.SECONDS)      // 写入超时
            .callTimeout(60, TimeUnit.SECONDS)      // 完整调用超时
            .build();
}
```

---

### 3.9 完整示例：外部服务客户端

**C# 源码：**
```csharp
public class ExternalUserService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public ExternalUserService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _httpClient.BaseAddress = new Uri(_configuration["ExternalService:BaseUrl"]);
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_configuration["ExternalService:ApiKey"]}");
    }

    public async Task<UserDto> GetUserAsync(long userId)
    {
        var response = await _httpClient.GetAsync($"/api/v1/users/{userId}");
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<UserDto>(content);
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
    {
        var json = JsonSerializer.Serialize(dto);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("/api/v1/users", content);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<UserDto>(result);
    }
}
```

**Java 目标：**
```java
package com.jd.mallcoo.trdmallcard.common.http;

import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.extern.slf4j.Slf4j;
import okhttp3.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.IOException;
import java.util.concurrent.TimeUnit;

/**
 * 外部服务 HTTP 客户端
 */
@Slf4j
@Service
public class ExternalUserService {

    private final OkHttpClient okHttpClient;
    private final OkHttpClientConfig config;
    private final ObjectMapper objectMapper;

    @Autowired
    public ExternalUserService(
            OkHttpClient okHttpClient,
            OkHttpClientConfig config,
            ObjectMapper objectMapper) {
        this.okHttpClient = okHttpClient;
        this.config = config;
        this.objectMapper = objectMapper;
    }

    /**
     * 获取用户信息
     */
    public UserDto getUser(Long userId) throws ExternalServiceException {
        Request request = new Request.Builder()
                .url(config.getBaseUrl() + "/api/v1/users/" + userId)
                .get()
                .build();

        return executeRequest(request, UserDto.class);
    }

    /**
     * 创建用户
     */
    public UserDto createUser(CreateUserDto dto) throws ExternalServiceException {
        MediaType JSON = MediaType.parse("application/json; charset=utf-8");
        RequestBody body = RequestBody.create(
                objectMapper.writeValueAsString(dto),
                JSON
        );

        Request request = new Request.Builder()
                .url(config.getBaseUrl() + "/api/v1/users")
                .post(body)
                .build();

        return executeRequest(request, UserDto.class);
    }

    /**
     * 执行 HTTP 请求
     */
    private <T> T executeRequest(Request request, Class<T> responseType) throws ExternalServiceException {
        try (Response response = okHttpClient.newCall(request).execute()) {
            if (!response.isSuccessful()) {
                String errorBody = response.body() != null ? response.body().string() : "Unknown error";
                log.error("HTTP request failed: {} - {}", response.code(), errorBody);
                throw new ExternalServiceException(
                        "HTTP error: " + response.code(),
                        response.code(),
                        errorBody
                );
            }

            String responseBody = response.body().string();
            return objectMapper.readValue(responseBody, responseType);
        } catch (IOException ex) {
            log.error("HTTP request IO exception", ex);
            throw new ExternalServiceException("Request failed", ex);
        }
    }
}

/**
 * 外部服务异常
 */
class ExternalServiceException extends RuntimeException {
    private final int statusCode;
    private final String errorBody;

    public ExternalServiceException(String message) {
        super(message);
        this.statusCode = -1;
        this.errorBody = null;
    }

    public ExternalServiceException(String message, int statusCode, String errorBody) {
        super(message);
        this.statusCode = statusCode;
        this.errorBody = errorBody;
    }

    public ExternalServiceException(String message, Throwable cause) {
        super(message, cause);
        this.statusCode = -1;
        this.errorBody = null;
    }

    public int getStatusCode() {
        return statusCode;
    }

    public String getErrorBody() {
        return errorBody;
    }
}
```

---

### 3.10 配置文件

**appsettings.json (C#):**
```json
{
  "ExternalService": {
    "BaseUrl": "https://api.external-service.com/",
    "ApiKey": "your-api-key-here",
    "TimeoutSeconds": 30
  }
}
```

**application.properties (Java):**
```properties
# 外部服务配置
external.service.baseUrl=https://api.external-service.com/
external.service.connectTimeout=10
external.service.readTimeout=30
external.service.writeTimeout=30
```

---

### 3.11 转换检查清单

- [ ] 创建 OkHttpClientConfig 配置类
- [ ] 配置连接超时、读取超时、写入超时
- [ ] 添加拦截器处理通用请求头（如 Authorization）
- [ ] GET 请求：使用 `Request.Builder().url().get().build()`
- [ ] POST 请求：使用 `RequestBody.create()` + `post(body)`
- [ ] PUT 请求：使用 `RequestBody.create()` + `put(body)`
- [ ] DELETE 请求：使用 `delete()` 方法
- [ ] 查询参数：使用 `HttpUrl.newBuilder().addQueryParameter()`
- [ ] 异常处理：使用自定义 ExternalServiceException
- [ ] JSON 序列化：使用 ObjectMapper
- [ ] 配置外部化到 application.properties

---

## 4. 完整转换示例（RPC 客户端）

### 4.1 C# 客户端代码示例（RPC 客户端）

**C# 原始代码：**
```csharp
// Startup.cs - 客户端初始化
var userClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(AppSettings.Key("ServiceDomain_UserCenter"));
userClient.RegistTracing(AppSettings.Key("SystemID"), AppSettings.Key("SystemName"), AppSettings.Key("Environment"));
Mc.ClientUser.Service.Client.APIClient.Init(userClient);

// 调用示例
var bonusParam = new ModifyVipBonusRequest {
    UserId = 12345,
    BonusChange = 100,
    BusinessType = "ORDER_COMPLETE"
};
var userBonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusParam);
```

### 8.2 Java 转换结果

**Java 客户端接口：**
```java
package com.jd.mallcoo.fun.api.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.fun.api.core.client.dto.request.BonusPostRequest;
import com.jd.mallcoo.fun.api.core.client.dto.response.BonusPostModel;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 用户服务客户端
 */
@RetrofitClient(baseUrl = "${user.service.url:http://user.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
@ConditionalClientOnProperty(name = "user.service.url")
public interface UserClient {

    /**
     * 修改VIP积分
     * @param request 积分修改请求
     * @return 修改结果
     */
    @POST("Bonus/ModifyVipBonus")
    ResultVO<BonusPostModel> modifyVipBonus(@Body BonusPostRequest request);
}
```

**Java 请求对象：**
```java
package com.jd.mallcoo.fun.api.core.client.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 积分修改请求
 */
@Data
@Accessors(chain = true)
public class BonusPostRequest {
    /** 用户ID */
    private Long userId;
    /** 积分变化量 */
    private Integer bonusChange;
    /** 业务类型 */
    private String businessType;
    /** 备注 */
    private String remark;
}
```

**Java 响应对象：**
```java
package com.jd.mallcoo.fun.api.core.client.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 积分修改响应
 */
@Data
@Accessors(chain = true)
public class BonusPostModel {
    /** 操作结果 */
    private Boolean success;
    /** 用户当前积分 */
    private Integer currentBonus;
    /** 变化明细 */
    private String changeDetail;
}
```

### 8.3 使用示例

**Java 使用代码：**
```java
@Service
public class UserService {
    
    @Autowired
    private UserClient userClient;
    
    public void modifyUserBonus(Long userId, Integer bonusChange, String businessType) {
        BonusPostRequest request = new BonusPostRequest()
            .setUserId(userId)
            .setBonusChange(bonusChange)
            .setBusinessType(businessType);
        
        ResultVO<BonusPostModel> result = userClient.modifyVipBonus(request);
        
        if (result.getCode() == 200) {
            // 处理成功响应
            BonusPostModel response = result.getData();
        } else {
            // 处理业务异常
            throw new BusinessException(result.getMessage());
        }
    }
}
```

---

## 5. 转换检查清单（RPC 客户端）

### 5.1 客户端接口转换检查

- [ ] 创建对应的 Java 接口（类名去掉 APIClient 后缀）
- [ ] 添加 @RetrofitClient 注解，配置正确的 baseUrl
- [ ] 添加 @Intercept(handler = TraceInterceptor.class) 注解
- [ ] 添加 @ConditionalClientOnProperty 注解，配置正确的配置属性名
- [ ] 转换所有 C# 方法为 Java 方法签名

### 5.2 方法转换检查

- [ ] 将 `ModifyVipBonusAsync` 转换为 `modifyVipBonus`
- [ ] 添加正确的 HTTP 方法注解（@POST、@GET 等）
- [ ] 添加正确的路径映射（"Bonus/ModifyVipBonus"）
- [ ] 参数使用 @Body 注解包装
- [ ] 返回类型使用统一的 ResultVO 包装

### 5.3 DTO 转换检查

- [ ] 创建对应的请求对象（request 包）
- [ ] 创建对应的响应对象（response 包）
- [ ] 使用 @Data 和 @Accessors(chain = true) 注解
- [ ] 保持字段名称和类型一致

### 5.4 配置转换检查

- [ ] 创建对应的 Spring Boot 配置
- [ ] 确保配置属性名正确映射
- [ ] 提供默认值配置

---

## 6. 常见问题

### 6.1 异步方法处理

**问题：** C# 使用异步方法，Java 如何处理？

**解决方案：** Java 方法定义为同步方法，内部可以通过 CompletableFuture 实现异步调用，或者直接使用同步调用方式。

### 6.2 参数映射

**问题：** C# 复杂参数如何映射到 Java？

**解决方案：** 创建对应的 DTO 类，使用 @Body 注解进行映射。

### 6.3 错误处理

**问题：** C# 异常如何映射到 Java？

**解决方案：** 自定义 ErrorDecoder，统一处理异常映射。

### 6.4 配置管理

**问题：** C# AppSettings 如何映射到 Java？

**解决方案：** 使用 Spring Boot ConfigurationProperties 或 @Value 注解。

---

## 7. 最佳实践

### 7.1 命名规范

- **客户端接口：** `[ServiceName]Client`（如 UserClient）
- **请求对象：** `[Action]Request`（如 BonusPostRequest）
- **响应对象：** `[Action]Model` 或 `[Action]Response`（如 BonusPostModel）
- **包名：** `com.jd.mallcoo.fun.api.core.client`

### 7.2 配置管理

- 使用 Spring Boot 的外部化配置
- 提供合理的默认值
- 配置属性名统一使用点号分隔

### 7.3 异常处理

- 统一使用 ResultVO 包装响应
- 自定义 ErrorDecoder 处理业务异常
- 提供详细的错误信息

### 7.4 日志记录

- 在客户端接口中添加适当的日志
- 记录请求和响应的关键信息
- 敏感信息脱敏处理

---

## 8. 维护和更新

### 8.1 版本控制

- 新增接口时保持向后兼容
- 修改接口时提供版本支持
- 废弃接口时提供明确的迁移路径

### 8.2 文档维护

- 及时更新本文档
- 记录特殊场景的处理方式
- 提供完整的示例代码

### 8.3 代码质量

- 使用静态代码检查工具
- 编写单元测试
- 进行集成测试验证

---

**文档维护：** 本文档应随着项目演进持续更新，确保与实际代码保持一致。