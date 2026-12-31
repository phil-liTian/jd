# mall-swarm 项目运行指南

> 适用分支：`master`（Spring Cloud 2025 + Spring Boot 3.5 + Sa-Token）
> JDK：17
> 最后更新：2026-07-03

---

## 一、项目简介

`mall-swarm` 是一套微服务商城系统，包含注册中心、配置中心、API 网关、监控中心、统一认证、后台管理、前台商城、商品搜索等模块。后端基于 Spring Cloud Alibaba 体系，前端为独立的 Vue 项目（`mall-admin-web` / `mall-app-web`），需单独拉取运行。

---

## 二、模块说明

| 模块 | 端口 | 角色 |
|------|------|------|
| `mall-common` | — | 通用工具类与公共代码 |
| `mall-mbg` | — | MyBatis Generator 生成的数据库操作代码 |
| `mall-gateway` | 8201 | Spring Cloud Gateway 网关，统一入口，Sa-Token 鉴权 |
| `mall-auth` | 8401 | 统一认证中心，通过 Feign 转发到 admin/portal |
| `mall-admin` | 8080 | 后台管理系统服务 |
| `mall-portal` | 8085 | 移动端商城服务 |
| `mall-search` | 8081 | 基于 Elasticsearch 的商品搜索服务 |
| `mall-monitor` | 8101 | Spring Boot Admin 监控中心 |
| `mall-demo` | — | 远程调用演示服务（可不启动） |

---

## 三、技术栈与版本

| 组件 | 版本 |
|------|------|
| JDK | 17 |
| Spring Boot | 3.5.14 |
| Spring Cloud | 2025.0.2 |
| Spring Cloud Alibaba | 2025.0.0.0 |
| Sa-Token | 1.42.0 |
| MyBatis | 3.5.19 |
| MySQL Connector | 9.3.0 |
| Druid | 1.2.24 |
| PageHelper | 6.1.1 |
| Knife4j | 4.5.0 |
| SpringDoc OpenAPI | 2.8.17 |
| Spring Boot Admin | 3.5.6 |
| Hutool | 5.8.40 |

---

## 四、中间件依赖

| 中间件 | 默认端口 | 默认账号 | 使用方 |
|--------|----------|----------|--------|
| Nacos | 8848 | — | 全部服务（注册 + 配置中心） |
| MySQL | 3306 | root/root | admin、portal、search |
| Redis | 6379 | 无密码 | gateway、admin、portal（共享会话） |
| MongoDB | 27017 | — | portal |
| Elasticsearch | 9200 | — | search |
| RabbitMQ | 5672 / 15672 | mall/mall | portal（订单延迟队列） |
| Logstash | 4560-4563 | — | 日志收集 |
| Kibana | 5601 | — | 日志可视化 |
| MinIO | 9000 | minioadmin/minioadmin | admin（可选对象存储） |
| Nginx | 80 | — | 前端反向代理 |

---

## 五、启动前置条件

1. **JDK 17** 已安装，`JAVA_HOME` 配置正确。
2. **Maven 3.6+** 已安装（或使用 IDE 自带）。
3. 以下中间件**至少**需要启动：Nacos、MySQL、Redis。其余按需启动：
   - 跑 `mall-search` → 需要 Elasticsearch。
   - 跑 `mall-portal` 完整功能 → 需要 MongoDB、RabbitMQ。
   - 跑日志链路 → 需要 Logstash + Kibana + Elasticsearch。
4. **初始化数据库**：导入 `document/sql/mall.sql` 到 MySQL，库名 `mall`。
5. **导入 Nacos 配置**：将 `config/{admin,gateway,portal,search,demo}/*-dev.yaml` 在 Nacos 控制台创建为对应 dataId 的配置（如 `mall-admin-dev.yaml`），分组使用默认 `DEFAULT_GROUP`。

> 中间件默认连接地址均为 `localhost`，如部署在远程主机，需修改 `application-dev.yml` 与 Nacos 中对应配置。

---

## 六、配置加载机制

每个服务的配置分两层：

1. **本地配置** `src/main/resources/application.yml` + `application-{profile}.yml`：定义端口、Nacos 地址、`spring.config.import` 入口。
2. **Nacos 配置** `mall-{service}-dev.yaml`：定义数据源、Redis、MQ、ES、OSS 等业务配置，支持热更新。

启动时服务先读取本地 `application-dev.yml`，再从 Nacos 拉取 `mall-{service}-dev.yaml` 合并。两份配置中相同的 key，Nacos 优先级更高（覆盖本地）。

---

## 七、运行方式

### 方式 A：本地 IDE 运行（推荐开发期）

1. **启动中间件**：本地或远程启动 Nacos、MySQL、Redis（必须），其余按需。
2. **导入 Nacos 配置**：见上文第五节第 5 步。
3. **构建项目**：

   ```bash
   mvn clean install -DskipTests
   ```
4. **按顺序启动服务**（每个服务对应一个主类，IDE 中右键运行）：

   | 顺序 | 模块 | 主类位置 |
   |------|------|----------|
   | 1 | mall-monitor | `mall-monitor/src/main/java/com/macro/mall/MallMonitorApplication.java` |
   | 2 | mall-gateway | `mall-gateway/src/main/java/com/macro/mall/MallGatewayApplication.java` |
   | 3 | mall-auth | `mall-auth/src/main/java/com/macro/mall/auth/MallAuthApplication.java` |
   | 4 | mall-admin | `mall-admin/src/main/java/com/macro/mall/MallAdminApplication.java` |
   | 5 | mall-portal | `mall-portal/src/main/java/com/macro/mall/portal/MallPortalApplication.java` |
   | 6 | mall-search | `mall-search/src/main/java/com/macro/mall/search/MallSearchApplication.java` |

   > mall-gateway 与 mall-auth 不依赖业务服务，可先起。mall-admin / mall-portal / mall-search 依赖各自的中间件就绪后再起。mall-demo 可不启动。
5. **验证**：见第八节。

### 方式 B：Docker Compose 运行

项目提供两份 compose 文件，先起环境，再起应用。

1. **启动中间件容器**：

   ```bash
   cd document/docker
   docker-compose -f docker-compose-env.yml up -d
   ```

   包含：mysql、redis、nginx、rabbitmq、elasticsearch、logstash、kibana、mongo、nacos-registry。
2. **导入 SQL**：

   ```bash
   docker exec -i mysql mysql -uroot -proot < document/sql/mall.sql
   ```
3. **导入 Nacos 配置**：访问 `http://<host>:8848/nacos/`（默认 nacos/nacos），按 `config/` 目录下的 yaml 文件创建配置。
4. **构建应用镜像并启动**：

   ```bash
   mvn clean package -DskipTests
   docker-compose -f docker-compose-app.yml up -d
   ```

   镜像名约定为 `mall/mall-{service}:1.0-SNAPSHOT`，由 `pom.xml` 中的 `docker-maven-plugin` 在 `package` 阶段构建。
5. **单独重启某服务**（已提供脚本）：

   ```bash
   cd document/sh
   ./mall-admin.sh
   ```

   脚本会 stop + rm 旧容器并以新镜像启动。

> Docker 部署需要 Docker 主机开启远程 API（`docker.host=http://192.168.3.101:2375`，见根 `pom.xml`）。如本地构建镜像，请改成 `localhost:2375` 或关闭远程构建直接 `docker build`。

### 方式 C：Kubernetes 运行

`document/k8s/` 下为每个服务提供 `deployment` + `service` 两份 yaml，按顺序 apply：

```bash
kubectl apply -f document/k8s/mall-monitor-deployment.yaml
kubectl apply -f document/k8s/mall-monitor-service.yaml
kubectl apply -f document/k8s/mall-gateway-deployment.yaml
kubectl apply -f document/k8s/mall-gateway-service.yaml
kubectl apply -f document/k8s/mall-auth-deployment.yaml
kubectl apply -f document/k8s/mall-auth-service.yaml
kubectl apply -f document/k8s/mall-admin-deployment.yaml
kubectl apply -f document/k8s/mall-admin-service.yaml
kubectl apply -f document/k8s/mall-portal-deployment.yaml
kubectl apply -f document/k8s/mall-portal-service.yaml
kubectl apply -f document/k8s/mall-search-deployment.yaml
kubectl apply -f document/k8s/mall-search-service.yaml
```

前置依赖：集群中已部署 Nacos、MySQL、Redis、ES、Mongo、RabbitMQ（可通过 Helm 或独立部署），且镜像已推送到集群可访问的镜像仓库。

---

## 八、运行验证

启动成功后，访问以下地址：

| 服务 | 地址 | 说明 |
|------|------|------|
| Nacos 控制台 | http://localhost:8848/nacos/ | 默认账号 nacos/nacos，查看服务注册列表 |
| Spring Boot Admin | http://localhost:8101 | 账号 macro/123456，监控各服务健康 |
| 网关 API 文档聚合 | http://localhost:8201/doc.html | Knife4j 聚合所有服务文档 |
| 单服务文档 | http://localhost:8080/swagger-ui.html 等 | 各业务服务独立文档 |
| Kibana | http://localhost:5601 | 日志查询（需启动 ELK） |

**接口自测**（后台登录示例）：

```bash
curl -X POST 'http://localhost:8201/mall-auth/auth/login?clientId=admin&username=admin&password=macro123'
```

返回 `data.token` 即登录成功。后续请求在 Header 携带 `Authorization: Bearer <token>`。

---

## 九、配置项调整清单（本地运行时常见）

| 配置项 | 文件位置 | 默认值 |
|--------|----------|--------|
| MySQL 地址/账号 | `config/admin/mall-admin-dev.yaml`、`config/portal/mall-portal-dev.yaml`、`config/search/mall-search-dev.yaml` | `localhost:3306`，root/root |
| Redis 地址 | `config/gateway/mall-gateway-dev.yaml` 等 | `localhost:6379` |
| Nacos 地址 | 各服务 `application-dev.yml` | `localhost:8848` |
| RabbitMQ | `config/portal/mall-portal-dev.yaml` | `localhost:5672`，mall/mall，vhost `/mall` |
| Elasticsearch | `config/search/mall-search-dev.yaml` | `localhost:9200` |
| MongoDB | `config/portal/mall-portal-dev.yaml` | `localhost:27017`，db `mall-port` |
| OSS / MinIO | `config/admin/mall-admin-dev.yaml` | OSS 用占位符；MinIO `localhost:9000` |
| Logstash | `config/admin/mall-admin-dev.yaml` 等 | `localhost` |
| Sa-Token JWT 密钥 | `mall-admin/.../application.yml` 等 | `sa-secret-key123`（生产请替换） |

> 修改 Nacos 中的配置后会自动热更新；修改本地 `application.yml` 需重启服务。

---

## 十、常见问题

1. **服务启动报 Nacos 连接失败**：先确认 Nacos 已启动且 `localhost:8848` 可访问；若 Nacos 在远程，需修改各服务 `application-dev.yml` 的 `server-addr`。
2. **登录返回 401 / 权限不足**：检查 Redis 是否连通，`path_resource_map` 是否已写入 Redis（由 `mall-admin` 启动时加载资源列表初始化）。
3. **mall-search 报 ES 连接错误**：确认 ES 7.17.3 已启动，且 `spring.elasticsearch.uris` 指向正确地址。
4. **mall-portal 下单后订单未取消**：检查 RabbitMQ 是否启动、`/mall` vhost 与 `mall/mall` 用户是否存在；延迟队列依赖死信转发，确认队列声明正确。
5. **Docker 构建镜像失败**：根 `pom.xml` 中 `docker.host` 默认指向 `192.168.3.101:2375`，本地构建需改为本机 Docker 地址或使用 Docker Desktop 默认 socket。
6. ** Knife4j 文档空白**：先确认 mall-gateway 已注册到 Nacos，且 `knife4j.gateway.enabled=true`、`strategy=discover`。

---

## 十一、关键文件索引

| 用途 | 路径 |
|------|------|
| 项目根 POM | `pom.xml` |
| 网关路由与白名单 | `mall-gateway/src/main/resources/application.yml` |
| 网关 Sa-Token 过滤器 | `mall-gateway/src/main/java/com/macro/mall/config/SaTokenConfig.java` |
| 各服务 Nacos 配置模板 | `config/{admin,gateway,portal,search,demo}/*-dev.yaml` |
| 数据库初始化脚本 | `document/sql/mall.sql` |
| 中间件 compose | `document/docker/docker-compose-env.yml` |
| 应用 compose | `document/docker/docker-compose-app.yml` |
| 服务重启脚本 | `document/sh/mall-{service}.sh` |
| K8s 部署文件 | `document/k8s/mall-{service}-{deployment,service}.yaml` |
| ELK 配置 | `document/elk/logstash.conf`、`logback-spring.xml` |
| 通信流程参考 | `COMMUNICATION_FLOW.md` |
