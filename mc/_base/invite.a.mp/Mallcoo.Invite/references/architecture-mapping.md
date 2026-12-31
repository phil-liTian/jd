# 项目结构映射规则

## 使用指南

### 已存在Java项目的情况
如果Java项目结构已存在，**跳过阶段2和阶段3**，直接：
1. 执行本规范的分析功能（第3-5节）
2. 更新模块映射关系
3. 进入阶段4：依赖分析与迁移计划制定

### 新建Java项目的情况
如果Java项目不存在，按照完整规范执行：
1. 分析.NET项目结构（第2节）
2. 创建Java项目结构（第6-8节）
3. 配置Maven模块（第9-11节）

## 原 .NET 6 项目实际结构 (netcoresource)

```
Mc.MallCard/
├── MallCard.Api/ (API 层)
│   ├── Mc.MallCard.Api/ (核心API服务 - ASP.NET Core Web API)
│   ├── Mc.MallCard.NonStandard.Api/ (非标准API服务 - ASP.NET Core Web API)
│   └── Mc.MallCard.Api.Tests/ (API测试)
├── MallCard.Service/ (业务服务层)
│   ├── Mallcoo.MVip.Service/ (MVip业务服务实现)
│   ├── Mallcoo.MVip.InterfaceAdapter/ (接口适配器)
│   └── Mallcoo.MVip.InterfaceHttp/ (HTTP接口)
├── MallCard.Repository/ (数据访问层)
│   └── Mc.MallCard.Repository/ (MongoDB仓储实现)
├── MallCard.Shared/ (共享库)
│   ├── Mallcoo.MVip.InterfaceHttpEntity/ (HTTP实体)
│   ├── Mc.MVip.Contract/ (契约/接口定义)
│   ├── Mc.MVip.Code/ (代码层)
│   ├── Mc.MVip.Util/ (工具类)
│   ├── Mc.MVip.Abstract/ (抽象类)
│   ├── Mallcoo.MVip.ExtendHelper/ (扩展助手)
│   └── Mallcoo.MVip.InterfaceHttpOtherEntity/ (其他HTTP实体)
├── MallCard.Util/ (工具库)
│   ├── Mc.MVip.Util/ (工具类)
│   ├── Mc.MVip.Abstract/ (抽象类)
│   └── Mallcoo.MVip.ExtendHelper/ (扩展助手)
├── MallCard.Client/ (客户端)
│   ├── Mc.MallCardHelper/ (客户端辅助工具)
│   └── Mc.MallCardHelper.NonStandard/ (非标准客户端辅助工具)
├── HttpService/ (HTTP服务独立模块)
│   ├── Mallcoo.HttpService.Api/ (HTTP服务API)
│   ├── Mallcoo.HttpService.Service/ (HTTP服务实现)
│   ├── Mallcoo.HttpService.Repository/ (HTTP服务仓储)
│   ├── Mallcoo.HttpService.Entity/ (HTTP服务实体)
│   ├── Mallcoo.HttpService.Contract/ (HTTP服务契约)
│   └── Mallcoo.HttpService.Client/ (HTTP服务客户端)
└── CircuitBreaker.AlertService.Job/ (熔断告警后台服务)
```

## 目标 Java 项目实际结构 (一对一映射)

```
mc-mallcard/ (父项目)
├── pom.xml
├── mc-mallcard-api/ (API宿主Web)
│   ├── mc-mallcard-api-hostweb/ (核心API宿主)
│   └── mc-mallcard-api-nonstandard-hostweb/ (非标准API宿主)
├── mc-mallcard-service/ (业务服务层)
│   ├── mc-mallcard-service/ (MVip核心业务服务)
│   ├── mc-mallcard-service-interface-adapter/ (接口适配器)
│   └── mc-mallcard-service-interface-http/ (HTTP接口服务)
├── mc-mallcard-repository/ (数据访问层)
│   └── mc-mallcard-repository/ (MongoDB仓储实现)
├── mc-mallcard-shared/ (共享库)
│   ├── mc-mallcard-shared-contract/ (契约/接口定义)
│   ├── mc-mallcard-shared-code/ (通用业务代码)
│   ├── mc-mallcard-shared-entity/ (HTTP实体)
│   ├── mc-mallcard-shared-entity-other/ (其他HTTP实体)
│   └── mc-mallcard-shared-extend-helper/ (扩展助手)
├── mc-mallcard-util/ (工具库)
│   ├── mc-mallcard-util/ (通用工具类)
│   └── mc-mallcard-util-abstract/ (抽象类)
├── mc-mallcard-client/ (客户端)
│   ├── mc-mallcard-client-helper/ (客户端辅助工具)
│   └── mc-mallcard-client-helper-nonstandard/ (非标准客户端辅助工具)
├── mc-mallcard-httpservice/ (HTTP服务独立模块)
│   ├── mc-mallcard-httpservice-api-hostweb/ (HTTP服务API宿主)
│   ├── mc-mallcard-httpservice-service/ (HTTP服务实现)
│   ├── mc-mallcard-httpservice-repository/ (HTTP服务仓储)
│   ├── mc-mallcard-httpservice-entity/ (HTTP服务实体)
│   ├── mc-mallcard-httpservice-contract/ (HTTP服务契约)
│   └── mc-mallcard-httpservice-client/ (HTTP服务客户端)
└── mc-mallcard-job/ (后台任务)
    └── mc-mallcard-job-circuitbreaker-alert/ (熔断告警后台任务)
```

## 3. 已存在Java项目结构分析

### 3.1 检查Java项目存在性
```bash
# 检查Java项目是否存在
if [ -d "{TargetProjectName}" ]; then
    echo "✅ Java项目已存在，进行结构分析"
    # 执行结构分析
    python3 analyze_existing_java.py --dotnet {OriginalProjectName} --java {TargetProjectName}
else
    echo "❌ Java项目不存在，需要新建"
fi
```

### 3.2 Java项目结构扫描
```bash
# 扫描现有Java项目结构
find {TargetProjectName} -type d -name "src" | head -20
find {TargetProjectName} -name "*.java" | wc -l
find {TargetProjectName} -name "pom.xml" | wc -l
```

### 3.3 模块存在性验证
| 模块 | 是否存在 | 文件数量 | 状态 |
|------|----------|----------|------|
| mc-{BaseProjectName}-shared-code | [ ] | 期待: 43 | ✅/❌ |
| mc-{BaseProjectName}-shared-contract | [ ] | 期待: 103 | ✅/❌ |
| mc-{BaseProjectName}-shared-entity | [ ] | 期待: 100+ | ✅/❌ |
| mc-{BaseProjectName}-util | [ ] | 期待: 9 | ✅/❌ |
| mc-{BaseProjectName}-repository | [ ] | 期待: ~10 | ✅/❌ |

### 3.4 模块完整性检查
```python
# 模块完整性检查脚本
def check_module_completeness(dotnet_path, java_path):
    # 分析.NET项目结构
    dotnet_modules = scan_dotnet_structure(dotnet_path)
    
    # 分析Java项目结构
    java_modules = scan_java_structure(java_path)
    
    # 生成映射报告
    mapping_report = generate_mapping_report(dotnet_modules, java_modules)
    
    # 识别缺失或不匹配的模块
    issues = identify_issues(mapping_report)
    
    return issues
```

### 3.5 更新模块映射关系
基于分析结果，更新模块映射关系：

| .NET 项目 | Java 模块 | 存在状态 | 迁移优先级 | 文件数 | 迁移状态 |
|----------|-----------|----------|------------|---------|----------|
| Mc.MVip.Code | mc-mallcard-shared-code | ✅ 已存在 | 1 | 43 | ✅ 完成 |
| Mc.MVip.Contract | mc-mallcard-shared-contract | ⏳ 部分存在 | 2 | 103 | 🔄 进行中 |
| Mallcoo.MVip.InterfaceHttpEntity | mc-mallcard-shared-entity | ❌ 缺失 | 3 | 100+ | 🚀 待迁移 |

## 4. 模块职责划分

### MallCard 核心模块

| 模块 | 职责 | 原 .NET 对应 | 说明 |
|------|------|-----------|------|
| mc-mallcard-api-hostweb | 核心 API 宿主 Web | Mc.MallCard.Api | 核心 MallCard API 服务 Web 层 |
| mc-mallcard-api-nonstandard-hostweb | 非标准 API 宿主 Web | Mc.MallCard.NonStandard.Api | 非标准 MallCard API 服务 Web 层 |
| mc-mallcard-service | 业务逻辑层、核心服务实现 | Mallcoo.MVip.Service | MVip 核心业务逻辑服务 |
| mc-mallcard-service-interface-adapter | 接口适配器 | Mallcoo.MVip.InterfaceAdapter | CRM/消费适配器实现 |
| mc-mallcard-service-interface-http | HTTP 接口服务 | Mallcoo.MVip.InterfaceHttp | VIP HTTP 接口实现 |
| mc-mallcard-repository | 数据访问层、仓储实现 | Mc.MallCard.Repository | MongoDB 仓储接口和实现 |
| mc-mallcard-shared-contract | 契约/接口定义 | Mc.MVip.Contract | 服务契约接口定义 |
| mc-mallcard-shared-code | 通用业务代码 | Mc.MVip.Code | 通用业务代码、枚举 |
| mc-mallcard-shared-entity | HTTP 实体 | Mallcoo.MVip.InterfaceHttpEntity | HTTP 接口实体类 |
| mc-mallcard-shared-entity-other | 其他 HTTP 实体 | Mallcoo.MVip.InterfaceHttpOtherEntity | 其他 HTTP 实体类 |
| mc-mallcard-shared-extend-helper | 扩展助手 | Mallcoo.MVip.ExtendHelper | 扩展助手类 |
| mc-mallcard-util | 通用工具类 | Mc.MVip.Util | 通用工具类 |
| mc-mallcard-util-abstract | 抽象类 | Mc.MVip.Abstract | 抽象基类 |
| mc-mallcard-client-helper | 客户端辅助工具 | Mc.MallCardHelper | 客户端辅助工具 |
| mc-mallcard-client-helper-nonstandard | 非标准客户端辅助工具 | Mc.MallCardHelper.NonStandard | 非标准客户端辅助工具 |

### HttpService 独立模块

| 模块 | 职责 | 原 .NET 对应 | 说明 |
|------|------|-----------|------|
| mc-mallcard-httpservice-api-hostweb | HTTP 服务 API 宿主 | Mallcoo.HttpService.Api | HTTP 服务 API Web 层 |
| mc-mallcard-httpservice-service | HTTP 服务实现 | Mallcoo.HttpService.Service | HTTP 服务业务逻辑 |
| mc-mallcard-httpservice-repository | HTTP 服务仓储 | Mallcoo.HttpService.Repository | HTTP 服务数据访问 |
| mc-mallcard-httpservice-entity | HTTP 服务实体 | Mallcoo.HttpService.Entity | HTTP 服务实体类 |
| mc-mallcard-httpservice-contract | HTTP 服务契约 | Mallcoo.HttpService.Contract | HTTP 服务契约接口 |
| mc-mallcard-httpservice-client | HTTP 服务客户端 | Mallcoo.HttpService.Client | HTTP 服务外部调用客户端 |

### 后台任务模块

| 模块 | 职责 | 原 .NET 对应 | 说明 |
|------|------|-----------|------|
| mc-mallcard-job-circuitbreaker-alert | 熔断告警后台任务 | CircuitBreaker.AlertService.Job | 熔断告警后台服务 |
| mc-mallcoo-pay-openplatform-service-client | 开放平台服务客户端 | (新增) | 开放平台外部调用客户端 |

## 标准包结构

### entity 包结构
```
com.{GroupName}.{BasePackage}.entity
└── {EntityName}.java (如：PaymentOrder.java)
```

### repository 包结构
```
com.{GroupName}.{BasePackage}.repository
├── {EntityName}Repository.java (接口)
└── impl/
    └── {EntityName}RepositoryImpl.java (实现)
```

### service 包结构
```
com.{GroupName}.{BasePackage}.service
├── {ModuleName}Service.java (接口)
└── impl/
    └── {ModuleName}ServiceImpl.java (实现)
```

### service-hostweb 包结构
```
com.{GroupName}.{BasePackage}.service.hostweb
├── controller/
│   └── {ControllerName}.java
└── application.properties
```

### api-hostweb 包结构
```
com.{GroupName}.{BasePackage}.api.hostweb
├── controller/
│   └── {ControllerName}.java
└── application.properties
```

### contract-model 包结构
```
com.{GroupName}.{BasePackage}.contract.model
├── base/
│   ├── RequestModel.java
│   └── ResponseModel.java
└── {Module}/
    ├── {Action}Request.java
    └── {Action}Response.java
```

### 其他模块包结构(utils、enum、cache 等)
```
com.{GroupName}.{BasePackage}.{moduleName}
└── {ClassName}.java
```

## 3. 已存在Java项目结构分析

### 3.1 检查Java项目存在性
```bash
# 检查Java项目是否已存在
if [ -d "{TargetProjectName}" ]; then
    echo "✅ Java项目已存在，进行结构分析"
    # 执行结构分析
    python3 analyze_existing_java.py --dotnet {OriginalProjectName} --java {TargetProjectName}
else
    echo "❌ Java项目不存在，需要新建"
fi
```

### 3.2 Java项目结构扫描
```bash
# 扫描现有Java项目结构
find {TargetProjectName} -type d -name "src" | head -20
find {TargetProjectName} -name "*.java" | wc -l
find {TargetProjectName} -name "pom.xml" | wc -l
```

### 3.3 模块存在性验证
| 模块 | 是否存在 | 文件数量 | 状态 |
|------|----------|----------|------|
| mc-{BaseProjectName}-shared-code | [ ] | 期待: 43 | ✅/❌ |
| mc-{BaseProjectName}-shared-contract | [ ] | 期待: 103 | ✅/❌ |
| mc-{BaseProjectName}-shared-entity | [ ] | 期待: 100+ | ✅/❌ |
| mc-{BaseProjectName}-util | [ ] | 期待: 9 | ✅/❌ |

### 3.4 复杂目录与多类拆分分析
**复杂目录识别**：
- **判断标准**: 包含2个以上类文件的C#文件夹或复杂命名
- **处理规则**: 按照C#目录结构生成对应的Java package结构

**多类文件拆分**：
- **判断标准**: 单个C#文件包含2个以上`public class`定义
- **拆分原则**: 保持语义相关性，将相关类放在同一package中
- **命名规范**: 多个类拆分使用_数字后缀

**特殊字符处理**：
- **使用_前缀**: 类名或包名包含系统关键字（class/interface）必须用_前缀
- **特殊字符**: 包含`-`等特殊字符用_替换
- **保留语义**: 转换后保持原有命名语义

### 3.5 更新模块映射关系
基于分析结果，更新模块映射关系：

| .NET 项目 | Java 模块 | 存在状态 | 迁移优先级 | 文件数 | 迁移状态 |
|----------|-----------|----------|---------|----------|
| Mc.MVip.Code | mc-mallcard-shared-code | ✅ 已存在 | 1 | 43 | ✅ 完成 |
| Mc.MVip.Contract | mc-mallcard-shared-contract | ✅ 已存在 | 2 | 103 | ✅ 完成 |
| Mallcoo.MVip.InterfaceHttpEntity | mc-mallcard-shared-entity | ✅ 已存在 | 3 | 100+ | ✅ 完成 |
| Mc.MVip.Util | mc-mallcard-util | ✅ 已存在 | 4 | 9 | ✅ 完成 |

### 3.6 结构差异分析
**已存在项目结构是否符合标准**：
- [ ] Maven多模块结构完整
- [ ] 包结构符合 references/architecture-mapping.md 规范
- [ ] 模块命名遵循标准
- [ ] 复杂目录和文件拆分正确

**需要补充的模块**：
| 模块 | 缺失状态 | 补充方案 |
|------|----------|----------|
| | mc-{BaseProjectName}-shared-entity-other | ❌ 缺失 | 新建模块，拆分复杂目录 |
| | mc-{BaseProjectName}-shared-extend-helper | ❌ 缺失 | 新建模块，处理特殊字符 |

### 3.7 输出分析报告
```
项目结构分析报告 - {OriginalProjectName}
========================================
Java项目状态: ✅ 已存在
总模块数: 23
已迁移模块数: 5
待迁移模块数: 18

推荐下一步:
1. ✅ 跳过创建阶段2和3，直接进入阶段4
2. 🔗 分析复杂目录结构和多类文件拆分
3. 🎯 制定基于实际存在结构的迁移计划
```

---

## 4. 模块依赖关系

### MallCard 核心模块依赖

```
mc-mallcard-api-hostweb
    ↓ 依赖
mc-mallcard-service
    ↓ 依赖
mc-mallcard-service-interface-adapter
    ↓ 依赖
mc-mallcard-service-interface-http
    ↓ 依赖
mc-mallcard-repository
    ↓ 依赖
mc-mallcard-shared-entity
    ↓ 依赖
mc-mallcard-shared-entity-other

横向依赖:
- mc-mallcard-util: 被所有模块依赖
- mc-mallcard-shared-contract: 被 service 和 hostweb 层依赖
- mc-mallcard-shared-code: 被 service 和 repository 层依赖
- mc-mallcard-shared-extend-helper: 被 service 和 interface 层依赖
- mc-mallcard-client-helper: 被 service 和 hostweb 层依赖
```

### HttpService 模块依赖

```
mc-mallcard-httpservice-api-hostweb
    ↓ 依赖
mc-mallcard-httpservice-service
    ↓ 依赖
mc-mallcard-httpservice-repository
    ↓ 依赖
mc-mallcard-httpservice-entity

横向依赖:
- mc-mallcard-httpservice-contract: 被 service 和 hostweb 层依赖
- mc-mallcard-httpservice-client: 被外部系统调用
```

### 后台任务模块依赖

```
mc-mallcard-job-circuitbreaker-alert
    ↓ 依赖
mc-mallcard-repository
    ↓ 依赖
mc-mallcard-util
```

## Maven 多模块配置示例

### 父 POM (pom.xml)
```xml
<project>
    <modelVersion>4.0.0</modelVersion>
    <groupId>{GroupName}</groupId>
    <artifactId>{TargetProjectName}</artifactId>
    <version>1.0.0</version>
    <packaging>pom</packaging>

    <modules>
        <!-- MallCard API 模块 -->
        <module>mc-mallcard-api-hostweb</module>
        <module>mc-mallcard-api-nonstandard-hostweb</module>

        <!-- MallCard 服务模块 -->
        <module>mc-mallcard-service</module>
        <module>mc-mallcard-service-interface-adapter</module>
        <module>mc-mallcard-service-interface-http</module>

        <!-- MallCard 数据访问模块 -->
        <module>mc-mallcard-repository</module>

        <!-- MallCard 共享库模块 -->
        <module>mc-mallcard-shared-contract</module>
        <module>mc-mallcard-shared-code</module>
        <module>mc-mallcard-shared-entity</module>
        <module>mc-mallcard-shared-entity-other</module>
        <module>mc-mallcard-shared-extend-helper</module>

        <!-- MallCard 工具库模块 -->
        <module>mc-mallcard-util</module>
        <module>mc-mallcard-util-abstract</module>

        <!-- MallCard 客户端模块 -->
        <module>mc-mallcard-client-helper</module>
        <module>mc-mallcard-client-helper-nonstandard</module>

        <!-- HttpService 独立模块 -->
        <module>mc-mallcard-httpservice-api-hostweb</module>
        <module>mc-mallcard-httpservice-service</module>
        <module>mc-mallcard-httpservice-repository</module>
        <module>mc-mallcard-httpservice-entity</module>
        <module>mc-mallcard-httpservice-contract</module>
        <module>mc-mallcard-httpservice-client</module>

        <!-- 后台任务模块 -->
        <module>mc-mallcard-job-circuitbreaker-alert</module>
    </modules>

    <properties>
       <project.build.sourceEncoding>UTF-8</project.build.sourceEncoding>
        <maven.compiler.source>17</maven.compiler.source>
        <maven.compiler.target>17</maven.compiler.target>
        <org.mapstruct.version>1.4.2.Final</org.mapstruct.version>
        <mc.basic.bom.version>3.0.1</mc.basic.bom.version>
        <mc.framework.bom.version>3.0.01</mc.framework.bom.version>
    </properties>

    <distributionManagement>
    <repository>
      <id>mallcoo-maven-local</id>
      <url>http://repo.mallcoo.cn/repository/mallcoo-maven-local/</url>
    </repository>
  </distributionManagement>

    <dependencyManagement>
        <dependencies>
            <dependency>
            <groupId>com.jd.mallcoo</groupId>
            <artifactId>mc-basic-bom</artifactId>
            <version>${mc.basic.bom.version}</version>
            <type>pom</type>
            <scope>import</scope>
        </dependency>
        <dependency>
            <groupId>com.jd.mallcoo</groupId>
            <artifactId>mc-framework-bom</artifactId>
            <version>${mc.framework.bom.version}</version>
            <type>pom</type>
            <scope>import</scope>
        </dependency>
        <dependency>
            <groupId>org.mapstruct</groupId>
            <artifactId>mapstruct</artifactId>
            <version>${org.mapstruct.version}</version>
        </dependency>
            <dependency>
        <groupId>com.alibaba</groupId>
        <artifactId>easyexcel</artifactId>
        <version>2.2.8</version>
      </dependency>
      <dependency>
        <groupId>com.jd.mallcoo</groupId>
        <artifactId>mc-common-validator</artifactId>
        <version>0.0.3</version>
      </dependency>
      <dependency>
        <groupId>com.jd.mallcoo</groupId>
        <artifactId>mc-mpuser-auth-filter</artifactId>
        <version>3.0.1</version>
      </dependency>
      <dependency>
        <groupId>com.jd.mallcoo</groupId>
        <artifactId>mc-user-login</artifactId>
        <version>3.0.4</version>
      </dependency>
      <!-- swagger -->
      <dependency>
        <groupId>com.github.xiaoymin</groupId>
        <artifactId>knife4j-openapi3-jakarta-spring-boot-starter</artifactId>
        <version>4.4.0</version>
      </dependency>
      <dependency>
        <groupId>org.springdoc</groupId>
        <artifactId>springdoc-openapi-starter-webmvc-ui</artifactId>
        <version>2.8.8</version>
      </dependency>
      <dependency>
        <groupId>io.swagger.core.v3</groupId>
        <artifactId>swagger-models</artifactId>
        <version>2.2.30</version>
      </dependency>
      <dependency>
        <groupId>io.swagger.core.v3</groupId>
        <artifactId>swagger-annotations</artifactId>
        <version>2.2.30</version>
      </dependency>
      <!-- swagger -->
      <dependency>
        <groupId>cn.hutool</groupId>
        <artifactId>hutool-all</artifactId>
        <version>5.6.3</version>
      </dependency>
      <dependency>
        <groupId>org.springframework.boot</groupId>
        <artifactId>spring-boot-starter-log4j2</artifactId>
        <version>3.4.2</version>
      </dependency>
        </dependencies>
    </dependencyManagement>

    <build>
    <pluginManagement><!-- lock down plugins versions to avoid using Maven defaults (may be moved to parent pom) -->
      <plugins>
        <!-- clean lifecycle, see https://maven.apache.org/ref/current/maven-core/lifecycles.html#clean_Lifecycle -->
        <plugin>
          <artifactId>maven-clean-plugin</artifactId>
          <version>3.1.0</version>
        </plugin>
        <!-- default lifecycle, jar packaging: see https://maven.apache.org/ref/current/maven-core/default-bindings.html#Plugin_bindings_for_jar_packaging -->
        <plugin>
          <artifactId>maven-resources-plugin</artifactId>
          <version>3.2.0</version>
          <configuration>
            <propertiesEncoding>UTF-8</propertiesEncoding>
          </configuration>
        </plugin>
        <plugin>
          <artifactId>maven-compiler-plugin</artifactId>
          <version>3.8.1</version>
        </plugin>
        <plugin>
          <artifactId>maven-surefire-plugin</artifactId>
          <version>2.22.1</version>
        </plugin>
        <plugin>
          <artifactId>maven-jar-plugin</artifactId>
          <version>3.0.2</version>
        </plugin>
        <plugin>
          <artifactId>maven-install-plugin</artifactId>
          <version>2.5.2</version>
        </plugin>
        <plugin>
          <artifactId>maven-deploy-plugin</artifactId>
          <version>2.8.2</version>
        </plugin>
        <!-- site lifecycle, see https://maven.apache.org/ref/current/maven-core/lifecycles.html#site_Lifecycle -->
        <plugin>
          <artifactId>maven-site-plugin</artifactId>
          <version>3.7.1</version>
        </plugin>
        <plugin>
          <artifactId>maven-project-info-reports-plugin</artifactId>
          <version>3.0.0</version>
        </plugin>
        <plugin>
          <groupId>org.springframework.boot</groupId>
          <artifactId>spring-boot-maven-plugin</artifactId>
          <version>3.4.2</version>
        </plugin>
      </plugins>
    </pluginManagement>

    <plugins>
      <plugin>
        <groupId>org.apache.maven.plugins</groupId>
        <artifactId>maven-compiler-plugin</artifactId>
        <configuration>
          <source>17</source>
          <target>17</target>
          <encoding>UTF-8</encoding>
          <annotationProcessorPaths>
            <path>
              <groupId>org.mapstruct</groupId>
              <artifactId>mapstruct-processor</artifactId>
              <version>${org.mapstruct.version}</version>
            </path>
            <path>
              <groupId>org.projectlombok</groupId>
              <artifactId>lombok</artifactId>
              <version>1.18.22</version>
            </path>
          </annotationProcessorPaths>
        </configuration>
      </plugin>

      <plugin>
        <groupId>org.apache.maven.plugins</groupId>
        <artifactId>maven-resources-plugin</artifactId>
        <configuration>
          <propertiesEncoding>UTF-8</propertiesEncoding>
        </configuration>
      </plugin>
    </plugins>
  </build>
</project>
```

### 子模块 POM 示例
```xml
<project>
    <modelVersion>4.0.0</modelVersion>
    <parent>
        <groupId>{GroupName}</groupId>
        <artifactId>{TargetProjectName}</artifactId>
        <version>1.0.0</version>
    </parent>

    <artifactId>{target-project-name}-entity</artifactId>
    <packaging>jar</packaging>

    <dependencies>
        <!-- Lombok -->
      <dependency>
        <groupId>org.projectlombok</groupId>
        <artifactId>lombok</artifactId>
      </dependency>

        <!-- Spring Boot -->
        <dependency>
            <groupId>org.springframework.boot</groupId>
            <artifactId>spring-boot-starter-data-mongodb</artifactId>
        </dependency>
    </dependencies>
</project>
```

## 命名规范

### Maven 模块命名
- 格式: `{target-project-name}-{module-name}`
- 示例: `mc-mallcoo-pay-entity`
- 使用小写,单词间用连字符分隔

### Java 包命名
- 格式: `com.{GroupName}.{BasePackage}.{module}`
- 示例: `com.jd.mallcoo.mallcoo.pay.entity`
- 全小写

### Java 类命名
- 实体类: `{EntityName}.java` (PascalCase)
- Repository: `{EntityName}Repository.java`
- Service: `{ModuleName}Service.java`
- Controller: `{ModuleName}Controller.java`
- DTO: `{Action}Request.java` / `{Action}Response.java`

## 模块创建顺序

推荐按以下顺序创建模块:

### MallCard 核心模块创建顺序

1. **mc-mallcard-util** - 基础工具类
2. **mc-mallcard-util-abstract** - 抽象基类
3. **mc-mallcard-shared-code** - 通用业务代码和枚举
4. **mc-mallcard-shared-contract** - 服务契约接口
5. **mc-mallcard-shared-entity** - HTTP 实体类
6. **mc-mallcard-shared-entity-other** - 其他 HTTP 实体类
7. **mc-mallcard-shared-extend-helper** - 扩展助手类
8. **mc-mallcard-repository** - 数据访问层
9. **mc-mallcard-service** - 核心业务服务
10. **mc-mallcard-service-interface-adapter** - 接口适配器
11. **mc-mallcard-service-interface-http** - HTTP 接口服务
12. **mc-mallcard-client-helper** - 客户端辅助工具
13. **mc-mallcard-client-helper-nonstandard** - 非标准客户端辅助工具
14. **mc-mallcard-api-hostweb** - 核心 API Web 层
15. **mc-mallcard-api-nonstandard-hostweb** - 非标准 API Web 层

### HttpService 模块创建顺序

1. **mc-mallcard-httpservice-entity** - HTTP 服务实体
2. **mc-mallcard-httpservice-contract** - HTTP 服务契约
3. **mc-mallcard-httpservice-repository** - HTTP 服务仓储
4. **mc-mallcard-httpservice-service** - HTTP 服务实现
5. **mc-mallcard-httpservice-client** - HTTP 服务客户端
6. **mc-mallcard-httpservice-api-hostweb** - HTTP 服务 API Web 层

### 后台任务模块创建顺序

1. **mc-mallcard-job-circuitbreaker-alert** - 熔断告警后台任务

## 复杂模块处理

对于包含多个子系统的复杂项目,可以采用以下策略:

1. **按业务领域拆分模块**
   - 每个业务领域独立的 entity、repository、service
   - 共享基础模块(enum、utils、baserepository)

2. **按技术层次拆分**
   - 标准的三层架构(entity、repository、service、web)

3. **混合模式**
   - 核心领域采用领域驱动设计(DDD)模块划分
   - 辅助功能采用标准分层结构

选择最适合项目复杂度的模块组织方式。
