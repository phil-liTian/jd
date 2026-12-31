# 环境配置提取到 prop 文件

## 背景

`mc-gateway/src/main/resources/application.properties` 中环境相关配置（MongoDB/Redis 连接信息、Dify、上传、工具层 URL）写死或带 `${ENV:default}` 占位。需按环境（dev/test/product）提取到 `mc-gateway/src/main/prop/*.properties`，复用现有 Maven profile + `@..@` 资源过滤机制。

## 现有机制

- `mc-gateway/pom.xml` 已配 maven-resources-plugin，delimiter `@`，`useDefaultDelimiters=false`
- `<filter>src/main/prop/${env}.properties</filter>` 按 `-P{dev,test,product}` 加载对应 prop 文件
- `application.properties` 已有 `user.api.url=@mpuser.api.url@` 范式
- `dev` 默认激活；三个 prop 文件当前仅含 `mpuser.api.url` 一项

## 提取清单

### 改动 application.properties（`@..@` 占位替换写死值）

| 当前 | 改为 |
|---|---|
| `spring.data.mongodb.uri=mongodb://imuser:${MONGO_PASSWORD:...}@master-t.stand4.mongo:29003/IM?authSource=admin&replicaSet=teststand4` | `spring.data.mongodb.uri=@mongo.uri@` |
| `spring.data.mongodb.database=IM` | `spring.data.mongodb.database=@mongo.database@` |
| `spring.data.redis.host=master-t.redis` | `spring.data.redis.host=@redis.host@` |
| `spring.data.redis.password=${REDIS_PASSWORD:ls9PlY978jgYrw6}` | `spring.data.redis.password=@redis.password@` |
| `mallcoo.dify.base-url=http://dify-new-t.mallcoo.cn/v1` | `mallcoo.dify.base-url=@dify.base-url@` |
| `mallcoo.dify.api-key=${DIFY_API_KEY:dataset-...}` | `mallcoo.dify.api-key=@dify.api-key@` |
| `mallcoo.upload.url=${UPLOAD_URL:https://upload3-t.mallcoo.cn}` | `mallcoo.upload.url=@upload.url@` |
| `mallcoo.tools.biz-log-url=https://mp-t.mallcoo.cn/api/mkassist/queryAll/list` | `mallcoo.tools.biz-log-url=@tools.biz-log-url@` |
| `mallcoo.tools.trace-url=...getTraceLogs` | `mallcoo.tools.trace-url=@tools.trace-url@` |
| `mallcoo.tools.operate-log-url=...getLatestAndAdjacentLogRecord` | `mallcoo.tools.operate-log-url=@tools.operate-log-url@` |
| `mallcoo.tools.server-log-url=...querySaasCheck` | `mallcoo.tools.server-log-url=@tools.server-log-url@` |
| `mallcoo.tools.central-log-url=...getBasicInfoList` | `mallcoo.tools.central-log-url=@tools.central-log-url@` |

### 保留在 application.properties 不动

- **环境无关**：`redis.port/database/timeout/lettuce池`、`server.port`、`management.*`、`retrofit.pool.*`、`jackson.*`、`mallcoo.upload.folder`、`mallcoo.agent.max-loop-rounds`、`mallcoo.agent.providers[0].code/name/models[]`、`logging.level.*`、`site.id`
- **仍走运行时 `${ENV}`**（按决策保留）：
  - `mallcoo.agent.model-name=${AGENT_MODEL:DeepSeek-V4-Flash}`
  - `mallcoo.agent.providers[0].base-url=${AI_GATEWAY_URL:https://modelservice.jdcloud.com}`
  - `mallcoo.agent.providers[0].api-key=${AI_GATEWAY_API_KEY:pk-...}`
- **已有 `@..@`**：`user.api.url=@mpuser.api.url@`

### 三个 prop 文件内容

dev/test/product 三个文件均填测试环境值（product 后续补生产值）。新增 key：

```properties
mongo.uri=mongodb://imuser:9AyNvBwnDj@master-t.stand4.mongo:29003/IM?authSource=admin&replicaSet=teststand4
mongo.database=IM
redis.host=master-t.redis
redis.password=ls9PlY978jgYrw6
dify.base-url=http://dify-new-t.mallcoo.cn/v1
dify.api-key=dataset-QpOaXa73cPmoEKxubjqlGpy8
upload.url=https://upload3-t.mallcoo.cn
tools.biz-log-url=https://mp-t.mallcoo.cn/api/mkassist/queryAll/list
tools.trace-url=https://mp-t.mallcoo.cn/api/bizlog/userQuery/getTraceLogs
tools.operate-log-url=https://mp-t.mallcoo.cn/api/bizlog/bizlog/getLatestAndAdjacentLogRecord
tools.server-log-url=https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck
tools.central-log-url=https://mp-t.mallcoo.cn/api/bizlog/userQuery/getBasicInfoList
```

加上原有 `mpuser.api.url`。

### Java 代码改动

仅 `mc-tools/src/main/java/cn/mallcoo/ai/tools/impl/DifyDocQueryTool.java`：

- `@Value("${mallcoo.dify.base-url:http://dify-new-t.mallcoo.cn/v1}")` → `@Value("${mallcoo.dify.base-url}")`
- `@Value("${mallcoo.dify.api-key:dataset-QpOaXa73cPmoEKxubjqlGpy8}")` → `@Value("${mallcoo.dify.api-key}")`

去掉默认值（值已由 prop 文件经 `@..@` 过滤注入，不再需要 `${...:default}` 兜底）。其他工具 `@Value` 本就无默认值，不动。

## 安全提示

按决策，Dify api-key、MongoDB 密码、Redis 密码以明文形式进入 git 仓库（prop 文件需提交才能让 Maven 过滤生效）。凭据将永久留在 git 历史中。

## 验证

1. `mvn clean package -Pdev -DskipTests` → 解压 jar 检查 `application.properties` 中 `@mongo.uri@` 等已替换为测试值
2. `mvn clean package -Pproduct -DskipTests` → 同样检查替换正确（当前 product 也填测试值，应与 dev 一致）
3. 启动应用，确认 Mongo/Redis 连接正常、Dify/工具层 URL 调用正常
