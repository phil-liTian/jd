# mc-cardvoucher 运维指南

## 文档定位

本文覆盖本地启动、环境变量、健康检查和常见启动阻碍。各服务的业务接口验证路径见对应领域 KB。

---

## 运行假设与待验证清单

> 本文档为薄版初稿，基于代码配置推断，未经本地运行验证。

### 环境变量必填项（每个 hostweb 模块）

| 变量 | 说明 | 示例值 |
|------|------|--------|
| `port` | HTTP 服务端口 | `8081`（coupon-api） |
| `spring.profiles.active` | 激活配置（dev/test/simulation/product） | `dev` |
| `logging.config` | 日志配置文件名 | `log4j2-dev.xml` |
| `trace.enabled` | Tracing 开关 | `false`（本地关闭） |
| `kafka.bootstrap-servers` | Kafka 地址（Tracing 用）| 本地可关闭 trace.enabled 后不填 |

### 数据库连接（测试环境）

所有模块测试环境 MySQL 连接串（来自 `*/src/main/prop/test.properties`）：
```
jdbc:mysql://hidden-t.mysql:3306/mc_demo?serverTimezone=Asia/Shanghai&useUnicode=true&characterEncoding=UTF-8&useSSL=false
username: crmuser
```

**注意**：`hidden-t.mysql` 是内网主机名，本地需通过 VPN 或 SSH 隧道访问。

### MongoDB 连接（待补充）

coupon-api 使用 3 个 MongoDB 实例（`CouponMongoConfig`、`CouponExtMongoConfig`、`SpMallMongoConfig`），连接配置在 `*/prop/dev.properties` 中（当前未获取具体配置）。

**待验证**：本地启动时如何绕过 MongoDB 连接（如使用 `MongoAutoConfiguration` 的 lazy 模式或 Mock bean）。

### RabbitMQ（ts-hostweb 必需）

ts 定时发送服务依赖 RabbitMQ（`spring.rabbitmq.host/port/username/password`），本地启动需提供 RabbitMQ 实例或 Mock。

---

## 本地启动步骤（coupon-api 示例）

```bash
# 1. 全量编译（首次）
mvn clean package -DskipTests

# 2. 启动 coupon-api（指定端口和 profile）
mvn -pl mc-coupon-api-hostweb spring-boot:run \
  -Dport=8081 \
  -Dspring.profiles.active=dev \
  -Dlogging.config=log4j2-console.xml

# 3. 健康检查
curl http://127.0.0.1:8081/actuator/health
```

---

## 已知启动阻碍（待验证）

| 阻碍 | 原因 | 绕过方法 |
|------|------|---------|
| 数据库连接失败 | 测试 DB 在内网 | VPN + 测试账号，或 Mock DataSource |
| MongoDB 连接失败 | 内网 MongoDB 实例 | 待确认本地 Mock 方式 |
| RabbitMQ 连接失败 | ts 服务依赖 RabbitMQ | 本地启动 Docker RabbitMQ 或关闭 ts 服务 |
| `circular references` | 配置 `spring.main.allow-circular-references=true` 已设置 | 已配置，不影响启动 |
| Apollo 配置缺失 | coupon-api-service 依赖 Apollo | 本地需配置 Apollo meta server 地址或关闭 Apollo |

---

## 日志路径

各模块使用 log4j2，日志配置由 `logging.config` 注入：
- `log4j2-dev.xml`：开发环境（控制台输出）
- `log4j2-prod.xml`：生产环境（文件输出，路径见配置）
- `log4j2-console.xml`：纯控制台输出（本地调试推荐）

---

## 待补充

- 每个模块本地启动最小依赖（哪些 Mock 可用）
- MongoDB 本地替代方案
- Apollo 本地禁用方式
- 完整测试环境接口验证命令
