# Repository 转换规则

本文档定义了从 C# (.NET Entity Framework) 到 Java (Spring Data MongoDB) 的 Repository 转换标准规则。

**⚠️ 核心原则（零丢失迁移）：**

请参阅 **[一致性校验规则](../docs/consistency-verification.md)** 了解适用于所有文件类型的通用四大铁律：

1. **字段 100% 一致** - C# 类中的每一个字段必须在 Java 类中有对应的字段
2. **方法 100% 一致** - C# 类中的每一个方法必须在 Java 类中有对应的方法
3. **继承 100% 一致** - Java 类的继承关系必须与 C# 类完全一致
4. **命名规范一致** - Java 类名、字段名、方法名必须与 C# 保持语义一致

本文档专注于 Repository 转换的**MongoDB 特定规则**（如 `@Repository` 注解、Async to Sync 转换等）。

### 📚 文档目录

- [基础结构](#基础结构)
  - [接口定义](#接口定义)
  - [必需注解](#必需注解)
- [Repository 基类设计](#repository-基类设计)
  - [C# 基类模式](#c-基类模式)
  - [Java 基类模式](#java-基类模式)
  - [具体仓储实现](#具体仓储实现)
  - [基类命名规则](#基类命名规则)
  - [转换规则](#转换规则)
  - [检查清单](#检查清单)
- [MongoDB 配置](#mongodb-配置)
  - [单数据源配置](#单数据源配置)
  - [多数据源配置](#多数据源配置)
  - [配置文件](#配置文件)
  - [配置检查清单](#配置检查清单)
- [Async to Sync 转换](#async-to-sync-转换)
  - [核心规则](#核心规则)
  - [转换示例](#转换示例)
- [方法命名约定](#方法命名约定)
- [自定义查询](#自定义查询)
  - [命名查询](#命名查询)
  - [@Query 注解](#query-注解)
- [完整示例](#完整示例)
  - [C# Repository](#c-repository)
  - [Java Repository](#java-repository)
- [常见陷阱](#常见陷阱)
- [相关文档](#相关文档)

---

## 📋 基础结构

### 接口定义

**C#**:
```csharp
public interface IProductRepository
{
    Task<Product> FindByIdAsync(string id);
    Task<List<Product>> GetAllAsync();
    Task InsertAsync(Product product);
}
```

**Java**:
```java
import org.springframework.data.mongodb.repository.MongoRepository;
import org.springframework.stereotype.Repository;

@Repository
public interface ProductRepository extends MongoRepository<Product, String> {
    
    Product findById(String id);
    
    List<Product> findAll();
    
    Product save(Product product);
}

依赖私服jar

<dependency>
    <groupId>com.jd.mallcoo</groupId>
    <artifactId>mc-mongodb-repository</artifactId>
</dependency>
```

### 必需注解

| C# | Java | 说明 |
|-----|------|------|
| 无特性 | `@Repository` | 标记为 Repository |
| 继承接口 | `extends MongoRepository<Entity, ID>` | mc-mongodb-repository 基类 |

---

## 🔧 Repository 基类设计

### C# 基类模式

**C# 典型基类**:
```csharp
namespace Mallcoo.Fun.Service.Repository.Base
{
    public class ServiceBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        public ServiceBaseRepository_Mongo(IRepositoryModel model)
            : base(model.ConnString, model.DbName, model.CollectionName,
                  model.WriteConcern, model.ReadPreference, model.Sequence)
        {
        }
    }
}
```

### Java 基类模式

**Java 对应基类**:
```java
package com.jd.mallcoo.{project}.{module}.repository.mongo;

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

### 具体仓储实现

**具体 Repository 继承基类**:
```java
package com.jd.mallcoo.{project}.{module}.repository.mongo;

import org.springframework.stereotype.Repository;
import com.jd.mallcoo.{project}.pojo.mongo.{Entity};

/**
 * {Entity} 仓储
 */
@Repository
public class {Entity}MongoRepository extends {BasePackage}BaseRepository<{Entity}, {IDType}> {
}
```

### 基类命名规则

| 模块类型 | 基类名 | Bean 前缀 |
|---------|--------|----------|
| service-core | `UserBaseRepository` | `user` |
| mp-core | `UserBaseRepository` | `user` |
| task-core | `UserBaseRepository` | `user` |
| api-core | `UserBaseRepository` | `user` |

### 转换规则

| C# 模式 | Java 模式 | 说明 |
|---------|----------|------|
| `ServiceBaseRepository_Mongo<TEntity, TKey>` | `{BasePackage}BaseRepository<TEntity, TKey>` | 基类命名 |
| `IRepositoryModel model` 构造函数注入 | `@Autowired initRepo()` 方法注入 | 依赖注入方式 |
| `model.ConnString, model.DbName` | `@Qualifier` Bean 选择 | 连接参数配置 |
| `MongoBaseRepository` | `MongoRepository` | mc-mongodb-repository 基类 |

### 检查清单

- [ ] 创建 `{BasePackage}BaseRepository` 基类
- [ ] 基类继承 `MongoRepository<TEntity, TKey>`
- [ ] 使用 `@Autowired` 注入 `MongoTemplate` 和 `MongoSequence`
- [ ] 使用 `@Qualifier` 指定对应的 Bean 名称
- [ ] 调用 `super.initRepository()` 初始化
- [ ] 具体 Repository 继承基类
- [ ] 具体 Repository 添加 `@Repository` 注解
- [ ] 包路径正确：`com.jd.{company}.{project}.{module}.repository.mongo`

---

## 🗄️ MongoDB 配置

### 单数据源配置

**配置类模板**:
```java
package com.jd.mallcoo.{project}.{module}.config;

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
    @ConfigurationProperties("spring.data.mongodb.demo")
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

### 多数据源配置

**配置示例**:
```java
@Configuration
public class MultiMongoDatabaseConfig {

    /**
     * HTTP 数据源
     */
    @Bean(name = "httpMongoProperties")
    @Primary
    @ConfigurationProperties("spring.data.mongodb.http")
    public MongoProperties httpMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "httpMongoSequece")
    public MongoSequence httpMongoSequece() {
        MongoSequence sequence = new MongoSequence();
        sequence.setCollectionName("http_sequence");
        return sequence;
    }

    @Bean(name = "httpMongoTemplate")
    @Primary
    public MongoTemplate httpMongoTemplate(
            @Qualifier("httpMongoProperties") MongoProperties mongoProperties) {
        return new MongoTemplate(
            new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri())
        );
    }

    /**
     * Tools 数据源
     */
    @Bean(name = "toolsMongoProperties")
    @ConfigurationProperties("spring.data.mongodb.tools")
    public MongoProperties toolsMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "toolsMongoSequece")
    public MongoSequence toolsMongoSequece() {
        MongoSequence sequence = new MongoSequence();
        sequence.setCollectionName("tools_sequence");
        return sequence;
    }

    @Bean(name = "toolsMongoTemplate")
    public MongoTemplate toolsMongoTemplate(
            @Qualifier("toolsMongoProperties") MongoProperties mongoProperties) {
        return new MongoTemplate(
            new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri())
        );
    }
}
```

### 配置文件

**application.properties**:
```properties
# MongoDB 数据源配置
spring.data.mongodb.demo.uri=mongodb://localhost:27017/${demo.database}

# 多数据源配置
spring.data.mongodb.http.uri=mongodb://localhost:27017/mallcoo_http
spring.data.mongodb.tools.uri=mongodb://localhost:27017/mallcoo_tools
```

### 配置检查清单

- [ ] 创建 `MongoDatabaseConfig` 配置类
- [ ] 添加 `@Configuration` 注解
- [ ] 配置 `MongoProperties` Bean，使用 `@Primary` 标记主数据源
- [ ] 配置 `MongoSequence` Bean，用于自增 ID
- [ ] 配置 `MongoTemplate` Bean，用于数据库操作
- [ ] 使用 `@Qualifier` 匹配 Bean 名称
- [ ] 使用 `@ConfigurationProperties` 绑定配置属性
- [ ] 多数据源时设置不同的 `collectionName`
- [ ] 包路径正确：`com.jd.{company}.{project}.{module}.config`

---

## 🔄 Async to Sync 转换

**❌ 错误示例**（字段不匹配）：
```csharp
// C#: ProductRepository.cs
public class ProductRepository {
    public Product FindById(string id);
    public List<Product> FindByCategory(string category);
    public Product Save(Product product);
    public void Delete(string id);
}
```

```java
// ❌ 错误：Repository 方法缺失
@Repository
public interface ProductRepository {
    Product findById(String id);

    List<Product> findByCategory(String category);
}
```

**✅ 正确示例**（方法完全匹配）：
```java
package com.jd.mallcoo.trdmallcard.repository.mongo;

import org.springframework.data.mongodb.repository.MongoRepository;
import org.springframework.stereotype.Repository;
import org.springframework.data.domain.Example;
import org.springframework.data.domain.Page;
import org.springframework.data.domain.Pageable;
import java.util.List;

/**
 * 产品仓储
 */
@Repository
public interface ProductRepository extends MongoRepository<Product, Long> {

    /**
     * 按 ID 查找产品
     *
     * @param id 产品ID
     * @return 产品信息
     */
    Product findById(String id);

    /**
     * 按分类查找产品
     *
     * @param category 分类
     * @return 产品列表
     */
    List<Product> findByCategory(String category);

    /**
     * 保存产品
     *
     * @param product 产品信息
     * @return 保存后的产品
     */
    Product save(Product product);

    /**
     * 删除产品
     *
     * @param id 产品ID
     */
    void delete(String id);

    /**
     * 查找所有产品
     *
     @return 所有产品列表
     */
    List<Product> findAll();

    /**
     * 分页查询产品
     *
     * @param pageable 分页参数
     * @return 分页结果
     */
    Page<Product> findAll(Pageable pageable);
}
```

**检查清单**：
- [ ] C# Repository 的每个方法都有对应的 Java 方法
- [ ] 方法名完全一致（注意大小写）
- [ ] 方法参数完全一致
- [ ] 方法返回类型正确映射
- [ ] 命名规范：`FindById`、`FindByX`、`GetAll`、`Save`、`Delete`、`Count`
- [ ] 返回类型：`Task<T>` → `T`，`void` 不变
- [ ] 无 async/await

---

### 铁律2: 方法签名必须完全一致

**❌ 错误示例**（方法签名不匹配）：
```csharp
// C#: FindByIdAsync(string id)
Task<Product> FindByIdAsync(string id);
Task<List<Product>> FindByCategoryAsync(string category);
Task<Product> SaveAsync(Product product);
Task DeleteAsync(string id);
Task<int> CountAsync();
```

```java
// ❌ 错误：方法签名错误
Product findById(String id);  // 少了 async，返回类型错误
List<Product> findByCategory(String category);  // 方法名错误
void delete(String id);  // 返回类型错误
```

**✅ 正确示例**（方法签名完全匹配）：
```java
Product findById(String id);  // 方法名、参数、返回类型都正确
List<Product> findByCategory(String category);  // 方法名正确
Product save(Product product);  // 返回类型正确（实体类型）
void delete(String id);  // void 返回类型正确
int count();  // 返回类型正确（int）
```

**检查清单**：
- [ ] 方法名与 C# 完全一致
- [ ] 方法参数列表完全一致
- [ ] 方法返回类型正确：`Task<T>` → `T`，`void` → `void`，`int` → `int`
- [ ] 泛型类型：`Task<List<T>>` → `List<T>`

---

### 铁律3: 方法实现逻辑必须一致（如果是实现类而非接口）

**❌ 错误示例**（实现逻辑不匹配）：
```csharp
// C#:
public override string GetSearchKey() {
    return string.Format("MallID:{0} CardNo:{1} Mobile:{2}", MallID, CardNo, Mobile);
}

public virtual ValidInfo Valid() {
    return new ValidInfo();
}
```

```java
// ❌ 错误：实现逻辑不匹配
@Override
public String GetSearchKey() {
    return String.format("mallID:%s", mallID);  // 逻辑完全不同
}

public ValidInfo Valid() {
    return new ValidInfo(1);  // 返回值不正确
}
```

**✅ 正确示例**（实现逻辑完全匹配）：
```java
@Override
public String GetSearchKey() {
    return String.format("MallID:%d CardNo:%s Mobile:%s", MallID, CardNo, Mobile);
}

public ValidInfo Valid() {
    return new ValidInfo();
}
```

**检查清单**：
- [ ] 方法实现逻辑完全一致（字符串格式化、条件判断、返回值）
- [ ] 构造函数/默认值逻辑完全一致
- [ ] 计算属性（getter）逻辑完全一致
- [ ] 验证方法（Valid/Validate）逻辑完全一致

---

### 铁律4: 继承关系必须完全一致

**❌ 错误示例**（继承关系不匹配）：
```csharp
// C#:
public abstract class BaseRepository<T, TKey> {
    public virtual string GetTableName() { return typeof(T).Name; }
}

public class ProductRepository : BaseRepository<Product, string> {
    public Product FindById(string id) { ... }
}
```

```java
// ❌ 错误：继承关系完全错误
@Repository
public interface ProductRepository extends MongoRepository<Product, Long> {
    // 缺少基础接口方法
}

public class ProductServiceImpl implements ProductRepository {
    // 缺少抽象类方法实现
}
```

**✅ 正确示例**（继承关系完全匹配）：
```java
/**
 * 基础仓储接口
 */
public interface BaseRepository<T, ID> {
    String GetTableName();
    default String GetTableName() {
        return "";
    }
}

/**
 * 产品仓储
 */
@Repository
public interface ProductRepository extends MongoRepository<Product, Long>, BaseRepository<Product, Long> {
    Product findById(String id);
    List<Product> findByCategory(String category);
    Product save(Product product);
    void delete(String id);
    List<Product> findAll();
    int count();
}

// 如果有实现类
@Service
public class ProductServiceImpl implements ProductRepository, BaseRepository<Product, Long> {
    // 继承所有接口方法
    @Override
    public String GetTableName() {
        return "Product";
    }
}
```

**检查清单**：
- [ ] 接口/抽象类方法全部继承
- [ ] 子类实现所有父类方法
- [ ] `@Override` 注解正确使用
- [ ] 方法签名完全一致

---

## 🔄 Async to Sync 转换

### 核心规则

| C# | Java | 说明 |
|-----|------|------|
| `async Task<T>` | `T` | 移除 async |
| `Task` | `void` | 移除 async |
| `await` | (移除) | 直接调用 |
| `*Async` 后缀 | (移除) | 方法名移除 Async |

### 转换示例

**C#**:
```csharp
public async Task<Product> FindByIdAsync(string id)
{
    return await _context.Products.FindAsync(id);
}

public async Task<List<Product>> GetAllAsync()
{
    return await _context.Products.ToListAsync();
}
```

**Java**:
```java
public Product findById(String id) {
    return productRepository.findById(id);
}

public List<Product> findAll() {
    return productRepository.findAll();
}
```

---

## 🎯 方法命名约定

| C# 方法名 | Java 方法名 | 说明 |
|-----------|------------|------|
| `FindByIdAsync` | `findById` | 按 ID 查找 |
| `GetAllAsync` | `findAll` | 查找所有 |
| `InsertAsync` | `save` | 插入/更新 |
| `DeleteAsync` | `deleteById` | 按 ID 删除 |
| `FindByXAsync` | `findByX` | 按字段查找 |

---

## 🔍 自定义查询

### 命名查询

| C# LINQ | Java 命名查询 |
|----------|------------|
| `Where(x => x.Status == 1)` | `findByStatus(int status)` |
| `Where(x => x.Name.Contains("xxx"))` | `findByNameContaining(String name)` |
| `Where(x => x.Type == 1 && x.IsDel == false)` | `findByTypeAndIsDel(int type, boolean isDel)` |

### @Query 注解

**复杂查询使用 @Query**:
```java
@Query("{'status': ?0, 'isDel': ?1}")
List<Product> findByStatusAndIsDel(int status, boolean isDel);

@Query(value = "{}", fields = "{'name': 1, 'price': 1}")
List<Product> findAllFieldsOnly();
```

---

## 📚 完整示例

### C# Repository

```csharp
namespace Mallcoo.Fun.Service.Repository
{
    public interface IProductRepository
    {
        Task<Product> FindByIdAsync(long id);
        Task<List<Product>> GetAllAsync();
        Task<List<Product>> GetByStatusAsync(int status);
        Task InsertAsync(Product product);
        Task DeleteAsync(long id);
    }

    public class ProductRepository : ServiceBaseRepository_Mongo<Product, long>, IProductRepository
    {
        public ProductRepository(IRepositoryModel model) : base(model)
        {
        }

        public async Task<Product> FindByIdAsync(long id)
        {
            var filter = Filter.Eq(x => x.ID, id);
            return await GetAsync(filter);
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await GetAllAsync();
        }

        public async Task<List<Product>> GetByStatusAsync(int status)
        {
            var filter = Filter.Eq(x => x.Status, status);
            return await GetListAsync(filter);
        }

        public async Task InsertAsync(Product product)
        {
            await AddAsync(product);
        }

        public async Task DeleteAsync(long id)
        {
            var filter = Filter.Eq(x => x.ID, id);
            await DeleteAsync(filter);
        }
    }
}
```

### Java Repository

**1. 基类定义**:
```java
package com.jd.mallcoo.{project}.{module}.repository.mongo;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;

/**
 * Repository 基类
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

**2. 具体仓储实现**:
```java
package com.jd.mallcoo.{project}.{module}.repository.mongo;

import org.springframework.stereotype.Repository;
import com.jd.mallcoo.{project}.pojo.mongo.Product;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import java.util.List;

/**
 * 产品仓储
 */
@Repository
public class ProductMongoRepository extends {BasePackage}BaseRepository<Product, Long> {

    /**
     * 按 ID 查找产品
     */
    public Product findById(Long id) {
        Query query = Query.query(Criteria.where("id").is(id));
        return get(query);
    }

    /**
     * 查找所有产品
     */
    public List<Product> findAll() {
        return getAll();
    }

    /**
     * 按状态查找产品
     */
    public List<Product> findByStatus(int status) {
        Query query = Query.query(Criteria.where("status").is(status));
        return getList(query);
    }

    /**
     * 保存产品
     */
    public Product save(Product product) {
        return insert(product);
    }

    /**
     * 删除产品
     */
    public void deleteById(Long id) {
        Query query = Query.query(Criteria.where("id").is(id));
        delete(query);
    }
}
```

**3. MongoDB 配置**:
```java
package com.jd.mallcoo.{project}.{module}.config;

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

    @Bean(name = "{BasePackage}MongoProperties")
    @Primary
    @ConfigurationProperties("spring.data.mongodb.demo")
    public MongoProperties mongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "{BasePackage}MongoSequece")
    public MongoSequence {basePackage}MongoSequece() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }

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

---

## ⚠️ 常见陷阱

| 问题 | 错误示例 | 正确示例 |
|------|----------|----------|
| 保留 async | `public async Product findById()` | `public Product findById()` |
| 方法名带 Async | `public Product findByIdAsync()` | `public Product findById()` |
| 缺少 @Repository | `public interface ProductRepository` | `@Repository public interface ProductRepository` |
| 返回类型 Task<T> | `public Product<Product> findById()` | `public Product findById()` |
| 使用 DbContext | `private readonly DbContext _context;` | Spring Data 自动管理 |
| 缺少基类 | `public interface ProductRepository extends MongoRepository<Product, Long>` | `public class ProductMongoRepository extends BaseRepository<Product, Long>` |
| 基类未初始化 | `public class ProductRepository extends BaseRepository {}` | 添加 `@Autowired initRepo()` 方法 |
| Bean 名称不匹配 | `@Qualifier("mongoTemplate")` | `@Qualifier("{BasePackage}MongoTemplate")` |
| 缺少 mc-mongodb-repository 依赖 | - | 添加 `mc-mongodb-repository` 依赖 |

---

## 📝 Maven 依赖

```xml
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
```

---

## 📚 相关文档

- **[一致性校验规则](../docs/consistency-verification.md)** - 适用于所有文件类型的四大铁律和通用验证规则
- **[验证检查清单](../docs/verification-checklist.md)** - 完整性与有效性校验检查清单

---

**文档维护：** 本文档包含 Repository 转换的核心规则，确保数据访问层正确转换。
