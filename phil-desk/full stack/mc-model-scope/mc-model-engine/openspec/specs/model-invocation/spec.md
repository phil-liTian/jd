# model-invocation Specification

## Purpose
提供按 model_engine_version 运行时动态构造 Spring AI OpenAiChatModel 调用 OCR 模型的能力，支持同版本字段合并调用与多模态图片消息，是识别网关的模型调用核心。
## Requirements
### Requirement: 运行时动态构造 OpenAiChatModel
系统 SHALL 按 model_engine_version 运行时构造 Spring AI OpenAiChatModel，不从全局自动配置取单实例：base-url 取 api_url，api-key 取 api_key，model 取 external_version，超时取 connect_timeout（null 默认 3000）/read_timeout（null 默认 10000）。

#### Scenario: 动态构造模型客户端
- **WHEN** 路由解析得到某 model_version_id
- **THEN** 查 model_engine_version 取 api_url/api_key/external_version/connect_timeout/read_timeout，构造 OpenAiChatModel 实例（不依赖 spring.ai.openai.* 全局配置）

#### Scenario: 超时默认值
- **WHEN** 版本的 connect_timeout 或 read_timeout 为 null
- **THEN** 分别用默认 3000ms / 10000ms

### Requirement: 同版本字段合并调用
路由解析后 SHALL 按 model_version_id 分组字段，同一版本的字段合并为一次 HTTP 调用，各字段的 out_field 列表传给调用器，从一次响应中分别提取各字段值。

#### Scenario: 多字段同版本合并
- **WHEN** 路由解析得 4 字段，其中 101/102/104 同属 model_version_id=1001，103 属 1003
- **THEN** 只发 2 次 HTTP 调用：1001 一次（提取 shop/mall/payment 三个 out_field），1003 一次（提取 orderNbr）

### Requirement: 多模态图片消息
图片 SHALL 以 Spring AI 多模态用户消息传入（Media 承载 base64 image 或 image url），不入库不修改。

#### Scenario: base64 图片传入
- **WHEN** 请求含 imageByteData
- **THEN** 构造 Media 承载 base64 图片，并入 User Message 传给 chat model

#### Scenario: 图片 URL 传入
- **WHEN** 请求含 imageUrl（无 imageByteData）
- **THEN** 构造 Media 承载 image url，并入 User Message 传给 chat model

#### Scenario: 相似度识别双图
- **WHEN** 调用 /api/v1/inference/similarity 且含 compareImageByteData/compareImageUrl
- **THEN** 主图与对比图均以 Media 传入同一条 User Message

### Requirement: 模型调用方式为 OpenAI Chat
系统 SHALL 用 Spring AI 1.1 的 OpenAI Chat（ChatClient + OpenAiChatModel）对接模型，模型提供 OpenAI 兼容 chat completions 接口。

#### Scenario: ChatClient 调用
- **WHEN** 构造完成 OpenAiChatModel
- **THEN** 用 ChatClient.create(chatModel) 发起多模态 chat 调用，取 response content

