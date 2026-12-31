# .NET 6 到 Java Spring Boot 转换方案

## 项目概述

- **原项目**: .NET 6 多层架构项目 (mallcoo.park.core)
- **目标项目**: Spring Boot 3 多模块项目 (mallcoo.park.java)
- **主要功能**: 停车服务、折扣服务、第三方支付集成、订单管理、网站应用、后台任务服务
- **技术栈转换**: .NET 6 → Java 17, ASP.NET Core → Spring Boot 3, Entity Framework → MyBatis

## 核心服务模块

- **停车服务**: 车位管理、停车计费、支付处理
- **折扣服务**: 优惠券管理、规则引擎、资格验证
- **第三方集成**: 支付网关、外部API对接、消息队列
- **订单服务**: 订单生命周期管理、导出服务、状态同步
- **网站应用**: 用户端网站、管理后台、移动端适配

## 架构特点

- **分层架构**: 6层清晰分离，符合Spring Boot最佳实践
- **微服务就绪**: 模块化设计，支持独立部署和扩展
- **数据访问**: MyBatis + MySQL，支持复杂查询和事务管理
- **缓存策略**: Redis集成，多级缓存架构
- **API设计**: RESTful风格，统一响应格式和错误处理

## 1. 项目架构转换方案

### 原.NET项目结构
```
mallcoo.park.core/
├── 0.Shared/ (共享层)
│   ├── Mc.Park.Code/ (公共代码库)
│   ├── Mc.Park.DiscountService.ContractModel/ (折扣服务契约模型)
│   ├── Mc.Park.Service.ContractModel/ (服务契约模型)
│   └── Mc.Park.Service.Open.ContractModel/ (开放服务契约模型)
├── 1.Entity/ (实体层)
│   ├── Mc.Park.Cache/ (缓存组件)
│   ├── Mc.Park.CacheEntity/ (缓存实体)
│   ├── Mc.Park.Entity/ (业务实体)
│   └── Mc.Park.Enum/ (枚举定义)
├── 2.Client/ (客户端层)
│   ├── Mc.Park.Client/ (主客户端)
│   ├── Mc.Park.DiscountService.Client/ (折扣服务客户端)
│   ├── Mc.Park.Outer.Client/ (外部客户端)
│   ├── Mc.Park.Service.Client/ (服务客户端)
│   ├── Mc.Park.Service.Open.Client/ (开放服务客户端)
│   ├── Mc.MallcooPayOrder.Service.Client/ (支付订单服务客户端)
│   └── Mc.DiscountCore.Client/ (折扣核心客户端)
├── 3.DataAccess/ (数据访问层)
│   ├── Mc.DiscountCore.BaseRepository/ (折扣核心基础仓储)
│   ├── Mc.DiscountCore.Repository/ (折扣核心仓储)
│   ├── Mc.Park.BaseRepository/ (基础仓储)
│   ├── Mc.Park.Service.Repository/ (服务仓储)
│   └── Mc.Park.MP.Repository/ (MP仓储)
├── 4.DiscountService/ (折扣服务层)
│   ├── Mc.Park.DiscountCore.ContractModel/ (折扣核心契约模型)
│   ├── Mc.Park.DiscountService.WebApi/ (折扣服务WebApi)
│   └── Mc.Park.Discount.Service/ (折扣服务业务逻辑)
├── 5.ParkThirdInterface/ (第三方接口层)
│   ├── Mc.Park.ThirdParty/ (第三方集成)
│   └── Mc.Park.ThirdService.WebApi/ (第三方服务WebApi)
├── 6.Service/ (服务层)
│   ├── Mc.Park.Service/ (主服务业务逻辑)
│   ├── Mc.Park.Service.WebApi/ (主服务WebApi)
│   ├── Mc.Park.ThirdService/ (第三方服务)
│   ├── Mallcoo.Park.ParkingSevice/ (停车服务)
│   └── Mc.Park.OrderExportService/ (订单导出服务)
├── 7.WebSite/ (网站层)
│   ├── Mc.Park.ClientApp.WebSite/ (客户端网站1.0)
│   └── Mc.Park.MP.WebSite/ (MP网站)
└── 7.1WebSite2.0/ (网站2.0层)
    └── Mc.Park.ClientAppV2.WebSite/ (客户端网站2.0)
```

### 目标Java项目结构
```
mallcoo.park.java/
├── mallcoo-park-contract/ (契约层 - API契约定义、DTO)
│   ├── mallcoo-park-discount-contract/ (折扣服务契约)
│   ├── mallcoo-park-service-contract/ (主服务契约)
│   └── mallcoo-park-open-contract/ (开放服务契约)
├── mallcoo-park-core/ (核心业务层 - 服务逻辑)
│   ├── mallcoo-park-discount-core/ (折扣核心业务)
│   ├── mallcoo-park-service-core/ (主服务业务逻辑)
│   ├── mallcoo-park-thirdparty-core/ (第三方集成核心)
│   └── mallcoo-park-parking-core/ (停车服务核心)
├── mallcoo-park-host/ (主机层 - Spring MVC控制器)
│   ├── mallcoo-park-discount-webapi/ (折扣服务WebAPI)
│   ├── mallcoo-park-service-webapi/ (主服务WebAPI)
│   ├── mallcoo-park-thirdservice-webapi/ (第三方服务WebAPI)
│   └── mallcoo-park-website/ (网站应用)
├── mallcoo-park-pojo/ (实体层 - MyBatis实体、Mapper)
│   ├── mallcoo-park-entity/ (业务实体)
│   ├── mallcoo-park-cache-entity/ (缓存实体)
│   └── mallcoo-park-enums/ (枚举定义)
├── mallcoo-park-common/ (通用工具层 - 工具类、常量)
│   ├── mallcoo-park-cache/ (缓存组件)
│   ├── mallcoo-park-code/ (公共代码库)
│   └── mallcoo-park-client/ (通用客户端)
└── mallcoo-park-repository/ (数据访问层 - MyBatis Mapper、DAO)
    ├── mallcoo-park-base-repository/ (基础仓储)
    ├── mallcoo-park-discount-repository/ (折扣数据访问)
    └── mallcoo-park-service-repository/ (服务数据访问)
```

### 模块职责划分
| Java模块 | 职责 | 原.NET对应 |
|----------|------|------------|
| contract | API契约定义、请求/响应DTO | ContractModel层 |
| core | 业务逻辑、服务实现 | Service层 |
| host | Web层、REST控制器、网站 | WebApi、WebSite层 |
| pojo | 数据实体、MyBatis实体、枚举 | Entity、CacheEntity、Enum层 |
| common | 工具类、常量、缓存、公共代码 | Code、Cache层 |
| repository | 数据访问、MyBatis Mapper、DAO | Repository、BaseRepository层 |

## 2. 依赖管理转换方案

### NuGet → Maven 映射表
| .NET Package | Maven Dependency | 版本 | 说明 |
|-------------|-----------------|------|------|
| Microsoft.AspNetCore.Mvc | spring-boot-starter-web | 3.4.2 | Web框架核心 |
| Swashbuckle.AspNetCore | springfox-swagger2 | 3.0.0 | API文档 |
| MallCoo.Framework.MongoDB | spring-boot-starter-data-mongodb | 4.3.2 | MongoDB集成 |
| SixLabors.ImageSharp | commons-imaging | 1.0.0 | 图片处理 |
| ZXing.Net | zxing-javase | 3.5.1 | 二维码生成 |
| Microsoft.AspNetCore.SystemWebAdapters | commons-fileupload | 1.5 | 文件上传 |
| Yarp.ReverseProxy | spring-cloud-starter-gateway | 4.1.0 | 反向代理 |

### Maven BOM配置
```xml
<dependencyManagement>
    <dependencies>
        <!-- Mc框架BOM -->
        <dependency>
            <groupId>com.jd.mallcoo</groupId>
            <artifactId>mc-basic-bom</artifactId>
            <version>${mc.basic.bom.version}</version>
            <type>pom</type>
            <scope>import</scope>
        </dependency>
        <!-- Spring Boot BOM -->
        <dependency>
            <groupId>org.springframework.boot</groupId>
            <artifactId>spring-boot-dependencies</artifactId>
            <version>3.4.2</version>
            <type>pom</type>
            <scope>import</scope>
        </dependency>
    </dependencies>
</dependencyManagement>
```



## 3. 项目架构转换方案

### 3.1 原.NET项目典型结构

```
{OriginalProjectName}/
├── HostWeb/ (ASP.NET Core Web API控制器)
├── {OriginalProjectName}/ (业务逻辑层)
├── {OriginalProjectName}.Client/ (.NET客户端SDK)
└── ContractModel/ (数据契约模型)
```

### 3.2 目标Java项目通用结构

```
{TargetProjectName}/
├── {TargetProjectName}-contract/ (契约层 - 请求/响应模型)
├── {TargetProjectName}-core/ (核心业务层 - 服务逻辑)
├── {TargetProjectName}-host/ (主机层 - Spring MVC控制器)
├── {TargetProjectName}-pojo/ (实体层 - 数据库实体)
└── {TargetProjectName}-common/ (通用工具层 - 工具类、常量)
```

### 3.3 模块职责划分

| 模块 | 职责 | 原.NET对应 |
|------|------|-----------|
| contract | API契约定义、DTO、请求/响应对象 | ContractModel |
| core | 业务逻辑、服务层、数据访问层 | 业务逻辑层 |
| host | Web层、控制器、路由 | HostWeb |
| pojo | 数据实体、数据库映射 | 实体类 |
| common | 工具类、常量、配置类 | 通用工具类 |

### 3.4 转换模板规则

#### 契约层包结构
```
{PackageName}.contract
├── base/ (基类：RequestModel, ResponseModel)
└── {Module}/ (模块名，如：user, order, product等)
    ├── {Action}Request.java
    └── {Action}Response.java
```

#### 核心层包结构
```
{PackageName}.core
├── service/ (服务接口)
├── service/impl/ (服务实现)
├── repository/ (数据访问层)
└── config/ (配置类)
```

#### 主机层包结构
```
{PackageName}.host.controller
└── {Module}Controller.java
```

---

## 4. 技术栈映射规则

### 4.1 依赖映射表（需根据项目调整）

| .NET Package | Maven Dependency | 说明 | 版本选择原则 |
|-------------|-----------------|------|------------|
| Microsoft.AspNetCore.Mvc | spring-boot-starter-web | Web框架核心 | 使用Spring Boot BOM版本 |
| Swashbuckle.AspNetCore | springdoc-openapi-starter-webmvc-ui | API文档 | 与Spring Boot版本兼容 |
| MongoDB.Driver | spring-boot-starter-data-mongodb | MongoDB集成 | 与Spring Boot版本兼容 |
| Microsoft.Extensions.DependencyInjection | spring-context | 依赖注入 | 内置依赖 |
| System.Text.Json | jackson-databind | JSON处理 | Spring Boot默认 |
| Microsoft.Extensions.Http | spring-boot-starter-webflux | HTTP客户端 | 或使用RestTemplate |

### 4.2 Maven BOM配置模板

```xml
<dependencyManagement>
    <dependencies>
        <!-- {TargetProjectName} 框架 BOM -->
        <dependency>
            <groupId>{GroupName}</groupId>
            <artifactId>{BasePackage}-bom</artifactId>
            <version>${{BasePackage}.bom.version}</version>
            <type>pom</type>
            <scope>import</scope>
        </dependency>
        <!-- Spring Boot BOM -->
        <dependency>
            <groupId>org.springframework.boot</groupId>
            <artifactId>spring-boot-dependencies</artifactId>
            <version>{SpringBootVersion}</version>
            <type>pom</type>
            <scope>import</scope>
        </dependency>
    </dependencies>
</dependencyManagement>
```

### 4.3 依赖选择指导

**必须依赖**：
- spring-boot-starter-web
- spring-boot-starter-data-mongodb（或其他数据库starter）

**可选依赖**（根据项目需要）：
- springdoc-openapi-starter-webmvc-ui（API文档）
- spring-boot-starter-validation（参数校验）
- spring-boot-starter-cache（缓存）
- commons-codec（编码工具）

---

## 5. 代码转换通用规则

### 5.1 语言语法转换

| C# | Java | 示例 |
|-----|------|------|
| `using` | `import` | using System; → import java.util.*; |
| `namespace` | `package` | namespace Mc.Service → package {PackageName}; |
| `class` | `class` | 相同（访问修饰符规则不同） |
| `interface` | `interface` | 相同 |
| `async/await` | `CompletableFuture` | async Task → CompletableFuture<T> |
| `var` | `var`（Java 11+） | 类型推断 |
| `string` | `String` | 字符串类型 |
| `bool` | `boolean` | 布尔类型 |
| `int` | `int` | 基本类型 |
| `Int32` | `Integer` | 包装类型 |
| `DateTime` | `LocalDateTime` | 日期时间 |
| `List<T>` | `List<T>` | 泛型集合 |
| `Dictionary<K,V>` | `Map<K,V>` | 键值对集合 |
| `null` | `null` | 空引用 |
| `==` (引用) | `Objects.equals()` | 对象相等比较 |
| `ToString()` | `toString()` | 字符串转换 |

### 5.2 框架注解转换

| ASP.NET Core | Spring Boot | 说明 |
|-------------|------------|------|
| `[ApiController]` | `@RestController` | REST控制器 |
| `[HttpGet]` | `@GetMapping` | GET请求映射 |
| `[HttpPost]` | `@PostMapping` | POST请求映射 |
| `[HttpPut]` | `@PutMapping` | PUT请求映射 |
| `[HttpDelete]` | `@DeleteMapping` | DELETE请求映射 |
| `[Route("api")]` | `@RequestMapping("api")` | 路由前缀 |
| `[FromBody]` | `@RequestBody` | 请求体绑定 |
| `[FromQuery]` | `@RequestParam` | 查询参数绑定 |
| `[FromRoute]` | `@PathVariable` | 路径变量绑定 |
| `[FromHeader]` | `@RequestHeader` | 请求头绑定 |

### 5.3 依赖注入转换

| .NET DI | Spring IoC | 说明 |
|---------|-----------|------|
| `services.AddScoped<T, U>()` | `@Service` | 服务注册 |
| `services.AddSingleton<T, U>()` | `@Component` + `@Scope("singleton")` | 单例 |
| `services.AddTransient<T, U>()` | `@Component` + `@Scope("prototype")` | 瞬态 |
| 构造函数注入 | `@Autowired` 构造函数注入 | 依赖注入 |
| `IServiceProvider` | `ApplicationContext` | 容器 |

### 5.4 异步处理转换

**C# async/await模式**：
```csharp
public async Task<Response> GetAsync(Request request)
{
    var result = await service.CallAsync();
    return result;
}
```

**Java CompletableFuture模式**：
```java
public CompletableFuture<Response> getAsync(Request request) {
    return service.callAsync()
        .thenApply(result -> result);
}

// 或同步包装（推荐用于简单场景）
public Response get(Request request) {
    Result result = service.call();
    return convertToResponse(result);
}
```

---

## 6. POJO转换规范（实体层）

### 6.1 类级注解转换

| .NET MongoDB注解 | Spring Data MongoDB注解 | 说明 |
|-----------------|------------------------|------|
| `[BsonId]` | `@Id` | 主键标识 |
| `[BsonCollection("{collectionName}")]` | `@Document(collection = "{collectionName}")` | 集合映射 |
| `[BsonElement("{fieldName}")]` | `@Field("{fieldName}")` | 字段映射 |
| `[BsonIgnoreExtraElements]` | 无（默认行为） | 忽略额外元素 |
| `[BsonDateTimeOptions(Kind = DateTimeKind.Local)]` | 无（配置统一处理） | 日期时间处理 |
| 实现`IAutoIncr<long>` | 无（在Repository层处理） | 自增ID接口 |

### 6.2 类文档注释转换

**C#格式**：
```csharp
/// <summary>
/// 商场信息表
/// </summary>
public class Mall { }
```

**Java格式**：
```java
/**
 * 商场信息表
 */
public class Mall { }
```

### 6.3 字段命名规范

| 规则 | C#示例 | Java示例 | 说明 |
|------|--------|----------|------|
| 主键ID | `ID` | `id` | 统一小写 |
| 帕斯卡命名 | `Name` | `name` | 首字母小写 |
| 缩写词 | `ENName` | `enName` | 缩写词后续字母小写 |
| 嵌套属性 | `CreatorID` | `creatorId` | 连续单词camelCase |
| 布尔属性 | `IsSupportNotification` | `isSupportNotification` | is前缀保留 |

**重要**：使用`@Field("{OriginalFieldName}")`注解保持数据库字段名不变，避免数据迁移问题。

### 6.4 类型映射表

| C#类型 | Java类型 | 说明 |
|--------|----------|------|
| `long` | `long` / `Long` | 非空用小写，可空用包装类 |
| `long?` | `Long` | 可空类型 |
| `int` | `int` / `Integer` | 非空用小写，可空用包装类 |
| `int?` | `Integer` | 可空类型 |
| `bool` | `boolean` | 布尔基本类型 |
| `bool?` | `Boolean` | 可空布尔 |
| `string` | `String` | 字符串 |
| `DateTime` | `LocalDateTime` / `ZonedDateTime` | 日期时间 |
| `List<T>` | `List<T>` | 泛型列表 |
| `Dictionary<K,V>` | `Map<K,V>` | 键值映射 |
| 枚举类型 | `int` / 自定义枚举 | 状态码或枚举类 |

### 6.5 属性/字段定义转换

**C#自动属性**：
```csharp
public long ID { get; set; }
public string Name { get; set; }
public long? GroupID { get; set; }
```

**Java字段+Getter/Setter**：
```java
@Id
private long id;

@Field("Name")
private String name;

@Field("GroupID")
private Long groupId;  // nullable使用包装类

// Getters and Setters
public long getId() {
    return id;
}

public void setId(long id) {
    this.id = id;
}

public String getName() {
    return name;
}

public void setName(String name) {
    this.name = name;
}

public Long getGroupId() {
    return groupId;
}

public void setGroupId(Long groupId) {
    this.groupId = groupId;
}
```

**注意**：布尔类型getter方法名称以`is`开头：
```java
@Field("IsSupportNotification")
private boolean isSupportNotification;

public boolean isIsSupportNotification() {
    return isSupportNotification;
}
```

### 6.6 内部类转换规则

内部类（嵌套类）遵循相同的转换规则：

```csharp
// C#内部类
public class Floor
{
    public int ID;
    public string Name;
    public bool IsHaveShop;

    public Floor()
    {
        IsHaveShop = true;
    }
}
```

```java
// Java内部类
public class Floor {
    @Field("ID")
    private int id;

    @Field("Name")
    private String name;

    @Field("IsHaveShop")
    private boolean isHaveShop;

    /**
     * 构造函数
     */
    public Floor() {
        this.isHaveShop = true;  // 保留默认值初始化
    }

    // Getters and Setters
    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public boolean isIsHaveShop() {
        return isHaveShop;
    }

    public void setIsHaveShop(boolean isHaveShop) {
        this.isHaveShop = isHaveShop;
    }
}
```

### 6.7 构造函数转换

**C#构造函数**：
```csharp
public Mall()
{
    // 无参构造函数
}

public InnerLoc(double x, double y)
{
    X = x;
    Y = y;
}
```

**Java构造函数**：
```java
// 无参构造函数（可选，如果没有自定义构造函数可省略）
public Mall() {
}

// 有参构造函数
public InnerLoc(double x, double y) {
    this.x = x;
    this.y = y;
}
```

**注意**：
- Java默认有无参构造函数（如果没有显式定义其他构造函数）
- 如果定义了有参构造函数且需要无参构造，必须显式定义
- 构造函数中的字段赋值使用`this`关键字

### 6.8 接口实现转换

**C#实现接口**：
```csharp
[BsonIgnoreExtraElements]
public class Mall : IAutoIncr<long>
{
    [BsonId]
    public long ID { get; set; }
}
```

**Java移除接口**（自增逻辑移至Repository层）：
```java
@Document(collection = "Mall")
public class Mall {
    @Id
    private long id;

    // 字段定义...
}
```

### 6.9 序列化接口

**Java实体类建议实现`Serializable`**（如果需要序列化）：
```java
import java.io.Serializable;

public class Mall implements Serializable {
    private static final long serialVersionUID = 1L;

    // 字段定义...
}
```

### 6.10 完整POJO转换示例

**C#原实体**：
```csharp
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 商场
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Mall : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public string Name { get; set; }

        /// <summary>
        ///英文名称
        /// </summary>
        public string ENName { get; set; }

        /// <summary>
        /// 集团商场id
        /// </summary>
        public long? GroupID { get; set; }

        /// <summary>
        /// 是否支持通知
        /// </summary>
        public bool IsSupportNotification;

        /// <summary>
        /// 地图坐标
        /// </summary>
        public Loc Location { get; set; }

        /// <summary>
        /// 楼层
        /// </summary>
        public List<Floor> FloorList { get; set; }

        public Mall() { }
    }
}
```

**Java转换后实体**：
```java
package com.jd.mallcoo.generalentity;

import java.util.List;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;
import org.springframework.data.mongodb.core.mapping.Document;
import java.io.Serializable;

/**
 * 商场信息表
 */
@Document(collection = "Mall")
public class Mall implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @Id
    private long id;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 英文名称
     */
    @Field("ENName")
    private String enName;

    /**
     * 集团ID
     */
    @Field("GroupID")
    private Long groupId;

    /**
     * 是否支持通知
     */
    @Field("IsSupportNotification")
    private boolean isSupportNotification;

    /**
     * 地图坐标
     */
    @Field("Location")
    private Loc location;

    /**
     * 楼层
     */
    @Field("FloorList")
    private List<Floor> floorList;

    /**
     * 无参构造函数
     */
    public Mall() {
    }

    // Getters and Setters
    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getEnName() {
        return enName;
    }

    public void setEnName(String enName) {
        this.enName = enName;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public boolean isIsSupportNotification() {
        return isSupportNotification;
    }

    public void setIsSupportNotification(boolean isSupportNotification) {
        this.isSupportNotification = isSupportNotification;
    }

    public Loc getLocation() {
        return location;
    }

    public void setLocation(Loc location) {
        this.location = location;
    }

    public List<Floor> getFloorList() {
        return floorList;
    }

    public void setFloorList(List<Floor> floorList) {
        this.floorList = floorList;
    }
}
```

### 6.11 POJO转换检查清单

转换实体类时，请对照以下清单逐项检查：

| 检查项 | 说明 | 示例 |
|--------|------|------|
| [ ] 类级注解 | `@Document`, `@Id`, `@Field` | `@Document(collection = "Mall")` |
| [ ] 字段命名 | PascalCase → camelCase | `ID` → `id`, `Name` → `name` |
| [ ] 字段映射 | 使用`@Field`保持数据库字段名 | `@Field("ENName")` |
| [ ] 类型映射 | nullable用包装类 | `long?` → `Long` |
| [ ] Getter/Setter | 布尔型用`is`前缀 | `isIsHaveShop()` |
| [ ] 构造函数 | 保留初始化逻辑 | 默认值设置 |
| [ ] 内部类 | 嵌套类独立转换 | `Floor`, `Loc`等 |
| [ ] 文档注释 | `///` → `/** */` | 类和字段注释 |
| [ ] 序列化 | 实现`Serializable`（可选） | `implements Serializable` |
| [ ] 删除废弃代码 | 移除注释掉的属性 | `// public bool ...` |

---

## 7. 数据层通用转换规则

### 7.1 数据库适配

本方案以MongoDB为例，其他数据库（MySQL、PostgreSQL等）可参照类似模式：

#### MongoDB实体映射模板

```csharp
// 原.NET实体
[BsonCollection("{collectionName}")]
public class {EntityName} : BaseEntity
{
    [BsonId]
    public long ID { get; set; }

    [BsonElement("{fieldName}")]
    public string {PropertyName} { get; set; }
}
```

```java
// Java实体（详细转换规则见第6节POJO转换规范）
@Document(collection = "{collectionName}")
public class {EntityName} extends BaseEntity {

    @Id
    private Long id;

    @Field("{fieldName}")
    private String {propertyName};

    // Getters and Setters
}
```

### 7.2 Repository模式转换

| .NET仓储模式 | Java Repository模式 | 说明 |
|-------------|-------------------|------|
| `repositoryContainer.Resolve<T>()` | `@Autowired` 注入 | 依赖注入 |
| `repo.Get(id)` | `repo.findById(id)` | 根据ID查询 |
| `repo.GetList(predicate)` | `repo.findAll(query)` | 条件查询列表 |
| LINQ Lambda查询 | `Query + Criteria` | 查询构建 |
| `repo.Insert(entity)` | `repo.save(entity)` | 插入数据 |
| `repo.Update(entity)` | `repo.save(entity)` | 更新数据 |
| 字段投影 | `query.fields().include()` | 字段选择控制 |

### 6.3 自定义Repository模板

```java
@Repository
public class {EntityName}Repository extends BaseRepository<{EntityName}, Long> {

    private static final List<String> INCLUDE_FIELDS = List.of(
        // 根据实际需求添加字段
    );

    /**
     * 根据ID获取实体
     */
    public {EntityName} get(Long id) {
        Criteria criteria = Criteria.where("id").is(id);
        Query query = new Query(criteria);
        return super.get(query, INCLUDE_FIELDS);
    }

    /**
     * 条件查询列表
     */
    public List<{EntityName}> getList(Query query) {
        return super.getList(query, INCLUDE_FIELDS);
    }

    /**
     * 自定义业务查询
     */
    public List<{EntityName}> findBy{Condition}(Object condition) {
        Criteria criteria = Criteria.where("{field}").is(condition);
        Query query = new Query(criteria);
        return super.getList(query, INCLUDE_FIELDS);
    }
}
```

---

## 8. 设计模式转换规则

### 7.1 静态工厂模式 → Spring Bean工厂

**C#静态工厂**：
```csharp
public class {ProviderFactory}
{
    private static Dictionary<string, I{Provider}> _providers;

    public static I{Provider} GetProvider(string name)
    {
        return _providers[name.ToLower()];
    }

    public static void RegisterProvider(string name, I{Provider} provider)
    {
        _providers[name.ToLower()] = provider;
    }
}
```

**Java Spring Bean工厂**：
```java
@Component
public class {ProviderFactory} {

    private final Map<String, I{Provider}> providers;

    @Autowired
    public {ProviderFactory}(List<I{Provider}> providerList) {
        this.providers = providerList.stream()
            .collect(Collectors.toMap(
                provider -> provider.getProviderName().toLowerCase(),
                Function.identity()
            ));
    }

    public I{Provider} getProvider(String name) {
        I{Provider} provider = providers.get(name.toLowerCase());
        if (provider == null) {
            throw new IllegalArgumentException(
                "未找到提供者: " + name + ". 可用提供者: " + providers.keySet());
        }
        return provider;
    }

    public Set<String> getAvailableProviders() {
        return providers.keySet();
    }
}
```

### 7.2 配置热加载 → @ConfigurationProperties

**C#配置**：
```csharp
public class {Configuration}
{
    private readonly IConfiguration _configuration;

    public {ProviderConfigs} Get{Provider}Configs()
    {
        var section = _configuration.GetSection("{Provider}");
        return new {ProviderConfigs} { ... };
    }
}
```

**Java Spring Boot配置**：
```java
@Configuration
@EnableConfigurationProperties({ProviderProperties}.class)
public class {ProviderConfiguration} {

    @Bean
    public {ProviderConfigs} {provider}Configs({ProviderProperties} properties) {
        return properties.toProviderConfigs();
    }
}

@ConfigurationProperties(prefix = "{provider}")
@Component
public class {ProviderProperties} {

    private String defaultProvider = "{default}";

    private Map<String, ProviderConfig> providers = new HashMap<>();

    public {ProviderConfigs} toProviderConfigs() {
        {ProviderConfigs} configs = new {ProviderConfigs}();
        configs.setDefaultProvider(defaultProvider);
        Map<String, {ProviderConfig}> providerMap = new HashMap<>();

        for (Map.Entry<String, ProviderConfig> entry : providers.entrySet()) {
            providerMap.put(entry.getKey(), entry.getValue().toConfig());
        }

        configs.setProviders(providerMap);
        return configs;
    }

    // Getters and Setters
    public static class ProviderConfig {
        private Boolean enabled = true;
        private String baseUrl;
        // 其他配置属性...

        public {ProviderConfig} toConfig() {
            {ProviderConfig} config = new {ProviderConfig}();
            // 转换逻辑...
            return config;
        }
    }
}
```

### 7.3 策略模式 → 接口实现 + Spring自动注入

**通用模式**：
```java
// 1. 定义策略接口
public interface I{Strategy} {
    String getStrategyName();
    Result execute(Context context);
}

// 2. 实现具体策略
@Component
public class {StrategyA} implements I{Strategy} {
    @Override
    public String getStrategyName() {
        return "strategyA";
    }

    @Override
    public Result execute(Context context) {
        // 具体实现
    }
}

// 3. 工厂类（参考7.1）
@Component
public class {StrategyFactory} {
    private final Map<String, I{Strategy}> strategies;

    @Autowired
    public {StrategyFactory}(List<I{Strategy}> strategyList) {
        this.strategies = strategyList.stream()
            .collect(Collectors.toMap(
                I{Strategy}::getStrategyName,
                Function.identity()
            ));
    }

    public I{Strategy} getStrategy(String name) {
        return strategies.get(name.toLowerCase());
    }
}
```

---

## 9. 服务架构转换模板

### 8.1 控制器层转换模板

```csharp
// 原.NET控制器
[ApiController]
[Route("{moduleName}")]
public class {Module}Controller : BaseApiController
{
    [HttpPost("{actionName}")]
    public async Task<{Response}> {Action}Async([FromBody] {Request} request)
    {
        // 业务逻辑
        var result = await service.{Action}Async(request);
        return result;
    }
}
```

```java
// 目标Java控制器
@RestController
@RequestMapping("{moduleName}")
@Api(tags = "{moduleDesc}接口")
public class {Module}Controller {

    @Autowired
    private {Module}Service {module}Service;

    @PostMapping("{actionName}")
    @ApiOperation(value = "{actionDesc}")
    public {Response} {action}(@RequestBody {Request} request) {
        return {module}Service.{action}(request);
    }
}
```

### 8.2 服务层转换模板

```java
// 1. 服务接口
public interface {Module}Service {
    {Response} {action}({Request} request);
}

// 2. 服务实现
@Service
public class {Module}ServiceImpl implements {Module}Service {

    @Autowired
    private {Entity}Repository {entity}Repository;

    @Override
    public {Response} {action}({Request} request) {
        // 业务逻辑
        {Entity} entity = {entity}Repository.get(request.getId());
        if (entity == null) {
            return createErrorResponse("未找到数据");
        }

        {Result} result = processEntity(entity);
        return createSuccessResponse(result);
    }
}
```

---

## 10. 配置管理转换规则

### 9.1 配置文件转换

**appsettings.json → application.yml**

```json
// 原配置
{
  "ConnectionStrings": {
    "MongoDb": "mongodb://localhost:27017/{database}"
  },
  "{Feature}": {
    "Enabled": true,
    "Config": { ... }
  }
}
```

```yaml
# 目标配置
spring:
  data:
    mongodb:
      uri: mongodb://localhost:27017/{database}

{feature}:
  enabled: true
  config: { ... }
```

### 9.2 配置类转换

```csharp
// C#配置绑定
public class {Config}
{
    public bool Enabled { get; set; }
    public {NestedConfig} Config { get; set; }
}
```

```java
// Java配置类
@ConfigurationProperties(prefix = "{configPrefix}")
@Component
public class {Config} {
    private Boolean enabled;
    private {NestedConfig} config;

    // Getters and Setters
}
```

### 9.3 MongoDB配置模板

```yaml
# application.yml
spring:
  data:
    mongodb:
      uri: mongodb://localhost:27017/{MongoDatabase}
      # 或分别配置
      # host: localhost
      # port: 27017
      # database: {MongoDatabase}
```

```java
@Configuration
public class MongoConfig {

    @Bean
    public MongoTemplate mongoTemplate(MongoDatabaseFactory databaseFactory) {
        return new MongoTemplate(databaseFactory);
    }

    @Bean
    public MongoCustomConversions mongoCustomConversions() {
        List<Converter<?, ?>> converters = new ArrayList<>();
        // 添加自定义转换器
        return new MongoCustomConversions(converters);
    }
}
```

---

## 11. 项目清单模板

### 10.1 模块识别清单

在使用本方案前，需要识别原项目包含的业务模块。请创建如下清单：

| 模块 | 控制器 | API端点 | 功能说明 | 复杂度 | 优先级 | 依赖 |
|------|--------|----------|----------|--------|--------|------|
| **{ModuleName}** | {Controller} | {Endpoint} | {Description} | {High/Medium/Low} | {P0/P1/P2} | {Dependencies} |

**说明**：
- **优先级定义**：P0（核心功能）、P1（重要功能）、P2（辅助功能）
- **复杂度定义**：High（多厂商、复杂逻辑）、Medium（常规CRUD）、Low（简单查询）
- **依赖**：数据库、外部服务、其他模块等

### 10.2 复杂模块专项方案

对于复杂度标记为**High**的模块，需要制定专项转换方案：

#### 专项方案模板

```markdown
## {ModuleName} 专项转换方案

### 业务场景
{描述该模块的业务场景和用途}

### 架构设计
- **设计模式**: {工厂模式 + 策略模式等}
- **外部依赖**: {外部API、第三方服务等}
- **配置管理**: {多配置、动态加载等}

### 原C#项目文件清单
| 文件路径 | 说明 | 行数 |
|----------|------|------|
| `{Path}` | {Description} | {Lines} |

### 转换要点
1. **设计模式适配**: {如何将C#设计模式转换为Java Spring模式}
2. **依赖注入方式**: {静态工厂→Spring Bean等}
3. **配置管理**: {@ConfigurationProperties等}
4. **HTTP客户端**: {HttpClient→RestTemplate等}
5. **异步处理**: {async/await→CompletableFuture等}
```

---

## 12. 实施通用步骤

### 11.1 阶段1: 准备阶段

**目标**：完成环境搭建和项目分析

**任务清单**：
- [ ] 环境搭建（Java {JavaVersion}, Maven, IDE）
- [ ] 原项目依赖分析
- [ ] 业务模块识别（使用10.1模板）
- [ ] 复杂模块识别并制定专项方案（使用10.2模板）
- [ ] 目标项目结构设计
- [ ] 变量定义（使用第2节模板）

### 11.2 阶段2: 基础框架搭建

**目标**：创建Java项目骨架

**任务清单**：
- [ ] 创建Maven多模块项目结构（使用3.2模板）
- [ ] 配置Spring Boot基础框架
- [ ] 配置Maven BOM（使用4.2模板）
- [ ] 实现基础工具类（如RequestModel、ResponseModel）
- [ ] 配置日志系统
- [ ] 配置数据库连接（使用9.3模板）

### 11.3 阶段3: 契约层转换

**目标**：转换所有请求/响应模型

**任务清单**：
- [ ] 转换基础模型（RequestModel、ResponseModel）
- [ ] 转换各模块的请求对象
- [ ] 转换各模块的响应对象
- [ ] 配置JSON序列化
- [ ] 添加参数校验注解
- [ ] 验证API契约兼容性

### 11.4 阶段4: 数据层转换

**目标**：实现数据访问层

**任务清单**：
- [ ] 创建数据库实体类（使用6.1模板）
- [ ] 创建自定义BaseRepository
- [ ] 创建各模块Repository（使用6.3模板）
- [ ] 配置数据源和连接池
- [ ] 验证数据访问功能

### 11.5 阶段5: 业务层转换

**目标**：迁移核心业务逻辑

**任务清单**：
- [ ] 转换服务接口
- [ ] 转换服务实现类（使用8.2模板）
- [ ] 处理设计模式转换（使用第7节规则）
- [ ] 处理异步操作转换（使用5.4规则）
- [ ] 添加异常处理机制
- [ ] 验证业务逻辑功能

### 11.6 阶段6: Web层转换

**目标**：实现REST API接口

**任务清单**：
- [ ] 创建Spring MVC控制器（使用8.1模板）
- [ ] 配置路由和请求映射
- [ ] 实现参数验证和绑定
- [ ] 添加API文档注解
- [ ] 验证API接口功能

### 11.7 阶段7: 集成和测试

**目标**：确保系统稳定运行

**任务清单**：
- [ ] 模块间集成测试
- [ ] API功能测试
- [ ] 性能测试
- [ ] 安全测试
- [ ] 兼容性测试

### 11.8 阶段8: 部署和优化

**目标**：完成生产环境部署

**任务清单**：
- [ ] Docker镜像构建
- [ ] 部署环境配置
- [ ] 监控和日志配置
- [ ] 性能优化
- [ ] 文档完善

---

## 13. 验证清单模板

### 12.1 文件完整性检查

- [ ] 所有C#控制器文件都有对应的Java控制器
- [ ] 所有API端点都已转换
- [ ] 所有契约模型都已转换
- [ ] 所有服务类都已转换
- [ ] 所有Repository都已创建

### 12.2 模块功能检查

针对每个业务模块：

| 模块 | API端点 | 功能验证 | 状态 |
|------|---------|----------|------|
| {ModuleName} | {Endpoint1} | [ ] 功能正常 | ⬜ |
| {ModuleName} | {Endpoint2} | [ ] 功能正常 | ⬜ |

### 12.3 架构转换检查

- [ ] 设计模式正确转换
- [ ] 依赖注入正确配置
- [ ] 配置管理正确实现
- [ ] 异步处理正确转换
- [ ] 数据访问正确实现

### 12.4 整体项目检查

- [ ] 所有模块文件已转换
- [ ] 没有遗漏的API端点
- [ ] 没有遗漏的业务逻辑
- [ ] 配置文件完整
- [ ] 单元测试通过
- [ ] 集成测试通过

---

## 14. 如何应用此方案

### 14.1 应用步骤

1. **变量定义**：
   - 使用第2节模板，定义项目特定变量
   - 替换文档中所有占位符

2. **项目分析**：
   - 使用11.1模板识别业务模块
   - 使用11.2模板制定复杂模块专项方案

3. **执行转换**：
   - 按照第12节的通用步骤执行
   - 参考对应的模板和规则
   - **POJO转换**：遵循第6节POJO转换规范

4. **验证结果**：
   - 使用第13节的验证清单
   - 确保所有检查项完成

### 14.2 自定义适配

**如果项目使用不同数据库**：
- 参考第7节数据层转换规则
- 替换MongoDB相关内容为目标数据库的方案

**如果项目有特殊需求**：
- 保留核心转换规则
- 添加项目特定的扩展章节

**如果项目规模较小**：
- 可以简化模块结构
- 但仍需遵循核心转换规则（包括POJO转换规范）

### 14.3 版本选择建议

**Spring Boot版本选择**：
- 推荐使用LTS版本（如3.4.x）
- 确保与Java版本兼容
- 参考官方兼容性矩阵

**Java版本选择**：
- Java 17 LTS（推荐）
- Java 21 LTS（更佳性能，但生态可能不成熟）

**依赖版本选择**：
- 优先使用Spring Boot BOM管理的版本
- 必要时覆盖特定依赖版本

---

## 15. 常见问题和解决方案

### 14.1 类型转换问题

| 问题 | C#类型 | Java类型 | 解决方案 |
|------|--------|----------|---------|
| 日期时间 | DateTime | LocalDateTime | 使用Jackson序列化配置 |
| 空引用 | null | null | 统一使用Objects.equals() |
| 集合初始化 | new List { ... } | List.of() | Java 9+ |

### 14.2 性能优化建议

- 使用`CompletableFuture`实现异步
- 合理使用缓存（@Cacheable）
- 优化数据库查询（字段投影）
- 使用连接池管理数据库连接

### 14.3 安全建议

- 启用参数校验（@Valid, @NotNull）
- 敏感配置加密
- API认证授权
- 防止SQL注入/NOSQL注入

---

## 16. 附录

### 15.1 完整项目结构示例

```
{TargetProjectName}/
├── pom.xml
├── {TargetProjectName}-contract/
│   ├── pom.xml
│   └── src/main/java/{PackageName}/contract/
│       ├── base/
│       │   ├── RequestModel.java
│       │   └── ResponseModel.java
│       └── {module}/
│           ├── {Action}Request.java
│           └── {Action}Response.java
├── {TargetProjectName}-core/
│   ├── pom.xml
│   └── src/main/java/{PackageName}/core/
│       ├── service/
│       │   ├── {Module}Service.java
│       │   └── impl/
│       │       └── {Module}ServiceImpl.java
│       ├── repository/
│       │   ├── mongo/
│       │   │   ├── BaseRepository.java
│       │   │   └── {Entity}Repository.java
│       │   └── redis/
│       │       └── CacheService.java
│       └── config/
│           └── {Module}Configuration.java
├── {TargetProjectName}-host/
│   ├── pom.xml
│   └── src/main/java/{PackageName}/host/
│       ├── controller/
│       │   └── {Module}Controller.java
│       └── application.yml
├── {TargetProjectName}-pojo/
│   ├── pom.xml
│   └── src/main/java/{PackageName}/pojo/
│       └── {Entity}.java
└── {TargetProjectName}-common/
    ├── pom.xml
    └── src/main/java/{PackageName}/common/
        ├── util/
        └── constant/
```

### 15.2 基础模型模板

**RequestModel.java**：
```java
package {PackageName}.contract.base;

import java.io.Serializable;

/**
 * 请求模型基类
 */
public class RequestModel implements Serializable {

    private static final long serialVersionUID = 1L;

    // 可添加通用字段，如：timestamp、sign等
}
```

**ResponseModel.java**：
```java
package {PackageName}.contract.base;

import java.io.Serializable;

/**
 * 响应模型基类
 */
public class ResponseModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 响应码：1-成功，0-失败
     */
    private Integer code;

    /**
     * 响应消息
     */
    private String message;

    // Getters and Setters
    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}
```

### 15.3 BaseController模板

```java
package {PackageName}.host.controller;

import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;

/**
 * 基础控制器
 */
@RestControllerAdvice
public class BaseController {

    /**
     * 全局异常处理
     */
    @ExceptionHandler(Exception.class)
    public ResponseModel handleException(Exception e) {
        ResponseModel response = new ResponseModel();
        response.setCode(0);
        response.setMessage("系统异常: " + e.getMessage());
        return response;
    }
}
```

---

**版本**: 1.0
**更新日期**: 2026-01-20
**适用框架**: ASP.NET Core 6 → Spring Boot 3
**维护**: 部门技术团队


