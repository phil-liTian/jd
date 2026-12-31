# .NET Project Type to Java Module Type Mapping

本文档定义了 .NET 项目类型到 Java 模块类型的映射规则，用于项目初始化时的模块类型识别。

## 核心原则

1. **模板驱动初始化**: 基于 @mc-demo/ 模板项目进行初始化
2. **一对一映射**: 每个 .NET 项目对应一个 Java 模块
3. **统一风格**: 相同类型的模块使用相同的模板配置
4. **可扩展性**: 支持自定义模块类型扩展

## .NET 项目类型识别

### 识别方法

通过分析 `.csproj` 文件确定项目类型：

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <!-- Web API 项目 -->
</Project>

<Project Sdk="Microsoft.NET.Sdk">
  <!-- 类库项目 -->
</Project>
```

```xml
<OutputType>Exe</OutputType>
<!-- 控制台应用 -->

<OutputType>Library</OutputType>
<!-- 类库 -->

<OutputType>WinExe</OutputType>
<!-- Windows 应用 -->
```

### .NET 项目类型分类

| .NET 项目类型特征 | Sdk | OutputType | 说明 |
|-----------------|-----|------------|------|
| Web API | `Microsoft.NET.Sdk.Web` | `Exe` | 外部 Web API |
| Console App | `Microsoft.NET.Sdk` | `Exe` | 控制台应用（后台任务） |
| Class Library | `Microsoft.NET.Sdk` | `Library` | 类库 |

## Java 模块类型定义

基于 @mc-demo/ 的标准模块类型：

### 1. API Contract 模块 (`*-api-contract`)

**用途**: API 契约定义模块，包含 DTO、请求/响应模型

**模板来源**: `mc-demo-api-contract`

**适用场景**:
- .NET 项目包含 API 契约接口
- 包含 ContractModel、DTO 命名空间
- 包含 *Param、*Request、*Response 类

**标准依赖**:
```xml
<dependencies>
  <dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-validation</artifactId>
  </dependency>
  <dependency>
    <groupId>io.swagger.core.v3</groupId>
    <artifactId>swagger-models</artifactId>
  </dependency>
  <dependency>
    <groupId>com.github.xiaoymin</groupId>
    <artifactId>knife4j-openapi3-jakarta-spring-boot-starter</artifactId>
  </dependency>
</dependencies>
```

**包结构**:
```
com.{GroupName}.{BasePackage}.api.contract
├── dto/          # 数据传输对象
├── request/      # 请求对象
└── response/     # 响应对象
```

---

### 2. API Core 模块 (`*-api-core`)

**用途**: 核心业务逻辑模块，供 api-host 使用

**模板来源**: `mc-demo-api-core`

**适用场景**:
- .NET 项目包含核心服务逻辑
- 包含 Repository、Service 实现
- 依赖 Contract 模块

**标准依赖**:
```xml
<dependencies>
  <!-- 内部依赖 -->
  <dependency>
    <groupId>com.{GroupName}</groupId>
    <artifactId>{project-name}-common</artifactId>
  </dependency>
  <dependency>
    <groupId>com.{GroupName}</groupId>
    <artifactId>{project-name}-pojo</artifactId>
  </dependency>
  <dependency>
    <groupId>com.{GroupName}</groupId>
    <artifactId>{project-name}-api-contract</artifactId>
  </dependency>

  <!-- 数据访问 -->
  <dependency>
    <groupId>com.baomidou</groupId>
    <artifactId>mybatis-plus-spring-boot3-starter</artifactId>
  </dependency>
  <dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-data-mongodb</artifactId>
  </dependency>
  <dependency>
    <groupId>com.jd.mallcoo</groupId>
    <artifactId>mc-mongodb-repository</artifactId>
  </dependency>

  <!-- 工具类 -->
  <dependency>
    <groupId>org.mapstruct</groupId>
    <artifactId>mapstruct</artifactId>
  </dependency>
  <dependency>
    <groupId>com.alibaba</groupId>
    <artifactId>fastjson</artifactId>
  </dependency>
  <dependency>
    <groupId>com.github.lianjiatech</groupId>
    <artifactId>retrofit-spring-boot-starter</artifactId>
  </dependency>
</dependencies>
```

**包结构**:
```
com.{GroupName}.{BasePackage}.api.core
├── repository/    # 仓储实现
├── service/      # 服务接口和实现
└── impl/         # 服务实现类
```

---

### 3. API Host 模块 (`*-api-host`)

**用途**: 外网 API 应用入口，可部署为独立服务

**模板来源**: `mc-demo-api-host`

**适用场景**:
- .NET Web API 项目
- 包含 `[ApiController]` 特性
- 包含 Controllers

**标准依赖**:
```xml
<dependencies>
  <!-- 内部依赖 -->
  <dependency>
    <groupId>com.{GroupName}</groupId>
    <artifactId>{project-name}-api-contract</artifactId>
  </dependency>
  <dependency>
    <groupId>com.{GroupName}</groupId>
    <artifactId>{project-name}-api-core</artifactId>
  </dependency>
  <dependency>
    <groupId>com.{GroupName}</groupId>
    <artifactId>{project-name}-common</artifactId>
  </dependency>

  <!-- Web 框架 -->
  <dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-web</artifactId>
  </dependency>
  <dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-aop</artifactId>
  </dependency>

  <!-- 日志 -->
  <dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-log4j2</artifactId>
  </dependency>
  <dependency>
    <groupId>com.lmax</groupId>
    <artifactId>disruptor</artifactId>
  </dependency>

  <!-- 监控 -->
  <dependency>
    <groupId>io.micrometer</groupId>
    <artifactId>micrometer-registry-prometheus</artifactId>
  </dependency>
  <dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-actuator</artifactId>
  </dependency>

  <!-- API 文档 -->
  <dependency>
    <groupId>com.github.xiaoymin</groupId>
    <artifactId>knife4j-openapi3-jakarta-spring-boot-starter</artifactId>
  </dependency>
</dependencies>
```

**构建配置**:
```xml
<profiles>
  <profile>
    <id>dev</id>
    <activation><activeByDefault>true</activeByDefault></activation>
  </profile>
  <profile><id>test</id></profile>
  <profile><id>simulation</id></profile>
  <profile><id>product</id></profile>
</profiles>

<build>
  <plugins>
    <plugin>
      <groupId>org.springframework.boot</groupId>
      <artifactId>spring-boot-maven-plugin</artifactId>
    </plugin>
    <plugin>
      <groupId>org.apache.maven.plugins</groupId>
      <artifactId>maven-deploy-plugin</artifactId>
      <configuration><skip>true</skip></configuration>
    </plugin>
  </plugins>
</build>
```

**包结构**:
```
com.{GroupName}.{BasePackage}.api.host
├── Application.java    # Spring Boot 启动类
└── controller/        # 控制器
```

---

### 4. MP Contract 模块 (`*-mp-contract`)

**用途**: 后台管理契约模块，供 mp-host 使用

**模板来源**: `mc-demo-mp-contract`

**适用场景**:
- 后台管理 API 契约
- 包含后台管理相关的 DTO、请求/响应模型

**标准依赖**: 与 API Contract 相同

---

### 5. MP Core 模块 (`*-mp-core`)

**用途**: 后台管理核心逻辑模块，供 mp-host 使用

**模板来源**: `mc-demo-mp-core`

**适用场景**:
- 后台管理服务逻辑
- 依赖 MP Contract 模块

**标准依赖**: 与 API Core 相同

---

### 6. MP Host 模块 (`*-mp-host`)

**用途**: 后台管理 API 应用入口

**模板来源**: `mc-demo-mp-host`

**适用场景**:
- .NET 后台管理 Web API 项目
- 包含后台管理相关的 Controllers

**标准依赖**:
```xml
<dependencies>
  <!-- 内部依赖 -->
  <dependency>
    <groupId>com.{GroupName}</groupId>
    <artifactId>{project-name}-mp-contract</artifactId>
  </dependency>
  <dependency>
    <groupId>com.{GroupName}</groupId>
    <artifactId>{project-name}-mp-core</artifactId>
  </dependency>

  <!-- 后台用户认证 -->
  <dependency>
    <groupId>com.jd.mallcoo</groupId>
    <artifactId>mc-mpuser-auth-filter</artifactId>
  </dependency>

  <!-- 其他依赖与 api-host 相同 -->
</dependencies>
```

---

### 7. Service Contract 模块 (`*-service-contract`)

**用途**: 内网服务契约模块，供 service-host 使用

**模板来源**: `mc-demo-service-contract`

**适用场景**:
- 内部服务契约接口
- 不对外暴露的 API 契约

**标准依赖**: 与 API Contract 相同

---

### 8. Service Core 模块 (`*-service-core`)

**用途**: 内网服务核心逻辑模块，供 service-host 使用

**模板来源**: `mc-demo-service-core`

**适用场景**:
- 内部服务业务逻辑
- 依赖 Service Contract 模块

**标准依赖**: 与 API Core 相同

---

### 9. Service Host 模块 (`*-service-host`)

**用途**: 内网服务应用入口

**模板来源**: `mc-demo-service-host`

**适用场景**:
- 内网服务 Web API 项目
- 不对外开放的 Controllers

**标准依赖**: 与 API Host 类似，但不包含外部认证相关依赖

---

### 10. Common 模块 (`*-common`)

**用途**: 通用工具类和基础配置模块

**模板来源**: `mc-demo-common`

**适用场景**:
- .NET 工具类库
- 基础配置、常量定义
- 不包含业务逻辑

**标准依赖**:
```xml
<dependencies>
  <dependency>
    <groupId>com.jd.mallcoo</groupId>
    <artifactId>mc-common-entity</artifactId>
  </dependency>
  <dependency>
    <groupId>org.springframework</groupId>
    <artifactId>spring-core</artifactId>
  </dependency>
  <dependency>
    <groupId>cn.hutool</groupId>
    <artifactId>hutool-all</artifactId>
  </dependency>
  <dependency>
    <groupId>com.fasterxml.jackson.datatype</groupId>
    <artifactId>jackson-datatype-jsr310</artifactId>
  </dependency>
  <dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-log4j2</artifactId>
  </dependency>
</dependencies>
```

---

### 11. POJO 模块 (`*-pojo`)

**用途**: 实体类模块

**模板来源**: `mc-demo-pojo`

**适用场景**:
- .NET 项目包含 Entity 类
- 包含 `[BsonId]`、`[BsonElement]` 特性
- 数据模型定义

**标准依赖**:
```xml
<dependencies>
  <dependency>
    <groupId>com.{GroupName}</groupId>
    <artifactId>{project-name}-common</artifactId>
  </dependency>
  <dependency>
    <groupId>com.baomidou</groupId>
    <artifactId>mybatis-plus-spring-boot3-starter</artifactId>
  </dependency>
  <dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-data-mongodb</artifactId>
  </dependency>
  <dependency>
    <groupId>com.jd.mallcoo</groupId>
    <artifactId>mc-mongodb-repository</artifactId>
  </dependency>
</dependencies>
```

**包结构**:
```
com.{GroupName}.{BasePackage}.pojo
├── mongo/       # MongoDB 实体
└── model/      # MyBatis 模型
```

---

### 12. Task Core 模块 (`*-task-core`)

**用途**: 定时任务核心逻辑模块

**模板来源**: `mc-demo-task-core`

**适用场景**:
- .NET 后台任务服务
- Console App 项目
- 包含定时任务逻辑

**标准依赖**:
```xml
<dependencies>
  <!-- 内部依赖 -->
  <dependency>
    <groupId>com.{GroupName}</groupId>
    <artifactId>{project-name}-common</artifactId>
  </dependency>
  <dependency>
    <groupId>com.{GroupName}</groupId>
    <artifactId>{project-name}-pojo</artifactId>
  </dependency>

  <!-- 数据访问 -->
  <dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-data-mongodb</artifactId>
  </dependency>
  <dependency>
    <groupId>com.baomidou</groupId>
    <artifactId>mybatis-plus-spring-boot3-starter</artifactId>
  </dependency>

  <!-- 定时任务 -->
  <dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-quartz</artifactId>
  </dependency>
</dependencies>
```

---

### 13. Task Host 模块 (`*-task-host`)

**用途**: 定时任务应用入口

**模板来源**: `mc-demo-task-host`

**适用场景**:
- .NET Console App（定时任务）
- 后台任务调度应用

**标准依赖**: 与 Task Core 相同，加上 Web 框架依赖

**构建配置**: 与 API Host 类似

---

## .NET 项目类型 → Java 模块类型映射表

| .NET 项目特征 | .NET 项目类型 | Java 模块类型 | 模板来源 |
|-------------|--------------|--------------|----------|
| Sdk="Microsoft.NET.Sdk.Web" + Controllers 命名空间 | Web API (外网) | api-host | mc-demo-api-host |
| Sdk="Microsoft.NET.Sdk.Web" + 后台管理 Controllers | Web API (后台) | mp-host | mc-demo-mp-host |
| Sdk="Microsoft.NET.Sdk.Web" + 内网 Controllers | Web API (内网) | service-host | mc-demo-service-host |
| Sdk="Microsoft.NET.Sdk" + OutputType="Exe" | Console App (定时任务) | task-host | mc-demo-task-host |
| Sdk="Microsoft.NET.Sdk" + ContractModel 命名空间 | Class Library (API 契约) | api-contract | mc-demo-api-contract |
| Sdk="Microsoft.NET.Sdk" + 后台管理 ContractModel | Class Library (后台契约) | mp-contract | mc-demo-mp-contract |
| Sdk="Microsoft.NET.Sdk" + 内网 ContractModel | Class Library (内网契约) | service-contract | mc-demo-service-contract |
| Sdk="Microsoft.NET.Sdk" + Service 命名空间 | Class Library (服务逻辑) | api-core | mc-demo-api-core |
| Sdk="Microsoft.NET.Sdk" + 后台管理 Service | Class Library (后台服务) | mp-core | mc-demo-mp-core |
| Sdk="Microsoft.NET.Sdk" + 内网 Service | Class Library (内网服务) | service-core | mc-demo-service-core |
| Sdk="Microsoft.NET.Sdk" + Entity 命名空间 | Class Library (实体) | pojo | mc-demo-pojo |
| Sdk="Microsoft.NET.Sdk" + Util 命名空间 | Class Library (工具类) | common | mc-demo-common |
| Sdk="Microsoft.NET.Sdk" + 任务逻辑 | Class Library (任务逻辑) | task-core | mc-demo-task-core |

## 项目初始化决策树

```
开始
  ↓
检查 .csproj 文件
  ↓
Sdk="Microsoft.NET.Sdk.Web"?
  ├─ 是 → 检查 Controllers 命名空间
  │       ├─ 外网 API → api-host
  │       ├─ 后台管理 API → mp-host
  │       └─ 内网 API → service-host
  │
  └─ 否 → Sdk="Microsoft.NET.Sdk"
          ↓
          OutputType="Exe"?
          ├─ 是 → task-host (定时任务应用)
          └─ 否 → 检查命名空间
                  ├─ ContractModel → 根据上下文选择 api-contract/mp-contract/service-contract
                  ├─ Entity → pojo
                  ├─ Service → 根据上下文选择 api-core/mp-core/service-core/task-core
                  └─ Util/Helper → common
```

## 初始化流程

### 步骤 1: 分析 .NET 项目结构

```bash
# 扫描所有 .csproj 文件
find . -name "*.csproj"

# 分析每个项目的类型
for csproj in $(find . -name "*.csproj"); do
  echo "=== $csproj ==="
  grep -E "(Sdk|OutputType)" "$csproj"
  grep -E "(namespace|ContractModel|Entity|Service|Controllers)" $(dirname "$csproj")/*.cs | head -n 5
done
```

### 步骤 2: 确定 Java 模块类型

根据上述映射表，确定每个 .NET 项目对应的 Java 模块类型。

### 步骤 3: 应用模板创建模块

```bash
# 为每个模块创建目录和文件
for module in {module-list}; do
  mkdir -p $module/src/main/java/com/{GroupName}/{BasePackage}/
  mkdir -p $module/src/main/resources
  mkdir -p $module/src/test/java
done
```

### 步骤 4: 生成 POM 文件

根据模块类型，使用对应的模板生成 POM 文件。

### 步骤 5: 配置父 POM

更新父 POM 文件，添加所有模块声明。

## 自定义扩展

如果 mc-demo 模板不足以满足需求，可以：

1. **创建自定义模块类型**: 在 references/ 目录下创建新的模块类型规范
2. **扩展映射表**: 在本文档中添加新的映射规则
3. **自定义模板**: 在 templates/ 目录下创建自定义模板

## 注意事项

1. **模块类型一致性**: 相同功能的模块应使用相同的模块类型
2. **依赖顺序**: Host 模块依赖 Core 模块，Core 模块依赖 Contract/POJO 模块
3. **命名规范**: 模块命名应统一使用小写 + 连字符（kebab-case）
4. **模板更新**: 如果 mc-demo 模板更新，需要同步更新本文档
