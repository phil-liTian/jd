# 配置文件规范

> 适用于 mc-model-engine 各可启动服务模块（service / task / mp）的 `src/main/resources/application.properties`。

---

## 分组顺序标准

所有服务的 `application.properties` 统一采用以下分组顺序，按从上到下排列。各服务按实际拥有的块保留，没有的块不写：

| 序号 | 分组 | 分隔线 |
|------|------|--------|
| 1 | Spring 基础 | `# ===== Spring 基础 =====` |
| 2 | 应用元信息 | `# ===== 应用元信息 =====` |
| 3 | 服务/容器 | `# ===== 服务/容器 =====` |
| 4 | 日志 | `# ===== 日志 =====` |
| 5 | 监控 Actuator | `# ===== 监控 Actuator =====` |
| 6 | 中间件（MongoDB / Redis） | `# ===== 中间件 =====` |
| 7 | Tracing | `# ===== Tracing =====` |
| 8 | 业务相关 | `# ===== 业务相关 =====` |

### 各分组含义

- **Spring 基础**：Spring 框架级开关与匹配策略（`spring.main.*`、`spring.mvc.*`、`spring.profiles.active`）。
- **应用元信息**：应用名、描述（`spring.application.name`、`spring.application.desc`），用于 tracing 检索。
- **服务/容器**：内嵌容器与端口（`server.port`、`server.tomcat.*`）。
- **日志**：日志配置入口（`logging.config`）。
- **监控 Actuator**：actuator 端点与暴露策略（`management.*`、`endpoints.*`）。
- **中间件**：MongoDB、Redis 等数据存储连接。
- **Tracing**：链路追踪相关（`trace.*`、`tracing.*`、`request.wrapper`）。
- **业务相关**：业务自定义配置（如 retrofit 连接池、外部 API 地址等）。

---

## 注释规约

1. **统一使用中文注释**，禁止 `\uXXXX` Unicode 转义。
   - ✅ `# 在 tracing 中可用该英文名称搜索`
   - ❌ `#在tracing中可以用该英文名称搜索`
2. **每个分组前用分隔线标注**：`# ===== 分组名 =====`。
3. 块内配置项之间不留多余空行；**块与块之间空一行**。
4. 必要时在配置项上方加单行中文注释说明用途（非显而易见的配置项）。

---

## 占位符变量约定

配置文件中的 `${...}` 占位符为**外部注入变量**，由部署环境（启动参数 / 配置中心 / 环境变量）提供，**不在本文件硬编码**：

| 占位符 | 含义 |
|--------|------|
| `${spring.profiles.active}` | 激活的 profile，启动时注入 |
| `${port}` | 服务端口，启动时注入 |
| `${logging.config}` | 日志配置文件路径，启动时注入 |
| `${mongo.photobonus.uri}` | MongoDB 连接串，部署环境注入 |
| `${spring.data.redis.*}` | Redis 连接信息，部署环境注入 |
| `${trace.enabled}` | tracing 开关，部署环境注入 |
| `${kafka.bootstrap-servers}` | Kafka 地址，部署环境注入 |
| `${user.api.url}` | 用户服务地址，部署环境注入 |

新增配置如需环境差异化，沿用 `${...}` 占位符方式，不要在文件中写死。

---

## 各服务对齐说明

不强制三服务配置项完全一致——**tracing / redis / retrofit / user.api.url 等"能力相关"配置按各服务实际使用情况保留**，不强行补齐：

| 块 | task | service | mp |
|----|------|---------|-----|
| Spring 基础 | ✅ | ✅ | ✅ |
| 应用元信息 | ✅ | ✅ | ✅ |
| 服务/容器 | ✅ | ✅ | ✅ |
| 日志 | ✅ | ✅ | ✅ |
| 监控 Actuator | ✅ | ✅ | ✅ |
| 中间件 - MongoDB | ✅ | ✅ | ✅ |
| 中间件 - Redis | ✅ | ✅ | ✅ |
| Tracing | ❌ | ✅ | ✅ |
| 业务相关 | ❌ | ❌ | ✅ |

> 注：task 模块当前也配置了 Redis，按其实际使用保留。

---

## 新增配置的流程

1. 判断配置项属于上述 8 个分组中的哪一类。
2. 放到对应分组内，保持分组顺序。
3. 非显而易见的配置项加中文注释说明用途。
4. 若为环境差异化配置，用 `${...}` 占位符，不硬编码。
5. 禁止使用 `\uXXXX` 转义。

---

## ❌ 禁止

- 使用 `\uXXXX` Unicode 转义写注释
- 跳过分隔线直接堆叠不同分组的配置项
- 在配置文件中硬编码本应由环境注入的值（端口、连接串、地址等）
- 块内配置项之间留多余空行
