# 消息中心 & 会员标签 对接指南

> 本文档适用于 mc-custom 项目（C端 `mc-custom-core` / 后台 `mc-custom-mpcore`），介绍如何对接「消息中心」发送通知和「BI 标签服务」打/删会员标签。

---

## 一、消息中心（MessageCenterClient）

### 1. 概述

消息中心统一负责向用户发送通知（短信、App 推送、站内信等渠道），业务方只需调用 `sendMessage` 接口，由消息中心根据 Event 配置决定走哪些渠道。

### 2. Client 接口位置

| 模块 | 包路径 | 文件 |
|------|--------|------|
| C端 (core) | `com.jd.mallcoo.custom.core.client.msg2` | `MessageCenterClient.java` |
| 后台 (mpcore) | `com.jd.mallcoo.custom.mpcore.client.msg2` | `MessageCenterClient.java` |

两个模块的 Client 定义基本一致，区别仅在返回值包装类型不同（core 用 `UserBaseResponse`，mpcore 用 `BaseMcAPIResponse`）。

### 3. 配置项

```properties
# application.properties（由 host-service 模块的 prop 文件提供）
msg2.service.url=http://msg2.dispatcher-t.mallcoo.cn/   # 测试环境
msg2.service.url=http://msg2.dispatcher.mallcoo.cn/     # 生产环境
```

各环境地址对照：

| 环境 | 地址 |
|------|------|
| dev / test | `http://msg2.dispatcher-t.mallcoo.cn/` |
| simulation | `http://msg2.dispatcher-p.mallcoo.cn/` |
| product | `http://msg2.dispatcher.mallcoo.cn/` |

### 4. 请求参数

#### SendMessageRequest

| 字段 | 类型 | 说明 |
|------|------|------|
| `Module` | String | 模块名，固定填 `"custombusiness"` |
| `Event` | String | 事件标识，需在消息中心后台预配置（如 `"XTD3_CommunityAuth_Approved"`） |
| `MallId` | long | 商场 ID |
| `Parameters` | `Map<String,String>` | 模板参数，填充消息模板中的占位符 |
| `UserAuth` | UserAuth | 目标用户信息 |
| `Order` | OrderCollection | 关联业务信息（可选，如 AuthApplyId、BusinessId） |

#### UserAuth

| 字段 | 类型 | 说明 |
|------|------|------|
| `UserId` | long | 用户 ID（优先使用） |
| `Uuid` | String | 用户 UUID（可选） |
| `Mobile` | String | 手机号（可选） |
| `Source` | int | 来源（可选） |
| `SourceUserId` | String | 第三方用户 ID（可选） |
| `UserType` | int | 用户类型，固定填 `1`（会员） |

#### OrderCollection（可选）

| 字段 | 类型 | 说明 |
|------|------|------|
| `BusinessId` | String | 业务 ID |
| `AuthApplyId` | String | 认证申请 ID |
| `RelationId` | String | 关联 ID |

### 5. 标准调用模板

#### 5.1 直接注入 Client 调用（推荐）

```java
@Service
public class XxxService extends ServiceBase {

    @Autowired
    private MessageCenterClient messageCenterClient;

    @Autowired
    private AsyncService asyncService;  // mpcore 有；core 用 @Async 或自行异步

    /**
     * 发送消息通知（异步，失败不影响主流程）
     */
    private void sendNotifyMessage(Long userId, Long mallId, String event, Map<String, String> parameters) {
        asyncService.asyncDo(() -> {
            try {
                SendMessageRequest sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                sendRequest.Event = event;
                sendRequest.MallId = mallId;
                sendRequest.Parameters = parameters;

                UserAuth userAuth = new UserAuth();
                userAuth.UserId = userId;
                userAuth.UserType = 1;
                sendRequest.UserAuth = userAuth;

                messageCenterClient.sendMessage(sendRequest);
            } catch (Exception e) {
                logger.error("消息发送失败: userId={}, mallId={}, event={}", userId, mallId, event, e);
            }
        });
    }
}
```

#### 5.2 通过 MessageService 封装调用（C端 core 专用）

C端 `mc-custom-core` 提供了 `MessageService` 封装，支持通过卡号/手机号查用户后发送：

```java
@Service
public class XxxService extends ServiceBase {

    @Autowired
    private MessageService messageService;

    public void doSomething() {
        SendMsgRequest req = new SendMsgRequest();
        req.setMallID(mallId);
        req.setMobile(mobile);       // 卡号/手机号二选一
        req.setEvent("Xxx_Event");
        Map<String, String> params = new HashMap<>();
        params.put("Title", "xxx");
        req.setParameters(params);
        messageService.sendMsg(req);
    }
}
```

### 6. 实际案例

#### 新天地V3 社区身份认证审核通知

```java
// 审核通过 → 通知用户
String event = "XTD3_CommunityAuth_Approved";
Map<String, String> parameters = new HashMap<>();
parameters.put("AuthType", "瑞安业主");
parameters.put("AuditTime", LocalDateTime.now().format(DTF));

// 审核驳回 → 通知用户
String event = "XTD3_CommunityAuth_Rejected";
parameters.put("RejectReason", "材料不清晰");
```

#### IFC 场馆预约驳回通知（mpcore）

```java
SendMessageRequest sendRequest = new SendMessageRequest();
sendRequest.Module = "custombusiness";
sendRequest.Event = "IFC_VIC_VenueOrder_Reject";
Map<String, String> parameters = new HashMap<>();
parameters.put("Title", venueManagement.getTitle());
parameters.put("RecordNo", order.getRecordNo());
parameters.put("RejectTime", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), ""));
parameters.put("Remark", request.getRemark());
sendRequest.Parameters = parameters;

UserAuth userAuth = new UserAuth();
userAuth.UserId = order.getUserID();
userAuth.UserType = 1;
sendRequest.UserAuth = userAuth;
sendRequest.MallId = request.getMallID();
messageCenterClient.sendMessage(sendRequest);
```

### 7. 注意事项

1. **Event 需预配置**：Event 名称需在消息中心后台预先配置模板和渠道规则，否则消息不会发出
2. **异步发送**：建议用 `asyncService.asyncDo()` 异步调用，避免阻塞主流程
3. **失败容错**：消息发送失败不应影响业务主流程，用 try-catch 包裹并记日志
4. **UserType 固定为 1**：表示会员用户
5. **Module 固定为 `"custombusiness"`**：表示定制业务模块

---

## 二、会员标签（BIClient — 打标签 / 删标签）

### 1. 概述

BI 标签服务用于给会员打标签（如"业主"、"办公认证"等），标签可用于会员分群、精准营销等场景。

### 2. Client 接口位置

| 模块 | 包路径 | 文件 |
|------|--------|------|
| C端 (core) | `com.jd.mallcoo.custom.core.client.bi` | `BIClient.java` |
| 后台 (mpcore) | `com.jd.mallcoo.custom.mpcore.client.bi` | `BIClient.java` |

两个模块定义一致。

### 3. 配置项

```properties
# application.properties（由 host-service 模块的 prop 文件提供）
bi.service.url=http://dataapi.service-t.mallcoo.cn/   # 测试环境
bi.service.url=http://dataapi.service.mallcoo.cn/      # 生产环境
```

各环境地址对照：

| 环境 | 地址 |
|------|------|
| dev / test | `http://dataapi.service-t.mallcoo.cn/` |
| simulation | `http://dataapi.service-p.mallcoo.cn/` |
| product | `http://dataapi.service.mallcoo.cn/` |

### 4. 请求参数

#### ChangetagModel

| 字段 | 类型 | JSON 映射 | 说明 |
|------|------|-----------|------|
| `mallId` | Long | `MallId` | 商场 ID |
| `userId` | Long | `UserId` | 用户 ID |
| `tagGroup` | String | `TagGroup` | 标签组名（如 `"新天地V3"`、`"聚梦天地"`） |
| `tagName` | String | `TagName` | 标签名（如 `"瑞安业主"`、`"酒店认证"`） |
| `tagValue` | String | `TagValue` | 标签值（可选） |

#### 返回值 ChangeResult

| 字段 | 说明 |
|------|------|
| `code` | 1 表示成功 |
| `message` | "ok" 表示成功 |
| `success()` | 便捷方法：`code == 1 && "ok".equals(message)` |

### 5. 接口方法

| 方法 | HTTP | 路径 | 说明 |
|------|------|------|------|
| `UserTag_Import` | POST | `api/userTag/import` | 打标签（增量，可重复调用） |
| `UserTag_Delete` | POST | `api/userTag/delete` | 删标签 |
| `ImportEvent` | POST | `api/ImportEvent` | 导入事件（非标签，另述） |

### 6. 标准调用模板

```java
@Service
public class XxxService extends ServiceBase {

    @Autowired
    private BIClient biClient;

    private static final String TAG_GROUP = "新天地V3";

    /**
     * 打会员标签（失败不影响主流程）
     */
    private void addMemberTag(Long userId, Long mallId, String tagName) {
        if (userId == null || mallId == null) {
            logger.warn("打标签跳过：userId或mallId为空");
            return;
        }
        try {
            ChangetagModel model = new ChangetagModel();
            model.setMallId(mallId);
            model.setUserId(userId);
            model.setTagGroup(TAG_GROUP);
            model.setTagName(tagName);

            List<ChangetagModel> list = new ArrayList<>();
            list.add(model);
            biClient.UserTag_Import(list);
        } catch (Exception e) {
            logger.error("打标签失败: userId={}, mallId={}, tagName={}", userId, mallId, tagName, e);
        }
    }

    /**
     * 删除会员标签（失败不影响主流程）
     */
    private void removeMemberTag(Long userId, Long mallId, String tagName) {
        try {
            ChangetagModel model = new ChangetagModel();
            model.setMallId(mallId);
            model.setUserId(userId);
            model.setTagGroup(TAG_GROUP);
            model.setTagName(tagName);

            List<ChangetagModel> list = new ArrayList<>();
            list.add(model);
            biClient.UserTag_Delete(list);
        } catch (Exception e) {
            logger.error("删标签失败: userId={}, mallId={}, tagName={}", userId, mallId, tagName, e);
        }
    }
}
```

### 7. 实际案例

#### 新天地V3 社区身份认证 — 审核通过打标签

```java
// 审核通过时，按认证类型打对应标签
private static final Map<String, String> AUTH_TYPE_TAG_MAP = new HashMap<>();
static {
    AUTH_TYPE_TAG_MAP.put("ruianOwner", "瑞安业主");
    AUTH_TYPE_TAG_MAP.put("ruianOffice", "瑞安办公");
    AUTH_TYPE_TAG_MAP.put("nearbyOffice", "周边办公");
}

private void addMemberTag(Xtd3WhiteCollarAuth auth) {
    String tagName = AUTH_TYPE_TAG_MAP.get(auth.getAuthType());
    ChangetagModel model = new ChangetagModel();
    model.setMallId(auth.getMallid());
    model.setUserId(auth.getUserID());
    model.setTagGroup("新天地V3");
    model.setTagName(tagName);
    biClient.UserTag_Import(Arrays.asList(model));
}
```

#### 航天科技认证 — 审核通过打标签 + 取消认证删标签

```java
// 打标签
ChangetagModel model = new ChangetagModel();
model.setMallId(mallId);
model.setUserId(userId);
model.setTagGroup("聚梦天地");
model.setTagName(tagType.getValue());  // "酒店认证" / "写字楼认证"
biClient.UserTag_Import(Arrays.asList(model));

// 删标签（取消认证时）
biClient.UserTag_Delete(Arrays.asList(model));
```

### 8. 注意事项

1. **标签组 + 标签名唯一确定一个标签**：同一个用户在同一个 `TagGroup` + `TagName` 下只会有一条记录
2. **打标签是幂等的**：重复调用 `UserTag_Import` 不会产生重复标签
3. **失败容错**：打标签失败不应影响业务主流程，用 try-catch 包裹并记日志
4. **批量操作**：`UserTag_Import` 和 `UserTag_Delete` 接收 `List<ChangetagModel>`，支持批量打标签
5. **TagGroup 命名规范**：建议用项目名，如 `"新天地V3"`、`"聚梦天地"`、`"光环宠物"` 等

---

## 三、完整审核闭环模板

以下是一个标准的「审核 → 打标签 + 发消息」完整闭环模板，可复用于各类认证/审核场景：

```java
/**
 * 审核操作（通过/拒绝）
 *
 * 审核通过：打会员标签 + 发消息通知用户
 * 审核驳回：发消息通知用户
 */
public Boolean audit(XxxAuditRequest request) {
    // 1. 参数校验
    // 2. 查询记录
    // 3. 校验状态（必须是待审核）

    // 4. 更新审核状态
    Update update = new Update();
    update.set("Status", request.getStatus());
    update.set("AuditTime", LocalDateTime.now());
    if (request.getStatus() == STATUS_REJECTED) {
        update.set("RejectReason", request.getRejectReason());
    }
    mongoTemplate.updateFirst(query, update, XxxEntity.class);

    // 5. 审核通过 → 打会员标签
    if (request.getStatus() == STATUS_VERIFIED) {
        addMemberTag(entity.getUserID(), entity.getMallid(), tagName);
    }

    // 6. 异步发送消息通知（通过/驳回都发）
    sendNotifyMessage(entity, request.getStatus(), request.getRejectReason());

    return true;
}
```

---

## 四、快速 Checklist

对接消息中心 / 标签服务时，按以下清单确认：

### 消息中心
- [ ] 确认 Event 已在消息中心后台配置（模板 + 渠道规则）
- [ ] 确认 Parameters 中的 key 与模板占位符一致
- [ ] 使用 `asyncService.asyncDo()` 异步发送
- [ ] try-catch 包裹，失败仅记日志
- [ ] `Module = "custombusiness"`，`UserType = 1`

### 会员标签
- [ ] 确认 TagGroup + TagName 在 BI 后台已注册
- [ ] userId 和 mallId 非空判断
- [ ] try-catch 包裹，失败仅记日志
- [ ] 取消认证时记得 `UserTag_Delete` 删标签
- [ ] 打标签是幂等的，可安全重复调用
