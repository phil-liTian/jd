# SpringBoot Demo — 项目说明

## 项目概述

Spring Boot 3 学习型后台服务，通过不同业务模块演示常见后端技术点：

- **用户管理**：标准 CRUD，演示 MyBatis-Plus 基本用法
- **员工管理**：复杂查询、一对多关联、ResultMap、MapStruct DTO 映射
- **并发控制**：MySQL 悲观/乐观锁、Redisson 分布式锁、事务隔离级别演示
- **缓存**：Redis 缓存穿透/击穿/雪崩问题演示及解决方案
- **消息队列**：RabbitMQ 订单消息发送与消费
- **文档存储**：MongoDB 文章管理（Spring Data MongoDB）
- **Lambda/Stream**：Java 8+ 函数式编程演示接口
- **访问日志**：请求过滤器 + 日志查询

---

## 目录结构

```
src/main/java/com/example/demo/
├── common/
│   ├── Result.java                   # 统一响应包装 { code, message, data }
│   ├── GlobalExceptionHandler.java   # 全局异常处理，捕获 BusinessException 等
│   ├── exception/
│   │   ├── BusinessException.java    # 业务异常（code: 400）
│   │   └── ResourceNotFoundException.java
│   └── filter/
│       └── RequestLoggingFilter.java # 请求访问日志过滤器
├── config/
│   ├── Knife4jConfig.java            # Knife4j/Swagger API 文档配置
│   ├── MybatisPlusConfig.java        # MyBatis-Plus 分页插件
│   ├── RabbitMQConfig.java           # RabbitMQ Exchange/Queue/Binding 声明
│   └── WebConfig.java               # CORS、静态资源等 Web 配置
├── controller/                       # HTTP 入口层，只做参数校验和调用 Service
├── dto/                              # 请求参数对象（Controller 接收）
├── vo/                               # 响应视图对象（Controller 返回）
├── entity/                           # 数据库实体（ORM 映射）
├── mapper/                           # MyBatis Mapper 接口（注解 SQL + XML）
├── mapstruct/                        # MapStruct 接口（Entity ↔ VO/DTO 转换）
├── repository/                       # Spring Data MongoDB Repository
├── service/                          # 业务接口
│   └── impl/                         # 业务实现
├── mq/
│   └── OrderMessageConsumer.java     # RabbitMQ 消息消费者
└── DemoApplication.java

src/main/resources/
├── application.yml
├── mapper/                           # MyBatis XML mapper 文件（复杂 SQL）
│   ├── EmployeeMapper.xml
│   └── ResultMapMapper.xml
├── sql/
│   └── init.sql                      # 数据库初始化脚本
└── static/                           # 前端静态页面（fetch/重定向演示）
```

---

## 技术栈

| 层面 | 选型 | 说明 |
|---|---|---|
| Web 框架 | Spring Boot 3.2 | |
| ORM | MyBatis-Plus 3.x | 注解 SQL 为主，复杂查询用 XML mapper |
| 关系数据库 | MySQL 8 | 数据库名 `springboot_demo`，端口 3306 |
| 文档数据库 | MongoDB | Spring Data MongoDB，数据库名 `springboot_demo` |
| 缓存 | Redis | 端口 6379，通过 `spring.data.redis` 配置 |
| 分布式锁 | Redisson 3.27 | `redisson-spring-boot-starter` |
| 消息队列 | RabbitMQ | 端口 5672，手动 ACK 模式 |
| DTO 映射 | MapStruct 1.5 | 编译期生成，接口在 `mapstruct/` 包下 |
| API 文档 | Knife4j 4.4 | 访问 `http://localhost:8080/doc.html` |
| 测试 | JUnit 5 + Mockito | `@WebMvcTest` + `@ExtendWith(MockitoExtension)` |

---

## 开发命令

```bash
# 启动应用
mvn spring-boot:run

# 编译（不运行测试）
mvn compile

# 运行全部测试
mvn test

# 运行单个测试类
mvn test -Dtest=UserServiceTest
mvn test -Dtest=UserControllerTest

# 初始化数据库（首次或重置）
mysql -u root -p < src/main/resources/sql/init.sql
```

---

## 代码分层约定

```
Controller（controller/）
  → 接收 DTO，返回 Result<VO>
  → 只做参数校验（@Valid）和 Service 调用，不含业务逻辑

Service（service/ + service/impl/）
  → 业务逻辑入口
  → 抛出 BusinessException / RuntimeException，由 GlobalExceptionHandler 统一捕获

Mapper（mapper/）
  → MyBatis 接口，直接操作 Entity
  → 简单 SQL 用注解，复杂关联查询用 XML mapper

MapStruct（mapstruct/）
  → Entity ↔ VO/DTO 转换，编译期生成实现类
  → 不得在 Service/Controller 中手动 set 字段做对象转换
```

**禁止跨层调用**：Controller 不得直接调用 Mapper；Service 不得依赖 HttpServletRequest/Response。

---

## 统一响应结构

所有接口返回 `Result<T>`：

```json
{
  "code": 200,
  "message": "success",
  "data": { ... }
}
```

业务异常时 `code: 400`，未找到资源时 `code: 404`，HTTP 状态码统一返回 200（前端按 `code` 判断）。

---

## 测试策略

- **Controller 层**：`@WebMvcTest` + `MockMvc`，mock 掉 Service，只测 HTTP 层行为（状态码、响应结构、参数校验）
- **Service 层**：`@ExtendWith(MockitoExtension.class)`，mock 掉 Mapper，只测业务逻辑
- **集成测试**（`IsolationLevelTest`、`OptimisticLockTest` 等）：需要真实数据库，标注了 `@SpringBootTest`，本地跑需先启动 MySQL
- 纯单元测试不依赖任何外部服务

---

## 中间件依赖

本地开发需启动以下服务：

| 服务 | 端口 | 用途 |
|---|---|---|
| MySQL 8 | 3306 | 主数据库 |
| Redis | 6379 | 缓存、分布式锁 |
| MongoDB | 27017 | 文章存储 |
| RabbitMQ | 5672 | 订单消息队列 |
