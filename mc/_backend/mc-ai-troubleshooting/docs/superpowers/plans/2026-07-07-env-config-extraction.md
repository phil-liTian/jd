# 环境配置提取到 prop 文件 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 将 `application.properties` 中 12 项环境相关配置提取到 `prop/{dev,test,product}.properties`，复用现有 Maven profile + `@..@` 资源过滤机制。

**Architecture:** 纯配置提取，零业务逻辑改动。Maven 构建时 `maven-resources-plugin` 用 `prop/${env}.properties` 中的值替换 `application.properties` 里的 `@var@` 占位符。Java 侧仅 `DifyDocQueryTool` 去掉两个 `@Value` 默认值（值已由 prop 注入，不再需要 `${...:default}` 兜底）。

**Tech Stack:** Spring Boot 3.3.5、Maven resources filtering、`@Value` 注入。

**关于测试:** 本任务为配置文件迁移，无可单元测试的业务逻辑。验证方式为：构建后解压 jar，检查 `application.properties` 中占位符是否被正确替换为 prop 文件中的值。这是对配置正确性的端到端验证，等价于"运行测试"。

---

## 文件结构

| 文件 | 责任 | 操作 |
|---|---|---|
| `mc-gateway/src/main/prop/dev.properties` | dev 环境配置值 | 追加 12 个 key |
| `mc-gateway/src/main/prop/test.properties` | test 环境配置值 | 追加 12 个 key |
| `mc-gateway/src/main/prop/product.properties` | product 环境配置值（暂填测试值） | 追加 12 个 key |
| `mc-gateway/src/main/resources/application.properties` | 主配置，环境项改 `@..@` 占位 | 修改 12 行 |
| `mc-tools/src/main/java/cn/mallcoo/ai/tools/impl/DifyDocQueryTool.java` | Dify 工具 | 去掉 2 个 `@Value` 默认值 |

三个 prop 文件本次都填**测试环境值**（product 后续由用户补生产值）。

---

### Task 1: 追加 dev.properties 配置项

**Files:**
- Modify: `mc-gateway/src/main/prop/dev.properties`

- [ ] **Step 1: 追加配置项**

在 `mc-gateway/src/main/prop/dev.properties` 末尾追加（保留原有 `mpuser.api.url` 行不动）。完整文件内容：

```properties
# 开发环境：mpuser 认证服务地址（测试环境认证域）
mpuser.api.url=http://mpauth.service-t.mallcoo.cn/

# ========================= MongoDB =========================
mongo.uri=mongodb://imuser:9AyNvBwnDj@master-t.stand4.mongo:29003/IM?authSource=admin&replicaSet=teststand4
mongo.database=IM

# ========================= Redis ===========================
redis.host=master-t.redis
redis.password=ls9PlY978jgYrw6

# ========================= Dify ============================
dify.base-url=http://dify-new-t.mallcoo.cn/v1
dify.api-key=dataset-QpOaXa73cPmoEKxubjqlGpy8

# ========================= 上传 ============================
upload.url=https://upload3-t.mallcoo.cn

# ======================= 工具层 URL ========================
tools.biz-log-url=https://mp-t.mallcoo.cn/api/mkassist/queryAll/list
tools.trace-url=https://mp-t.mallcoo.cn/api/bizlog/userQuery/getTraceLogs
tools.operate-log-url=https://mp-t.mallcoo.cn/api/bizlog/bizlog/getLatestAndAdjacentLogRecord
tools.server-log-url=https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck
tools.central-log-url=https://mp-t.mallcoo.cn/api/bizlog/userQuery/getBasicInfoList
```

- [ ] **Step 2: Commit**

```bash
git add mc-gateway/src/main/prop/dev.properties
git commit -m "feat(config): dev 环境配置提取到 prop 文件"
```

---

### Task 2: 追加 test.properties 配置项

**Files:**
- Modify: `mc-gateway/src/main/prop/test.properties`

- [ ] **Step 1: 追加配置项**

在 `mc-gateway/src/main/prop/test.properties` 末尾追加（保留原有 `mpuser.api.url` 行不动）。完整文件内容：

```properties
# 测试环境：mpuser 认证服务地址
mpuser.api.url=http://mpauth.service-t.mallcoo.cn/

# ========================= MongoDB =========================
mongo.uri=mongodb://imuser:9AyNvBwnDj@master-t.stand4.mongo:29003/IM?authSource=admin&replicaSet=teststand4
mongo.database=IM

# ========================= Redis ===========================
redis.host=master-t.redis
redis.password=ls9PlY978jgYrw6

# ========================= Dify ============================
dify.base-url=http://dify-new-t.mallcoo.cn/v1
dify.api-key=dataset-QpOaXa73cPmoEKxubjqlGpy8

# ========================= 上传 ============================
upload.url=https://upload3-t.mallcoo.cn

# ======================= 工具层 URL ========================
tools.biz-log-url=https://mp-t.mallcoo.cn/api/mkassist/queryAll/list
tools.trace-url=https://mp-t.mallcoo.cn/api/bizlog/userQuery/getTraceLogs
tools.operate-log-url=https://mp-t.mallcoo.cn/api/bizlog/bizlog/getLatestAndAdjacentLogRecord
tools.server-log-url=https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck
tools.central-log-url=https://mp-t.mallcoo.cn/api/bizlog/userQuery/getBasicInfoList
```

- [ ] **Step 2: Commit**

```bash
git add mc-gateway/src/main/prop/test.properties
git commit -m "feat(config): test 环境配置提取到 prop 文件"
```

---

### Task 3: 追加 product.properties 配置项（暂填测试值）

**Files:**
- Modify: `mc-gateway/src/main/prop/product.properties`

- [ ] **Step 1: 追加配置项**

在 `mc-gateway/src/main/prop/product.properties` 末尾追加（保留原有 `mpuser.api.url` 行不动）。本次暂填测试环境值，生产值后续由用户补充。完整文件内容：

```properties
# 生产环境：mpuser 认证服务地址
mpuser.api.url=http://mpauth.service.mallcoo.cn/

# 以下为测试环境值占位，生产值待补充
# TODO: 补充生产环境真实值（Mongo/Redis/Dify/工具层 URL）

# ========================= MongoDB =========================
mongo.uri=mongodb://imuser:9AyNvBwnDj@master-t.stand4.mongo:29003/IM?authSource=admin&replicaSet=teststand4
mongo.database=IM

# ========================= Redis ===========================
redis.host=master-t.redis
redis.password=ls9PlY978jgYrw6

# ========================= Dify ============================
dify.base-url=http://dify-new-t.mallcoo.cn/v1
dify.api-key=dataset-QpOaXa73cPmoEKxubjqlGpy8

# ========================= 上传 ============================
upload.url=https://upload3-t.mallcoo.cn

# ======================= 工具层 URL ========================
tools.biz-log-url=https://mp-t.mallcoo.cn/api/mkassist/queryAll/list
tools.trace-url=https://mp-t.mallcoo.cn/api/bizlog/userQuery/getTraceLogs
tools.operate-log-url=https://mp-t.mallcoo.cn/api/bizlog/bizlog/getLatestAndAdjacentLogRecord
tools.server-log-url=https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck
tools.central-log-url=https://mp-t.mallcoo.cn/api/bizlog/userQuery/getBasicInfoList
```

- [ ] **Step 2: Commit**

```bash
git add mc-gateway/src/main/prop/product.properties
git commit -m "feat(config): product 环境配置占位（暂填测试值，待补生产值）"
```

---

### Task 4: 修改 application.properties 用 @..@ 占位

**Files:**
- Modify: `mc-gateway/src/main/resources/application.properties`

- [ ] **Step 1: 替换 MongoDB 配置**

将 `mc-gateway/src/main/resources/application.properties` 中：

```properties
# MongoDB
spring.data.mongodb.uri=mongodb://imuser:${MONGO_PASSWORD:9AyNvBwnDj}@master-t.stand4.mongo:29003/IM?authSource=admin&replicaSet=teststand4
spring.data.mongodb.database=IM
```

替换为：

```properties
# MongoDB（由 prop/${env}.properties 经 @..@ 过滤注入）
spring.data.mongodb.uri=@mongo.uri@
spring.data.mongodb.database=@mongo.database@
```

- [ ] **Step 2: 替换 Redis host 与 password**

将：

```properties
# Redis
spring.data.redis.host=master-t.redis
spring.data.redis.port=6379
spring.data.redis.password=${REDIS_PASSWORD:ls9PlY978jgYrw6}
```

替换为：

```properties
# Redis（host/password 由 prop 注入，port/database/池配置环境无关留此）
spring.data.redis.host=@redis.host@
spring.data.redis.port=6379
spring.data.redis.password=@redis.password@
```

- [ ] **Step 3: 替换 Dify 配置**

将：

```properties
# ========================= Dify ============================
mallcoo.dify.base-url=http://dify-new-t.mallcoo.cn/v1
mallcoo.dify.api-key=${DIFY_API_KEY:dataset-QpOaXa73cPmoEKxubjqlGpy8}
```

替换为：

```properties
# ========================= Dify ============================
mallcoo.dify.base-url=@dify.base-url@
mallcoo.dify.api-key=@dify.api-key@
```

- [ ] **Step 4: 替换上传 URL**

将：

```properties
# ======================== 上传 =============================
mallcoo.upload.url=${UPLOAD_URL:https://upload3-t.mallcoo.cn}
mallcoo.upload.folder=troubleshoot-images
```

替换为：

```properties
# ======================== 上传 =============================
mallcoo.upload.url=@upload.url@
mallcoo.upload.folder=troubleshoot-images
```

- [ ] **Step 5: 替换工具层 5 个 URL**

将：

```properties
# ======================= 工具层 URL ========================
mallcoo.tools.biz-log-url=https://mp-t.mallcoo.cn/api/mkassist/queryAll/list
mallcoo.tools.trace-url=https://mp-t.mallcoo.cn/api/bizlog/userQuery/getTraceLogs
mallcoo.tools.operate-log-url=https://mp-t.mallcoo.cn/api/bizlog/bizlog/getLatestAndAdjacentLogRecord
mallcoo.tools.server-log-url=https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck
mallcoo.tools.central-log-url=https://mp-t.mallcoo.cn/api/bizlog/userQuery/getBasicInfoList
```

替换为：

```properties
# ======================= 工具层 URL ========================
mallcoo.tools.biz-log-url=@tools.biz-log-url@
mallcoo.tools.trace-url=@tools.trace-url@
mallcoo.tools.operate-log-url=@tools.operate-log-url@
mallcoo.tools.server-log-url=@tools.server-log-url@
mallcoo.tools.central-log-url=@tools.central-log-url@
```

- [ ] **Step 6: 确认未误改保留项**

检查 `application.properties` 中以下项**未被改动**（仍保留原样）：
- `mallcoo.agent.model-name=${AGENT_MODEL:DeepSeek-V4-Flash}` （保留 `${ENV}`）
- `mallcoo.agent.providers[0].base-url=${AI_GATEWAY_URL:https://modelservice.jdcloud.com}` （保留 `${ENV}`）
- `mallcoo.agent.providers[0].api-key=${AI_GATEWAY_API_KEY:pk-532d4646-5557-414e-95ad-aa65676588f5}` （保留 `${ENV}`）
- `mallcoo.agent.providers[0].code/name/models[]` （环境无关）
- `mallcoo.agent.max-loop-rounds=8` （环境无关）
- `mallcoo.upload.folder=troubleshoot-images` （环境无关）
- `spring.data.redis.port/database/timeout/lettuce池` （环境无关）
- `user.api.url=@mpuser.api.url@` （原有 `@..@`，不动）
- `server.port`、`management.*`、`retrofit.pool.*`、`jackson.*`、`logging.level.*`、`site.id`

- [ ] **Step 7: Commit**

```bash
git add mc-gateway/src/main/resources/application.properties
git commit -m "feat(config): application.properties 环境项改 @..@ 占位"
```

---

### Task 5: 去掉 DifyDocQueryTool 的 @Value 默认值

**Files:**
- Modify: `mc-tools/src/main/java/cn/mallcoo/ai/tools/impl/DifyDocQueryTool.java:35,38`

- [ ] **Step 1: 读取当前文件确认行号**

Run: `grep -n "mallcoo.dify" mc-tools/src/main/java/cn/mallcoo/ai/tools/impl/DifyDocQueryTool.java`
Expected: 输出两行，分别含 `@Value("${mallcoo.dify.base-url:http://dify-new-t.mallcoo.cn/v1}")` 和 `@Value("${mallcoo.dify.api-key:dataset-QpOaXa73cPmoEKxubjqlGpy8}")`

- [ ] **Step 2: 去掉 base-url 默认值**

将 `mc-tools/src/main/java/cn/mallcoo/ai/tools/impl/DifyDocQueryTool.java` 中：

```java
    @Value("${mallcoo.dify.base-url:http://dify-new-t.mallcoo.cn/v1}")
```

替换为：

```java
    @Value("${mallcoo.dify.base-url}")
```

- [ ] **Step 3: 去掉 api-key 默认值**

将：

```java
    @Value("${mallcoo.dify.api-key:dataset-QpOaXa73cPmoEKxubjqlGpy8}")
```

替换为：

```java
    @Value("${mallcoo.dify.api-key}")
```

- [ ] **Step 4: Commit**

```bash
git add mc-tools/src/main/java/cn/mallcoo/ai/tools/impl/DifyDocQueryTool.java
git commit -m "refactor(tools): DifyDocQueryTool 去掉 @Value 默认值（值已由 prop 注入）"
```

---

### Task 6: 构建验证（dev profile）

**Files:** 无（仅构建 + 检查产物）

- [ ] **Step 1: 用 dev profile 构建**

Run: `mvn clean package -pl mc-gateway -am -Pdev -DskipTests`
Expected: BUILD SUCCESS

- [ ] **Step 2: 解压 jar 检查 application.properties 占位符已替换**

Run: `unzip -p mc-gateway/target/mc-gateway-1.0.0-SNAPSHOT.jar BOOT-INF/classes/application.properties | grep -E "mongo.uri|redis.host|dify.base-url|tools.biz-log-url|upload.url"`
Expected: 输出行中**不应**出现 `@mongo.uri@` 等占位符，应为实际值，例如：
```
spring.data.mongodb.uri=mongodb://imuser:9AyNvBwnDj@master-t.stand4.mongo:29003/IM?authSource=admin&replicaSet=teststand4
spring.data.redis.host=master-t.redis
mallcoo.dify.base-url=http://dify-new-t.mallcoo.cn/v1
mallcoo.tools.biz-log-url=https://mp-t.mallcoo.cn/api/mkassist/queryAll/list
mallcoo.upload.url=https://upload3-t.mallcoo.cn
```

- [ ] **Step 3: 确认保留项未被替换为 @..@**

Run: `unzip -p mc-gateway/target/mc-gateway-1.0.0-SNAPSHOT.jar BOOT-INF/classes/application.properties | grep -E "AGENT_MODEL|AI_GATEWAY_URL|AI_GATEWAY_API_KEY"`
Expected: 仍保留 `${AGENT_MODEL:...}`、`${AI_GATEWAY_URL:...}`、`${AI_GATEWAY_API_KEY:...}` 运行时占位符（未被 prop 替换，因为它们用的是 `${}` 不是 `@..@`）

- [ ] **Step 4: 确认无残留 @..@ 占位符**

Run: `unzip -p mc-gateway/target/mc-gateway-1.0.0-SNAPSHOT.jar BOOT-INF/classes/application.properties | grep "@.*@"`
Expected: 仅 `user.api.url=@mpuser.api.url@` 这一行可能残留（如果它也被过滤则无输出）。**不应**出现 `@mongo.uri@`、`@redis.host@` 等未替换占位符。

> 注：`user.api.url=@mpuser.api.url@` 应被 prop 文件替换为实际 URL；若仍残留说明过滤未生效，需排查。

---

### Task 7: 构建验证（product profile）

**Files:** 无

- [ ] **Step 1: 用 product profile 构建**

Run: `mvn clean package -pl mc-gateway -am -Pproduct -DskipTests`
Expected: BUILD SUCCESS

- [ ] **Step 2: 解压 jar 确认 product prop 值已注入**

Run: `unzip -p mc-gateway/target/mc-gateway-1.0.0-SNAPSHOT.jar BOOT-INF/classes/application.properties | grep -E "mongo.uri|mpuser.api.url"`
Expected:
```
spring.data.mongodb.uri=mongodb://imuser:9AyNvBwnDj@master-t.stand4.mongo:29003/IM?authSource=admin&replicaSet=teststand4
user.api.url=http://mpauth.service.mallcoo.cn/
```
（`mpuser.api.url` 为生产域 `service.mallcoo.cn`，区别于 dev/test 的 `service-t.mallcoo.cn`，证明 product prop 生效；mongo.uri 当前与 dev 同值，符合预期——待用户补生产值）

- [ ] **Step 3: 最终 Commit（如有构建产物清理）**

无需额外提交（配置改动已在 Task 1-5 提交）。若构建过程中无新文件改动，跳过此步。

---

## 完成标志

- 三个 prop 文件均含 12 个新 key
- `application.properties` 中 12 项改为 `@..@`，保留项（AI 网关 `${ENV}`、环境无关项）未动
- `DifyDocQueryTool` 两个 `@Value` 默认值已去掉
- dev/product 两个 profile 构建产物中占位符均被正确替换
- product prop 暂填测试值，待用户补充生产值（文件内已留 TODO 注释）

## 后续（不在本计划范围）

- 用户补充 `product.properties` 中的生产真实值（Mongo/Redis/Dify/工具层 URL）
- 考虑凭据安全：当前 Dify api-key、Mongo/Redis 密码明文进 git，若需整改可改为 prop 里仍写 `${ENV:测试默认值}`、生产由 K8s Secret 注入
