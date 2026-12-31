# Java 锁演示设计文档

**日期**：2026-06-13  
**范围**：在现有 Spring Boot + MyBatis 项目中新增 `synchronized` 与 `ReentrantLock` 的对比演示，场景为防重复创建用户。

---

## 目标

通过可运行的代码和并发测试，直观展示 JVM 两种内置锁机制的语法差异与线程安全效果。

---

## 架构

新增以下文件，不修改现有 `UserService` / `UserServiceImpl`：

```
controller/LockDemoController.java      # 暴露两个 HTTP 接口
service/LockDemoService.java            # 接口定义
service/impl/LockDemoServiceImpl.java   # 两种锁的具体实现
test/.../LockDemoServiceTest.java       # 并发单元测试
```

请求流转：`LockDemoController` → `LockDemoService` → `LockDemoServiceImpl` → `UserMapper`（复用现有）

---

## 实现细节

### createWithSynchronized

```java
public synchronized User createWithSynchronized(String username) {
    // 查重：username 已存在则抛 RuntimeException
    // 插入：userMapper.insert(user)
}
```

- 锁粒度：`LockDemoServiceImpl` 实例
- 同一时刻只有一个线程可进入该方法

### createWithReentrantLock

```java
private final ReentrantLock lock = new ReentrantLock();

public User createWithReentrantLock(String username) {
    lock.lock();
    try {
        // 查重：username 已存在则抛 RuntimeException
        // 插入：userMapper.insert(user)
    } finally {
        lock.unlock();
    }
}
```

- 显式加锁，`finally` 保证释放
- 临界区范围与 `synchronized` 版本一致，便于对比

---

## HTTP 接口

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/lock-demo/synchronized` | 用 synchronized 防重创建 |
| POST | `/lock-demo/reentrant` | 用 ReentrantLock 防重创建 |

请求体：`{ "username": "alice" }`  
响应：统一 `Result<User>` 结构

---

## 测试设计

文件：`LockDemoServiceTest`  
框架：`@ExtendWith(MockitoExtension.class)`，Mock `UserMapper`，不依赖数据库

**并发测试流程**（两个方法各一个测试用例）：

1. 用 `ExecutorService`（10 线程）+ `CountDownLatch` 模拟同时请求
2. 所有线程就绪后同时触发相同 username 的创建
3. 用 `AtomicInteger` 统计成功次数
4. 断言：`successCount == 1`，其余 9 次因重复而抛异常

---

## 约束

- 不修改 `UserService`、`UserServiceImpl`、`UserController` 等现有文件
- `LockDemoServiceImpl` 复用 `UserMapper`，不新增数据访问层
- 测试不依赖真实数据库
