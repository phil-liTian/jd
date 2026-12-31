# MongoDB Article CRUD 示例 — 设计文档

## 目标

在现有 Spring Boot 3 项目中新增一个 MongoDB CRUD 示例，通过 Article（文章）实体演示 Spring Data MongoDB Repository 的基本用法，并与已有的 MyBatis Plus 示例形成对比，突出两种数据库在代码层面的差异。

## 技术选型

**方案：Spring Data MongoDB Repository**

- 使用 `MongoRepository<Article, String>` 接口，与项目中 `BaseMapper<T>` 风格一致
- 对比 MyBatis Plus 的 `MpEmployee` 示例，清晰展示 MongoDB vs MySQL 的代码差异
- 代码量最小，聚焦在 MongoDB 概念差异上

## 与 MySQL 的关键差异对比

| 对比点 | MySQL（MyBatis Plus） | MongoDB |
|---|---|---|
| 实体注解 | `@TableName` | `@Document` |
| ID 类型 | `Long` | `String`（ObjectId） |
| 数据访问层 | `BaseMapper<T>` | `MongoRepository<T, String>` |
| 建表/建集合 | 需要 DDL | 首次插入时自动创建 Collection |

## 数据模型

### Article 实体

```java
@Document("articles")
public class Article {
    @Id
    private String id;          // ObjectId，MongoDB 自动生成
    private String title;
    private String content;
    private String authorName;
    private List<String> tags;  // 标签列表，直接存为数组
    private LocalDateTime createdAt;
}
```

### ArticleDTO（请求体）

```java
public class ArticleDTO {
    private String id;           // 更新时必传，创建时不传
    @NotBlank private String title;
    @NotBlank private String content;
    private String authorName;
    private List<String> tags;
}
```

### ArticleVO（响应体）

与 ArticleDTO 字段相同，额外包含 `id` 和 `createdAt`。

## API 接口

所有参数通过 RequestBody 或 RequestParam 传递，不使用路径参数。

| 方法 | 路径 | 参数 | 说明 |
|---|---|---|---|
| POST | `/articles/create` | RequestBody ArticleDTO | 创建文章 |
| GET | `/articles/list` | 无 | 查询所有文章 |
| GET | `/articles/detail` | `?id=xxx` | 按 ID 查询 |
| PUT | `/articles/update` | RequestBody ArticleDTO（含 id） | 更新文章 |
| DELETE | `/articles/delete` | `?id=xxx` | 删除文章 |

所有接口统一返回 `Result<T>` 包装。

## 文件结构

```
entity/Article.java
repository/ArticleRepository.java        # extends MongoRepository<Article, String>
service/ArticleService.java
service/impl/ArticleServiceImpl.java
controller/ArticleController.java
dto/ArticleDTO.java
vo/ArticleVO.java
```

## 配置变更

### pom.xml

新增依赖：

```xml
<dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-data-mongodb</artifactId>
</dependency>
```

### application.yml

新增 MongoDB 连接：

```yaml
spring:
  data:
    mongodb:
      host: localhost
      port: 27017
      database: springboot_demo
```

与 MySQL、Redis 配置共存，互不干扰。

## 测试

本示例不添加测试。
