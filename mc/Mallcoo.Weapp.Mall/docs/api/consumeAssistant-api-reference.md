# 消费助手（consumeAssistant）接口调用清单

> 文档沉淀范围：`views/consumeAssistant/` 目录下所有业务页面与组件的后端接口调用。
> 仅涵盖 `common.invokeAPI`、`wx.uploadFile` 等真正发起 HTTP 请求的调用点；IM SDK（wfc）内部封装的 WebSocket 通信不在本清单范围内。

## 模块概览
- `pages/chat/`：消费助手主聊天页（含登录、消息收发、转人工、留言、反馈、评论、弹层）
- `pages/chat-box/`：消息中心列表页
- `pages/feedbackResult/`：工单详情结果页
- `components/chat-box/`：首页未读消息悬浮卡片
- `components/chat-input/`：聊天输入框组件（含常用功能、转人工、结束留言等）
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
- `${getApp().globalData.domain}` → 运行时注入的域名前缀，业务接口统一拼接 `api/` 子路径
- `api/assistantstd/` → 消费助手标准业务接口前缀
- `api/assistantstd/robot/` → 机器人/人工客服流转接口前缀
- `api/assistantstd/messageBox/` → 消息中心接口前缀
- `api/assistantstd/common/` → 通用配置接口前缀
- `api/assistantstd/workOrder/` → 工单（留言/反馈）接口前缀
- `api/assistantstd/user/` → 用户相关接口前缀
- `api/assistantstd/message/` → 消息互动接口前缀
- `api/medal/mission/` → 勋章任务接口前缀
- `api/content/Common/` → 内容公共接口前缀
- `api/user/` → 用户中心接口前缀
- `api/photobonus/` → 拍小票返积分接口前缀
- `api.ApiRootUrl_User`（来自 `utils/config/api.js`）→ 等同于 `${domain}api/user/`
- 上传服务：`https://upload3${env}.mallcoo.cn/`（独立文件上传域名）

---

## api/assistantstd/chat/beginNewSession
- **调用文件**：`views/consumeAssistant/components/chat-input/chat-input.js`
- **调用方法**：`startNewChat`
- **所属模块**：聊天输入框
- **触发时机**：用户开启新一轮会话时调用（输入框组件方法，由外部触发）
- **请求参数**：
  - `targetId`(String, 当前会话目标 ID，取自本地 storage 中的 `conversation.target`)
- **关键字段**：无业务字段消费
- **业务用途**：通知后端为当前会话开启新一轮对话上下文，用于区分上下文切换。

---

## api/assistantstd/common/getFunctionConfig
- **调用文件**：`views/consumeAssistant/components/chat-input/chat-input.js`、`views/consumeAssistant/pages/chat/chat.js`
- **调用方法**：`getFunctionConfig`
- **所属模块**：聊天输入框、聊天主页面
- **触发时机**：页面初始化时拉取常用功能与主题配置
- **请求参数**：
  - `mallId`(String, 商场 ID)
- **关键字段**：`data.commonFunctions`、`data.logo`、`data.displayName`、`data.title`
- **业务用途**：渲染底部「常用功能」入口列表与助手名称、Logo、分享标题；输入框与主页面共用同一接口但分别维护各自的渲染状态。

---

## api/assistantstd/robot/stopKfReception
- **调用文件**：`views/consumeAssistant/components/chat-input/chat-input.js`
- **调用方法**：`stopKfReception`
- **所属模块**：聊天输入框
- **触发时机**：用户点击「停止」按钮，主动结束人工客服接待
- **请求参数**：
  - `targetId`(String, 当前会话目标 ID)
- **关键字段**：`d.bizCode`、`d.msg`
- **业务用途**：服务端停止当前人工客服接待会话，成功后展示「操作成功」提示。

---

## api/assistantstd/robot/endMessage
- **调用文件**：`views/consumeAssistant/components/chat-input/chat-input.js`、`views/consumeAssistant/components/tracingFile/index.js`
- **调用方法**：`stopLeaveMsg`、`endMessage`
- **所属模块**：聊天输入框、工单追踪组件
- **触发时机**：用户结束留言；提交工单反馈后调用以结束留言会话
- **请求参数**：
  - `targetId`(String, 当前会话目标 ID)
- **关键字段**：`d.bizCode`、`d.msg`
- **业务用途**：通知后端关闭当前会话的留言通道，停止后续留言推送。

---

## api/assistantstd/robot/kfReception
- **调用文件**：`views/consumeAssistant/components/chat-input/chat-input.js`、`views/consumeAssistant/pages/chat/chat.js`
- **调用方法**：`transferService`
- **所属模块**：聊天输入框、聊天主页面
- **触发时机**：用户点击「转人工」按钮请求人工客服接待
- **请求参数**：
  - `targetId`(String, 当前会话目标 ID)
- **关键字段**：`d.bizCode`、`e`（错误描述）
- **业务用途**：将当前会话从机器人切换到人工客服通道，成功提示「操作成功」。

---

## api/medal/mission/receivePrize
- **调用文件**：`views/consumeAssistant/components/message-box-pop/index.js`、`views/consumeAssistant/pages/chat-box/index.js`
- **调用方法**：`receivePrize`
- **所属模块**：未读消息弹层、消息中心列表页
- **触发时机**：用户在消息卡片上点击领取勋章任务奖励
- **请求参数**：
  - `mallId`(String, 商场 ID)
  - `missionId`(String, 任务 ID，取自 `dataset.id`)
- **关键字段**：`m`、`d`、`e`
- **业务用途**：领取对应任务的勋章奖励，成功后展示「领取成功」。

---

## api/assistantstd/messageBox/getUnRead
- **调用文件**：`views/consumeAssistant/components/message-box-pop/index.js`
- **调用方法**：`getUnReadMsg`
- **所属模块**：未读消息弹层
- **触发时机**：弹层 `show` 属性变为 true 时触发
- **请求参数**：
  - `mallId`(String, 商场 ID)
  - `cursor`(String/null, 游标，首次传 null)
  - `limit`(Number, 拉取条数，默认 20)
  - `read`(Boolean, 是否已读过滤，默认 false)
- **关键字段**：`data`（消息数组）、`produceTime`、`internalMessage`
- **业务用途**：拉取未读消息列表并按时间分组展示在弹层中，未登录时跳过请求。

---

## api/assistantstd/common/getFaqConfigList
- **调用文件**：`views/consumeAssistant/components/welcome-message/welcome-message.js`
- **调用方法**：`changeFaq`
- **所属模块**：欢迎语组件
- **触发时机**：组件加载/用户刷新常见问题时
- **请求参数**：
  - `mallId`(String, 商场 ID)
- **关键字段**：`data`（FAQ 列表）
- **业务用途**：拉取商场配置的常见问题列表，渲染为可点击的快捷提问入口。

---

## api/user/user/GetUserAndMallCard
- **调用文件**：`views/consumeAssistant/components/raiders/index.js`、`views/consumeAssistant/pages/chat/chat.js`
- **调用方法**：`getUserAndMallCard`（raiders）、`getUserInfo`（chat）
- **所属模块**：会员卡攻略组件、聊天主页面
- **触发时机**：组件初始化判断是否开卡；主页面 `onShow` 时刷新用户头像与昵称
- **请求参数**：
  - `MallId`(String, 商场 ID)
- **关键字段**：`d.SyncState`、`d.CardTitle`、`d.Avatar`、`d.NickName`
- **业务用途**：raiders 组件判断用户开卡状态（SyncState≠2 则跳转开卡页）；chat 页面用于展示用户头像、昵称、是否持卡。`raiders/index.js` 中通过 `api.ApiRootUrl_User + 'user/GetUserAndMallCard'` 拼接，等价于 `${domain}api/user/user/GetUserAndMallCard`。

---

## api/assistantstd/workOrder/update
- **调用文件**：`views/consumeAssistant/components/tracingFile/index.js`
- **调用方法**：`onSubmit`
- **所属模块**：工单追踪组件
- **触发时机**：用户填写完工单反馈信息后点击提交
- **请求参数**：
  - `complaintType`(String, 投诉类型)
  - `complaintTypeId`(String, 投诉类型 ID)
  - `description`(String, 问题描述)
  - `attachments`(Array<String>, 附件 URL 列表)
  - `workOrderNo`(String, 工单号)
  - `messageId`(String/Number, 关联消息 muid)
  - `supportFeedbackChannels`(String, 接收方式编码，单选)
  - `supportFeedbackContact`(String, 联系方式，按接收方式决定是否必填)
  - `mallId`(String, 商场 ID)
  - `targetId`(String, 当前会话目标 ID)
- **关键字段**：`d.bizCode`、`d.msg`
- **业务用途**：更新工单反馈信息（包括投诉类型、附件、联系方式），成功后置工单状态为 0 并触发结束留言。

---

## api/assistantstd/user/imLoginToGroup
- **调用文件**：`views/consumeAssistant/pages/chat/login.js`
- **调用方法**：`login`
- **所属模块**：聊天页登录模块
- **触发时机**：进入聊天页 `onLoad` 阶段，IM 连接未建立或商场切换时
- **请求参数**：
  - `clientId`(String, wfc 客户端 ID)
  - `mallId`(String, 商场 ID)
  - `platform`(Number, 固定 6，代表微信小程序)
  - `uuid`(String/null, 轻 UID，未登录游客为 null)
  - `version`(String, 固定 '2.0')
  - `code`(String, wx.login 拿到的 code)
  - `appId`(String, 小程序 appId)
- **关键字段**：`data.userId`、`data.token`、`data.type`、`data.targetId`
- **业务用途**：用 code + clientId 换取 IM 登录凭证，连接 wfc，并把会话信息（type/target）写入本地缓存以驱动后续消息收发。

---

## api/assistantstd//common/getSysFunctionUrl
- **调用文件**：`views/consumeAssistant/components/chat-text/chat-text.js`
- **调用方法**：`gotoFunctionId`
- **所属模块**：富文本消息组件
- **触发时机**：消息内链接包含 `sysFuncId=` 参数时，点击链接跳转系统功能
- **请求参数**：
  - `mallId`(String, 商场 ID)
  - `sysFunctionResIds`(Array<String>, 系统功能资源 ID 列表，单元素)
- **关键字段**：`data[0].Url`
- **业务用途**：根据系统功能 ID 查询跳转地址并路由跳转。接口路径中含双斜杠 `//`，为代码原样保留。

---

## api/assistantstd/messageBox/getLatest
- **调用文件**：`views/consumeAssistant/components/chat-box/chat-box.js`
- **调用方法**：`getList`
- **所属模块**：首页未读消息悬浮卡片
- **触发时机**：定时器触发拉取最新消息（基于 `getApp().globalData.messageTimer`）
- **请求参数**：
  - `mallId`(String, 商场 ID)
- **关键字段**：`data[0]`（最新一条消息对象）
- **业务用途**：拉取最新一条消息用于首页悬浮提示，3 秒后自动收起并触发未读事件。

---

## api/assistantstd/workOrder/getDetailByNo
- **调用文件**：`views/consumeAssistant/pages/feedbackResult/index.js`
- **调用方法**：`getInfo`
- **所属模块**：工单详情结果页
- **触发时机**：页面 `onLoad` 接收 `workOrderNo` 参数后
- **请求参数**：
  - `workOrderNo`(String, 工单号)
- **关键字段**：`data`（工单详情对象）
- **业务用途**：根据工单号拉取工单详情，渲染反馈结果页内容。

---

## api/assistantstd/common/getHistoryPlateNo
- **调用文件**：`views/consumeAssistant/components/park-pop/index.js`
- **调用方法**：`getParkNo`
- **所属模块**：车牌输入弹层
- **触发时机**：组件 `ready` 生命周期
- **请求参数**：
  - `mallId`(String, 商场 ID)
- **关键字段**：`data.plateNos`、`data.defaultProvince`
- **业务用途**：拉取当前用户在商场的历史车牌列表与默认省份，用于车牌键盘初始展示。

---

## api/content/Common/GetModule
- **调用文件**：`views/consumeAssistant/components/public-facilities/index.js`
- **调用方法**：`getList`
- **所属模块**：公共设施查询组件
- **触发时机**：接收到带 `convenience` 字段的消息后调用，加载模块详情
- **请求参数**：
  - `MallID`(String, 商场 ID)
  - `ItemID`(String, 公共设施模块 ID，取自 `message.ui.mcObj.convenienceId`)
- **关键字段**：`d`（模块详情对象，含 LocationModels 等）
- **业务用途**：拉取公共设施（如洗手间、母婴室等）的楼层位置列表用于展示。

---

## api/assistantstd/robot/dequeue
- **调用文件**：`views/consumeAssistant/pages/chat/chat.js`
- **调用方法**：`dequeue`
- **所属模块**：聊天主页面
- **触发时机**：用户在排队中点击「取消排队」按钮
- **请求参数**：
  - `targetId`(String, 当前会话目标 ID)
  - `kfId`(String, 客服 ID，取自 `dataset.kfid`)
- **关键字段**：`d.bizCode`、`e`
- **业务用途**：取消人工客服排队，成功后提示「已取消人工客服排队」。

---

## api/assistantstd/message/messageComment
- **调用文件**：`views/consumeAssistant/pages/chat/chat.js`
- **调用方法**：`sendCommentData`
- **所属模块**：聊天主页面
- **触发时机**：用户在消息上点击评论/反馈后提交
- **请求参数**：
  - `action`(Number, 操作类型，1 或 2)
  - `desc`(String, 描述文本)
  - `mallId`(String, 商场 ID)
  - `messageId`(String/Number, 消息 muid)
  - `tags`(Array, 标签列表)
- **关键字段**：`d.bizCode`、`e`
- **业务用途**：对指定消息提交点赞/吐槽评论，成功后关闭评论弹层并触发回调。

---

## api/assistantstd/messageBox/getUnReadCount
- **调用文件**：`views/consumeAssistant/pages/chat/chat.js`
- **调用方法**：`getUnReadCount`
- **所属模块**：聊天主页面
- **触发时机**：页面显示或收到消息后查询未读总数
- **请求参数**：
  - `mallId`(String, 商场 ID)
- **关键字段**：`d.data.count`
- **业务用途**：判断是否有未读消息，决定是否展示红点提示。

---

## api/assistantstd/workOrder/getConfig
- **调用文件**：`views/consumeAssistant/pages/chat/chat.js`
- **调用方法**：`getPopupData`
- **所属模块**：聊天主页面
- **触发时机**：用户首次点击工单反馈入口时（懒加载）
- **请求参数**：
  - `mallId`(String, 商场 ID)
- **关键字段**：`data`（弹层基础数据，包含投诉类型选项等）
- **业务用途**：拉取工单反馈弹层的基础配置（投诉类型、接收方式选项等），缓存后供后续提交使用。

---

## api/assistantstd/user/submitFeedback
- **调用文件**：`views/consumeAssistant/pages/chat/chat.js`
- **调用方法**：`onCompleteSubmit`
- **所属模块**：聊天主页面
- **触发时机**：用户完成人工客服对话后点击「提交反馈」
- **请求参数**：
  - `attachments`(Array<String>, 附件 URL 列表，从消息内容中提取)
  - `content`(Array<String>, 反馈文本内容数组)
  - `mallId`(String, 商场 ID)
  - `targetId`(String, 当前会话目标 ID)
- **关键字段**：`d.bizCode`、`d.msg`
- **业务用途**：提交本轮人工客服的反馈内容，成功后展示「生成反馈」按钮，失败时回退到反馈输入态。

---

## api/assistantstd/user/eventTrigger
- **调用文件**：`views/consumeAssistant/pages/chat/chat.js`
- **调用方法**：`eventTrigger`
- **所属模块**：聊天主页面
- **触发时机**：页面 `onShow` 时触发欢迎语事件
- **请求参数**：
  - `code`(String, 固定 'VisitHomePage')
  - `mallId`(String, 商场 ID)
  - `params`(Object, 含 `targetId`)
- **关键字段**：无业务字段消费（成功/失败均为空回调）
- **业务用途**：通知后端用户访问了首页，用于触发服务端推送欢迎语或活动配置。

---

## api/photobonus/Ticket/GetBonusVersion
- **调用文件**：`views/consumeAssistant/pages/chat/chat.js`
- **调用方法**：`getVersion`
- **所属模块**：聊天主页面
- **触发时机**：用户点击「拍小票」入口时
- **请求参数**：
  - `mallId`(String, 商场 ID)
- **关键字段**：`d.data`（版本标识，'V2' 或其他）
- **业务用途**：判断拍小票返积分功能版本，V2 走 OCR 组件，其他走旧版跳转。

---

## api/assistantstd/messageBox/getList
- **调用文件**：`views/consumeAssistant/pages/chat-box/index.js`
- **调用方法**：`getList`
- **所属模块**：消息中心列表页
- **触发时机**：页面 `onLoad` 与下拉加载更多时
- **请求参数**：
  - `mallId`(String, 商场 ID)
  - `cursor`(String/null, 游标，首页传 null)
  - `limit`(Number, 每页条数，默认 100)
- **关键字段**：`data.data`（消息数组）、`data.nextCursor`、`data.data.length`
- **业务用途**：分页拉取消息中心消息列表，按日期分组渲染，依据返回条数判断是否到底。

---

## wx.uploadFile（文件上传服务）
- **调用文件**：`views/consumeAssistant/pages/chat/chat.js`
- **调用方法**：`uploadFile`
- **所属模块**：聊天主页面
- **触发时机**：用户选择图片/视频后发送消息前，或添加工单附件时
- **请求参数**：
  - `url`(String, `https://upload3${env}.mallcoo.cn/`)
  - `filePath`(String, 临时文件路径)
  - `name`(String, 固定 'file')
  - `formData.folder`(String, 固定 'sp_mall')
  - `formData.authType`(Number, 固定 3)
- **关键字段**：`code`、`fullPath`
- **业务用途**：上传图片/视频到文件服务，返回 `fullPath` 后用于消息发送或工单附件提交。

---

## 辅助文件说明
- **`views/consumeAssistant/config.js`**：IM SDK（wildfirechat）连接配置，包括 WSS 端口、IM_SERVER_HOST、ICE 地址等，不直接调用业务后端接口。
- **`views/consumeAssistant/utils/notify.js`、`utils/toast.js`、`utils/time.js`、`utils/tools.js`**：本地工具函数，无后端接口调用。
- **`views/consumeAssistant/pages/chat/ui.js`、`pages/chat/msg-type/voice-manager.js`、`pages/chat/file-save-manager.js`**：聊天页面 UI 转换与语音/文件管理器，无后端接口调用。
- **`views/consumeAssistant/components/chat-recommend/`、`comment-btn/`、`common-problem/`、`mc-head/`、`popup/`、`popupLayer/`、`shop/`、`point/`、`parking/`、`activity/`、`rich-text/`、`mp-html-new/`、`button-wrapper/`、`PlateKeyBoard/`**：纯 UI 组件或第三方富文本组件，无后端接口调用。
- **`views/consumeAssistant/wfc/`、`mini_npm/`**：IM SDK 源码与第三方 npm 包（atob、btoa、base64-arraybuffer、long、events、wechat-mini-programs-apis），不在本接口清单范围。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | api/assistantstd/chat/beginNewSession | 聊天输入框 | components/chat-input/chat-input.js |
| 2 | api/assistantstd/common/getFunctionConfig | 聊天输入框/聊天主页 | components/chat-input/chat-input.js、pages/chat/chat.js |
| 3 | api/assistantstd/robot/stopKfReception | 聊天输入框 | components/chat-input/chat-input.js |
| 4 | api/assistantstd/robot/endMessage | 聊天输入框/工单追踪 | components/chat-input/chat-input.js、components/tracingFile/index.js |
| 5 | api/assistantstd/robot/kfReception | 聊天输入框/聊天主页 | components/chat-input/chat-input.js、pages/chat/chat.js |
| 6 | api/medal/mission/receivePrize | 未读消息弹层/消息中心 | components/message-box-pop/index.js、pages/chat-box/index.js |
| 7 | api/assistantstd/messageBox/getUnRead | 未读消息弹层 | components/message-box-pop/index.js |
| 8 | api/assistantstd/common/getFaqConfigList | 欢迎语组件 | components/welcome-message/welcome-message.js |
| 9 | api/user/user/GetUserAndMallCard | 会员卡攻略/聊天主页 | components/raiders/index.js、pages/chat/chat.js |
| 10 | api/assistantstd/workOrder/update | 工单追踪 | components/tracingFile/index.js |
| 11 | api/assistantstd/user/imLoginToGroup | 聊天登录 | pages/chat/login.js |
| 12 | api/assistantstd//common/getSysFunctionUrl | 富文本消息 | components/chat-text/chat-text.js |
| 13 | api/assistantstd/messageBox/getLatest | 首页未读悬浮 | components/chat-box/chat-box.js |
| 14 | api/assistantstd/workOrder/getDetailByNo | 工单详情页 | pages/feedbackResult/index.js |
| 15 | api/assistantstd/common/getHistoryPlateNo | 车牌弹层 | components/park-pop/index.js |
| 16 | api/content/Common/GetModule | 公共设施 | components/public-facilities/index.js |
| 17 | api/assistantstd/robot/dequeue | 聊天主页 | pages/chat/chat.js |
| 18 | api/assistantstd/message/messageComment | 聊天主页 | pages/chat/chat.js |
| 19 | api/assistantstd/messageBox/getUnReadCount | 聊天主页 | pages/chat/chat.js |
| 20 | api/assistantstd/workOrder/getConfig | 聊天主页 | pages/chat/chat.js |
| 21 | api/assistantstd/user/submitFeedback | 聊天主页 | pages/chat/chat.js |
| 22 | api/assistantstd/user/eventTrigger | 聊天主页 | pages/chat/chat.js |
| 23 | api/photobonus/Ticket/GetBonusVersion | 聊天主页 | pages/chat/chat.js |
| 24 | api/assistantstd/messageBox/getList | 消息中心列表 | pages/chat-box/index.js |
| 25 | wx.uploadFile（upload3.mallcoo.cn） | 聊天主页文件上传 | pages/chat/chat.js |

---

## 关键业务流程串联

### 流程1：进入消费助手 → IM 登录 → 拉取配置
1. `pages/chat/login.js#login` 调用 `api/assistantstd/user/imLoginToGroup` 拿到 userId/token 并连接 wfc
2. `pages/chat/chat.js#getFunctionConfig` 拉取常用功能与主题配置
3. `pages/chat/chat.js#eventTrigger` 触发 `VisitHomePage` 事件，服务端下发欢迎语
4. `pages/chat/chat.js#getUserInfo` 拉取用户头像/昵称/持卡状态

### 流程2：转人工客服 → 排队 → 接待 → 结束
1. 用户点击「转人工」→ `transferService` 调用 `api/assistantstd/robot/kfReception`
2. 排队中可取消：`dequeue` 调用 `api/assistantstd/robot/dequeue`
3. 接待结束：`stopKfReception` 调用 `api/assistantstd/robot/stopKfReception`
4. 留言结束：`stopLeaveMsg`/`endMessage` 调用 `api/assistantstd/robot/endMessage`

### 流程3：工单反馈（留言追踪）
1. `pages/chat/chat.js#getPopupData` 懒加载 `api/assistantstd/workOrder/getConfig` 拉取投诉类型与接收方式
2. 用户填写附件 → `uploadFile` 上传到 `upload3.mallcoo.cn`
3. `components/tracingFile/index.js#onSubmit` 调用 `api/assistantstd/workOrder/update` 提交工单
4. 提交成功后触发 `endMessage` 关闭留言通道
5. 用户从消息中心进入 `pages/feedbackResult/index.js`，调用 `api/assistantstd/workOrder/getDetailByNo` 查看结果

### 流程4：消息中心未读提示
1. 首页悬浮卡 `components/chat-box/chat-box.js#getList` 定时调用 `api/assistantstd/messageBox/getLatest`
2. 聊天页 `pages/chat/chat.js#getUnReadCount` 调用 `api/assistantstd/messageBox/getUnReadCount` 判断红点
3. 点击进入 `pages/chat-box/index.js#getList` 分页拉取 `api/assistantstd/messageBox/getList`
4. 弹层 `components/message-box-pop/index.js#getUnReadMsg` 调用 `api/assistantstd/messageBox/getUnRead` 拉取未读详情
5. 涉及勋章奖励时调用 `api/medal/mission/receivePrize` 领取

### 流程5：消息互动（评论/反馈）
1. 用户在消息上长按或点击评论按钮 → `pages/chat/chat.js#commentBtnEvent`
2. 提交评论 → `sendCommentData` 调用 `api/assistantstd/message/messageComment`
3. 完成人工客服后提交整体反馈 → `onCompleteSubmit` 调用 `api/assistantstd/user/submitFeedback`

### 流程6：消息内系统功能跳转
1. `components/chat-text/chat-text.js#linkTap` 解析消息内链接
2. 链接含 `sysFuncId=` 时调用 `gotoFunctionId` → `api/assistantstd//common/getSysFunctionUrl`
3. 拿到 `data[0].Url` 后调用 `common.goRoutePage` 跳转
