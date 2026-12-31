# Spring Boot 用户 CRUD 项目设计文档

**日期**: 2026-06-12  
**目标**: 学习用途，完整实现用户增删改查，展示 Spring Boot 标准三层架构

---

## 技术栈

| 组件 | 选型 |
|------|------|
| 框架 | Spring Boot 3.x |
| 数据库 | MySQL 8.x |
| ORM | MyBatis 3.x（注解模式，无 XML） |
| 连接池 | HikariCP（Spring Boot 默认） |
| 构建工具 | Maven |
| Java 版本 | Java 17 |

---

## 项目结构

```
springboot-demo/
├── pom.xml
└── src/main/
    ├── java/com/example/demo/
    │   ├── DemoApplication.java
    │   ├── controller/
    │   │   └── UserController.java
    │   ├── service/
    │   │   ├── UserService.java
    │   │   └── impl/UserServiceImpl.java
    │   ├── mapper/
    │   │   └── UserMapper.java
    │   ├── entity/
    │   │   └── User.java
    │   ├── dto/
    │   │   └── UserDTO.java
    │   └── common/
    │       ├── Result.java
    │       └── GlobalExceptionHandler.java
    └── resources/
        └── application.yml
```

---

## 数据库设计

```sql
CREATE TABLE user (
    id          BIGINT PRIMARY KEY AUTO_INCREMENT,
    username    VARCHAR(50)  NOT NULL,
    email       VARCHAR(100) NOT NULL,
    phone       VARCHAR(20),
    age         INT,
    created_at  DATETIME DEFAULT CURRENT_TIMESTAMP,
    updated_at  DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);
```

---

## API 接口设计

所有参数通过请求体（Body）或查询参数（Query）传递，不使用路径变量。

| 方法 | 路径 | 参数 | 说明 |
|------|------|------|------|
| POST | `/api/users` | Body JSON | 新建用户 |
| GET | `/api/users/list` | 无 | 查询所有用户 |
| GET | `/api/users/detail` | Query `?id=1` | 查询单个用户 |
| PUT | `/api/users` | Body JSON（含 id） | 更新用户 |
| DELETE | `/api/users` | Query `?id=1` | 删除用户 |

### 请求/响应示例

**POST /api/users**
```json
// Request Body
{ "username": "张三", "email": "zhangsan@example.com", "phone": "13800000000", "age": 25 }

// Response
{ "code": 200, "message": "success", "data": { "id": 1, "username": "张三", ... } }
```

**GET /api/users/detail?id=1**
```json
// Response
{ "code": 200, "message": "success", "data": { "id": 1, "username": "张三", ... } }
```

**统一错误响应**
```json
{ "code": 400, "message": "用户不存在", "data": null }
```

---

## 架构分层职责

| 层 | 类 | 职责 |
|----|----|------|
| Controller | UserController | 接收 HTTP 请求，参数校验，调用 Service，返回 Result |
| Service | UserService / UserServiceImpl | 业务逻辑，调用 Mapper |
| Mapper | UserMapper | MyBatis 注解 SQL，直接操作数据库 |
| Entity | User | 与数据库表字段一一对应 |
| DTO | UserDTO | 接收前端请求参数（不暴露 created_at 等字段） |
| Common | Result | 统一响应体 `{ code, message, data }` |
| Common | GlobalExceptionHandler | 捕获未处理异常，返回统一错误格式 |

---

## 数据流

```
HTTP Request
    → UserController（参数接收）
        → UserService（业务处理）
            → UserMapper（SQL 执行）
                → MySQL
            ← User Entity
        ← User Entity
    ← Result<UserDTO>
HTTP Response
```
