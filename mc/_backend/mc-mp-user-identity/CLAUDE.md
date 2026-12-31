# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

`mc-mpuser` is a Mallcoo (猫管家/商场会员) multi-module Maven project providing the MP-backend user identity, authentication, and permission services. It is a Spring Boot 2.6.6 / Java 11 system composed of three independently deployable HTTP services plus shared library modules. Data is stored in MongoDB (multiple logical DBs), and the services call each other and external Mallcoo services over Retrofit.

## Build & Run

The parent POM is `com.jd.mallcoo:mc-mpuser:0.0.1`. Build from the repo root with Maven:

```bash
# Build everything (dev profile is active by default)
mvn clean install -DskipTests

# Build a single module (from repo root, with dependencies)
mvn -pl mc-mpuser-auth-host -am clean package -DskipTests

# Build for a specific environment (selects prop/*.properties filter)
mvn -P product clean package -DskipTests      # profiles: dev(default) | test | simulation | product

# Run a service locally (each host is a Spring Boot fat-jar)
mvn -pl mc-mpuser-auth-host -P dev spring-boot:run
```

Tests: the repo has effectively no test coverage (3 test files total). `mvn test` runs but exercises almost nothing — do not rely on it to catch regressions.

Artifacts are published to Mallcoo's internal Maven repository (`http://repo.mallcoo.cn/repository/mallcoo-maven-local/`) via `distributionManagement`. The `mc-mpuser-contract` module is versioned independently (`0.3.0`) and is the only module meant to be consumed as a client dependency by other services — when you change its API, bump `mp.user.contract.version` and publish it.

## Module Layout

Twelve modules. The dependency direction is **host → core → {model, enums, common, mall-core, contract}**. Never let a core/library module depend on a host module.

**Deployable host apps** (each has its own `ServiceInitializer` main class — there is no `*Application.java`):
- `mc-mpuser-auth-host` — `mp-user-auth` service. CMS user accounts, roles, login tokens, login logs, auth config, maintenance, organizations, platforms, scan-code login. Main: `com.jd.mallcoo.mp.user.auth.web.ServiceInitializer`.
- `mc-mpuser-passport-host` — passport/C-end login (SMS vcode, password, third-party/Dongsheng/scan-code login, ticket exchange).
- `mc-mpuser-pmsn-host` — permission/menu service (`mp-user-pmsn`). Aggregates three Mongo DBs: `pmsn` core, `menu`, and `innerauth`. Runs on port 8080 (the other two default to Spring Boot 8080 via embedded Tomcat; check each `application.properties`).

**Core (service + dao) modules** — `mc-mpuser-auth-core`, `mc-mpuser-passport-core`, `mc-mpuser-pmsn-core`. Each holds `service/`, `dao/` (+ `dao/config` for Mongo config), and `domain/`. The pmsn-core module is split by DB: `core`, `menu`, `innerauth` sub-packages, each with its own dao+config.

**Library modules**:
- `mc-mpuser-contract` — Retrofit `@RetrofitClient` interfaces (`contract/client/*Api.java`) + request/DTO classes. This is the published client SDK other services use to call this system. Note its `pom.xml` is standalone (not a child of the parent POM) and pins its own BOM versions.
- `mc-mpuser-auth-filter` — reusable permission interceptor (`UserPermissionInterceptor`, `@CheckPermission` annotation, `AuthContextUtil`, `AesUtil`). Intended to be a dependency of *other* Mallcoo apps that need to enforce MP permissions on their own controllers.
- `mc-mpuser-model` — Mongo `@Document` pojos (`mp.user.pojo`, `mall.pojo`, `InnerAuth`). 
- `mc-mpuser-enums` — shared enums.
- `mc-mpuser-common` — `BizException`/`ExceptionEnum`, `ModelConverter`, `Pager`, cache config, OpenPlatform API proxy.
- `mc-mall-core` — DAOs and Retrofit client APIs for the broader Mall (mall, shop, promotion, organization, menu, sms, todo, ding-todo) — the integration layer to the legacy Mall domain.

## Architecture & Conventions

**Configuration via Maven resource filtering, not Spring profiles.** `src/main/resources/application.properties` is full of `${...}` placeholders (Mongo URIs, service URLs, `dingtalk.appKey`, `senghuo.mallId=13271`, etc.). These are resolved at build time by Maven filtering against `src/main/prop/${env}.properties`, where `env` comes from the active Maven profile (`dev|test|simulation|product`). So the environment is baked in at `mvn -P <env> package` time — to run against `test`, rebuild with `-P test`. `spring.profiles.active` itself is just a filtered placeholder. Each host also ships `log4j2-{console,dev,prd}.xml` and `ehcache.xml`.

**MongoDB is the only datastore.** `DataSourceAutoConfiguration` and `MongoDataAutoConfiguration` are excluded in each `ServiceInitializer`; each host wires its own `MongoConfig`/`*MongoConfig` beans (one per logical DB — e.g. auth-host uses `mpuser` + `mall`; pmsn-host uses `mpuser` + `menu` + `mall` + `innerauth`). DAOs are hand-written against `MongoTemplate`, not Spring Data repositories. There is no JPA/SQL.

**Response wrapping.** Every host has a `ResponseControllerAdvice` (`@RestControllerAdvice` scoped to its `controllers` package) that wraps any non-`ResultVO` return into `ResultVO<T>`. Controllers therefore return raw DTOs/lists — do not manually wrap in `ResultVO`. If you need to bypass wrapping (e.g. streaming, raw JSON), return `ResultVO` directly or use the host's `IgnoreResponseBodyAdvice` mechanism (see passport-host). `ExceptionControllerAdvice` translates `BizException`/`ExceptionEnum` into `ResultVO` error codes.

**Inter-service calls use Retrofit, not `RestTemplate`.** Client interfaces live in `mc-mpuser-contract` under `contract/client/` (e.g. `AuthApi`, `ClientUserApi`, `CrmApi`, `SmsApi`, `DongshengApi`), annotated `@RetrofitClient(baseUrl = "${...}", poolName = "...")`. Base URLs and connection-pool sizing (`retrofit.pool.*.max-idle-connections`, `keep-alive-second`) are in `application.properties`. `@RetrofitScan("com.jd.mallcoo.*")` is on each `ServiceInitializer`. When adding a new remote endpoint, define it on the contract interface and bump the contract version.

**Permission enforcement** is in `mc-mpuser-auth-filter`: annotate a controller method with `@CheckPermission({"perm.name"})` (optionally `siteId`); the `UserPermissionInterceptor` resolves the current user via `AuthContextUtil` and calls `AuthApiClientProxy.hasPermission(token, permNames, siteId)` (which hits `AuthApi` → auth-host `permission/hasPermission`). The interceptor must be registered in the consuming app's web config (see `FilterConfig` in each host).

**Cross-cutting details worth knowing:**
- Logging is **Log4j2** (logback is excluded everywhere). Don't add logback dependencies.
- Caching uses **EhCache 2.x** (`spring.cache.type=ehcache`, `classpath:ehcache.xml`).
- Fastjson safe-mode is enabled globally via `System.setProperty("fastjson.parser.safeMode", "true")` in each `ServiceInitializer`.
- Actuator/Prometheus metrics are exposed on **management port 9595** (`management.server.port=9595`); `heapdump` is disabled.
- `spring.mvc.pathmatch.matching-strategy=ANT_PATH_MATCHER` is set for Swagger/Springfox compatibility — keep it when adding path-based controllers.
- `spring.main.allow-circular-references=true` is enabled; some service beans have circular deps. Prefer breaking cycles when feasible, but don't be surprised they exist.
- `request.wrapper=BodyReader` — requests are wrapped for body caching/re-reading (see `mc-common-filters` `BodyReader`); interceptors that read the body must account for this.

## Working in This Repo

- Controllers go in `<host>/web/controllers`, services+daos in the matching `-core` module, Mongo pojos in `mc-mpuser-model`, enums in `mc-mpuser-enums`, Retrofit client APIs + cross-service DTOs in `mc-mpuser-contract`.
- When you add/change a field on a `contract` DTO or a Retrofit endpoint signature, you are changing the published SDK — rebuild and publish `mc-mpuser-contract` (`0.3.0`) and update consumers.
- There is no CodeGraph index here and minimal tests; for non-trivial changes, build the affected host with `mvn -pl <module> -am package` and run the service to exercise the flow manually.
