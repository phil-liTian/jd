# MallChat IM 核心功能实现

> 本文梳理 MallChat 后端 `mallchat-chat-server` 中 IM 场景下值得关注的工程实现，按功能模块组织，每个模块给出关键类、设计思路与代码位置（`文件:行号`），便于阅读源码时按图索骥。

---

## 目录

1. [WebSocket 接入与连接管理](#1-websocket-接入与连接管理)
2. [微信扫码登录](#2-微信扫码登录)
3. [鉴权与 Token 管理](#3-鉴权与-token-管理)
4. [消息发送（写路径）](#4-消息发送写路径)
5. [消息投递（读路径）](#5-消息投递读路径)
6. [消息类型策略模式](#6-消息类型策略模式)
7. [消息互动：点赞 / 撤回 / 已读](#7-消息互动点赞--撤回--已读)
8. [会话列表与游标分页](#8-会话列表与游标分页)
9. [多级缓存设计](#9-多级缓存设计)
10. [分布式锁注解](#10-分布式锁注解)
11. [频控注解](#11-频控注解)
12. [敏感词过滤（DFA / AC 自动机）](#12-敏感词过滤dfa--ac-自动机)
13. [AI 聊天机器人](#13-ai-聊天机器人)
14. [Spring 事件驱动](#14-spring-事件驱动)
15. [用户在线状态与 IP 归属地](#15-用户在线状态与-ip-归属地)
16. [群成员 / 房间体系](#16-群成员--房间体系)

---

## 1. WebSocket 接入与连接管理

**核心类**：`NettyWebSocketServer` / `NettyWebSocketServerHandler` / `WebSocketServiceImpl`

| 能力 | 实现位置 | 说明 |
| --- | --- | --- |
| Netty 启动 | `NettyWebSocketServer` | Netty + WebSocket 协议升级 |
| 连接建立 | `NettyWebSocketServerHandler.handlerAdded` / `userEventTriggered` | 握手完成时 `connect(channel)` |
| 心跳检测 | `userEventTriggered` 中 `IdleStateEvent.READER_IDLE` | 读空闲直接关闭连接 |
| 离线回收 | `handlerRemoved` / `channelInactive` | 触发 `removed(channel)` |
| 请求分发 | `channelRead0` | 按 `WSReqTypeEnum` 分发 LOGIN / HEARTBEAT |

**内存连接表**（`WebSocketServiceImpl`）：

```java
ONLINE_WS_MAP       // Channel           → WSChannelExtraDTO  所有连接
ONLINE_UID_MAP      // uid               → List<Channel>      多端登录
WAIT_LOGIN_MAP      // 登录码 (Caffeine)  → Channel            扫码登录中
```

- `WebSocketServiceImpl.java:67-71` 三张表的定义
- `WebSocketServiceImpl.java:190-211` `online` / `offline` 维护 uid↔channel
- `WebSocketServiceImpl.java:256-280` `sendToAllOnline` / `sendToUid` 推送入口

---

## 2. 微信扫码登录

**核心类**：`WebSocketServiceImpl` / `WxMsgService` / `WxPortalController`

**设计要点**：用 Caffeine 本地缓存存「登录码 → Channel」，规避分布式 WS 推送的回查成本。

```mermaid
sequenceDiagram
    participant 前端
    participant WS as WebSocketService
    participant 微信
    participant 手机
    WS->>WS: generateLoginCode()<br/>Redis incr 取唯一码<br/>WAIT_LOGIN_MAP.put(code, channel)
    WS->>微信: qrCodeCreateTmpTicket(code)
    微信-->>前端: 二维码
    手机->>微信: 扫码关注
    微信->>WS: 关注/扫码 event 回调(code, openid)
    WS->>WS: scanSuccess(code) 推送"已扫描"<br/>scanLoginSuccess(code, uid) 登录成功
    WS-->>前端: 推送 token + 用户信息
```

- 登录码生成：`WebSocketServiceImpl.java:121-130`（CAS 重试保证 Caffeine 内不冲突）
- 扫码回调入口：`WxPortalController` + `user/service/handler/`（继承 `AbstractHandler` 按微信消息类型分发）
- 二维码有效期 1 小时，Caffeine `expireAfterWrite` 与 Redis 一致

---

## 3. 鉴权与 Token 管理

**核心类**：`LoginServiceImpl` / `JwtUtils`

- Token 中心化存 Redis（`USER_TOKEN_STRING`），5 天过期，剩 2 天时自动续期
- `verify` 同时校验 JWT 签名与 Redis 中是否一致 —— 解决"单点登出 / Token 失效"问题
- `renewalTokenIfNecessary` 用 `@Async` 异步续期
- WS 握手阶段在 `HttpHeadersHandler` 取 token，绑定到 `Channel` attr，握手完成后 `authorize` 完成登录

```java
// LoginServiceImpl.java:46
return Objects.equals(token, realToken); // 双重校验：JWT 有效 + Redis 一致
```

---

## 4. 消息发送（写路径）

**核心类**：`ChatController` → `ChatServiceImpl.sendMsg` → `AbstractMsgHandler` → `MessageSendEvent` → MQ

```mermaid
flowchart TD
    A[ChatMessageReq] --> B[ChatServiceImpl.sendMsg]
    B --> C{Room 类型校验}
    C -->|热门群| D[跳过]
    C -->|单聊| E[校验拉黑状态]
    C -->|普通群| F[校验群成员身份]
    D & E & F --> G[MsgHandlerFactory.getStrategyNoNull]
    G --> H[AbstractMsgHandler.checkAndSaveMsg]
    H --> I[validator 校验 body]
    I --> J[messageDao.save]
    J --> K[发布 MessageSendEvent]
```

- 入口：`ChatServiceImpl.java:104-111`
- 校验：`ChatServiceImpl.java:113-129`（热门群跳过 / 单聊拉黑 / 群聊成员）
- 策略分发：`MsgHandlerFactory`（`@PostConstruct` 自注册，`MsgHandlerFactory.java:14-26`）
- 事务事件：`ChatServiceImpl.java:109` `publishEvent(new MessageSendEvent(...))`

**关键设计**：发送时只落库 + 发事件，**不做推送**。推送交给 MQ Consumer 异步处理，确保发送接口 RT 稳定。

---

## 5. 消息投递（读路径）

**核心类**：`MessageSendListener` → `MQProducer` → `MsgSendConsumer` → `PushService`

| 阶段 | 类 | 行号 | 职责 |
| --- | --- | --- | --- |
| 事务提交前发 MQ | `MessageSendListener.messageRoute` | `:69-73` | `BEFORE_COMMIT` 保证不丢消息 |
| 热门群 AI 应答 | `MessageSendListener.handlerMsg` | `:75-82` | `AFTER_COMMIT` 触发 OpenAI |
| 消费者处理 | `MsgSendConsumer.onMessage` | `:73-99` | 写扩散 + 推送 |
| 推送入口 | `PushService.sendPushMsg` | `:22-32` | 通过 `PUSH_TOPIC` 异步推 |

**写扩散逻辑**（`MsgSendConsumer.java:73-99`）：

```
热门群   → hotRoomCache.refreshActiveTime + 推送所有在线用户
普通群   → groupMemberCache.getMemberUidList + 更新每个成员 Contact + 推送成员
单聊     → roomFriendDao.getByRoomId + 更新双方 Contact + 推送双方
```

**为什么用写扩散而不是读扩散？**
- IM 场景读多写多，会话列表要求实时性
- 群规模可控（普通群），写扩散量级可接受
- 热门群（万人群）特殊处理：只推送在线用户，不写 Contact

---

## 6. 消息类型策略模式

**核心类**：`AbstractMsgHandler<Req>` + `MsgHandlerFactory` + 8 个具体 Handler

| 消息类型 | Handler | 说明 |
| --- | --- | --- |
| 文本 | `TextMsgHandler` | @ 用户、回复 |
| 图片 | `ImgMsgHandler` | OSS 上传 |
| 语音 | `SoundMsgHandler` | 时长字段 |
| 视频 | `VideoMsgHandler` | |
| 文件 | `FileMsgHandler` | |
| 表情 | `EmojisMsgHandler` | |
| 撤回 | `RecallMsgHandler` | 改 Message.type + extra.recall |
| 系统 | `SystemMsgHandler` | 系统通知 |

**自注册机制**（`AbstractMsgHandler.java:26-31`）：

```java
@PostConstruct
private void init() {
    ParameterizedType genericSuperclass = (ParameterizedType) this.getClass().getGenericSuperclass();
    this.bodyClass = (Class<Req>) genericSuperclass.getActualTypeArguments()[0];
    MsgHandlerFactory.register(getMsgTypeEnum().getType(), this);
}
```

**模板方法**：`checkAndSaveMsg`（`AbstractMsgHandler.java:42-55`）—— 校验 → 落库 → 子类扩展 `saveMsg`。

每个 Handler 还要实现 `showMsg` / `showReplyMsg` / `showContactMsg`，承担「消息渲染」职责，前端展示逻辑下沉到后端。

---

## 7. 消息互动：点赞 / 撤回 / 已读

### 7.1 点赞 / 标记

**核心类**：`AbstractMsgMarkStrategy` + `MsgMarkFactory` + `LikeStrategy` / `DisLikeStrategy`

- 加分布式锁：`@RedissonLock(key = "#uid")` —— `ChatServiceImpl.java:209`
- 乐观 upsert：`messageMarkDao.saveOrUpdate` —— `AbstractMsgMarkStrategy.java:71`
- 仅在状态变化时发 `MessageMarkEvent` —— `:74-75`
- 复用策略模式，新增标记类型只需继承 `AbstractMsgMarkStrategy` 并 `@PostConstruct` 注册

### 7.2 撤回

**核心类**：`RecallMsgHandler.recall`

- 权限校验：`ChatServiceImpl.checkRecall`（`:291-302`）
  - 管理员（`CHAT_MANAGER` 角色）任意撤回
  - 普通用户：仅自己消息 + 2 分钟内
- 实现：不删 Message，改 `type=RECALL` + `extra.recall={recallUid, time}`
- 事件：`MessageRecallEvent` → 监听器刷缓存 + WS 广播

### 7.3 已读

**核心类**：`ChatServiceImpl.msgRead`（`:273-289`）

- 加分布式锁 `@RedissonLock(key = "#uid")` 防并发
- upsert `Contact.readTime`
- 已读回执通过 WS 推送给消息发送方

---

## 8. 会话列表与游标分页

**核心类**：`ContactService` / `CursorPageBaseResp`

- 所有列表都用**游标分页**而非 offset 分页 —— 避免新消息插入导致翻页错位
- 游标 = 上一页最后一条记录的排序字段（时间 / msgId）
- `getLastMsgId`（`ChatServiceImpl.java:186-195`）—— 限制被踢出群的人只能看到踢出前的消息
- 群成员分页（`ChatServiceImpl.java:143-173`）：在线列表 + 离线列表拼接，先查在线，不够再补离线

---

## 9. 多级缓存设计

**核心类**：`AbstractRedisStringCache` + 各 `*Cache`

| 缓存 | 类型 | TTL | 用途 |
| --- | --- | --- | --- |
| `RoomCache` | Redis String | 5 min | 房间基本信息 |
| `GroupMemberCache` | Spring Cache(`@Cacheable`) | - | 群成员 uid 列表 |
| `MsgCache` | Spring Cache | - | 单条 Message |
| `HotRoomCache` | Redis ZSet | - | 热门群聊有序集合（按活跃时间） |
| `UserCache` | Redis | - | 用户在线数 / 基本信息 |
| `WAIT_LOGIN_MAP` | Caffeine | 1h | 登录码（本地内存） |

**抽象基类** `AbstractRedisStringCache`（`RoomCache.java:23`）：
- 统一 `getKey` / `getExpireSeconds` / `load` 三方法
- 批量加载 `load(List<K>)` 解决缓存击穿
- 失效统一通过 `evict` 方法

**热点房间用 Redis ZSet**（`HotRoomCache.java:39-41`）：
- score = 最近消息时间
- 翻页通过 `zRangeByScoreWithScores` 游标查询

---

## 10. 分布式锁注解

**核心类**：`@RedissonLock` + `RedissonLockAspect`

**注解设计**（`RedissonLock.java`）：
- `prefixKey`：默认取方法全限定名
- `key`：SpEL 表达式，支持 `#uid` / `#req.msgId`
- `waitTime`：默认 -1，不等待直接失败（避免雪崩）

**切面**（`RedissonLockAspect.java:31-38`）：
```java
@Around("@annotation(...RedissonLock)")
@Order(0) // 确保在事务外
```

**关键点**：`@Order(0)` 让锁切面在事务切面外执行 —— 锁包裹事务，避免「事务提交但锁已释放」导致并发问题。

---

## 11. 频控注解

**核心类**：`@FrequencyControl` + `FrequencyControlAspect` + `FrequencyControlUtil`

**注解能力**：
- `@Repeatable` —— 一个方法可叠加多个频控规则
- 三种 target：
  - `UID` —— 按用户限流（从 `RequestHolder` 取）
  - `IP` —— 按 IP 限流
  - `EL` —— SpEL 表达式自定义 key
- `time` + `count` —— 滑动窗口内最大次数

**切面**（`FrequencyControlAspect.java:34-59`）：
- 把多个注解转成 `List<FrequencyControlDTO>`
- 委托给编程式工具 `FrequencyControlUtil.executeWithFrequencyControlList`
- 策略工厂 `TOTAL_COUNT_WITH_IN_FIX_TIME_FREQUENCY_CONTROLLER` 固定窗口计数

**注解 vs 编程式双轨**：注解满足 80% 场景；复杂业务（如群内 + 全局双重限流）用编程式 `FrequencyControlUtil`。

---

## 12. 敏感词过滤（DFA / AC 自动机）

**核心类**：`common/algorithm/sensitiveWord/` 包

| 实现 | 复杂度 | 适用 |
| --- | --- | --- |
| `DFAFilter` | O(n·L) | 简单字典树，性能可接受 |
| `ACFilter` | O(n) | 经典 AC 自动机 |
| `ACProFilter` | O(n) | 优化版（`ACProTrie`），减少回溯 |

**词库加载**：`MyWordFactory` 实现 `IWordFactory`，从 DB `SensitiveWord` 表加载，启动时构建 Trie。

**DFA 实现**（`DFAFilter.java`）：
- `Word` 节点 = `{char, end, Map<Character, Word> next}`
- 大小写归一 + 跳过标点（`skipSet`）
- `filter` 返回替换 `*` 后的文本；`hasSensitiveWord` 判断存在

**优化点**：`ACProFilter` 用 `ACProTrie` 增加 fail 指针，避免 DFA 在匹配失败时回到 root 重新扫描，长文本场景下显著优于 DFA。

---

## 13. AI 聊天机器人

**核心类**：`AbstractChatAIHandler` + `ChatAIHandlerFactory` + `GPTChatAIHandler` / `ChatGLM2Handler`

**设计**：复用消息发送链路，AI 机器人就是一个「特殊用户」。

```java
// AbstractChatAIHandler.java:48-58
public void chat(Message message) {
    if (!supports(message)) return;
    threadPoolTaskExecutor.execute(() -> {  // 独立线程池 AICHAT_EXECUTOR
        String text = doChat(message);
        if (StringUtils.isNotBlank(text)) answerMsg(text, message);
    });
}
```

**回答组装**（`AbstractChatAIHandler.java:77-108`）：
- 拼接 `@提问者 AI回答`
- > 800 字分段发送（每段一条 Message）
- 复用 `chatService.sendMsg(answerReq, getChatAIUserId())`，走完整消息链路

**触发点**：`MessageSendListener.handlerMsg` —— 仅热门群（`isHotRoom`）触发 AI 应答（`MessageSendListener.java:79-82`）。

**多 AI 后端**：`ChatAIHandlerFactory` 按机器人 uid 注册，`GPTChatAIHandler` 与 `ChatGLM2Handler` 可共存。

---

## 14. Spring 事件驱动

**核心类**：`common/event/` + `common/event/listener/`

10 类业务事件：

| 事件 | 监听器 | 触发场景 |
| --- | --- | --- |
| `MessageSendEvent` | `MessageSendListener` | 消息发送 → 发 MQ + AI 应答 |
| `MessageRecallEvent` | `MessageRecallListener` | 撤回 → 刷缓存 + WS 广播 |
| `MessageMarkEvent` | `MessageMarkListener` | 点赞 → WS 广播 |
| `UserOnlineEvent` | `UserOnlineListener` | 上线 → Redis + DB + 推送 |
| `UserOfflineEvent` | `UserOfflineListener` | 离线 → Redis + DB + 推送 |
| `UserRegisterEvent` | `UserRegisterListener` | 注册 → 发欢迎消息 |
| `UserApplyEvent` | `UserApplyListener` | 好友申请 |
| `UserBlackEvent` | `UserBlackListener` | 拉黑 |
| `GroupMemberAddEvent` | `GroupMemberAddListener` | 加群 |
| `ItemReceiveEvent` | `ItemReceiveListener` | 道具发放 |

**关键设计**：

1. **事务监听** `@TransactionalEventListener`
   - `BEFORE_COMMIT`：发 MQ（保证事务提交才发，但又不丢消息）
   - `AFTER_COMMIT`：异步副作用（AI 应答、推送）
2. **`@Async` 异步监听**：`UserOnlineListener` / `MessageRecallListener` 全异步，主流程不阻塞
3. **多监听器解耦**：一个事件多个监听器各司其职（如上线既要更新 Redis 又要更新 DB 又要推送）

---

## 15. 用户在线状态与 IP 归属地

### 在线状态

- 内存：`ONLINE_UID_MAP` (uid → List<Channel>) —— 多端登录支持
- Redis：`UserCache.online` / `getOnlineNum` —— 跨节点统计在线数
- 上下线均发 Spring 事件，监听器异步落 DB + 推送好友

### IP 归属地

**核心类**：`IpServiceImpl`

- 单线程池（`refresh-ipDetail`）异步刷新，避免阻塞 WS 线程
- 调用淘宝 IP 库：`https://ip.taobao.com/outGetIpInfo`
- 3 次重试 + 2s 间隔（`IpServiceImpl.java:75-88`）
- 单线程设计避免压垮第三方接口
- `DisposableBean.destroy` 优雅关闭，最多等 30s 处理完积压

---

## 16. 群成员 / 房间体系

**Room 类型**（`RoomTypeEnum`）：

| 类型 | hotFlag | 特征 |
| --- | --- | --- |
| 热门群 | YES | 全员群，推送所有在线用户，不写 Contact |
| 普通群 | NO | 写扩散到成员 Contact |
| 单聊 | NO | 仅两个 uid，写双方 Contact |

**核心表**：
- `Room` —— 房间基本信息
- `RoomGroup` —— 群扩展（群名、头像）
- `RoomFriend` —— 单聊扩展（uid1、uid2、拉黑状态）
- `GroupMember` —— 群成员（含角色 `GroupRoleEnum`：群主/管理员/成员）
- `Contact` —— 用户↔房间会话（lastMsgId、readTime、gapCount）
- `Message` + `MessageMark` —— 消息 + 标记

**会话 Contact 的设计**：每个用户对每个房间一行 Contact，记录该用户的最后已读 msgId、未读数等，是写扩散的落地表。

---

## 附：技术栈速查

| 关注点 | 技术 |
| --- | --- |
| WebSocket | Netty 4 + WebSocket |
| ORM | MyBatis-Plus |
| 缓存 | Redis + Caffeine + Spring Cache |
| 分布式锁 | Redisson |
| 消息队列 | RocketMQ |
| 鉴权 | JWT + Redis 中心化 |
| 微信登录 | WxJava |
| AI | OpenAI / ChatGLM2 |
| 敏感词 | DFA / AC 自动机 |
| OSS | MinIO |
| 工具 | Hutool / Lombok |

---

## 附：阅读建议路线

1. **从接入层切入**：`NettyWebSocketServer` → `NettyWebSocketServerHandler` → `WebSocketServiceImpl.connect / authorize`
2. **走登录流程**：`handleLoginReq` → 微信回调 → `scanLoginSuccess` → `loginSuccess`
3. **走消息发送**：`ChatController.sendMsg` → `ChatServiceImpl.sendMsg` → `AbstractMsgHandler` → `MessageSendListener` → MQ
4. **走消息投递**：`MsgSendConsumer.onMessage` → `PushService` → `WebSocketServiceImpl.sendToUid`
5. **走互动**：`setMsgMark` / `recallMsg` / `msgRead` → 事件 → 监听器 → 推送
6. **看横切**：`@RedissonLock` / `@FrequencyControl` 切面 + SpEL 解析
7. **看算法**：`DFAFilter` → `ACFilter` → `ACProFilter` 逐步优化

每个模块都遵循「注解/接口 → 抽象类 → 具体实现 → 工厂注册」的统一风格，阅读时抓住抽象基类即可。
