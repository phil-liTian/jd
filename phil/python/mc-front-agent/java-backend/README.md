# Java Agent Backend

基于 Spring Boot 3、Java 17 和 MongoDB 重建的 Agent 服务端。原 `backend/` Python 实现保持不变。

## 已实现

- `POST /api/analyze`：诊断 SSE 流
- `POST /api/chat`：会话追问 SSE 流
- `POST /api/tool_result`：浏览器插件工具结果回传
- `POST/GET/DELETE /api/sessions`：会话管理
- `POST /api/account/curr`：MallCoo 当前用户代理
- `POST /auth/login`、`GET /auth/me`：bcrypt + JWT 登录
- OpenAI 兼容 GLM 流式调用、Dify 知识库检索
- `capture_console`、`capture_network`、`read_dom` 远程工具桥接
- `replay_request` 本地工具及 URL/method 安全校验
- 工具 30 秒超时、失败重试一次、最多 3 轮工具调用

SSE 事件保持兼容：`__SESSION__`、`__TOOL_CALL__`、`__TOOL_RESULT__`、`__ERROR__`、`[DONE]`。

## 启动

先准备 MongoDB，再设置环境变量：

```bash
export MONGODB_URI='mongodb://localhost:27017/mc_front_agent'
export GLM_API_KEY='your-key'
export DIFY_BASE_URL='https://your-dify.example.com/v1'
export DIFY_API_KEY='your-dify-key'
export DIFY_DATASET_ID='dataset-id'
export JWT_SECRET='replace-with-at-least-32-bytes-secret'

mvn spring-boot:run
```

默认监听 `8000` 端口。完整配置项见 `.env.example`。

## MongoDB 集合

- `users`
- `sessions`
- `chat_messages`

`users.passwordHash` 使用 bcrypt。可将 Python 版已有 bcrypt 哈希直接导入 MongoDB，例如：

```javascript
db.users.insertOne({
  _id: crypto.randomUUID(),
  username: "admin",
  passwordHash: "$2b$12$...",
  role: "admin",
  active: true
})
```

## 构建与测试

```bash
mvn test
mvn package
```
