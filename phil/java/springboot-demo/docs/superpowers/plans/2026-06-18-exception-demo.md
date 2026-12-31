# 全局异常 & 自定义业务异常 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 新建 `BusinessException` / `ResourceNotFoundException` 自定义异常类，扩展 `GlobalExceptionHandler` 精细处理 5 类异常（含 404 接口不存在、405 方法不对、参数校验失败），并将 `UserServiceImpl` 中的裸 `RuntimeException` 替换为语义明确的 `ResourceNotFoundException`。

**Architecture:** 自定义异常类放入 `common/exception/` 子包；`GlobalExceptionHandler` 删除原 `RuntimeException` 兜底处理器，改为按优先级精细分发；`UserServiceImpl` 仅替换抛出异常的类型，业务逻辑不变；相关存量测试同步更新断言。

**Tech Stack:** Spring Boot 3, Java 17, JUnit 5, Mockito

---

## 文件结构

| 操作 | 路径 |
|------|------|
| 新建 | `src/main/java/com/example/demo/common/exception/BusinessException.java` |
| 新建 | `src/main/java/com/example/demo/common/exception/ResourceNotFoundException.java` |
| 修改 | `src/main/java/com/example/demo/common/GlobalExceptionHandler.java` |
| 修改 | `src/main/java/com/example/demo/service/impl/UserServiceImpl.java` |
| 修改 | `src/main/resources/application.yml` |
| 新建 | `src/test/java/com/example/demo/common/GlobalExceptionHandlerTest.java` |
| 修改 | `src/test/java/com/example/demo/service/UserServiceTest.java` |
| 修改 | `src/test/java/com/example/demo/controller/UserControllerTest.java` |

---

## Task 1：创建自定义异常类

**Files:**
- Create: `src/main/java/com/example/demo/common/exception/BusinessException.java`
- Create: `src/main/java/com/example/demo/common/exception/ResourceNotFoundException.java`

- [ ] **Step 1: 创建 BusinessException**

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

- [ ] **Step 2: 创建 ResourceNotFoundException**

```java
package com.example.demo.common.exception;

public class ResourceNotFoundException extends BusinessException {

    public ResourceNotFoundException(String message) {
        super(404, message);
    }
}
```

- [ ] **Step 3: 编译验证**

```bash
mvn compile
```

期望：`BUILD SUCCESS`，无编译错误

---

## Task 2：扩展 GlobalExceptionHandler + 更新 application.yml + 新增测试

**Files:**
- Modify: `src/main/java/com/example/demo/common/GlobalExceptionHandler.java`
- Modify: `src/main/resources/application.yml`
- Create: `src/test/java/com/example/demo/common/GlobalExceptionHandlerTest.java`

- [ ] **Step 1: 编写 GlobalExceptionHandlerTest（红）**

```java
package com.example.demo.common;

import com.example.demo.common.exception.BusinessException;
import com.example.demo.common.exception.ResourceNotFoundException;
import org.junit.jupiter.api.Test;
import org.springframework.http.HttpHeaders;
import org.springframework.validation.FieldError;
import org.springframework.validation.BindingResult;
import org.springframework.web.HttpRequestMethodNotSupportedException;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.servlet.NoHandlerFoundException;

import java.util.List;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

class GlobalExceptionHandlerTest {

    private final GlobalExceptionHandler handler = new GlobalExceptionHandler();

    @Test
    void resourceNotFoundException_returns404Code() {
        ResourceNotFoundException ex = new ResourceNotFoundException("用户不存在，id: 1");
        Result<Void> result = handler.handleResourceNotFound(ex);
        assertEquals(404, result.getCode());
        assertEquals("用户不存在，id: 1", result.getMessage());
    }

    @Test
    void businessException_returnsCustomCode() {
        BusinessException ex = new BusinessException(422, "库存不足");
        Result<Void> result = handler.handleBusinessException(ex);
        assertEquals(422, result.getCode());
        assertEquals("库存不足", result.getMessage());
    }

    @Test
    void noHandlerFoundException_returns404WithPath() {
        NoHandlerFoundException ex = new NoHandlerFoundException("GET", "/api/nonexistent", new HttpHeaders());
        Result<Void> result = handler.handleNoHandlerFound(ex);
        assertEquals(404, result.getCode());
        assertTrue(result.getMessage().contains("/api/nonexistent"));
    }

    @Test
    void methodNotSupported_returns405WithMethod() {
        HttpRequestMethodNotSupportedException ex = new HttpRequestMethodNotSupportedException("DELETE");
        Result<Void> result = handler.handleMethodNotSupported(ex);
        assertEquals(405, result.getCode());
        assertTrue(result.getMessage().contains("DELETE"));
    }

    @Test
    void validationException_returns400WithFieldError() {
        FieldError fieldError = new FieldError("userDTO", "username", "不能为空");
        BindingResult bindingResult = mock(BindingResult.class);
        when(bindingResult.getFieldErrors()).thenReturn(List.of(fieldError));
        MethodArgumentNotValidException ex = mock(MethodArgumentNotValidException.class);
        when(ex.getBindingResult()).thenReturn(bindingResult);
        Result<Void> result = handler.handleValidationException(ex);
        assertEquals(400, result.getCode());
        assertEquals("username: 不能为空", result.getMessage());
    }

    @Test
    void unknownException_returns500() {
        Exception ex = new Exception("数据库连接失败");
        Result<Void> result = handler.handleException(ex);
        assertEquals(500, result.getCode());
        assertEquals("服务器内部错误", result.getMessage());
    }
}
```

- [ ] **Step 2: 运行测试确认失败**

```bash
mvn test -Dtest=GlobalExceptionHandlerTest
```

期望：编译错误，`handleResourceNotFound` 等方法在 `GlobalExceptionHandler` 中不存在

- [ ] **Step 3: 更新 GlobalExceptionHandler**

完整替换文件内容：

```java
package com.example.demo.common;

import com.example.demo.common.exception.BusinessException;
import com.example.demo.common.exception.ResourceNotFoundException;
import org.springframework.validation.FieldError;
import org.springframework.web.HttpRequestMethodNotSupportedException;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;
import org.springframework.web.servlet.NoHandlerFoundException;

@RestControllerAdvice
public class GlobalExceptionHandler {

    @ExceptionHandler(ResourceNotFoundException.class)
    public Result<Void> handleResourceNotFound(ResourceNotFoundException e) {
        return Result.error(404, e.getMessage());
    }

    @ExceptionHandler(BusinessException.class)
    public Result<Void> handleBusinessException(BusinessException e) {
        return Result.error(e.getCode(), e.getMessage());
    }

    @ExceptionHandler(NoHandlerFoundException.class)
    public Result<Void> handleNoHandlerFound(NoHandlerFoundException e) {
        return Result.error(404, "接口不存在: " + e.getRequestURL());
    }

    @ExceptionHandler(HttpRequestMethodNotSupportedException.class)
    public Result<Void> handleMethodNotSupported(HttpRequestMethodNotSupportedException e) {
        return Result.error(405, "不支持的请求方法: " + e.getMethod());
    }

    @ExceptionHandler(MethodArgumentNotValidException.class)
    public Result<Void> handleValidationException(MethodArgumentNotValidException e) {
        FieldError fieldError = e.getBindingResult().getFieldErrors().get(0);
        return Result.error(400, fieldError.getField() + ": " + fieldError.getDefaultMessage());
    }

    @ExceptionHandler(Exception.class)
    public Result<Void> handleException(Exception e) {
        return Result.error(500, "服务器内部错误");
    }
}
```

- [ ] **Step 4: 更新 application.yml（追加两行配置）**

在现有内容末尾追加：

```yaml
spring:
  datasource:
    url: jdbc:mysql://localhost:3306/springboot_demo?useSSL=false&serverTimezone=Asia/Shanghai&allowPublicKeyRetrieval=true
    username: root
    password: Phil@1123
    driver-class-name: com.mysql.cj.jdbc.Driver
  data:
    redis:
      host: localhost
      port: 6379
  mvc:
    throw-exception-if-no-handler-found: true
  web:
    resources:
      add-mappings: false

mybatis-plus:
  mapper-locations: classpath:mapper/*.xml
  configuration:
    map-underscore-to-camel-case: true
    log-impl: org.apache.ibatis.logging.stdout.StdOutImpl

server:
  port: 8080
```

- [ ] **Step 5: 运行 GlobalExceptionHandlerTest 确认通过**

```bash
mvn test -Dtest=GlobalExceptionHandlerTest
```

期望：6 个测试全部 PASS

---

## Task 3：重构 UserServiceImpl + 同步更新存量测试

**Files:**
- Modify: `src/main/java/com/example/demo/service/impl/UserServiceImpl.java`
- Modify: `src/test/java/com/example/demo/service/UserServiceTest.java`
- Modify: `src/test/java/com/example/demo/controller/UserControllerTest.java`

- [ ] **Step 1: 更新 UserServiceImpl**

将 `findById` 方法中的 `RuntimeException` 替换为 `ResourceNotFoundException`：

```java
package com.example.demo.service.impl;

import com.example.demo.common.exception.ResourceNotFoundException;
import com.example.demo.entity.User;
import com.example.demo.mapper.UserMapper;
import com.example.demo.service.UserService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.util.List;

@Service
public class UserServiceImpl implements UserService {

    @Autowired
    private UserMapper userMapper;

    @Override
    public User create(User user) {
        userMapper.insert(user);
        return user;
    }

    @Override
    public List<User> findAll() {
        return userMapper.findAll();
    }

    @Override
    public User findById(Long id) {
        return userMapper.findById(id)
            .orElseThrow(() -> new ResourceNotFoundException("用户不存在，id: " + id));
    }

    @Override
    public User update(User user) {
        findById(user.getId());
        userMapper.update(user);
        return findById(user.getId());
    }

    @Override
    public void deleteById(Long id) {
        findById(id);
        userMapper.deleteById(id);
    }

    /**
     * 批量创建用户（事务示例）。
     *
     * 核心要点：
     * 1. @Transactional 默认传播级别为 REQUIRED：有事务则加入，没有则新建。
     * 2. 默认只回滚 RuntimeException / Error；受检异常不回滚。
     *    如需对受检异常也回滚，用 rollbackFor = Exception.class。
     * 3. Spring 事务通过 AOP 代理实现，同类内部直接调用（this.xxx()）
     *    不走代理，事务不会生效——所以事务方法必须从外部调用。
     *
     * 运行效果演示：
     * - 正常传入：所有用户均插入成功，统一提交。
     * - username 为 "error" 时：抛出 RuntimeException，
     *   已插入的行全部回滚，数据库里不会留下任何脏数据。
     */
    @Override
    @Transactional(rollbackFor = Exception.class)
    public List<User> batchCreate(List<User> users) {
        for (User user : users) {
            if ("error".equals(user.getUsername())) {
                throw new RuntimeException("用户名非法，事务回滚: " + user.getUsername());
            }
            userMapper.insert(user);
        }
        return users;
    }
}
```

- [ ] **Step 2: 更新 UserServiceTest — 将三处 RuntimeException 断言改为 ResourceNotFoundException**

完整替换文件内容：

```java
package com.example.demo.service;

import com.example.demo.common.exception.ResourceNotFoundException;
import com.example.demo.entity.User;
import com.example.demo.mapper.UserMapper;
import com.example.demo.service.impl.UserServiceImpl;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import java.util.List;
import java.util.Optional;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.Mockito.*;

@ExtendWith(MockitoExtension.class)
class UserServiceTest {

    @Mock
    private UserMapper userMapper;

    @InjectMocks
    private UserServiceImpl userService;

    @Test
    void create_insertsUserAndReturnsWithId() {
        doAnswer(inv -> {
            User u = inv.getArgument(0);
            u.setId(1L);
            return 1;
        }).when(userMapper).insert(any(User.class));

        User input = new User();
        input.setUsername("张三");
        input.setEmail("z@example.com");

        User result = userService.create(input);

        assertEquals(1L, result.getId());
        verify(userMapper).insert(input);
    }

    @Test
    void findAll_returnsAllUsers() {
        User u1 = new User(); u1.setUsername("张三");
        User u2 = new User(); u2.setUsername("李四");
        when(userMapper.findAll()).thenReturn(List.of(u1, u2));

        List<User> result = userService.findAll();

        assertEquals(2, result.size());
        assertEquals("张三", result.get(0).getUsername());
    }

    @Test
    void findById_whenExists_returnsUser() {
        User user = new User();
        user.setId(1L);
        user.setUsername("张三");
        when(userMapper.findById(1L)).thenReturn(Optional.of(user));

        User result = userService.findById(1L);

        assertEquals("张三", result.getUsername());
    }

    @Test
    void findById_whenNotExists_throwsResourceNotFoundException() {
        when(userMapper.findById(99L)).thenReturn(Optional.empty());

        ResourceNotFoundException ex = assertThrows(ResourceNotFoundException.class,
            () -> userService.findById(99L));
        assertTrue(ex.getMessage().contains("用户不存在"));
        assertEquals(404, ex.getCode());
    }

    @Test
    void update_whenExists_updatesAndReturnsUser() {
        User existing = new User();
        existing.setId(1L);
        existing.setUsername("张三");

        User updated = new User();
        updated.setId(1L);
        updated.setUsername("张三改");

        when(userMapper.findById(1L))
            .thenReturn(Optional.of(existing))
            .thenReturn(Optional.of(updated));

        User result = userService.update(updated);

        assertEquals("张三改", result.getUsername());
        verify(userMapper).update(updated);
    }

    @Test
    void update_whenNotExists_throwsResourceNotFoundException() {
        User user = new User();
        user.setId(99L);
        when(userMapper.findById(99L)).thenReturn(Optional.empty());

        assertThrows(ResourceNotFoundException.class, () -> userService.update(user));
        verify(userMapper, never()).update(any());
    }

    @Test
    void deleteById_whenExists_callsMapper() {
        User user = new User(); user.setId(1L);
        when(userMapper.findById(1L)).thenReturn(Optional.of(user));

        userService.deleteById(1L);

        verify(userMapper).deleteById(1L);
    }

    @Test
    void deleteById_whenNotExists_throwsResourceNotFoundException() {
        when(userMapper.findById(99L)).thenReturn(Optional.empty());

        assertThrows(ResourceNotFoundException.class, () -> userService.deleteById(99L));
        verify(userMapper, never()).deleteById(any());
    }
}
```

- [ ] **Step 3: 更新 UserControllerTest — 将 detailUser_whenNotExists 改为期望 404**

完整替换文件内容：

```java
package com.example.demo.controller;

import com.example.demo.common.exception.ResourceNotFoundException;
import com.example.demo.entity.User;
import com.example.demo.service.UserService;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.WebMvcTest;
import org.springframework.boot.test.mock.mockito.MockBean;
import org.springframework.http.MediaType;
import org.springframework.test.web.servlet.MockMvc;

import java.util.List;

import static org.mockito.ArgumentMatchers.any;
import static org.mockito.Mockito.*;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.*;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.*;

@WebMvcTest(UserController.class)
class UserControllerTest {

    @Autowired
    private MockMvc mockMvc;

    @Autowired
    private ObjectMapper objectMapper;

    @MockBean
    private UserService userService;

    @Test
    void createUser_returnsCode200AndCreatedUser() throws Exception {
        User saved = new User();
        saved.setId(1L);
        saved.setUsername("zhangsan");
        saved.setEmail("z@example.com");
        when(userService.create(any(User.class))).thenReturn(saved);

        String body = "{\"username\":\"zhangsan\",\"email\":\"z@example.com\",\"age\":25}";

        mockMvc.perform(post("/api/users")
                .contentType(MediaType.APPLICATION_JSON)
                .content(body))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.id").value(1))
            .andExpect(jsonPath("$.data.username").value("zhangsan"));
    }

    @Test
    void listUsers_returnsCode200AndAllUsers() throws Exception {
        User u1 = new User(); u1.setUsername("zhangsan");
        User u2 = new User(); u2.setUsername("lisi");
        when(userService.findAll()).thenReturn(List.of(u1, u2));

        mockMvc.perform(get("/api/users/list"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.length()").value(2));
    }

    @Test
    void detailUser_whenExists_returnsCode200AndUser() throws Exception {
        User user = new User();
        user.setId(1L);
        user.setUsername("zhangsan");
        when(userService.findById(1L)).thenReturn(user);

        mockMvc.perform(get("/api/users/detail").param("id", "1"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.username").value("zhangsan"));
    }

    @Test
    void detailUser_whenNotExists_returnsCode404() throws Exception {
        when(userService.findById(99L))
            .thenThrow(new ResourceNotFoundException("用户不存在，id: 99"));

        mockMvc.perform(get("/api/users/detail").param("id", "99"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(404))
            .andExpect(jsonPath("$.message").value("用户不存在，id: 99"));
    }

    @Test
    void updateUser_returnsCode200AndUpdatedUser() throws Exception {
        User updated = new User();
        updated.setId(1L);
        updated.setUsername("zhangsan-updated");
        when(userService.update(any(User.class))).thenReturn(updated);

        String body = "{\"id\":1,\"username\":\"zhangsan-updated\",\"email\":\"z@example.com\",\"age\":26}";

        mockMvc.perform(put("/api/users")
                .contentType(MediaType.APPLICATION_JSON)
                .content(body))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.username").value("zhangsan-updated"));
    }

    @Test
    void deleteUser_returnsCode200() throws Exception {
        doNothing().when(userService).deleteById(1L);

        mockMvc.perform(delete("/api/users").param("id", "1"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }
}
```

- [ ] **Step 4: 运行全部受影响测试确认通过**

```bash
mvn test -Dtest="GlobalExceptionHandlerTest,UserServiceTest,UserControllerTest"
```

期望：20 个测试（6+8+6）全部 PASS
