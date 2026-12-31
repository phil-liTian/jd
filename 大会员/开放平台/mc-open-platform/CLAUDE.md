# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 项目概述

mc-open-platform 是 MallCOO（商场 COO）开放平台后端，对外提供 OpenAPI 与后台管理能力。
Java 11 + Spring Boot 2.6.6，Maven 多模块工程。数据层以 MongoDB 为主，部分关系型数据走 MyBatis-Plus（Kingbase8/MySQL）。

## 构建与运行

```bash
# 全量编译（跳过测试）
mvn clean compile -DskipTests

# 只编译某模块及其依赖模块（-am 同时构建依赖）
mvn -pl mc-open-host-service -am compile -DskipTests

# 打包某个可部署的 host 模块
mvn -pl mc-open-host-api -am package -DskipTests

# 本地启动某个 host 应用（每个 host 模块都是独立 Spring Boot 应用）
mvn -pl mc-open-host-service -am spring-boot:run
```

- 制品发布到内部仓库 `repo.mallcoo.cn`（见根 pom `distributionManagement`）。
- 编译依赖 Lombok + MapStruct 注解处理器（根 pom 已配置 `annotationProcessorPaths`），IDE 需启用注解处理。
- 配置项以 `${...}` 占位符形式存在 `application.properties` 中，实际值由外部配置中心/环境注入，本机直接跑通常需要补齐 profile 与外部参数。
- 日志走 log4j2（`log4j2-dev.xml` / `log4j2-prd.xml` / `log4j2-console.xml`）。

## 架构

### 两类模块：可部署应用 vs 共享库

**可部署的 host 模块**（每个都是独立 Spring Boot 应用，入口类统一叫 `ServiceInitializer`，不是 `Application`）：

| 模块 | spring.application.name | 说明 |
|------|-------------------------|------|
| mc-open-host-api | mc-open-app | 对外 OpenAPI 入口（C 端开放接口） |
| mc-open-host-mp | mc-open2-mp-api | 小程序对外 API，context-path=/api/open |
| mc-open-host-mpex | mc-open-mpex | 小程序扩展接口 |
| mc-open-host-app | mc-open-app | App 端接口 |
| mc-open-host-service | mc-open2-service | 后台管理 Service（运营后台） |
| mc-open-host-tool | mc-open-tool | 工具接口 |

**共享库模块**（被 host 模块依赖）：

| 模块 | 职责 |
|------|------|
| mc-open-core | 通用核心业务逻辑：Mongo Repository + MyBatis Mapper，service/app/mpex/api 复用 |
| mc-open-core-mp | 小程序专用核心逻辑（host-mp 依赖它，而非 core） |
| mc-open-model | Mongo 实体 / DTO / SQL 表定义 |
| mc-open-contract | 接口契约（`mpapi/dto` 下的 DTO，跨模块共享） |
| mc-open-contract-poxy | 契约代理（host-service / host-mp 依赖） |
| mc-open-common | 公共工具与常量 |
| mc-open-enums | 枚举 |

依赖关系要点：`mc-open-host-mp` 依赖 `mc-open-core-mp`，其余 host 模块依赖 `mc-open-core`；`host-service` 与 `host-mp` 额外依赖 `mc-open-contract-poxy`。

### 分层约定

Controller（host-* 模块）→ Service / Repository / Mapper（core / core-mp 模块）→ 数据层。

- Controller 层在各 host 模块的 `web/controllers` 下，按 `mpuser/v1`、`user/v2` 等版本目录组织。
- 数据访问在 core 模块：`core/mongo/open/repository/*Repository.java`（Mongo）与 `core/mongo/open/repository/mapper/*Mapper.java`（MyBatis-Plus，继承 `BaseMapperX`）。
- 新增功能严格按层走，Controller 不写业务逻辑，不跨层调用。

### 数据层：双 Mongo + 关系型

- **两个 MongoDB 库**：`open`（别名 `OpenPlatform`）与 `openext`（别名 `OpenPlatform_Ext`），通过 `MongoTemplate` 手动配置（入口类 `exclude = {DataSourceAutoConfiguration.class, MongoDataAutoConfiguration.class}`，由 `OpenExtMongoConfig` 等配置类接管）。
- **关系型**：MyBatis-Plus 3.5.5，驱动为 Kingbase8（`com.kingbase8.Driver`）或 MySQL 8.0.33；含 ShardingSphere sharding-jdbc 4.1.1。MapperScan 在 core-mp 中配置。
- 实体集中在 `mc-open-model` 的 `mongo/open/entity` 与 `mongo/open/ext/entity` 下，改实体字段需同步关注建表 SQL（`mc-open-model/.../create_tables.sql` 与根目录 `create_tables_postgres.sql`）。

### 外部服务调用

通过 Retrofit（`retrofit-spring-boot-starter`，`@RetrofitScan("com.jd.mallcoo.*")`）调用 user/mp/mall/tsp 等内部服务，连接池参数在 `application.properties` 的 `retrofit.pool.*` 配置。

### 入口类约定

所有 host 模块的启动类都是 `ServiceInitializer`（`@SpringBootApplication` + `@ComponentScan("com.jd.mallcoo.*")` + `@RetrofitScan` + `@EnableAspectJAutoProxy(excludeProxy = true)`）。找启动类时搜 `ServiceInitializer`，不要搜 `Application`。

## 约定与规范

- 代码规范见 `java-standards` skill；Mongo 实体转 DTO / Mongo→MyBatis 迁移有对应 skill 可用。
- 命名：类 PascalCase，方法/变量 camelCase，常量 UPPER_SNAKE。
- 监控端口：Prometheus management 端口 9595 / 9596（`management.server.port`），与业务端口分离。
- 分支：默认在 `master` 上做 PR；当前本地工作分支为 `master_local_paas`。

## 易踩的坑

- Mongo 查询注意 N+1，批量场景用 `in` 查询而非循环单查。
- 改 `mc-open-model` 实体字段要同步检查建表 SQL 两处文件，容易漏。
- host-mp 与其他 host 模块底层 core 不同（core-mp vs core），改动核心逻辑时注意是否需要两边同步。
- `spring.main.allow-circular-references=true` 已开启，存在循环依赖设计，重构时留意。
