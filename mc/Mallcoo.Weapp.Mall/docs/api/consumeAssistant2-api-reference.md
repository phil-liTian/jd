# 消费助手 2.0（consumeAssistant2.0）接口调用清单

> 文档沉淀范围：`views/consumeAssistant2.0/` 目录下所有业务页面与组件的后端接口调用。
> 仅涵盖 `common.invokeAPI`、`wx.request`、`wx.uploadFile` 等真正发起 HTTP 请求的调用点；IM SDK（wfc、Centrifuge）内部封装的 WebSocket 通信不在本清单范围。

## 模块概览
- `pages/chat/`：消费助手 2.0 主聊天页（含登录、SSE 流式对话、消息收发、转人工、留言、反馈、评论、IM 连接）
- `pages/chat-box/`：消息中心列表页
- `pages/feedbackResult/`：工单详情结果页
- `components/chat-box/`：首页未读消息悬浮卡片
- `components/chat-input/`：聊天输入框组件（含常用功能、转人工、结束留言、新会话、语音转文字）
- `components/chat-text/`：富文本消息组件（含系统功能跳转）
- `components/message-box-pop/`：未读消息弹层
- `components/welcome-message/`：欢迎语与常见问题组件
- `components/raiders/`：会员卡升级/保级攻略组件
- `components/tracingFile/`：工单追踪（留言反馈）组件
- `components/park-pop/`：历史车牌查询组件
- `components/public-facilities/`：公共设施查询组件
- 其他组件（chat-recommend、comment-btn、common-problem、mc-head、popup、popupLayer、shop、point、parking、activity、rich-text、mp-html-new、button-wrapper、PlateKeyBoard）：UI 展示或本地逻辑，无直接后端接口调用
- `wfc/`、`mini_npm/`、`utils/`：IM SDK、第三方依赖与工具函数，不在本清单范围

## API 根路径约定
- `${getApp().globalData.domain}` → 运行时注入的域名前缀（含 `-t` 测试前缀），业务接口统一拼接 `api/` 子路径
- `api/assistant2/` → 消费助手 2.0 主业务接口前缀
- `api/assistant2/session/` → 会话流转（转人工、排队、留言）接口前缀
- `api/assistant2/message/` → 消息发送与历史接口前缀
- `api/assistant2/messageBox/` → 消息中心接口前缀
- `api/assistant2/common/` → 通用配置接口前缀
- `api/assistant2/workOrder/` → 工单（留言/反馈）接口前缀
- `api/assistant2/user/` → 用户相关接口前缀
- `api/assistant2/chat/` → 聊天（SSE 流式、欢迎语、新会话）接口前缀
- `api/user/` → 用户中心接口前缀（`ApiRootUrl_User`）
- `api/content/Common/` → 内容模块通用接口前缀
- `api/medal/mission/` → 勋章任务接口前缀
- `api/photobonus/Ticket/` → 小票拍照识别接口前缀

---

## api/assistant2/user/imLogin
- **调用文件**：`views/consumeAssistant2.0/pages/chat/login.js`
- **调用方法**：`loginV3`
- **所属模块**：聊天页 - 登录
- **触发时机**：进入聊天页 `onLoad` 时调用 `init()`，依次获取 LightUID、code、appId 后发起登录
- **请求参数**：
  - `mallId`(Number, 商场 ID，取自 `getApp().globalData.mallId`)
  - `platform`(Number, 固定 6，表示小程序平台)
  - `uuid`(String, 轻用户 UID，未登录时为 null)
  - `version`(String, 固定 '3.0')
  - `code`(String, 微信登录 code)
  - `appId`(String, 小程序 appId)
- **关键字段**：`bizCode`、`userId`、`token`、`targetId`、`channel`
- **业务用途**：用于消费助手 2.0 用户身份认证，返回的 userId、token、channel、targetId 用于后续 IM 连接、消息发送、历史拉取等所有业务接口的鉴权与会话标识；登录结果会缓存到 storage（userId、token、conversation）和 `globalData.assistantConversationData` 中，未登录用户走游客身份。

---

## api/assistant2/chat/chat-messages
- **调用文件**：`views/consumeAssistant2.0/pages/chat/request.js`
- **调用方法**：`streamChatRequest`（主流程）、`fallbackRequest`（备用）
- **所属模块**：聊天页 - SSE 流式 AI 对话
- **触发时机**：用户在 `chat-input` 中输入文本或语音转文字后点击发送，且当前 `chatStatus == 1`（AI 模式）时，由 `chat.js` 的 `sendToAI` 调用；使用 `wx.request` + `enableChunked` 监听 `onChunkReceived` 解析 SSE 流；当环境不支持 `onChunkReceived` 时降级到 `fallbackRequest`
- **请求参数**：
  - `channel`(String, 会话频道，固定 '')
  - `data.content`(String, 用户发送的文本内容)
  - `data.type`(Number, 固定 1，文本消息)
  - `fromType`(Number, 固定 1，用户发送)
  - `mallId`(Number, 商场 ID)
  - `origin`(Number, 固定 1)
  - `proxySend`(Boolean, 固定 false)
  - `sender`(String, 发送者 ID，取自 `conversation.userId`)
  - Header: `Authorization`(令牌)、`Accept: text/event-stream`
- **关键字段**：`bizCode`、`data.content`、`data.type`、`data.messageType`、`data.sendTime`、`data.data`
- **业务用途**：与 AI 进行流式对话，逐 chunk 接收 AI 回复；当 `bizCode == 1` 时累加 `data.content` 到当前消息文本，当 `data.type == 2` 时将 `data.data` 作为 mcObj（如活动、商户、停车等富文本卡片）；流结束后根据 `messageType`（1001 文本、1002 转人工）切换 `chatStatus`，必要时触发 IM 连接；`bizCode == 1201` 表示会话失效需重新开启新会话。

---

## api/assistant2/message/send
- **调用文件**：`views/consumeAssistant2.0/pages/chat/chat.js`
- **调用方法**：`sendMessageToAssistant`
- **所属模块**：聊天页 - 人工/留言消息发送
- **触发时机**：用户发送消息且 `chatStatus` 为 2（人工）或 3（留言）时，由 `imClientSendMessage` 在调用 IM `sendMessage` 之前先调用本接口将消息落库
- **请求参数**：
  - `channel`(String, 会话频道，取自 `conversation.channel`)
  - `data.content`(String, 消息内容)
  - `data.type`(Number, 消息类型，如文本为 1)
  - `fromType`(Number, 固定 1)
  - `mallId`(Number, 商场 ID)
  - `origin`(Number, 固定 1)
  - `proxySend`(Boolean, 固定 false)
  - `sender`(String, 发送者 ID)
- **关键字段**：`bizCode`、`data`
- **业务用途**：在 IM 通道发送消息前将消息内容同步到后端，便于消息持久化与跨端漫游；当 `bizCode == 1202` 时表示当前会话已结束（如客服已断开），需调用 `stopKfReception` 重置状态后拒绝发送。

---

## api/assistant2/message/getHistory
- **调用文件**：`views/consumeAssistant2.0/pages/chat/chat.js`
- **调用方法**：`getHistoryDataV3`
- **所属模块**：聊天页 - 历史消息
- **触发时机**：登录成功后 `handleLoginDataV3` 首次拉取；`onShow` 时距上次拉取超过 3 秒会再次拉取；下拉加载更多 `loadOldMessages` 时分页拉取
- **请求参数**：
  - `mallId`(Number, 商场 ID)
  - `targetId`(String, 会话目标 ID)
  - `cursor`(String, 可选，分页游标，首次不传)
- **关键字段**：`bizCode`、`data.data`（消息列表）、`data.nextCursor`、`data.customerStatus`
- **业务用途**：拉取用户与会话对端的历史聊天记录，组装为 UI 消息列表；`customerStatus` 用于决定 `chatStatus`（2 人工、3 留言、4 排队）；`nextCursor` 用于下拉分页加载。

---

## api/assistant2/message/v3/messageComment
- **调用文件**：`views/consumeAssistant2.0/pages/chat/chat.js`
- **调用方法**：`sendCommentData`
- **所属模块**：聊天页 - 消息评论反馈
- **触发时机**：用户在 `comment-btn` 组件中点踩（type=1）或对 AI 回复进行评论时触发 `commentBtnEvent`
- **请求参数**：
  - `action`(Number, 评论类型，1 点踩)
  - `desc`(String, 评论描述)
  - `mallId`(Number, 商场 ID)
  - `messageId`(String, 被评论消息的 muid)
  - `tags`(Array, 评论标签)
- **关键字段**：`bizCode`
- **业务用途**：对 AI 回复进行点踩反馈并提交描述与标签，便于后续 AI 优化；点踩成功后关闭评论弹层并触发回调。

---

## api/assistant2/session/kfReception
- **调用文件**：`views/consumeAssistant2.0/pages/chat/chat.js`、`views/consumeAssistant2.0/components/chat-input/chat-input.js`
- **调用方法**：`chat.js#transferService`、`chat-input.js#transferService`
- **所属模块**：聊天页 - 转人工客服
- **触发时机**：用户点击「转人工」按钮，或 `chat-input` 中触发 `transferService` 事件时调用
- **请求参数**：
  - `targetId`(String, 会话目标 ID，取自缓存的 `conversation.target`)
- **关键字段**：`bizCode`
- **业务用途**：将当前 AI 会话切换到人工客服，后端会派单给空闲客服，客服接入后通过 IM 推送状态变更消息（1101 转接中、1002 已接入）；调用成功后弹 Toast 提示。

---

## api/assistant2/session/stopKfReception
- **调用文件**：`views/consumeAssistant2.0/components/chat-input/chat-input.js`
- **调用方法**：`stopKfReception`
- **所属模块**：聊天输入框 - 结束人工客服
- **触发时机**：用户在 `chat-input` 中点击「结束人工」按钮（`showStopFn`）时调用
- **请求参数**：
  - `targetId`(String, 会话目标 ID)
- **关键字段**：`bizCode`、`bizCode == 1202` 表示会话已结束
- **业务用途**：主动结束当前人工客服会话，触发 `stopKfReception` 事件让父页面重置 `chatStatus` 为 1（AI 模式）并断开 IM 连接。

---

## api/assistant2/session/dequeue
- **调用文件**：`views/consumeAssistant2.0/pages/chat/chat.js`
- **调用方法**：`dequeue`
- **所属模块**：聊天页 - 取消排队
- **触发时机**：用户在排队中（`chatStatus == 4`）点击消息卡片上的「取消排队」按钮
- **请求参数**：
  - `targetId`(String, 会话目标 ID)
  - `kfId`(String, 客服 ID，取自 dataset.kfid)
- **关键字段**：`bizCode`
- **业务用途**：取消当前排队状态，调用成功后调用 `endMessage` 重置为 AI 模式并断开 IM 连接。

---

## api/assistant2/session/endMessage
- **调用文件**：`views/consumeAssistant2.0/pages/chat/chat.js`、`views/consumeAssistant2.0/components/chat-input/chat-input.js`、`views/consumeAssistant2.0/components/tracingFile/index.js`
- **调用方法**：`chat.js#stopLeaveMsg`、`chat-input.js#stopLeaveMsg`、`tracingFile/index.js#endMessage`
- **所属模块**：聊天页 / 工单组件 - 结束留言
- **触发时机**：用户点击「结束留言」按钮；提交工单反馈成功后由 `tracingFile` 调用；`chat-input` 中触发 `endMessage` 事件
- **请求参数**：
  - `targetId`(String, 会话目标 ID)
- **关键字段**：`bizCode`、`bizCode == 1202` 表示会话已结束
- **业务用途**：结束当前留言会话，重置 `chatStatus` 为 1（AI 模式）并断开 IM 连接；`tracingFile` 中用于工单提交后自动结束留言。

---

## api/assistant2/chat/welcome-recommend
- **调用文件**：`views/consumeAssistant2.0/pages/chat/chat.js`
- **调用方法**：`eventTrigger`
- **所属模块**：聊天页 - 欢迎语触发
- **触发时机**：`onLoad` 拉取 `conversation` 后调用一次；`onShow` 时再次调用
- **请求参数**：
  - `mallId`(Number, 商场 ID)
  - `targetId`(String, 会话目标 ID)
- **关键字段**：无业务字段使用（仅 resolve）
- **业务用途**：通知后端用户已进入聊天页，后端据此推送欢迎语与推荐消息（type=1010）到 IM 通道；前端不直接消费返回值，仅作为事件触发信号。

---

## api/assistant2/chat/v3/beginNewSession
- **调用文件**：`views/consumeAssistant2.0/components/chat-input/chat-input.js`
- **调用方法**：`startNewChat`
- **所属模块**：聊天输入框 - 开启新会话
- **触发时机**：用户点击「重新开始」按钮，且非加载/语音转换中
- **请求参数**：
  - `targetId`(String, 会话目标 ID)
- **关键字段**：`bizCode`
- **业务用途**：开启一段新的 AI 会话，成功后触发 `startNewChat` 事件让父页面拉取最新历史并重置状态；用于会话失效（`bizCode == 1201`）或用户主动重启对话。

---

## api/assistant2/common/getFunctionConfig
- **调用文件**：`views/consumeAssistant2.0/pages/chat/chat.js`、`views/consumeAssistant2.0/components/chat-input/chat-input.js`
- **调用方法**：`chat.js#getFunctionConfig`、`chat-input.js#getFunctionConfig`
- **所属模块**：聊天页 - 常用功能配置
- **触发时机**：`chat.js#init` 中 `onLoad` 时拉取；`chat-input` 中按需调用
- **请求参数**：
  - `mallId`(Number, 商场 ID)
  - Method: GET
- **关键字段**：`bizCode`、`data.commonFunctions`、`data.logo`、`data.displayName`、`data.title`
- **业务用途**：获取商场配置的常用功能列表（如开卡、积分、停车等入口）、Logo、显示名称，用于欢迎语卡片与 `chat-input` 顶部的常用功能区展示。

---

## api/assistant2/common/getFaqConfigList
- **调用文件**：`views/consumeAssistant2.0/components/welcome-message/welcome-message.js`
- **调用方法**：`changeFaq`
- **所属模块**：欢迎语组件 - 常见问题
- **触发时机**：组件 `ready` 后调用（实际从 `handleUIObj` 数据观察者中触发）
- **请求参数**：
  - `mallId`(Number, 商场 ID)
- **关键字段**：`bizCode`、`data`
- **业务用途**：拉取商场配置的常见问题列表，展示在欢迎语下方供用户点击快速提问。

---

## api/assistant2/common/getHistoryPlateNo
- **调用文件**：`views/consumeAssistant2.0/components/park-pop/index.js`
- **调用方法**：`getParkNo`
- **所属模块**：车牌查询弹层
- **触发时机**：组件 `ready` 后调用
- **请求参数**：
  - `mallId`(Number, 商场 ID)
- **关键字段**：`data.plateNos`、`data.defaultProvince`
- **业务用途**：获取用户在该商场的历史车牌与默认省份，用于停车查询弹层中的快速选择。

---

## api/assistant2//common/getSysFunctionUrl
- **调用文件**：`views/consumeAssistant2.0/components/chat-text/chat-text.js`
- **调用方法**：`gotoFunctionId`
- **所属模块**：富文本消息 - 系统功能跳转
- **触发时机**：用户点击富文本中的链接且 `href` 包含 `sysFuncId=` 时
- **请求参数**：
  - `mallId`(Number, 商场 ID)
  - `sysFunctionResIds`(Array, 系统功能资源 ID 列表，单元素数组)
- **关键字段**：`bizCode`、`data[0].Url`
- **业务用途**：根据系统功能 ID 查询跳转 URL，用于富文本消息中点击系统功能卡片时跳转到对应业务页面（注意路径中存在双斜杠 `//`，需后端兼容）。

---

## api/assistant2/messageBox/getUnReadCount
- **调用文件**：`views/consumeAssistant2.0/pages/chat/chat.js`
- **调用方法**：`getUnReadCount`
- **所属模块**：聊天页 - 未读消息计数
- **触发时机**：`onLoad` 登录成功后调用
- **请求参数**：
  - `mallId`(Number, 商场 ID)
- **关键字段**：`bizCode`、`data.count`
- **业务用途**：查询消息中心未读消息数，当 `count > 0` 时设置 `unread: true`，在聊天页顶部显示未读红点提示。

---

## api/assistant2/messageBox/getUnRead
- **调用文件**：`views/consumeAssistant2.0/components/message-box-pop/index.js`
- **调用方法**：`getUnReadMsg`
- **所属模块**：消息中心弹层
- **触发时机**：弹层 `show` 属性变为 true 时调用
- **请求参数**：
  - `mallId`(Number, 商场 ID)
  - `cursor`(String, 固定 null)
  - `limit`(Number, 固定 20)
  - `read`(Boolean, 固定 false)
- **关键字段**：`data`
- **业务用途**：拉取最近 20 条未读消息，展示在消息中心弹层中，按今天/昨天/月份分组展示。

---

## api/assistant2/messageBox/getList
- **调用文件**：`views/consumeAssistant2.0/pages/chat-box/index.js`
- **调用方法**：`getList`
- **所属模块**：消息中心列表页
- **触发时机**：`onLoad` 时调用；上拉触底 `onReachBottom` 时分页加载
- **请求参数**：
  - `mallId`(Number, 商场 ID)
  - `cursor`(String, 分页游标，首页为 null)
  - `limit`(Number, 页大小 100)
- **关键字段**：`data.data`、`data.nextCursor`
- **业务用途**：分页拉取消息中心列表，按今天/昨天/月份分组展示；`isAll` 字段标记是否加载完毕。

---

## api/assistant2/messageBox/getLatest
- **调用文件**：`views/consumeAssistant2.0/components/chat-box/chat-box.js`
- **调用方法**：`getList`
- **所属模块**：首页未读消息悬浮卡片
- **触发时机**：组件初始化后调用；5 秒后再次轮询
- **请求参数**：
  - `mallId`(Number, 商场 ID)
- **关键字段**：`data[0]`
- **业务用途**：拉取最近一条消息中心消息，作为悬浮卡片展示在首页；3 秒后隐藏并触发 `unReadMessageEvent` 通知父组件。

---

## api/assistant2/workOrder/getConfig
- **调用文件**：`views/consumeAssistant2.0/pages/chat/chat.js`
- **调用方法**：`getPopupData`
- **所属模块**：聊天页 - 工单配置
- **触发时机**：`onLoad` 中调用并缓存到 `popupBaseData`；`onShow` 时再次拉取
- **请求参数**：
  - `mallId`(Number, 商场 ID)
- **关键字段**：`bizCode`、`data`
- **业务用途**：获取工单（留言反馈）配置，包括投诉类型、投诉问题列表等，用于 `tracingFile` 与留言弹层中展示选项；缓存在父页面避免重复拉取。

---

## api/assistant2/workOrder/update
- **调用文件**：`views/consumeAssistant2.0/components/tracingFile/index.js`
- **调用方法**：`onSubmit`
- **所属模块**：工单追踪组件 - 提交反馈
- **触发时机**：用户在工单卡片中选择投诉类型、联系方式、上传附件后点击提交
- **请求参数**：
  - `complaintType`(String, 投诉类型)
  - `attachments`(Array, 附件 URL 列表)
  - `complaintTypeId`(String, 投诉类型 ID)
  - `description`(String, 描述)
  - `workOrderNo`(String, 工单号)
  - `messageId`(String, 关联消息 ID)
  - `supportFeedbackChannels`(Number, 反馈渠道，0 无需反馈/1 电话/2 邮件/3 短信/4 小程序/5 公众号)
  - `supportFeedbackContact`(String, 联系方式)
  - `mallId`(Number, 商场 ID)
  - `targetId`(String, 会话目标 ID)
- **关键字段**：`bizCode`
- **业务用途**：提交工单反馈，包括投诉类型、问题描述、附件、联系方式等；成功后将 `workOrderStatus` 置为 0，调用 `endMessage` 结束留言会话，并触发 `tracingFileSubmit` 事件让父组件刷新 UI。

---

## api/assistant2/workOrder/getDetailByNo
- **调用文件**：`views/consumeAssistant2.0/pages/feedbackResult/index.js`
- **调用方法**：`getInfo`
- **所属模块**：工单详情结果页
- **触发时机**：`onLoad` 时从 `options.workOrderNo` 取出工单号后调用
- **请求参数**：
  - `workOrderNo`(String, 工单号)
- **关键字段**：`bizCode`、`data`
- **业务用途**：根据工单号拉取工单详情，展示在反馈结果页中。

---

## api/assistant2/user/submitFeedback
- **调用文件**：`views/consumeAssistant2.0/pages/chat/chat.js`
- **调用方法**：`onCompleteSubmit`
- **所属模块**：聊天页 - 提交留言反馈
- **触发时机**：用户在留言状态下输入内容后点击「完成反馈」按钮
- **请求参数**：
  - `attachments`(Array, 附件 URL 列表，从消息列表中匹配 URL 提取)
  - `content`(Array, 文本内容列表，从消息列表中提取非 URL 文本)
  - `mallId`(Number, 商场 ID)
  - `targetId`(String, 会话目标 ID)
- **关键字段**：`bizCode`
- **业务用途**：将用户在留言阶段的聊天内容（文本与链接附件）批量提交到后端生成工单；成功后展示「生成工单」按钮，失败时回退到留言输入态。

---

## api/user/user/GetUserAndMallCard
- **调用文件**：`views/consumeAssistant2.0/pages/chat/chat.js`、`views/consumeAssistant2.0/components/raiders/index.js`
- **调用方法**：`chat.js#getUserInfo`、`raiders/index.js#getUserAndMallCard`
- **所属模块**：聊天页 - 用户信息 / 攻略组件 - 开卡判断
- **触发时机**：`chat.js#init` 中 `onLoad` 拉取；`raiders` 中处理会员卡升级消息时调用
- **请求参数**：
  - `MallId`(Number, 商场 ID)
- **关键字段**：`Avatar`、`NickName`、`CardTitle`、`SyncState`
- **业务用途**：`chat.js` 用于获取用户头像与昵称展示在消息列表中，`CardTitle` 用于判断是否开卡（控制「去开卡」入口显示）；`raiders` 中用于判断 `SyncState`，若未开卡则跳转到开卡页，已开卡则拉取会员卡升级条件。

---

## api/photobonus/Ticket/GetBonusVersion
- **调用文件**：`views/consumeAssistant2.0/pages/chat/chat.js`
- **调用方法**：`getVersion`
- **所属模块**：聊天页 - 小票 OCR 版本
- **触发时机**：用户点击「拍小票」入口（`openOcr`）前调用
- **请求参数**：
  - `mallId`(Number, 商场 ID)
- **关键字段**：`data`（'V2' 或其他）
- **业务用途**：判断商场的小票识别版本，`V2` 走新版 OCR 组件，其他版本跳转到旧版积分录入页；调用失败时降级到旧版入口。

---

## api/medal/mission/receivePrize
- **调用文件**：`views/consumeAssistant2.0/pages/chat-box/index.js`、`views/consumeAssistant2.0/components/message-box-pop/index.js`
- **调用方法**：`receivePrize`
- **所属模块**：消息中心 - 奖励领取
- **触发时机**：用户在消息中心列表或弹层中点击可领取的勋章任务奖励
- **请求参数**：
  - `mallId`(Number, 商场 ID)
  - `missionId`(String, 任务 ID，取自 dataset.id)
- **关键字段**：`bizCode`
- **业务用途**：领取勋章任务奖励，成功后 Toast 提示「领取成功」。

---

## api/content/Common/GetModule
- **调用文件**：`views/consumeAssistant2.0/components/public-facilities/index.js`
- **调用方法**：`getList`
- **所属模块**：公共设施查询组件
- **触发时机**：组件初始化后调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `ItemID`(Number, 公共设施项 ID，取自消息 `mcObj.convenienceId`)
- **关键字段**：`data`
- **业务用途**：根据公共设施项 ID 拉取详情列表（如洗手间、母婴室等），展示在公共设施卡片中。

---

## https://upload3${env}.mallcoo.cn/
- **调用文件**：`views/consumeAssistant2.0/pages/chat/chat.js`
- **调用方法**：`uploadFile`
- **所属模块**：聊天页 - 文件上传
- **触发时机**：用户在 `chat-input` 中选择图片/视频/文件后调用 `uploadFileToMc`
- **请求参数**：
  - URL: `https://upload3${env}.mallcoo.cn/`（`env` 为空或 `-t` 测试前缀）
  - Method: POST (multipart/form-data)
  - `filePath`(String, 本地文件路径)
  - `name`: 'file'
  - `formData.folder`(String, 固定 'sp_mall')
  - `formData.authType`(Number, 固定 3)
  - Header: `SSOCookie`(固定值)
- **关键字段**：`code`、`fullPath`
- **业务用途**：将用户选择的图片、视频、文件上传到 Mallcoo 文件服务器，返回的 `fullPath` 作为消息内容发送；上传失败时从聊天列表移除该占位消息。

---

## 辅助文件说明
- **`pages/chat/login.js`**：登录与防抖节流工具函数，封装 `loginV3` 调用 `imLogin`；无独立接口调用，仅作为登录入口被 `chat.js` 引用。
- **`pages/chat/ui.js`**：聊天 UI 工具函数，无后端接口调用。
- **`pages/chat/file-save-manager.js`**：文件保存管理器，封装 `wx.downloadFile` 与 `wx.openDocument`，不涉及业务接口。
- **`pages/chat/msg-type/voice-manager.js`**：语音消息播放管理，无后端接口调用。
- **`utils/im-client.js`**：IM 客户端封装，基于 Centrifuge 实现 WebSocket 连接、订阅、消息收发；通过 `wss://${domain}/api/im/connection/websocket` 长连接通信，本清单不展开。
- **`utils/notify.js`、`utils/time.js`、`utils/toast.js`、`utils/tools.js`、`utils/wx.js`**：通用工具函数，无业务接口调用。
- **`config.js`**：IM 与 AV 引擎配置（IM_SERVER_HOST、APP_SERVER、ICE_ADDRESS 等），定义连接参数但不发起请求。
- **`wfc/`**：WildFireChat IM SDK 源码（消息模型、AV 引擎、Proto 协议等），本清单不展开。
- **`mini_npm/`**：第三方依赖（atob、btoa、base64-arraybuffer、long、events 等），无业务接口调用。
- **`components/chat-recommend/`、`components/comment-btn/`、`components/common-problem/`、`components/mc-head/`、`components/popup/`、`components/popupLayer/`、`components/shop/`、`components/point/`、`components/parking/`、`components/activity/`、`components/rich-text/`、`components/mp-html-new/`、`components/button-wrapper/`、`components/PlateKeyBoard/`**：UI 展示或本地逻辑组件，无直接后端接口调用。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
|------|---------|------|---------|
| 1 | api/assistant2/user/imLogin | 登录 | pages/chat/login.js |
| 2 | api/assistant2/chat/chat-messages | SSE 流式 AI 对话 | pages/chat/request.js |
| 3 | api/assistant2/message/send | 消息发送（人工/留言） | pages/chat/chat.js |
| 4 | api/assistant2/message/getHistory | 历史消息 | pages/chat/chat.js |
| 5 | api/assistant2/message/v3/messageComment | 消息评论反馈 | pages/chat/chat.js |
| 6 | api/assistant2/session/kfReception | 转人工客服 | pages/chat/chat.js、components/chat-input/chat-input.js |
| 7 | api/assistant2/session/stopKfReception | 结束人工客服 | components/chat-input/chat-input.js |
| 8 | api/assistant2/session/dequeue | 取消排队 | pages/chat/chat.js |
| 9 | api/assistant2/session/endMessage | 结束留言 | pages/chat/chat.js、components/chat-input/chat-input.js、components/tracingFile/index.js |
| 10 | api/assistant2/chat/welcome-recommend | 触发欢迎语 | pages/chat/chat.js |
| 11 | api/assistant2/chat/v3/beginNewSession | 开启新会话 | components/chat-input/chat-input.js |
| 12 | api/assistant2/common/getFunctionConfig | 常用功能配置 | pages/chat/chat.js、components/chat-input/chat-input.js |
| 13 | api/assistant2/common/getFaqConfigList | 常见问题 | components/welcome-message/welcome-message.js |
| 14 | api/assistant2/common/getHistoryPlateNo | 历史车牌 | components/park-pop/index.js |
| 15 | api/assistant2//common/getSysFunctionUrl | 系统功能跳转 | components/chat-text/chat-text.js |
| 16 | api/assistant2/messageBox/getUnReadCount | 未读消息计数 | pages/chat/chat.js |
| 17 | api/assistant2/messageBox/getUnRead | 未读消息列表 | components/message-box-pop/index.js |
| 18 | api/assistant2/messageBox/getList | 消息中心列表 | pages/chat-box/index.js |
| 19 | api/assistant2/messageBox/getLatest | 最近消息 | components/chat-box/chat-box.js |
| 20 | api/assistant2/workOrder/getConfig | 工单配置 | pages/chat/chat.js |
| 21 | api/assistant2/workOrder/update | 工单提交 | components/tracingFile/index.js |
| 22 | api/assistant2/workOrder/getDetailByNo | 工单详情 | pages/feedbackResult/index.js |
| 23 | api/assistant2/user/submitFeedback | 留言反馈提交 | pages/chat/chat.js |
| 24 | api/user/user/GetUserAndMallCard | 用户信息 | pages/chat/chat.js、components/raiders/index.js |
| 25 | api/photobonus/Ticket/GetBonusVersion | 小票 OCR 版本 | pages/chat/chat.js |
| 26 | api/medal/mission/receivePrize | 勋章奖励领取 | pages/chat-box/index.js、components/message-box-pop/index.js |
| 27 | api/content/Common/GetModule | 公共设施详情 | components/public-facilities/index.js |
| 28 | https://upload3${env}.mallcoo.cn/ | 文件上传 | pages/chat/chat.js |

---

## 关键业务流程串联

### 流程 1：进入聊天页 → AI 对话
1. `onLoad` → `init()` 调用 `getFunctionConfig` 拉取常用功能配置
2. `getUserInfo` 拉取用户头像/昵称/开卡状态
3. `loginV3` 调用 `imLogin` 获取 userId、token、channel、targetId
4. `eventTrigger` 调用 `welcome-recommend` 通知后端推送欢迎语
5. `handleLoginDataV3` 调用 `getHistory` 拉取历史消息，渲染列表
6. `getUnReadCount` 拉取消息中心未读数
7. 用户输入文本 → `sendToAI` → `streamChatRequest`（SSE 流式）→ `api/assistant2/chat/chat-messages` 流式接收 AI 回复
8. AI 回复中若包含 `messageType=1002`（转人工），切换 `chatStatus=2` 并调用 `transformIM` 连接 IM

### 流程 2：转人工客服 → 排队 → 接入
1. 用户点击「转人工」→ `transferService` 调用 `kfReception`
2. 后端派单中，IM 推送 `messageType=1101`（转接中）→ UI 显示排队提示
3. 排队期间 `chatStatus=4`，禁止发送消息，可点击「取消排队」→ `dequeue`
4. 客服接入后 IM 推送 `messageType=2001` → `handleLoginDataV3` 刷新历史
5. 用户发送消息 → `imClientSendMessage` 先调 `message/send` 落库，再走 IM 通道推送

### 流程 3：留言反馈 → 工单提交
1. 客服离线或会话结束 → `chatStatus=3`（留言）
2. 用户输入内容 → `imClientSendMessage`（留言态仍走 IM 通道）
3. 用户点击「完成反馈」→ `onCompleteSubmit` 调用 `submitFeedback` 提交文本与附件生成工单
4. 工单卡片渲染后，用户可点击「补充反馈」→ `tracingFile` 弹层 → `getPopupData` 拉取工单配置
5. 用户选择投诉类型、联系方式 → `onSubmit` 调用 `workOrder/update` 提交 → 成功后 `endMessage` 结束留言
6. 工单详情可在 `feedbackResult` 页通过 `workOrder/getDetailByNo` 查看

### 流程 4：消息中心
1. 聊天页 `getUnReadCount` 显示未读红点
2. 点击红点 → `message-box-pop` 弹层 `getUnRead` 拉取 20 条未读
3. 点击「查看全部」→ `chat-box` 列表页 `getList` 分页拉取
4. 列表中的勋章奖励可点击 `receivePrize` 领取
5. 首页悬浮卡片 `chat-box` 组件 `getLatest` 轮询最新一条

### 流程 5：结束会话
1. 用户点击「结束人工」→ `chat-input#stopKfReception` → `stopKfReception` 接口
2. 用户点击「结束留言」→ `chat-input#stopLeaveMsg` → `endMessage` 接口
3. 任意结束接口成功后，触发对应事件，父页面 `disConnect` 断开 IM 并重置 `chatStatus=1`
4. 客服端主动结束会话时，IM 推送 `messageType=1203` 或 `2002` → `disConnect`
