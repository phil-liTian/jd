# Spring Boot 示例项目

Spring Boot 3 + MyBatis-Plus + MySQL + Redis 的多功能演示项目，涵盖 CRUD、事务、缓存、分布式锁、全局日志等常见后端开发场景。

## 技术栈

| 组件 | 版本/说明 |
|------|----------|
| Java | 17 |
| Spring Boot | 3.2 |
| MyBatis-Plus | 3.5.7 |
| MySQL | 8.x |
| Redis / Redisson | 分布式锁 |
| Knife4j | 4.4（API 文档） |
| MapStruct | DTO ↔ Entity 映射 |

## 环境要求

- JDK 17+
- Maven 3.6+
- MySQL 8.x（本地运行）
- Redis（分布式锁示例需要）

## 快速开始

### 1. 初始化数据库

```bash
mysql -u root -p < src/main/resources/sql/init.sql
```

创建 `springboot_demo` 数据库及所有演示表。

### 2. 配置数据库连接

编辑 `src/main/resources/application.yml`，修改数据库密码：

```yaml
spring:
  datasource:
    password: your_password   # ← 替换为本机 MySQL 密码
```

### 3. 启动应用

```bash
mvn spring-boot:run
```

启动成功后访问 API 文档：http://localhost:8080/doc.html

### 4. 运行测试

```bash
mvn test
```

---

## API 文档

启动后访问 Knife4j 交互式文档：**http://localhost:8080/doc.html**

---

## 功能模块

### 用户管理（`/api/users`）

标准 CRUD，使用 MyBatis 注解 SQL + DTO/VO/MapStruct 分层。

```bash
# 创建用户
curl -X POST http://localhost:8080/api/users \
  -H "Content-Type: application/json" \
  -d '{"username":"zhangsan","email":"z@example.com","age":25}'

# 查询所有
curl http://localhost:8080/api/users/list

# 查询单个
curl "http://localhost:8080/api/users/detail?id=1"

# 更新
curl -X PUT http://localhost:8080/api/users \
  -H "Content-Type: application/json" \
  -d '{"id":1,"username":"zhangsan","email":"new@example.com","age":26}'

# 删除
curl -X DELETE "http://localhost:8080/api/users?id=1"
```

### 员工管理（`/api/employees`、`/api/mp/employees`）

- `EmployeeController`：MyBatis XML + ResultMap 一对一/一对多映射演示
- `MpEmployeeController`：MyBatis-Plus 分页、逻辑删除演示

### Lambda & Stream（`/api/lambda`、`/api/stream`）

Java 8+ 函数式编程常用操作演示（filter、map、reduce、collect 等）。

### 事务与隔离级别（`/api/isolation`、`/api/tx-failure`）

- 事务传播行为与隔离级别对比演示
- 事务失效场景演示（同类内部调用、非 public 方法等）

### Redis 缓存问题（`/api/cache-problem`、`/api/cache-consistency`）

- 缓存穿透、击穿、雪崩场景演示
- 双写一致性方案对比（延迟双删、Canal 等）

### 分布式锁（`/api/lock`、`/api/optimistic-lock`、`/api/redisson-lock`）

- 悲观锁（`SELECT FOR UPDATE`）
- 乐观锁（MyBatis-Plus `@Version`）
- Redisson 分布式锁 + 看门狗机制

### 全局请求日志（`/api/logs`）

每次请求自动生成 traceId，记录完整的访问日志到 `logs/spring.log`。

```bash
# 查询最近 50 条访问记录
curl http://localhost:8080/api/logs

# 按 traceId 查询入参和出参（traceId 从日志文件或响应 Header 中获取）
curl "http://localhost:8080/api/logs?traceId=<uuid>"

# 自定义返回条数（最大 200）
curl "http://localhost:8080/api/logs?limit=20"
```

---

## 项目结构

```
src/main/java/com/example/demo/
├── DemoApplication.java
├── common/
│   ├── Result.java                    # 统一响应体 { code, message, data }
│   ├── GlobalExceptionHandler.java    # 全局异常处理
│   ├── exception/
│   │   ├── BusinessException.java
│   │   └── ResourceNotFoundException.java
│   └── filter/
│       └── RequestLoggingFilter.java  # 请求日志过滤器（traceId + 耗时）
├── config/
│   ├── WebConfig.java                 # Filter 注册
│   ├── MybatisPlusConfig.java         # 分页插件
│   └── Knife4jConfig.java             # API 文档配置
├── controller/                        # 各业务 HTTP 接口
├── service/
│   ├── LogQueryService.java           # 日志文件查询
│   └── impl/                          # 各业务 Service 实现
├── mapper/                            # MyBatis Mapper
├── mapstruct/                         # MapStruct 转换器
├── entity/                            # 数据库实体
├── dto/                               # 请求参数对象
└── vo/                                # 响应视图对象
```

## 统一响应格式

```json
{ "code": 200, "message": "success", "data": {} }
```

错误时：

```json
{ "code": 404, "message": "用户不存在，id: 99", "data": null }
```
