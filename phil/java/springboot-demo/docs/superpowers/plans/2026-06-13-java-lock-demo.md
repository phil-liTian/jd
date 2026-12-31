# Java 锁演示 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在现有 Spring Boot 项目中新增 `LockDemoService`，用防重复创建用户的场景演示 `synchronized` 与 `ReentrantLock` 的区别，并通过并发单元测试验证正确性。

**Architecture:** 新增 `LockDemoService` 接口 + `LockDemoServiceImpl` 实现（复用现有 `UserMapper`），`LockDemoController` 暴露两个 POST 接口。`UserMapper` 新增 `findByUsername` 查询方法。不修改任何现有文件（`UserMapper` 除外）。

**Tech Stack:** Spring Boot 3, MyBatis（注解 SQL），JUnit 5, Mockito, `java.util.concurrent`

---

## 文件清单

| 操作 | 文件路径 | 职责 |
|------|----------|------|
| 修改 | `src/main/java/com/example/demo/mapper/UserMapper.java` | 新增 `findByUsername` 方法 |
| 新建 | `src/main/java/com/example/demo/service/LockDemoService.java` | 接口：声明两个创建方法 |
| 新建 | `src/main/java/com/example/demo/service/impl/LockDemoServiceImpl.java` | 两种锁的具体实现 |
| 新建 | `src/main/java/com/example/demo/controller/LockDemoController.java` | HTTP 接口暴露 |
| 新建 | `src/test/java/com/example/demo/service/LockDemoServiceTest.java` | 并发单元测试 |

---

## Task 1：给 `UserMapper` 新增 `findByUsername`

**Files:**
- Modify: `src/main/java/com/example/demo/mapper/UserMapper.java`

- [ ] **Step 1：在 `UserMapper` 接口末尾添加方法**

  在 `deleteById` 方法之后追加：

  ```java
  @Select("SELECT * FROM user WHERE username = #{username}")
  Optional<User> findByUsername(String username);
  ```

  完整文件末尾应为：

  ```java
      @Delete("DELETE FROM user WHERE id = #{id}")
      int deleteById(Long id);

      @Select("SELECT * FROM user WHERE username = #{username}")
      Optional<User> findByUsername(String username);
  }
  ```

- [ ] **Step 2：编译验证**

  ```bash
  mvn compile -q
  ```

  预期：`BUILD SUCCESS`，无编译错误。

- [ ] **Step 3：提交**

  ```bash
  git add src/main/java/com/example/demo/mapper/UserMapper.java
  git commit -m "feat: add findByUsername to UserMapper"
  ```

---

## Task 2：创建 `LockDemoService` 接口

**Files:**
- Create: `src/main/java/com/example/demo/service/LockDemoService.java`

- [ ] **Step 1：创建接口文件**

  ```java
  package com.example.demo.service;

  import com.example.demo.entity.User;

  public interface LockDemoService {
      User createWithSynchronized(String username);
      User createWithReentrantLock(String username);
  }
  ```

- [ ] **Step 2：编译验证**

  ```bash
  mvn compile -q
  ```

  预期：`BUILD SUCCESS`。

- [ ] **Step 3：提交**

  ```bash
  git add src/main/java/com/example/demo/service/LockDemoService.java
  git commit -m "feat: add LockDemoService interface"
  ```

---

## Task 3：用 TDD 实现 `createWithSynchronized`

**Files:**
- Create: `src/test/java/com/example/demo/service/LockDemoServiceTest.java`
- Create: `src/main/java/com/example/demo/service/impl/LockDemoServiceImpl.java`

- [ ] **Step 1：写失败测试**

  创建 `src/test/java/com/example/demo/service/LockDemoServiceTest.java`：

  ```java
  package com.exao.service;

  import com.example.demo.entity.User;
  import com.example.demo.mapper.UserMapper;
  import com.example.demo.service.impl.LockDemoServiceImpl;
  import org.junit.jupiter.api.Test;
  import org.junit.jupiter.api.extension.ExtendWith;
  import org.mockito.InjectMocks;
  import org.mockito.Mock;
  import org.mockito.junit.jupiter.MockitoExtension;

  import java.util.Optional;
  import java.util.concurrent.CountDownLatch;
  import java.util.concurrent.ExecutorService;
  import java.util.concurrent.Executors;
  import java.util.concurrent.TimeUnit;
  import java.util.concurrent.atomic.AtomicInteger;
  import java.util.concurrent.atomic.AtomicReference;

  import static org.junit.jupiter.api.Assertions.assertEquals;
  import static org.mockito.ArgumentMatchers.any;
  import static org.mockito.Mockito.doAnswer;

  @ExtendWith(MockitoExtension.class)
  class LockDemoServiceTest {

      @Mock
      private UserMapper userMapper;

      @InjectMocks
      private LockDemoServiceImpl lockDemoService;

      @Test
      void createWithSynchronized_concurrentCalls_onlyOneSucceeds() throws InterruptedException {
          AtomicReference<User> stored = new AtomicReference<>(null);

          doAnswer(inv -> Optional.ofNullable(stored.get()))
              .when(userMapper).findByUsername("alice");

          doAnswer(inv -> {
              User u = inv.getArgument(0);
              u.setId(1L);
              stored.set(u);
              return 1;
          }).when(userMapper).insert(any(User.class));

          int threadCount = 10;
          ExecutorService executor = Executors.newFixedThreadPool(threadCount);
          CountDownLatch startGate = new CountDownLatch(1);
          CountDownLatch doneLatch = new CountDownLatch(threadCount);
          AtomicInteger successCount = new AtomicInteger(0);

          for (int i = 0; i < threadCount; i++) {
              executor.submit(() -> {
                  try {
                      startGate.await();
                      lockDemoService.createWithSynchronized("alice");
                      successCount.incrementAndGet();
                  } catch (RuntimeException e) {
                      // 预期：重复创建被拒
                  } catch (InterruptedException e) {
                      Thread.currentThread().interrupt();
                  } finally {
                      doneLatch.countDown();
                  }
              });
          }

          startGate.countDown();
          doneLatch.await(5, TimeUnit.SECONDS);
          executor.shutdown();

          assertEquals(1, successCount.get());
      }
  }
  ```

- [ ] **Step 2：运行测试确认失败**

  ```bash
  mvn test -Dtest=LockDemoServiceTest#createWithSynchronized_concurrentCalls_onlyOneSucceeds -q
  ```

  预期：编译失败，提示 `LockDemoServiceImpl` 不存在。

- [ ] **Step 3：创建 `LockDemoServiceImpl`（只实现 `createWithSynchronized`）**

  创建 `src/main/java/com/example/demo/service/impl/LockDemoServiceImpl.java`：

  ```java
  package com.example.demo.service.impl;

  import com.example.demo.entity.User;
  import com.example.demo.mapper.UserMapper;
  import com.example.demo.service.LockDemoService;
  import org.springframework.beans.factory.annotation.Autowired;
  import org.springframework.stereotype.Service;

  import java.util.concurrent.locks.ReentrantLock;

  @Service
  public class LockDemoServiceImpl implements LockDemoService {

      @Autowired
      private UserMapper userMapper;

      private final ReentrantLock lock = new ReentrantLock();

      @Override
      public synchronized User createWithSynchronized(String username) {
          if (userMapper.findByUsername(username).isPresent()) {
              throw new RuntimeException("用户名已存在: " + username);
          }
          User user = new User();
          user.setUsername(username);
          userMapper.insert(user);
          return user;
      }

      @Override
      public User createWithReentrantLock(String username) {
          throw new UnsupportedOperationException("待实现");
      }
  }
  ```

- [ ] **Step 4：运行测试确认通过**

  ```bash
  mvn test -Dtest=LockDemoServiceTest#createWithSynchronized_concurrentCalls_onlyOneSucceeds -q
  ```

  预期：`BUILD SUCCESS`，1 个测试通过。

- [ ] **Step 5：提交**

  ```bash
  git add src/test/java/com/example/demo/service/LockDemoServiceTest.java \
          src/main/java/com/example/demo/service/impl/LockDemoServiceImpl.java
  git commit -m "feat: implement createWithSynchronized with concurrent test"
  ```

---

## Task 4：用 TDD 实现 `createWithReentrantLock`

**Files:**
- Modify: `src/test/java/com/example/demo/service/LockDemoServiceTest.java`
- Modify: `src/main/java/com/example/demo/service/impl/LockDemoServiceImpl.java`

- [ ] **Step 1：在 `LockDemoServiceTest` 末尾追加第二个测试方法**

  在 `createWithSynchronized_concurrentCalls_onlyOneSucceeds` 方法之后、类的最后一个 `}` 之前添加：

  ```java
      @Test
      void createWithReentrantLock_concurrentCalls_onlyOneSucceeds() throws InterruptedException {
          AtomicReference<User> stored = new AtomicReference<>(null);

          doAnswer(inv -> Optional.ofNullable(stored.get()))
              .when(userMapper).findByUsername("bob");

          doAnswer(inv -> {
              User u = inv.getArgument(0);
              u.setId(2L);
              stored.set(u);
              return 1;
          }).when(userMapper).insert(any(User.class));

          int threadCount = 10;
          ExecutorService executor = Executors.newFixedThreadPool(threadCount);
          CountDownLatch startGate = new CountDownLatch(1);
          CountDownLatch doneLatch = new CountDownLatch(threadCount);
          AtomicInteger successCount = new AtomicInteger(0);

          for (int i = 0; i < threadCount; i++) {
              executor.submit(() -> {
                  try {
                      startGate.await();
                      lockDemoService.createWithReentrantLock("bob");
                      successCount.incrementAndGet();
                  } catch (RuntimeException e) {
                      // 预期：重复创建被拒
                  } catch (InterruptedException e) {
                      Thread.currentThread().interrupt();
                  } finally {
                      doneLatch.countDown();
                  }
              });
          }

          startGate.countDown();
          doneLatch.await(5, TimeUnit.SECONDS);
          executor.shutdown();

          assertEquals(1, successCount.get());
      }
  ```

- [ ] **Step 2：运行测试确认失败**

  ```bash
  mvn test -Dtest=LockDemoServiceTest#createWithReentrantLock_concurrentCalls_onlyOneSucceeds -q
  ```

  预期：FAIL，因为 `createWithReentrantLock` 抛 `UnsupportedOperationException`。

- [ ] **Step 3：在 `LockDemoServiceImpl` 中实现 `createWithReentrantLock`**

  将 `createWithReentrantLock` 方法替换为：

  ```java
      @Override
      public User createWithReentrantLock(String username) {
          lock.lock();
          try {
              if (userMapper.findByUsername(username).isPresent()) {
                  throw new RuntimeException("用户名已存在: " + username);
              }
              User user = new User();
              user.setUsername(username);
              userMapper.insert(user);
              return user;
          } finally {
              lock.unlock();
          }
      }
  ```

- [ ] **Step 4：运行全部测试确认通过**

  ```bash
  mvn test -Dtest=LockDemoServiceTest -q
  ```

  预期：`BUILD SUCCESS`，2 个测试全部通过。

- [ ] **Step 5：提交**

  ```bash
  git add src/test/java/com/example/demo/service/LockDemoServiceTest.java \
          src/main/java/com/example/demo/service/impl/LockDemoServiceImpl.java
  git commit -m "feat: implement createWithReentrantLock with concurrent test"
  ```

---

## Task 5：创建 `LockDemoController`

**Files:**
- Create: `src/main/java/com/example/demo/controller/LockDemoController.java`

- [ ] **Step 1：创建 Controller 文件**

  ```java
  package com.example.demo.controller;

  import com.example.demo.common.Result;
  import com.example.demo.entity.User;
  import com.example.demo.service.LockDemoService;
  import org.springframework.beans.factory.annotation.Autowired;
  import org.springframework.web.bind.annotation.*;

  import java.util.Map;

  @RestController
  @RequestMapping("/lock-demo")
  public class LockDemoController {

      @Autowired
      private LockDemoService lockDemoService;

      @PostMapping("/synchronized")
      public Result<User> createWithSynchronized(@RequestBody Map<String, String> body) {
          return Result.success(lockDemoService.createWithSynchronized(body.get("username")));
      }

      @PostMapping("/reentrant")
      public Result<User> createWithReentrantLock(@RequestBody Map<String, String> body) {
          return Result.success(lockDemoService.createWithReentrantLock(body.get("username")));
      }
  }
  ```

- [ ] **Step 2：运行全部测试确认无回归**

  ```bash
  mvn test -q
  ```

  预期：`BUILD SUCCESS`，所有测试通过。

- [ ] **Step 3：提交**

  ```bash
  git add src/main/java/com/example/demo/controller/LockDemoController.java
  git commit -m "feat: add LockDemoController with synchronized and reentrant endpoints"
  ```
