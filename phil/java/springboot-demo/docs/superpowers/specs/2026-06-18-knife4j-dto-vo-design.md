# Knife4j + DTO/VO 分层设计文档

**日期**：2026-06-18  
**状态**：待实现

---

## 目标

在现有 Spring Boot 3 + MyBatis + MySQL 项目中：
1. 引入 Knife4j（OpenAPI 3）提供可交互的 API 文档，支持在 UI 上直接调试
2. 补全 DTO/VO 分层：请求入参用 DTO，响应出参用 VO，实体与视图彻底分离
3. 使用 MapStruct 处理 Entity → VO 的转换

---

## 改造范围

### 需要增加 VO 的模块

| Controller | 现有返回类型 | 新增 VO |
|---|---|---|
| `UserController` | `User` | `UserVO` |
| `EmployeeController` | `Employee` | `EmployeeVO` |
| `MpEmployeeController` | `MpEmployee` | `MpEmployeeVO` |
| `ResultMapController` | `EmployeeWithResume` / `EmployeeWithProjects` | `EmployeeWithResumeVO` / `EmployeeWithProjectsVO` |
| `CacheConsistencyDemoController` | `Product` | `ProductVO` |

### 不加 VO 的模块

- `LambdaBasicController` / `LambdaStreamController`：返回 `Map<String, Object>`，演示用数据结构
- `IsolationDemoController`、`LockDemoController`、`TxFailureDemoController` 等所有纯 Demo Controller：返回 `DemoResult`、`String` 等演示概念用结果，不属于业务响应

---

## 包结构

```
com.example.demo
├── vo/                          # 新增：视图响应对象
│   ├── UserVO.java
│   ├── EmployeeVO.java
│   ├── MpEmployeeVO.java
│   ├── EmployeeWithResumeVO.java
│   ├── EmployeeWithProjectsVO.java
│   └── ProductVO.java
└── mapstruct/                   # 新增：MapStruct 转换接口
    ├── UserMapper.java
    ├── EmployeeMapper.java
    └── ProductMapper.java
```

> `mapstruct` 包与 `mapper`（MyBatis）包名不同，无冲突。

---

## VO 字段设计原则

- **不暴露**数据库内部字段（如 `updatedAt`）
- **保留**前端有意义的字段（`id`、业务字段、`createdAt`）
- `MpEmployee.status`（`@TableLogic` 逻辑删除标记）不直接暴露，改为 `statusLabel: String`（值 `"正常"` / `"已删除"`），作为演示 MapStruct 自定义转换的示例

---

## MapStruct 规范

依赖（pom.xml）：
```xml
<dependency>
    <groupId>org.mapstruct</groupId>
    <artifactId>mapstruct</artifactId>
    <version>1.5.5.Final</version>
</dependency>
<dependency>
    <groupId>org.mapstruct</groupId>
    <artifactId>mapstruct-processor</artifactId>
    <version>1.5.5.Final</version>
    <scope>provided</scope>
</dependency>
```

接口形式：
```java
@Mapper(componentModel = "spring")
public interface UserMapper {
    UserVO toVO(User user);
    List<UserVO> toVOList(List<User> users);
}
```

自定义字段映射示例（`MpEmployeeMapper`）：
```java
@Mapper(componentModel = "spring")
public interface EmployeeMapper {
    @Mapping(target = "statusLabel", expression = "java(e.getStatus() == 1 ? \"正常\" : \"已删除\")")
    MpEmployeeVO toVO(MpEmployee e);
}
```

---

## Knife4j 配置

依赖（pom.xml）：
```xml
<dependency>
    <groupId>com.github.xiaoymin</groupId>
    <artifactId>knife4j-openapi3-jakarta-spring-boot-starter</artifactId>
    <version>4.4.0</version>
</dependency>
```

配置类 `config/Knife4jConfig.java`：
```java
@Configuration
public class Knife4jConfig {
    @Bean
    public OpenAPI openAPI() {
        return new OpenAPI()
            .info(new Info().title("SpringBoot Demo API").version("1.0").description("学习示例"));
    }
}
```

访问地址：`http://localhost:8080/doc.html`

---

## 注解规范

| 注解 | 位置 | 说明 |
|---|---|---|
| `@Tag(name, description)` | Controller 类 | 接口分组名称 |
| `@Operation(summary)` | 每个接口方法 | 接口简述 |
| `@Schema(description, example)` | VO / DTO 字段 | 字段说明与示例值 |
| `@Parameter(description, example)` | `@RequestParam` 参数 | 查询参数说明 |

所有 DTO 字段同步补 `@Schema`，保证 Knife4j 请求体文档完整，可直接调试。

---

## 测试

本次改造不修改现有测试。
