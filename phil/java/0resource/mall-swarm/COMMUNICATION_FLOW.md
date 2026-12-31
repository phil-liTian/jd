# mall-swarm 微服务通信数据流向

> 适用版本：`master` 分支（Spring Cloud 2025 + Spring Boot 3.5 + Sa-Token）
> 最后更新：2026-07-03

本文档梳理 `mall-swarm` 项目中各微服务之间、服务与中间件之间的通信机制与数据流向，作为架构理解和问题排查的参考。

---

## 一、整体通信总览

```
                          ┌───────────────┐
                          │  前端 / App    │  mall-admin-web / mall-app-web
                          └───────┬───────┘
                                  │ HTTP (REST + JSON)
                                  ▼
                          ┌───────────────┐
                          │ mall-gateway  │  端口 8201
                          │  (Spring Cloud│  - 路由转发
                          │   Gateway)    │  - Sa-Token 鉴权
                          └───────┬───────┘  - CORS / 白名单
                                  │ lb://service-id
       ┌──────────────┬───────────┼────────────┬──────────────┐
       ▼              ▼           ▼            ▼              ▼
  ┌────────┐    ┌────────┐  ┌────────┐   ┌────────┐    ┌────────┐
  │mall-auth│   │mall-admin│ │mall-portal│ │mall-search│ │mall-demo│
  │ 8401   │    │ 8080   │  │ 8085   │   │ 8081   │    │ -      │
  └───┬────┘    └───┬────┘  └───┬────┘   └───┬────┘    └───┬────┘
      │ Feign       │           │             │             │ Feign
      └─────────────┼───────────┘             │             │
                    │                         │             │
                    ▼                         ▼             ▼
              ┌──────────────────────────────────────────────┐
              │  Nacos (注册中心 + 配置中心)   localhost:8848 │
              └──────────────────────────────────────────────┘

  数据存储层：
  ┌────────┐  ┌────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐
  │ MySQL  │  │ Redis  │  │MongoDB   │  │Elasticsearch│ │ RabbitMQ │
  │  3306  │  │  6379  │  │  27017   │  │   9200   │  │   5672   │
  └────────┘  └────────┘  └──────────┘  └──────────┘  └──────────┘

  监控/日志：
  ┌────────────┐  ┌────────────┐
  │mall-monitor│  │ Logstash   │
  │  8101      │  │  5601(Kibana)│
  └────────────┘  └────────────┘
```

服务端口速查：

| 服务 | 端口 | 角色 |
|------|------|------|
| mall-gateway | 8201 | API 网关，统一入口 |
| mall-auth | 8401 | 统一认证中心 |
| mall-admin | 8080 | 后台管理服务 |
| mall-portal | 8085 | 移动端商城服务 |
| mall-search | 8081 | 商品搜索服务 |
| mall-demo | - | 远程调用示例 |
| mall-monitor | 8101 | Spring Boot Admin 监控 |
| Nacos | 8848 | 注册中心 + 配置中心 |

---

## 二、外部请求进入：网关层通信

### 2.1 路由转发

`mall-gateway/src/main/resources/application.yml` 中定义了基于 Spring Cloud Gateway 的路由规则，所有外部请求先到网关，再按路径前缀转发到对应服务（负载均衡 `lb://service-id`）：

| 路径前缀 | 路由目标 | StripPrefix |
|----------|----------|-------------|
| `/mall-auth/**` | `lb://mall-auth` | 1 |
| `/mall-admin/**` | `lb://mall-admin` | 1 |
| `/mall-portal/**` | `lb://mall-portal` | 1 |
| `/mall-search/**` | `lb://mall-search` | 1 |
| `/mall-demo/**` | `lb://mall-demo` | 1 |

`StripPrefix=1` 表示转发时去掉第一段路径前缀，例如：

```
客户端请求:  POST http://host:8201/mall-admin/admin/login
网关转发:    POST http://mall-admin:8080/admin/login
```

### 2.2 鉴权过滤器（Sa-Token）

`mall-gateway/src/main/java/com/macro/mall/config/SaTokenConfig.java` 注册了一个 `SaReactorFilter`，对所有进入网关的请求做：

1. **白名单放行**：`IgnoreUrlsConfig` 中配置的路径（登录、注册、Swagger 文档、`/mall-portal/home/**`、`/mall-portal/product/**` 等）直接放行。
2. **前台会员认证**：匹配 `/mall-portal/**` 调用 `StpMemberUtil.checkLogin()` 校验会员登录状态。
3. **后台用户认证**：匹配 `/mall-admin/**` 调用 `StpUtil.checkLogin()` 校验管理员登录状态。
4. **权限校验**：从 Redis 的 `path_resource_map` 哈希中读取「URL 模式 → 所需权限」映射，用 `AntPathMatcher` 匹配当前请求路径，命中则调用 `StpUtil.checkPermissionOr(...)` 校验权限。

> 鉴权所需的登录态和权限元数据均存放在 **Redis**（共享会话），网关与服务通过同一 Redis 完成令牌识别。

### 2.3 网关层典型数据流

```
前端 ──Bearer Token──▶ mall-gateway
                         │
                         ├─ 读 Redis 校验 token（Sa-Token）
                         ├─ 读 Redis path_resource_map 校验权限
                         │
                         ▼
                    Nacos 拉取服务列表
                         │
                         ▼
              lb://mall-admin (负载均衡选择实例)
                         │
                         ▼
                    mall-admin 服务
```

---

## 三、服务间通信：OpenFeign

项目使用 Spring Cloud OpenFeign 进行声明式服务间调用，依赖 Nacos 做服务发现。`@FeignClient("service-name")` 中的服务名通过 Nacos 解析为实际实例地址。

### 3.1 mall-auth → mall-admin / mall-portal（统一登录）

`mall-auth` 作为统一认证中心，根据 `clientId` 把登录请求转发到对应业务服务：

| Feign 接口 | 目标服务 | 调用端点 | 用途 |
|------------|----------|----------|------|
| `UmsAdminService` | `mall-admin` | `POST /admin/login` | 后台管理员登录 |
| `UmsMemberService` | `mall-portal` | `POST /sso/login` | 前台会员登录 |

`AuthController.login()` 流程：

```
前端 ──POST /auth/login?clientId=admin&username=..&password=..──▶ mall-gateway
                                                                  │
                                                                  ▼
                                                              mall-auth
                                                                  │
                                       clientId == ADMIN_CLIENT_ID ? ────┐
                                       clientId == PORTAL_CLIENT_ID ? ───┤
                                                                       ▼
                                                          Feign 调用 mall-admin / mall-portal
                                                                       │
                                                                       ▼
                                                            返回 token 给前端
```

### 3.2 mall-demo → mall-admin / mall-portal / mall-search

`mall-demo` 是远程调用演示服务，定义了三个 Feign 客户端：

| Feign 接口 | 目标服务 | 调用端点 |
|------------|----------|----------|
| `FeignAdminService` | `mall-admin` | `POST /admin/login`、`GET /brand/listAll` |
| `FeignPortalService` | `mall-portal` | `POST /sso/login`、`GET /cart/list` |
| `FeignSearchService` | `mall-search` | `GET /esProduct/search/simple` |

> 项目中实际的业务服务（`mall-admin`、`mall-portal`、`mall-search`）之间目前**没有直接 Feign 调用**，各自负责自己的领域数据；服务间解耦通过 RabbitMQ（订单取消等异步流程）和共享数据库实现。

---

## 四、服务与中间件通信

### 4.1 Nacos（注册中心 + 配置中心）

每个业务服务通过 `application-dev.yml` 配置 Nacos：

```yaml
spring:
  cloud:
    nacos:
      discovery:
        server-addr: localhost:8848     # 服务注册
      config:
        server-addr: localhost:8848     # 配置拉取
        file-extension: yaml
  config:
    import:
      - nacos:mall-{service}-dev.yaml?refreshEnabled=true   # 热更新配置
```

`config/` 目录下保存了各服务的 Nacos 配置文件模板（`mall-admin-dev.yaml`、`mall-portal-dev.yaml`、`mall-gateway-dev.yaml` 等），运行时由服务从 Nacos 拉取。

### 4.2 MySQL（主数据库）

- 实例：`jdbc:mysql://localhost:3306/mall`
- 使用方：`mall-admin`、`mall-portal`、`mall-search`
- ORM：MyBatis + PageHelper + Druid 连接池
- mapper 位置：`classpath:dao/*.xml` 与 `classpath*:com/**/mapper/*.xml`（mall-mbg 生成的通用 mapper）

### 4.3 Redis（缓存 + 共享会话）

| 使用方 | 用途 | 关键 Key |
|--------|------|----------|
| `mall-gateway` | Sa-Token 鉴权、`path_resource_map`（URL→权限映射） | `auth:path_resource_map` |
| `mall-admin` | 管理员 token、权限缓存、资源列表 | `ums:admin` |
| `mall-portal` | 会员 token、验证码、订单号生成 | `ums:authCode`、`ums:member`、`oms:orderId` |

> 网关、admin、portal 共享同一 Redis 实例，使登录态在网关层即可识别，避免每次回源到业务服务。

### 4.4 MongoDB（前台行为数据）

仅 `mall-portal` 使用，存储会员行为类数据：

- `MemberReadHistoryRepository` —— 浏览历史
- `MemberProductCollectionRepository` —— 商品收藏
- `MemberBrandAttentionRepository` —— 品牌关注

### 4.5 Elasticsearch（商品搜索）

仅 `mall-search` 使用：

- ES 端点：`localhost:9200`
- 仓储：`EsProductRepository`
- 数据来源：从 MySQL 同步商品数据到 ES（通过 `mall-search` 的 `EsProductDao` 查询 MySQL 后写入）

### 4.6 RabbitMQ（异步消息）

仅 `mall-portal` 使用，用于订单超时取消的延迟队列：

- vhost：`/mall`，用户 `mall/mall`
- 队列定义在 `QueueEnum`：

| 队列类型 | Exchange | Queue | RoutingKey |
|----------|----------|-------|------------|
| 实际消费队列 | `mall.order.direct` | `mall.order.cancel` | `mall.order.cancel` |
| 延迟（死信）队列 | `mall.order.direct.ttl` | `mall.order.cancel.ttl` | `mall.order.cancel.ttl` |

**延迟队列实现方式**：发送方 `CancelOrderSender` 给消息设置 `expiration`（TTL），消息先进入 `mall.order.cancel.ttl`；到期后通过 `x-dead-letter-exchange` / `x-dead-letter-routing-key` 转发到 `mall.order.cancel`，由 `CancelOrderReceiver` 消费并调用 `OmsPortalOrderService.cancelOrder(orderId)`。

数据流：

```
下单 ──▶ OmsPortalOrderService
            │
            ├─ 写 MySQL（订单状态：待支付）
            │
            └─ CancelOrderSender.sendMessage(orderId, delayTimes)
                    │
                    ▼
              RabbitMQ TTL 队列（mall.order.cancel.ttl）
                    │  到期（如 30 分钟未支付）
                    ▼
              死信转发到 mall.order.cancel
                    │
                    ▼
              CancelOrderReceiver.handle(orderId)
                    │
                    ▼
              OmsPortalOrderService.cancelOrder(orderId)
                    │
                    ▼
              更新 MySQL 订单状态为已取消 + 解锁库存
```

> 另有 `OrderTimeOutCancelTask`（`@Scheduled` 每 10 分钟扫描）作为兜底，但默认 `@Component` 被注释掉，未启用——主流程走 RabbitMQ 延迟队列。

### 4.7 对象存储（OSS / MinIO）

仅 `mall-admin` 使用：

- `OssController` + `OssServiceImpl` —— 阿里云 OSS，前端直传 + 服务端签名 + 回调
- `MinioController` —— MinIO 本地对象存储，上传/下载文件

### 4.8 监控与日志

- `mall-monitor`（Spring Boot Admin，端口 8101）通过 Nacos 发现所有服务并采集 Actuator 端点（`/actuator/**` 已在网关白名单中放行）。
- `mall-admin` 配置了 Logstash（`logstash.host=localhost`），日志通过 Logback 输出到 Logstash → Elasticsearch → Kibana（端口 5601）。

---

## 五、典型业务场景数据流

### 5.1 后台管理员登录

```
mall-admin-web
   │ POST /mall-auth/auth/login?clientId=admin&username=..&password=..
   ▼
mall-gateway (白名单放行 /mall-auth/**)
   │ lb://mall-auth
   ▼
mall-auth (AuthController.login)
   │ Feign @FeignClient("mall-admin") → POST /admin/login
   ▼
mall-admin (UmsAdminController.login)
   │ 校验密码 → Sa-Token 登录 → 写 Redis
   ▼
返回 token ────────────────────────────────────▶ 前端
```

### 5.2 后台访问受保护接口（带权限校验）

```
mall-admin-web （携带 Authorization: Bearer <token>）
   │ GET /mall-admin/admin/info
   ▼
mall-gateway
   │ 1. Sa-Token 校验 token（读 Redis）
   │ 2. path_resource_map 命中 /admin/info → 需要 ums:admin:info 权限
   │ 3. StpUtil.checkPermissionOr(...) 校验通过
   │ lb://mall-admin
   ▼
mall-admin (返回用户信息)
```

### 5.3 前台会员下单（异步取消）

```
mall-app-web （携带会员 token）
   │ POST /mall-portal/order/generateOrder
   ▼
mall-gateway (StpMemberUtil.checkLogin)
   │ lb://mall-portal
   ▼
mall-portal (OmsPortalOrderService.generateOrder)
   │ 1. 写 MySQL：订单 + 订单商品
   │ 2. 写 Redis：订单号、库存锁定
   │ 3. CancelOrderSender.sendMessage(orderId, 30min TTL)
   ▼
RabbitMQ: mall.order.cancel.ttl
   │ 30 分钟后到期
   ▼
mall.order.cancel (Dead Letter)
   │
   ▼
CancelOrderReceiver.handle(orderId)
   │ cancelOrder(orderId) → 更新 MySQL 订单状态为已取消
   ▼
解锁库存
```

### 5.4 商品搜索

```
mall-app-web
   │ GET /mall-search/esProduct/search?keyword=..
   ▼
mall-gateway (白名单放行 /mall-search/**)
   │ lb://mall-search
   ▼
mall-search (EsProductService.search)
   │ Spring Data Elasticsearch 查询 ES (localhost:9200)
   ▼
返回商品列表
```

---

## 六、通信协议汇总表

| 通信方向 | 协议/组件 | 说明 |
|----------|-----------|------|
| 前端 ↔ 网关 | HTTP + JSON | 统一入口 `:8201`，Bearer Token 头 |
| 网关 ↔ 业务服务 | HTTP + JSON | Spring Cloud Gateway `lb://` 负载均衡 |
| 服务 ↔ 服务 | OpenFeign over HTTP | `@FeignClient` 声明式调用，Nacos 服务发现 |
| 服务 ↔ Nacos | HTTP（注册/拉取） | 服务注册、配置拉取、健康检查 |
| 服务 ↔ MySQL | JDBC + Druid | MyBatis mapper 执行 SQL |
| 服务 ↔ Redis | Redis 协议 | Sa-Token 会话、缓存、`path_resource_map` |
| mall-portal ↔ MongoDB | MongoDB 协议 | 浏览/收藏/关注行为数据 |
| mall-search ↔ Elasticsearch | HTTP + JSON | 商品搜索 |
| mall-portal 内部 ↔ RabbitMQ | AMQP | 订单取消延迟队列（死信队列实现） |
| mall-admin ↔ OSS/MinIO | HTTP | 对象存储直传/签名 |
| mall-monitor ↔ 业务服务 | HTTP（Actuator） | Spring Boot Admin 监控 |
| 业务服务 → Logstash | TCP/HTTP | 日志收集 → ES → Kibana |

---

## 七、关键文件索引

| 模块 | 关键文件 |
|------|----------|
| 网关路由 | `mall-gateway/src/main/resources/application.yml` |
| 网关鉴权 | `mall-gateway/src/main/java/com/macro/mall/config/SaTokenConfig.java` |
| 网关白名单 | `mall-gateway/src/main/java/com/macro/mall/config/IgnoreUrlsConfig.java` |
| 认证中心入口 | `mall-auth/src/main/java/com/macro/mall/auth/controller/AuthController.java` |
| 认证 Feign | `mall-auth/src/main/java/com/macro/mall/auth/service/UmsAdminService.java`、`UmsMemberService.java` |
| Demo Feign | `mall-demo/src/main/java/com/macro/mall/demo/service/Feign*.java` |
| RabbitMQ 配置 | `mall-portal/src/main/java/com/macro/mall/portal/config/RabbitMqConfig.java` |
| 队列枚举 | `mall-portal/src/main/java/com/macro/mall/portal/domain/QueueEnum.java` |
| 延迟队列发送方 | `mall-portal/src/main/java/com/macro/mall/portal/component/CancelOrderSender.java` |
| 延迟队列消费方 | `mall-portal/src/main/java/com/macro/mall/portal/component/CancelOrderReceiver.java` |
| Nacos 配置模板 | `config/{admin,gateway,portal,search,demo}/*.yaml` |
