# MongoDB Article CRUD 示例 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在 Spring Boot 3 项目中新增基于 Spring Data MongoDB 的 Article CRUD 示例，通过 `/articles/*` 接口演示文档数据库的增删改查。

**Architecture:** 遵循项目现有三层架构（Controller → Service → Repository），用 `MongoRepository<Article, String>` 替代 MyBatis 的 `BaseMapper<T>`，用 `@Document` 替代 `@TableName`。MapStruct 负责 Article ↔ ArticleVO 转换，所有接口通过 `Result<T>` 统一包装响应。

**Tech Stack:** Spring Boot 3.2, Spring Data MongoDB, MapStruct 1.5.5, Knife4j 4.4, Jakarta Validation

---

## 文件清单

| 操作 | 路径 |
|---|---|
| 修改 | `pom.xml` |
| 修改 | `src/main/resources/application.yml` |
| 新建 | `src/main/java/com/example/demo/entity/Article.java` |
| 新建 | `src/main/java/com/example/demo/dto/ArticleDTO.java` |
| 新建 | `src/main/java/com/example/demo/vo/ArticleVO.java` |
| 新建 | `src/main/java/com/example/demo/repository/ArticleRepository.java` |
| 新建 | `src/main/java/com/example/demo/mapstruct/ArticleMapper.java` |
| 新建 | `src/main/java/com/example/demo/service/ArticleService.java` |
| 新建 | `src/main/java/com/example/demo/service/impl/ArticleServiceImpl.java` |
| 新建 | `src/main/java/com/example/demo/controller/ArticleController.java` |

---

### Task 1：添加依赖与 MongoDB 配置

**Files:**
- Modify: `pom.xml`
- Modify: `src/main/resources/application.yml`

- [ ] **Step 1：在 pom.xml 的 `<dependencies>` 块末尾添加 MongoDB starter**

  在 `</dependencies>` 之前插入：

  ```xml
  <dependency>
      <groupId>org.springframework.boot</groupId>
      <artifactId>spring-boot-starter-data-mongodb</artifactId>
  </dependency>
  ```

- [ ] **Step 2：在 application.yml 的 `spring.data` 节点下添加 MongoDB 连接配置**

  `spring.data` 节点当前只有 `redis`，在其下追加 `mongodb`：

  ```yaml
  spring:
    data:
      redis:
        host: localhost
        port: 6379
      mongodb:
        host: localhost
        port: 27017
        database: springboot_demo
  ```

- [ ] **Step 3：验证编译通过**

  ```bash
  mvn compile -q
  ```

  预期：无报错输出。

- [ ] **Step 4：提交**

  ```bash
  git add pom.xml src/main/resources/application.yml
  git commit -m "feat: add spring-data-mongodb dependency and config"
  ```

---

### Task 2：创建 Article 实体与数据传输对象

**Files:**
- Create: `src/main/java/com/example/demo/entity/Article.java`
- Create: `src/main/java/com/example/demo/dto/ArticleDTO.java`
- Create: `src/main/java/com/example/demo/vo/ArticleVO.java`

- [ ] **Step 1：创建 Article 实体**

  ```java
  package com.example.demo.entity;

  import org.springframework.data.annotation.Id;
  import org.springframework.data.mongodb.core.mapping.Document;

  import java.time.LocalDateTime;
  import java.util.List;

  @Document("articles")
  public class Article {

      @Id
      private String id;
      private String title;
      private String content;
      private String authorName;
      private List<String> tags;
      private LocalDateTime createdAt;

      public String getId() { return id; }
      public void setId(String id) { this.id = id; }
      public String getTitle() { return title; }
      public void setTitle(String title) { this.title = title; }
      public String getContent() { return content; }
      public void setContent(String content) { this.content = content; }
      public String getAuthorName() { return authorName; }
      public void setAuthorName(String authorName) { this.authorName = authorName; }
      public List<String> getTags() { return tags; }
      public void setTags(List<String> tags) { this.tags = tags; }
      public LocalDateTime getCreatedAt() { return createdAt; }
      public void setCreatedAt(LocalDateTime createdAt) { this.createdAt = createdAt; }
  }
  ```

- [ ] **Step 2：创建 ArticleDTO**

  ```java
  package com.example.demo.dto;

  import io.swagger.v3.oas.annotations.media.Schema;
  import jakarta.validation.constraints.NotBlank;

  import java.util.List;

  @Schema(description = "文章请求体")
  public class ArticleDTO {

      @Schema(description = "文章 ID（更新时必传，创建时不传）", example = "64f1a2b3c4d5e6f7a8b9c0d1")
      private String id;

      @NotBlank
      @Schema(description = "标题", example = "Spring Boot 入门")
      private String title;

      @NotBlank
      @Schema(description = "正文内容", example = "Spring Boot 是...")
      private String content;

      @Schema(description = "作者名", example = "张三")
      private String authorName;

      @Schema(description = "标签列表", example = "[\"Java\", \"Spring\"]")
      private List<String> tags;

      public String getId() { return id; }
      public void setId(String id) { this.id = id; }
      public String getTitle() { return title; }
      public void setTitle(String title) { this.title = title; }
      public String getContent() { return content; }
      public void setContent(String content) { this.content = content; }
      public String getAuthorName() { return authorName; }
      public void setAuthorName(String authorName) { this.authorName = authorName; }
      public List<String> getTags() { return tags; }
      public void setTags(List<String> tags) { this.tags = tags; }
  }
  ```

- [ ] **Step 3：创建 ArticleVO**

  ```java
  package com.example.demo.vo;

  import io.swagger.v3.oas.annotations.media.Schema;

  import java.time.LocalDateTime;
  import java.util.List;

  @Schema(description = "文章响应对象")
  public class ArticleVO {

      @Schema(description = "文章 ID", example = "64f1a2b3c4d5e6f7a8b9c0d1")
      private String id;

      @Schema(description = "标题", example = "Spring Boot 入门")
      private String title;

      @Schema(description = "正文内容", example = "Spring Boot 是...")
      private String content;

      @Schema(description = "作者名", example = "张三")
      private String authorName;

      @Schema(description = "标签列表", example = "[\"Java\", \"Spring\"]")
      private List<String> tags;

      @Schema(description = "创建时间", example = "2024-01-01T10:00:00")
      private LocalDateTime createdAt;

      public String getId() { return id; }
      public void setId(String id) { this.id = id; }
      public String getTitle() { return title; }
      public void setTitle(String title) { this.title = title; }
      public String getContent() { return content; }
      public void setContent(String content) { this.content = content; }
      public String getAuthorName() { return authorName; }
      public void setAuthorName(String authorName) { this.authorName = authorName; }
      public List<String> getTags() { return tags; }
      public void setTags(List<String> tags) { this.tags = tags; }
      public LocalDateTime getCreatedAt() { return createdAt; }
      public void setCreatedAt(LocalDateTime createdAt) { this.createdAt = createdAt; }
  }
  ```

- [ ] **Step 4：编译验证**

  ```bash
  mvn compile -q
  ```

  预期：无报错。

- [ ] **Step 5：提交**

  ```bash
  git add src/main/java/com/example/demo/entity/Article.java \
          src/main/java/com/example/demo/dto/ArticleDTO.java \
          src/main/java/com/example/demo/vo/ArticleVO.java
  git commit -m "feat: add Article entity, DTO and VO"
  ```

---

### Task 3：创建 Repository 与 MapStruct Mapper

**Files:**
- Create: `src/main/java/com/example/demo/repository/ArticleRepository.java`
- Create: `src/main/java/com/example/demo/mapstruct/ArticleMapper.java`

- [ ] **Step 1：创建 ArticleRepository**

  注意包名为 `repository`（区别于 mybatis 的 `mapper`），这是 Spring Data 的命名惯例。

  ```java
  package com.example.demo.repository;

  import com.example.demo.entity.Article;
  import org.springframework.data.mongodb.repository.MongoRepository;

  public interface ArticleRepository extends MongoRepository<Article, String> {
  }
  ```

- [ ] **Step 2：创建 ArticleMapper（MapStruct）**

  ```java
  package com.example.demo.mapstruct;

  import com.example.demo.dto.ArticleDTO;
  import com.example.demo.entity.Article;
  import com.example.demo.vo.ArticleVO;
  import org.mapstruct.Mapper;

  @Mapper(componentModel = "spring")
  public interface ArticleMapper {

      ArticleVO toVO(Article article);

      Article toEntity(ArticleDTO dto);
  }
  ```

- [ ] **Step 3：编译验证**

  ```bash
  mvn compile -q
  ```

  预期：无报错，MapStruct 在 `target/generated-sources` 自动生成实现类。

- [ ] **Step 4：提交**

  ```bash
  git add src/main/java/com/example/demo/repository/ArticleRepository.java \
          src/main/java/com/example/demo/mapstruct/ArticleMapper.java
  git commit -m "feat: add ArticleRepository and ArticleMapper"
  ```

---

### Task 4：创建 Service 接口与实现

**Files:**
- Create: `src/main/java/com/example/demo/service/ArticleService.java`
- Create: `src/main/java/com/example/demo/service/impl/ArticleServiceImpl.java`

- [ ] **Step 1：创建 ArticleService 接口**

  ```java
  package com.example.demo.service;

  import com.example.demo.entity.Article;
  import com.example.demo.dto.ArticleDTO;

  import java.util.List;

  public interface ArticleService {

      Article create(ArticleDTO dto);

      List<Article> listAll();

      Article getById(String id);

      Article update(ArticleDTO dto);

      void deleteById(String id);
  }
  ```

- [ ] **Step 2：创建 ArticleServiceImpl**

  ```java
  package com.example.demo.service.impl;

  import com.example.demo.common.exception.ResourceNotFoundException;
  import com.example.demo.dto.ArticleDTO;
  import com.example.demo.entity.Article;
  import com.example.demo.mapstruct.ArticleMapper;
  import com.example.demo.repository.ArticleRepository;
  import com.example.demo.service.ArticleService;
  import org.springframework.beans.factory.annotation.Autowired;
  import org.springframework.stereotype.Service;

  import java.time.LocalDateTime;
  import java.util.List;

  @Service
  public class ArticleServiceImpl implements ArticleService {

      @Autowired
      private ArticleRepository articleRepository;

      @Autowired
      private ArticleMapper articleMapper;

      @Override
      public Article create(ArticleDTO dto) {
          Article article = articleMapper.toEntity(dto);
          article.setCreatedAt(LocalDateTime.now());
          return articleRepository.save(article);
      }

      @Override
      public List<Article> listAll() {
          return articleRepository.findAll();
      }

      @Override
      public Article getById(String id) {
          return articleRepository.findById(id)
                  .orElseThrow(() -> new ResourceNotFoundException("Article not found: " + id));
      }

      @Override
      public Article update(ArticleDTO dto) {
          Article existing = getById(dto.getId());
          existing.setTitle(dto.getTitle());
          existing.setContent(dto.getContent());
          existing.setAuthorName(dto.getAuthorName());
          existing.setTags(dto.getTags());
          return articleRepository.save(existing);
      }

      @Override
      public void deleteById(String id) {
          getById(id);
          articleRepository.deleteById(id);
      }
  }
  ```

- [ ] **Step 3：查看 ResourceNotFoundException 的包路径确认可用**

  ```bash
  grep -r "class ResourceNotFoundException" src/main/java
  ```

  预期输出包含：`com/example/demo/common/exception/ResourceNotFoundException.java`

- [ ] **Step 4：编译验证**

  ```bash
  mvn compile -q
  ```

  预期：无报错。

- [ ] **Step 5：提交**

  ```bash
  git add src/main/java/com/example/demo/service/ArticleService.java \
          src/main/java/com/example/demo/service/impl/ArticleServiceImpl.java
  git commit -m "feat: add ArticleService and ArticleServiceImpl"
  ```

---

### Task 5：创建 Controller

**Files:**
- Create: `src/main/java/com/example/demo/controller/ArticleController.java`

- [ ] **Step 1：创建 ArticleController**

  ```java
  package com.example.demo.controller;

  import com.example.demo.common.Result;
  import com.example.demo.dto.ArticleDTO;
  import com.example.demo.mapstruct.ArticleMapper;
  import com.example.demo.service.ArticleService;
  import com.example.demo.vo.ArticleVO;
  import io.swagger.v3.oas.annotations.Operation;
  import io.swagger.v3.oas.annotations.tags.Tag;
  import jakarta.validation.Valid;
  import org.springframework.beans.factory.annotation.Autowired;
  import org.springframework.web.bind.annotation.*;

  import java.util.List;
  import java.util.stream.Collectors;

  @Tag(name = "文章管理（MongoDB）", description = "演示 Spring Data MongoDB Repository 基本 CRUD")
  @RestController
  @RequestMapping("/articles")
  public class ArticleController {

      @Autowired
      private ArticleService articleService;

      @Autowired
      private ArticleMapper articleMapper;

      @Operation(summary = "创建文章")
      @PostMapping("/create")
      public Result<ArticleVO> create(@Valid @RequestBody ArticleDTO dto) {
          return Result.success(articleMapper.toVO(articleService.create(dto)));
      }

      @Operation(summary = "查询所有文章")
      @GetMapping("/list")
      public Result<List<ArticleVO>> list() {
          List<ArticleVO> vos = articleService.listAll().stream()
                  .map(articleMapper::toVO)
                  .collect(Collectors.toList());
          return Result.success(vos);
      }

      @Operation(summary = "按 ID 查询文章")
      @GetMapping("/detail")
      public Result<ArticleVO> detail(@RequestParam String id) {
          return Result.success(articleMapper.toVO(articleService.getById(id)));
      }

      @Operation(summary = "更新文章（DTO 中 id 必传）")
      @PutMapping("/update")
      public Result<ArticleVO> update(@Valid @RequestBody ArticleDTO dto) {
          return Result.success(articleMapper.toVO(articleService.update(dto)));
      }

      @Operation(summary = "删除文章")
      @DeleteMapping("/delete")
      public Result<Void> delete(@RequestParam String id) {
          articleService.deleteById(id);
          return Result.success();
      }
  }
  ```

- [ ] **Step 2：编译验证**

  ```bash
  mvn compile -q
  ```

  预期：无报错。

- [ ] **Step 3：提交**

  ```bash
  git add src/main/java/com/example/demo/controller/ArticleController.java
  git commit -m "feat: add ArticleController with MongoDB CRUD endpoints"
  ```

---

### Task 6：启动验证

- [ ] **Step 1：确保本地 MongoDB 已启动**

  ```bash
  mongosh --eval "db.runCommand({ ping: 1 })" --quiet
  ```

  预期：`{ ok: 1 }`。若未启动，执行 `brew services start mongodb-community`（macOS Homebrew）。

- [ ] **Step 2：启动应用**

  ```bash
  mvn spring-boot:run
  ```

  预期日志中出现 `Started DemoApplication`，无 `MongoTimeoutException`。

- [ ] **Step 3：用 curl 验证 CRUD 流程**

  创建文章：
  ```bash
  curl -s -X POST http://localhost:8080/articles/create \
    -H "Content-Type: application/json" \
    -d '{"title":"MongoDB 入门","content":"MongoDB 是文档数据库","authorName":"张三","tags":["MongoDB","NoSQL"]}' | python3 -m json.tool
  ```
  预期：`code: 200`，`data.id` 为非空字符串（ObjectId）。

  查询所有（将上一步返回的 id 记为 `$ID`）：
  ```bash
  curl -s http://localhost:8080/articles/list | python3 -m json.tool
  ```
  预期：`data` 为包含一条记录的数组，`tags` 字段为 `["MongoDB","NoSQL"]`。

  按 ID 查询：
  ```bash
  curl -s "http://localhost:8080/articles/detail?id=$ID" | python3 -m json.tool
  ```
  预期：返回刚创建的文章。

  更新：
  ```bash
  curl -s -X PUT http://localhost:8080/articles/update \
    -H "Content-Type: application/json" \
    -d "{\"id\":\"$ID\",\"title\":\"MongoDB 进阶\",\"content\":\"聚合管道...\",\"authorName\":\"李四\",\"tags\":[\"MongoDB\"]}" | python3 -m json.tool
  ```
  预期：`data.title` 变为 `MongoDB 进阶`。

  删除：
  ```bash
  curl -s -X DELETE "http://localhost:8080/articles/delete?id=$ID" | python3 -m json.tool
  ```
  预期：`code: 200`，`data: null`。

  验证已删除（应返回 400/404）：
  ```bash
  curl -s "http://localhost:8080/articles/detail?id=$ID" | python3 -m json.tool
  ```
  预期：`code` 为非 200，`message` 包含 `not found`。

- [ ] **Step 4：查看 Knife4j 文档**

  浏览器打开 `http://localhost:8080/doc.html`，确认"文章管理（MongoDB）"分组出现在左侧菜单。
