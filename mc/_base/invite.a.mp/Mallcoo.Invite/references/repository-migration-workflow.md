# Repository 迁移完整流程

本文档详细说明从 C# (.NET Entity Framework) 到 Java (Spring Data MongoDB) 的 Repository 迁移完整流程。

**⚠️ 核心原则**：
- 遵循 [Repository 转换规则](repository-conversion.md) 中的所有规则
- 严格遵守 [一致性校验规则](../docs/consistency-verification.md) 四大铁律
- 零丢失迁移，100% 代码质量

---

## 📋 迁移流程总览

```
C# Repository 迁移流程
│
├─ 步骤1: 创建 MongoDB 配置
│  └─ 为每个 Core 模块创建 MongoDatabaseConfig.java
│
├─ 步骤2: 创建 Repository 基类
│  └─ 为每个 Core 模块创建 {BasePackage}BaseRepository.java
│
├─ 步骤3: 创建 Entity 对应的 Repository
│  ├─ 分析 C# Repository 接口和实现
│  ├─ 创建 Java Repository 接口
│  ├─ 实现 Repository 方法（如果需要）
│  └─ 添加 @Repository 注解
│
└─ 步骤4: 配置检查
   └─ 验证配置、依赖和注解完整性
```

---

## 🔧 步骤1: 创建 MongoDB 配置

### 1.1 确定需要创建配置的模块

**需要创建 MongoDB 配置的 Core 模块**：
- `{project}-api-core`
- `{project}-mp-core`
- `{project}-service-core`
- `{project}-task-core`

**不需要创建配置的模块**：
- `{project}-common`
- `{project}-pojo`
- `{project}-api-contract`
- `{project}-mp-contract`
- `{project}-service-contract`
- `{project}-api-host`
- `{project}-mp-host`
- `{project}-service-host`
- `{project}-task-host`

### 1.2 配置文件位置

```
{destproject}/
└── {module}/
    └── src/main/java/
        └── com/jd/{company}/{project}/{module}/
            └── config/
                └── MongoDatabaseConfig.java  ← 配置文件位置
```

### 1.3 配置类模板

```java
package com.jd.{company}.{project}.{module}.config;

import com.jd.mallcoo.mongo.MongoSequence;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Primary;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.SimpleMongoClientDatabaseFactory;

/**
 * Mongo 数据源配置
 */
@Configuration
public class MongoDatabaseConfig {

    /**
     * MongoDB 属性配置
     */
    @Bean(name = "{BasePackage}MongoProperties")
    @Primary
    @ConfigurationProperties("spring.data.mongodb.{basePackage}")
    public MongoProperties mongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    /**
     * MongoDB 自增序列
     */
    @Bean(name = "{BasePackage}MongoSequece")
    public MongoSequence {basePackage}MongoSequece() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }

    /**
     * MongoDB 模板
     */
    @Bean(name = "{BasePackage}MongoTemplate")
    @Primary
    public MongoTemplate mongoTemplate(
            @Qualifier("{BasePackage}MongoProperties") MongoProperties mongoProperties) {
        MongoTemplate mongoTemplate = new MongoTemplate(
            new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri())
        );
        return mongoTemplate;
    }
}
```

### 1.4 变量替换规则

| 变量 | 说明 | 示例 |
|------|------|------|
| `{BasePackage}` | 基类包前缀（小写） | `user`, `demo`, `trdmallcard` |
| `{basePackage}` | 基类包前缀（驼峰首字母小写） | `user`, `demo`, `trdmallcard` |
| `{module}` | 模块名称 | `api-core`, `mp-core`, `service-core`, `task-core` |
| `{project}` | 项目名称 | `mc-demo`, `mc-trdmallcard` |
| `{company}` | 公司名称 | `mallcoo` |

### 1.5 配置属性名称

**根据模块类型，配置属性名称如下**：

| 模块类型 | {BasePackage} | 配置属性 |
|---------|--------------|---------|
| api-core | `user` / `api` | `spring.data.mongodb.demo` |
| mp-core | `user` / `mp` | `spring.data.mongodb.demo` |
| service-core | `user` / `service` | `spring.data.mongodb.demo` |
| task-core | `user` / `task` | `spring.data.mongodb.demo` |

**注意**：模板示例中使用 `user` 作为 Bean 前缀，实际项目中应根据项目特征选择合适的名称。

### 1.6 完整配置示例

**api-core 模块配置**：
```java
// 文件位置: mc-demo-api-core/src/main/java/com/jd/mallcoo/demo/api/core/config/MongoDatabaseConfig.java

@Configuration
public class MongoDatabaseConfig {

    @Bean(name = "userMongoProperties")
    @Primary
    @ConfigurationProperties("spring.data.mongodb.demo")
    public MongoProperties mongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "userMongoSequece")
    public MongoSequence userMongoSequece() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }

    @Bean(name="userMongoTemplate")
    @Primary
    public MongoTemplate mongoTemplate(@Qualifier("userMongoProperties")MongoProperties mongoProperties) {
        MongoTemplate mongoTemplate = new MongoTemplate(new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri()));
        return mongoTemplate;
    }
}
```

---

## 🔧 步骤2: 创建 Repository 基类

### 2.1 基类文件位置

```
{destproject}/
└── {module}/
    └── src/main/java/
        └── com/jd/{company}/{project}/{module}/
            └── repository/mongo/
                └── {BasePackage}BaseRepository.java  ← 基类位置
```

### 2.2 基类模板

```java
package com.jd.{company}.{project}.{module}.repository.mongo;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;

/**
 * Repository 基类
 * 统一 MongoDB Template 和 Sequence 注入
 */
public class {BasePackage}BaseRepository<TEntity, TKey> extends MongoRepository<TEntity, TKey> {

    public static final String LongID = "_id";

    @Autowired
    public void initRepo(@Qualifier("{BasePackage}MongoTemplate") MongoTemplate mongoTemplate,
                        @Qualifier("{BasePackage}MongoSequece") MongoSequence sequence) {
        super.initRepository(mongoTemplate, sequence);
    }
}
```

### 2.3 基类命名规则

**根据模块类型，基类命名如下**：

| 模块类型 | 基类名 | Bean 前缀 |
|---------|--------|----------|
| api-core | `UserBaseRepository` | `user` |
| mp-core | `UserBaseRepository` | `user` |
| service-core | `UserBaseRepository` | `user` |
| task-core | `UserBaseRepository` | `user` |

**注意**：
- 基类名中的 `{BasePackage}` 应与步骤1中的 `{BasePackage}` 保持一致
- 示例中使用 `UserBaseRepository`，实际项目应根据特征选择

### 2.4 完整基类示例

**api-core 模块基类**：
```java
// 文件位置: mc-demo-api-core/src/main/java/com/jd/mallcoo/demo/api/core/repository/mongo/UserBaseRepository.java

package com.jd.mallcoo.demo.api.core.repository.mongo;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;

/**
 * Repository 基类
 */
public class UserBaseRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {
    @Autowired
    public void initRepo(@Qualifier("userMongoTemplate") MongoTemplate mongoTemplate,
                        @Qualifier("userMongoSequece") MongoSequence sequence) {
        super.initRepository(mongoTemplate, sequence);
    }
}
```

---

## 🔧 步骤3: 创建 Entity 对应的 Repository

### 3.1 Repository 文件位置

```
{destproject}/
└── {module}/
    └── src/main/java/
        └── com/jd/{company}/{project}/{module}/
            └── repository/mongo/
                ├── {BasePackage}BaseRepository.java  ← 基类
                └── {Entity}MongoRepository.java      ← 具体Repository
```

### 3.2 分析 C# Repository

**C# Repository 典型结构**：

```csharp
// C# Repository 接口
public interface IUserRepository
{
    Task<User> FindByIdAsync(long id);
    Task<List<User>> GetAllAsync();
    Task<List<User>> GetByStatusAsync(int status);
    Task InsertAsync(User user);
    Task DeleteAsync(long id);
    Task<int> CountAsync();
}

// C# Repository 实现
public class UserRepository : ServiceBaseRepository_Mongo<User, long>, IUserRepository
{
    public UserRepository(IRepositoryModel model) : base(model)
    {
    }

    public async Task<User> FindByIdAsync(long id)
    {
        var filter = Filter.Eq(x => x.ID, id);
        return await GetAsync(filter);
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await GetAllAsync();
    }

    public async Task<List<User>> GetByStatusAsync(int status)
    {
        var filter = Filter.Eq(x => x.Status, status);
        return await GetListAsync(filter);
    }

    public async Task InsertAsync(User user)
    {
        await AddAsync(user);
    }

    public async Task DeleteAsync(long id)
    {
        var filter = Filter.Eq(x => x.ID, id);
        await DeleteAsync(filter);
    }

    public async Task<int> CountAsync()
    {
        return await CountAsync();
    }
}
```

### 3.3 创建 Java Repository

**Java Repository 结构**：

```java
package com.jd.{company}.{project}.{module}.repository.mongo;

import org.springframework.stereotype.Repository;
import com.jd.{company}.{project}.pojo.mongo.{Entity};

/**
 * {Entity} 仓储
 */
@Repository
public class {Entity}MongoRepository extends {BasePackage}BaseRepository<{Entity}, {IDType}> {
}
```

### 3.4 Repository 完整示例

**示例：UserMongoRepository**

```java
// 文件位置: mc-demo-api-core/src/main/java/com/jd/mallcoo/demo/api/core/repository/mongo/UserMongoRepository.java

package com.jd.mallcoo.demo.api.core.repository.mongo;

import org.springframework.stereotype.Repository;
import com.jd.mallcoo.demo.pojo.mongo.User;

/**
 * User 仓储
 */
@Repository
public class UserMongoRepository extends UserBaseRepository<User, Long> {
}
```

### 3.5 复杂 Repository 实现（如果需要）

**如果 C# Repository 有复杂查询逻辑，需要在 Java Repository 中实现**：

```java
package com.jd.mallcoo.demo.api.core.repository.mongo;

import org.springframework.stereotype.Repository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import com.jd.mallcoo.demo.pojo.mongo.User;
import java.util.List;

/**
 * User 仓储
 */
@Repository
public class UserMongoRepository extends UserBaseRepository<User, Long> {

    /**
     * 按姓名查找用户
     */
    public User getByName(String name) {
        Query query = Query.query(Criteria.where("name").is(name));
        return get(query);
    }

    /**
     * 按状态查找用户列表
     */
    public List<User> getByStatus(int status) {
        Query query = Query.query(Criteria.where("status").is(status));
        return getList(query);
    }
}
```

### 3.6 Repository 命名规则

| C# 类名 | Java 类名 | 说明 |
|---------|----------|------|
| `UserRepository` | `UserMongoRepository` | 添加 `Mongo` 后缀 |
| `ProductRepository` | `ProductMongoRepository` | 添加 `Mongo` 后缀 |
| `OrderRepository` | `OrderMongoRepository` | 添加 `Mongo` 后缀 |

### 3.7 Entity 对应关系

| C# Entity | Java Entity | Java Repository |
|-----------|-------------|------------------|
| `User` | `User` | `UserMongoRepository` |
| `Product` | `Product` | `ProductMongoRepository` |
| `Order` | `Order` | `OrderMongoRepository` |

---

## 🔧 步骤4: 配置检查

### 4.1 检查清单

- [ ] 每个需要 MongoDB 的 Core 模块都有 `MongoDatabaseConfig.java`
- [ ] 每个需要 MongoDB 的 Core 模块都有 `{BasePackage}BaseRepository.java`
- [ ] 每个 Entity 都有对应的 `{Entity}MongoRepository.java`
- [ ] 所有 Repository 都添加了 `@Repository` 注解
- [ ] 所有 Repository 都继承了 `{BasePackage}BaseRepository<{Entity}, {IDType}>`
- [ ] Bean 名称（`@Qualifier`）在配置类、基类、Repository 之间保持一致
- [ ] `pom.xml` 中包含 `mc-mongodb-repository` 依赖
- [ ] `pom.xml` 中包含 `spring-boot-starter-data-mongodb` 依赖
- [ ] `application.properties` 中包含 MongoDB 连接配置

### 4.2 Maven 依赖检查

**确保 POM 文件包含以下依赖**：

```xml
<dependencies>
    <!-- Spring Data MongoDB -->
    <dependency>
        <groupId>org.springframework.boot</groupId>
        <artifactId>spring-boot-starter-data-mongodb</artifactId>
    </dependency>

    <!-- mc-mongodb-repository 私服库 -->
    <dependency>
        <groupId>com.jd.mallcoo</groupId>
        <artifactId>mc-mongodb-repository</artifactId>
    </dependency>
</dependencies>
```

### 4.3 配置文件检查

**确保 `application.properties` 包含 MongoDB 配置**：

```properties
# MongoDB 数据源配置
spring.data.mongodb.demo.uri=mongodb://localhost:27017/{database}
```

### 4.4 Bean 名称一致性检查

**确保以下 Bean 名称在整个模块中保持一致**：

1. **配置类中的 Bean 名称**：
   - `{BasePackage}MongoProperties`
   - `{BasePackage}MongoSequece`
   - `{BasePackage}MongoTemplate`

2. **基类中的 @Qualifier 引用**：
   - `@Qualifier("{BasePackage}MongoTemplate")`
   - `@Qualifier("{BasePackage}MongoSequece")`

3. **配置属性名称**：
   - `@ConfigurationProperties("spring.data.mongodb.{basePackage}")`

### 4.5 Entity ID 类型检查

**确保 Repository 中的 ID 类型与 Entity 一致**：

| Entity ID 字段类型 | Repository ID 类型 |
|------------------|-------------------|
| `long` | `Long` |
| `String` | `String` |
| `int` | `Integer` |

---

## 📝 完整迁移示例

### 示例项目结构

```
mc-demo/
├── mc-demo-api-core/
│   ├── pom.xml
│   └── src/main/java/com/jd/mallcoo/demo/api/core/
│       ├── config/
│       │   └── MongoDatabaseConfig.java           ← MongoDB 配置
│       └── repository/mongo/
│           ├── UserBaseRepository.java            ← 基类
│           └── UserMongoRepository.java            ← 具体Repository
├── mc-demo-pojo/
│   └── src/main/java/com/jd/mallcoo/demo/pojo/
│       ├── mongo/
│       │   ├── User.java                          ← Entity
│       │   └── Product.java
│       └── mongo/base/
│           └── BaseEntity.java                    ← Entity 基类
└── mc-demo-api-host/
    └── src/main/resources/
        └── application.properties                  ← 配置文件
```

### 示例文件内容

**1. MongoDB 配置**：
```java
// mc-demo-api-core/src/main/java/com/jd/mallcoo/demo/api/core/config/MongoDatabaseConfig.java
@Configuration
public class MongoDatabaseConfig {
    @Bean(name = "userMongoProperties")
    @Primary
    @ConfigurationProperties("spring.data.mongodb.demo")
    public MongoProperties mongoProperties() {
        return new MongoProperties();
    }

    @Bean(name = "userMongoSequece")
    public MongoSequence userMongoSequece() {
        return new MongoSequence();
    }

    @Bean(name="userMongoTemplate")
    @Primary
    public MongoTemplate mongoTemplate(@Qualifier("userMongoProperties") MongoProperties mongoProperties) {
        return new MongoTemplate(new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri()));
    }
}
```

**2. Repository 基类**：
```java
// mc-demo-api-core/src/main/java/com/jd/mallcoo/demo/api/core/repository/mongo/UserBaseRepository.java
public class UserBaseRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {
    @Autowired
    public void initRepo(@Qualifier("userMongoTemplate") MongoTemplate mongoTemplate,
                        @Qualifier("userMongoSequece") MongoSequence sequence) {
        super.initRepository(mongoTemplate, sequence);
    }
}
```

**3. 具体Repository**：
```java
// mc-demo-api-core/src/main/java/com/jd/mallcoo/demo/api/core/repository/mongo/UserMongoRepository.java
@Repository
public class UserMongoRepository extends UserBaseRepository<User, Long> {
}

@Repository
public class ProductMongoRepository extends UserBaseRepository<Product, Long> {
}
```

**4. 配置文件**：
```properties
# mc-demo-api-host/src/main/resources/application.properties
spring.data.mongodb.demo.uri=mongodb://localhost:27017/demo
```

---

## 🎯 迁移注意事项

### 注意事项1: 模块识别

**只有 Core 模块需要创建 Repository 配置和基类**：
- ✅ `{project}-api-core` - 需要创建
- ✅ `{project}-mp-core` - 需要创建
- ✅ `{project}-service-core` - 需要创建
- ✅ `{project}-task-core` - 需要创建
- ❌ `{project}-api-host` - 不需要创建
- ❌ `{project}-mp-host` - 不需要创建
- ❌ `{project}-pojo` - 不需要创建

### 注意事项2: Bean 命名一致性

**Bean 名称在整个模块中必须保持一致**：
- 配置类定义的 Bean 名称：`userMongoProperties`, `userMongoSequece`, `userMongoTemplate`
- 基类 @Qualifier 引用的 Bean 名称：`userMongoTemplate`, `userMongoSequece`
- 两者必须完全匹配

### 注意事项3: 多数据源配置

**如果项目有多个 MongoDB 数据源**：
1. 为每个数据源创建不同的 Bean 名称
2. 使用 `@Primary` 标记主数据源
3. 不同模块使用不同的配置属性前缀

示例：
```java
// API 模块使用 api 数据源
@ConfigurationProperties("spring.data.mongodb.api")

// Service 模块使用 service 数据源
@ConfigurationProperties("spring.data.mongodb.service")
```

### 注意事项4: Entity ID 类型

**确保 Repository 的泛型参数与 Entity 的 ID 类型一致**：

```java
// Entity ID 是 long 类型
public class User extends BaseEntity {
    @Id
    @AutoIncKey
    private long id;  // ← long 类型
}

// Repository 必须使用 Long 类型
public class UserMongoRepository extends UserBaseRepository<User, Long> {
}
```

### 注意事项5: Repository 方法实现

**如果 C# Repository 有自定义方法，需要在 Java Repository 中实现**：

```csharp
// C# Repository
public Task<List<User>> GetByStatusAsync(int status)
{
    var filter = Filter.Eq(x => x.Status, status);
    return await GetListAsync(filter);
}
```

```java
// Java Repository
public List<User> getByStatus(int status) {
    Query query = Query.query(Criteria.where("status").is(status));
    return getList(query);
}
```

### 注意事项6: 依赖检查

**确保所有依赖都已添加到 pom.xml**：

```xml
<dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-data-mongodb</artifactId>
</dependency>

<dependency>
    <groupId>com.jd.mallcoo</groupId>
    <artifactId>mc-mongodb-repository</artifactId>
</dependency>
```

---

## 📋 迁移完成检查清单

### 配置检查

- [ ] 所有 Core 模块都有 `MongoDatabaseConfig.java`
- [ ] Bean 名称配置正确且一致
- [ ] 配置属性前缀正确
- [ ] `@Primary` 注解正确使用

### 基类检查

- [ ] 所有 Core 模块都有 `{BasePackage}BaseRepository.java`
- [ ] 继承 `MongoRepository<TEntity, TKey>`
- [ ] `@Autowired` 注入正确
- [ ] `@Qualifier` Bean 名称正确

### Repository 检查

- [ ] 每个 Entity 都有对应的 `MongoRepository`
- [ ] `@Repository` 注解存在
- [ ] 继承基类正确
- [ ] 泛型参数正确（Entity 类型、ID 类型）

### Entity 检查

- [ ] Entity 类有 `@Document` 注解
- [ ] Entity 类继承 `BaseEntity`
- [ ] ID 字段有 `@Id` 和 `@AutoIncKey` 注解
- [ ] 字段有 `@Field` 注解（可选，用于映射字段名）

### 配置文件检查

- [ ] `application.properties` 包含 MongoDB URI 配置
- [ ] 配置属性前缀与代码中的 `@ConfigurationProperties` 匹配

### 依赖检查

- [ ] `pom.xml` 包含 `spring-boot-starter-data-mongodb`
- [ ] `pom.xml` 包含 `mc-mongodb-repository`

---

## 🚀 迁移后续步骤

### 1. 编译检查

```bash
cd {destproject}
mvn clean compile
```

### 2. 运行测试

```bash
mvn test
```

### 3. 验证一致性

```bash
./verify-file-consistency.sh <csharp_file> <java_file>
```

### 4. 代码审查

- 检查所有 Repository 是否遵循转换规则
- 验证配置、基类、具体Repository的一致性
- 确保 Bean 名称正确匹配

---

## 📚 相关文档

- **[Repository 转换规则](repository-conversion.md)** - 完整转换规则
- **[一致性校验规则](../docs/consistency-verification.md)** - 四大铁律
- **[验证检查清单](../docs/verification-checklist.md)** - 完整性校验
- **[Entity 转换规则](entity-conversion.md)** - Entity 转换
- **[Service 转换规则](service-conversion.md)** - Service 转换

---

**文档维护：** 本文档提供 Repository 迁移的完整流程和步骤，确保零丢失迁移。
