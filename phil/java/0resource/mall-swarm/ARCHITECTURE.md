# mall-swarm 架构图

> 技术栈：Java 17 · Spring Boot 3.5.14 · Spring Cloud 2025.0.2 · Spring Cloud Alibaba 2025.0.0.0 · Sa-Token 1.42.0 · MyBatis 3.5.19
> 代码基准：仓库当前 `master`

---

## 一、整体架构

```mermaid
flowchart TB
    subgraph CLIENT["客户端层"]
        WEB["mall-admin-web<br/>后台管理前端"]
        APP["mall-app-web<br/>移动端商城"]
    end

    subgraph GW["网关层"]
        GATEWAY["mall-gateway :8201<br/>Spring Cloud Gateway (WebFlux)<br/>路由转发 · Sa-Token 鉴权 · knife4j 聚合文档"]
    end

    subgraph BIZ["业务服务层"]
        AUTH["mall-auth :8401<br/>统一认证中心"]
        ADMIN["mall-admin :8080<br/>后台管理服务"]
        PORTAL["mall-portal :8085<br/>前台商城服务"]
        SEARCH["mall-search :8081<br/>商品搜索服务"]
        DEMO["mall-demo :8082<br/>Feign 调用示例"]
    end

    subgraph INFRA["注册 / 配置中心"]
        NACOS["Nacos :8848<br/>服务注册 + 配置中心"]
    end

    subgraph DATA["数据与中间件层"]
        MYSQL[("MySQL :3306<br/>mall 库")]
        REDIS[("Redis :6379<br/>会话 + 缓存")]
        MONGO[("MongoDB :27017<br/>mall-port")]
        ES[("Elasticsearch :9200<br/>pms 索引")]
        MQ[["RabbitMQ :5672<br/>vhost /mall"]]
        OSS["阿里云 OSS / MinIO :9000<br/>对象存储"]
    end

    subgraph OPS["监控与日志"]
        MONITOR["mall-monitor :8101<br/>Spring Boot Admin Server"]
        LOGSTASH["Logstash → ES → Kibana"]
    end

    WEB --> GATEWAY
    APP --> GATEWAY

    GATEWAY -->|"lb://mall-auth"| AUTH
    GATEWAY -->|"lb://mall-admin"| ADMIN
    GATEWAY -->|"lb://mall-portal"| PORTAL
    GATEWAY -->|"lb://mall-search"| SEARCH
    GATEWAY -->|"lb://mall-demo"| DEMO

    AUTH -.->|"Feign POST /admin/login"| ADMIN
    AUTH -.->|"Feign POST /sso/login"| PORTAL
    DEMO -.->|Feign| ADMIN
    DEMO -.->|Feign| PORTAL
    DEMO -.->|Feign| SEARCH

    GATEWAY <--> NACOS
    AUTH <--> NACOS
    ADMIN <--> NACOS
    PORTAL <--> NACOS
    SEARCH <--> NACOS
    DEMO <--> NACOS
    MONITOR <--> NACOS

    GATEWAY --> REDIS
    ADMIN --> MYSQL
    ADMIN --> REDIS
    ADMIN --> OSS
    PORTAL --> MYSQL
    PORTAL --> REDIS
    PORTAL --> MONGO
    PORTAL --> MQ
    SEARCH --> MYSQL
    SEARCH --> ES
    DEMO --> MYSQL

    MONITOR -.->|"Actuator 采集"| ADMIN
    MONITOR -.->|"Actuator 采集"| PORTAL
    MONITOR -.->|"Actuator 采集"| SEARCH
    MONITOR -.->|"Actuator 采集"| GATEWAY

    ADMIN -.-> LOGSTASH
    PORTAL -.-> LOGSTASH
    SEARCH -.-> LOGSTASH
    GATEWAY -.-> LOGSTASH
```

实线 = 同步调用 / 数据读写，虚线 = 旁路（Feign、监控采集、日志上报）。

---

## 二、服务一览

| 服务 | 端口 | 职责 | 关键依赖 |
|------|------|------|----------|
| `mall-gateway` | 8201 | 统一入口，路由 + 鉴权 + API 文档聚合 | Redis |
| `mall-auth` | 8401 | 统一认证中心，按 `clientId` 分发登录 | 无（纯 Feign 转发） |
| `mall-admin` | 8080 | 后台管理：商品 / 订单 / 营销 / 权限 / 内容 | MySQL、Redis、OSS、MinIO |
| `mall-portal` | 8085 | 前台商城：首页 / 商品 / 购物车 / 订单 / 会员 / 支付 | MySQL、Redis、MongoDB、RabbitMQ |
| `mall-search` | 8081 | 商品搜索，MySQL → ES 同步 | MySQL、Elasticsearch |
| `mall-demo` | 8082 | OpenFeign 远程调用演示 | MySQL |
| `mall-monitor` | 8101 | Spring Boot Admin Server，经 Nacos 自动纳管 | 无 |

---

## 三、Maven 模块依赖

```mermaid
flowchart BT
    COMMON["mall-common<br/>CommonResult · 全局异常 · RedisService<br/>WebLogAspect · logback-spring.xml"]
    MBG["mall-mbg<br/>MyBatis Generator 产物<br/>约 80 个 Mapper + Model"]

    MBG --> COMMON
    ADMIN["mall-admin"] --> MBG
    PORTAL["mall-portal"] --> MBG
    SEARCH["mall-search"] --> MBG
    DEMO["mall-demo"] --> MBG
    AUTH["mall-auth"] --> COMMON
    GATEWAY["mall-gateway"] --> COMMON
    MONITOR["mall-monitor"]

    MONITOR -.->|"不依赖任何内部模块"| MONITOR
```

- `mall-gateway` / `mall-auth` 依赖 `mall-common` 时排除了 `spring-boot-starter-web`（网关是 WebFlux 响应式栈，不能引入 Servlet 容器）。
- `mall-monitor` 独立，只有 web + nacos-discovery + spring-boot-admin-server + security。

---

## 四、业务域划分

```mermaid
flowchart LR
    subgraph A["mall-admin（后台）"]
        PMS["PMS 商品<br/>品牌 · SPU · 属性 · 分类 · SKU 库存"]
        UMS_A["UMS 权限<br/>管理员 · 角色 · 菜单 · 资源 · 会员等级"]
        OMS_A["OMS 订单<br/>订单 · 退货申请 · 退货原因 · 订单设置"]
        SMS["SMS 营销<br/>优惠券 · 秒杀 · 首页广告与推荐"]
        CMS["CMS 内容<br/>专题 · 优选专区"]
        FILE["文件<br/>OSS 直传 · MinIO"]
    end

    subgraph P["mall-portal（前台）"]
        HOME["首页聚合"]
        PROD["商品 / 品牌浏览"]
        CART["购物车"]
        ORDER["订单 · 退货 · 支付宝沙箱"]
        MEMBER["会员 · 优惠券 · 收货地址"]
        BEHAVIOR["行为数据<br/>浏览历史 · 收藏 · 品牌关注"]
    end

    subgraph S["mall-search（搜索）"]
        ESIDX["EsProduct<br/>index=pms · ik_max_word"]
    end

    BEHAVIOR -.->|MongoDB| M[("mall-port")]
    ESIDX -.->|"EsProductDao 查 MySQL<br/>saveAll 写入"| ESDB[("Elasticsearch")]
```

三个业务服务**之间没有任何 Feign 直调**，全仓 `@FeignClient` 只出现在 `mall-auth`（2 处）和 `mall-demo`（3 处）。它们之间的耦合靠共享 MySQL `mall` 库完成。

---

## 五、网关请求处理链路

```mermaid
flowchart TB
    REQ["客户端请求<br/>Authorization: Bearer token"] --> ROUTE

    ROUTE{"路由匹配<br/>Path=/mall-xxx/**"} -->|未命中| R404["404"]
    ROUTE -->|命中| STRIP["StripPrefix=1<br/>剥离第一段路径"]
    STRIP --> WHITE{"白名单命中？<br/>IgnoreUrlsConfig"}

    WHITE -->|是| LB
    WHITE -->|否| SCOPE{"路径归属"}

    SCOPE -->|"/mall-portal/**"| MLOGIN["StpMemberUtil.checkLogin()<br/>会员登录态"]
    SCOPE -->|"/mall-admin/**"| ALOGIN["StpUtil.checkLogin()<br/>管理员登录态"]

    MLOGIN --> PERM
    ALOGIN --> PERM

    PERM{"path_resource_map 命中？<br/>AntPathMatcher"} -->|是| CHECK["StpUtil.checkPermissionOr(...)"]
    PERM -->|否| LB
    CHECK -->|通过| LB
    CHECK -->|不通过| R403["403 无权限"]

    LB["Nacos 拉取实例列表<br/>lb:// 负载均衡"] --> SVC["目标业务服务"]

    MLOGIN -.->|读| REDIS[("Redis")]
    ALOGIN -.->|读| REDIS
    PERM -.->|读| REDIS
```

路由表（`mall-gateway/src/main/resources/application.yml`）：

| 路径前缀 | 目标 | 过滤器 |
|----------|------|--------|
| `/mall-auth/**` | `lb://mall-auth` | StripPrefix=1 |
| `/mall-admin/**` | `lb://mall-admin` | StripPrefix=1 |
| `/mall-portal/**` | `lb://mall-portal` | StripPrefix=1 |
| `/mall-search/**` | `lb://mall-search` | StripPrefix=1 |
| `/mall-demo/**` | `lb://mall-demo` | StripPrefix=1 |

主要白名单：`/mall-auth/**`、`/mall-search/**`、`/mall-portal/{sso/login,sso/register,sso/getAuthCode,home/**,product/**,brand/**,alipay/**}`、`/mall-admin/{admin/login,admin/register,minio/upload}`、`/actuator/**`、Swagger 文档相关。

---

## 六、典型时序

### 6.1 后台管理员登录

```mermaid
sequenceDiagram
    participant W as mall-admin-web
    participant G as mall-gateway
    participant A as mall-auth
    participant AD as mall-admin
    participant R as Redis

    W->>G: POST /mall-auth/auth/login?clientId=admin
    Note over G: /mall-auth/** 在白名单，直接放行
    G->>A: lb://mall-auth → POST /auth/login
    Note over A: 按 clientId 分发
    A->>AD: Feign POST /admin/login
    AD->>AD: 校验密码
    AD->>R: Sa-Token 写入登录态
    AD-->>A: token
    A-->>G: CommonResult(token)
    G-->>W: token
```

### 6.2 带权限校验的受保护接口

```mermaid
sequenceDiagram
    participant W as mall-admin-web
    participant G as mall-gateway
    participant R as Redis
    participant AD as mall-admin

    W->>G: GET /mall-admin/admin/info（Bearer token）
    G->>R: 校验 token 有效性
    G->>R: 读 path_resource_map
    Note over G: /admin/info → 需 ums:admin:info
    G->>G: StpUtil.checkPermissionOr(...)
    G->>AD: lb://mall-admin → GET /admin/info
    AD-->>G: 用户信息
    G-->>W: CommonResult
```

### 6.3 下单与超时自动取消

```mermaid
sequenceDiagram
    participant APP as mall-app-web
    participant G as mall-gateway
    participant P as mall-portal
    participant DB as MySQL
    participant MQ as RabbitMQ

    APP->>G: POST /mall-portal/order/generateOrder
    G->>G: StpMemberUtil.checkLogin()
    G->>P: lb://mall-portal
    P->>DB: 写订单 + 订单商品（待支付）
    P->>MQ: CancelOrderSender 发送带 TTL 的消息
    Note over MQ: 进入 mall.order.cancel.ttl<br/>exchange = mall.order.direct.ttl
    P-->>APP: 订单创建成功

    Note over MQ: TTL 到期（如 30 分钟未支付）
    MQ->>MQ: 死信转发 → mall.order.cancel
    MQ->>P: CancelOrderReceiver.handle(orderId)
    P->>DB: 订单置为已取消 + 解锁库存
```

> 另有 `OrderTimeOutCancelTask` 定时扫描作为兜底方案，主流程走 RabbitMQ 死信延迟队列。

---

## 七、中间件使用矩阵

| | MySQL | Redis | MongoDB | ES | RabbitMQ | OSS/MinIO | Logstash |
|---|:--:|:--:|:--:|:--:|:--:|:--:|:--:|
| mall-gateway | | ✅ 会话 + 权限映射 | | | | | ✅ |
| mall-auth | | | | | | | |
| mall-admin | ✅ | ✅ | | | | ✅ | ✅ |
| mall-portal | ✅ | ✅ | ✅ 行为数据 | | ✅ 订单延迟队列 | | ✅ |
| mall-search | ✅ 数据源 | | | ✅ 索引 | | | ✅ |
| mall-demo | ✅ | | | | | | ✅ |
| mall-monitor | | | | | | | |

Redis 关键用途：

| 使用方 | 用途 |
|--------|------|
| gateway | Sa-Token 会话校验、`path_resource_map`（URL → 所需权限） |
| admin | 管理员 token、权限与资源缓存 |
| portal | 会员 token、短信验证码、订单号生成 |

网关与业务服务**共享同一 Redis 实例**，这是登录态能在网关层直接识别、无需回源业务服务的前提。

---

## 八、配置管理

```mermaid
flowchart LR
    subgraph LOCAL["服务本地"]
        BOOT["application.yml<br/>端口 · 服务名 · 路由 · Sa-Token"]
        PROF["application-{dev,prod}.yml<br/>Nacos 地址 + config.import"]
    end

    subgraph NACOS["Nacos :8848"]
        CFG["mall-{service}-{env}.yaml<br/>数据源 · 中间件 · 业务开关<br/>refreshEnabled=true 热更新"]
        REG["服务注册表"]
    end

    REPO["仓库 config/ 目录<br/>admin · gateway · portal · search · demo"] -->|"手工导入"| CFG
    PROF -->|拉取| CFG
    BOOT --> SVC["服务实例"]
    CFG --> SVC
    SVC -->|注册 + 心跳| REG
```

两个需要注意的点：

- `config/` 目录下**没有 auth 子目录**，但 `mall-auth/application-dev.yml` 仍然 `import: nacos:mall-auth-dev.yaml`，首次部署需手工在 Nacos 建这条配置，否则启动失败。
- `mall-monitor` 不走 Nacos 配置中心，只用 Nacos 做服务发现，配置全在本地 `application-dev.yml`。

---

## 九、环境差异

| 维度 | dev | prod |
|------|-----|------|
| 中间件地址 | `localhost` | 容器名 `db` / `redis` / `mongo` / `rabbit` / `es` / `minio` / `logstash` |
| 日志上报 | `enableInnerLog: false` | 开启，日志落盘 `/var/logs` |
| MQ | 基础配置 | 额外开启 publisher-confirms |
| 镜像 | 本地启动 | `docker-maven-plugin` 构建，基础镜像 `openjdk:17`，`-Dspring.profiles.active=prod` |

---

## 十、关键文件索引

| 关注点 | 文件 |
|--------|------|
| 网关路由 / 白名单 | `mall-gateway/src/main/resources/application.yml` |
| 网关鉴权过滤器 | `mall-gateway/.../config/SaTokenConfig.java` |
| 白名单加载 | `mall-gateway/.../config/IgnoreUrlsConfig.java` |
| 认证分发 | `mall-auth/.../controller/AuthController.java` |
| 认证 Feign | `mall-auth/.../service/UmsAdminService.java`、`UmsMemberService.java` |
| MQ 配置与收发 | `mall-portal/.../config/RabbitMqConfig.java`、`component/CancelOrder{Sender,Receiver}.java`、`domain/QueueEnum.java` |
| ES 同步 | `mall-search/.../dao/EsProductDao.java`、`service/impl/EsProductServiceImpl.java` |
| 统一响应 / 异常 | `mall-common/.../api/CommonResult.java`、`exception/GlobalExceptionHandler.java` |
| 日志接入 | `mall-common/src/main/resources/logback-spring.xml` |
| Nacos 配置模板 | `config/{admin,gateway,portal,search,demo}/*.yaml` |
