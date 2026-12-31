# 消息中心事件配置指南

> 本文档说明如何在消息中心后台为定制业务创建事件配置（Event），使后端 `sendMessage` 能正确触发短信、App 推送等通知。

---

## 一、前置准备

1. 登录 mp 后台（测试环境：https://mp-t.mallcoo.cn）
2. 进入 **消息中心 → 事件配置 → 新建事件**
3. 需要提前确认目标商场 ID（如 `10232`）

---

## 二、创建事件步骤

### 1. 填写事件基本信息

| 字段 | 值 | 说明 |
|------|-----|------|
| 模块 | 定制业务 | `moduleLabel=custombusiness`，**moduleId 测试=41、生产=25**，需先调 `getModules` 确认 |
| 事件名称 | 自定义，如 `OneXTD周边办公认证成功` | 展示名，中文可读 |
| 事件标签 | 自定义，如 `oneXtdAuthSuccess` | **后端代码中 `Event` 字段填此值** |
| 商场 | 选择目标商场（如 `10232`） | 可多选 |
| 是否定制 | 是 | `isCustom=1` |

### 2. 配置参数（bizArgInfos）

每个参数对应消息模板中的占位符，后端 `Parameters` Map 的 key 必须与 `argLabel` 一致。

| 参数名 | argLabel | argType | 说明 |
|--------|----------|---------|------|
| 时间 | `time` | `time`（1） | 24小时制，支持年月日 |
| 用户名 | `userName` | `thing`（1） | 10个汉字内 |
| 驳回原因 | `rejectReason` | `thing`（1） | 10个汉字内 |

### 3. 配置跳转信息（redirectInfo，可选）

审核通知可配跳转到对应后台页面：

| 字段 | 说明 |
|------|------|
| `title` | 跳转标题，如 `团购>团购列表` |
| `funcId` | 功能页 ID |

### 4. 提交保存

---

## 三、参数类型说明

| argType 值 | 类型名 | 限制 |
|------------|--------|------|
| 1 | `thing` | 10个汉字内；纯英文名20个字母内；中英混合按中文名算 |
| 2 | `number` | 仅数字，32位以内，可带小数 |
| 3 | `letter` | 仅英文字母，32位以内 |
| 4 | `symbol` | 5位以内符号 |
| 5 | `character_string` | 32位以内数字、字母或符号 |
| 6 | `time` | 24小时制，支持年月日；时间段用 `~` 连接 |
| 7 | `date` | 年月日；时间段用 `~` 连接 |
| 8 | `amount` | 1个币种符号 + 10位以内纯数字，可带小数，结尾可带"元" |
| 9 | `phone_number` | 17位以内，数字、符号 |
| 10 | `car_number` | 车牌号，8位以内 |
| 11 | `name` | 10个汉字内；纯英文名20个字母内；中英混合按中文名算 |
| 12 | `phrase` | 5个以内纯汉字 |
| 13 | `rich_text` | 富文本，不限制，仅邮件等极少数渠道可用 |

> **注意**：`rich_text` 需与消息中心产品经理沟通后才能使用。

---

## 四、实际案例：新天地V3 社区身份认证

### 事件1：认证成功

```json
{
  "eventInfo": {
    "moduleId": 25,
    "mallIds": "13373",
    "isCustom": 1,
    "showType": 0,
    "moduleName": "定制业务",
    "moduleLabel": "custombusiness",
    "eventName": "OneXTD周边办公认证成功",
    "eventLabel": "oneXtdAuthSuccess",
    "mallIdss": [13373]
  },
  "redirectInfo": {
    "title": "团购>团购列表",
    "funcId": 923384
  },
  "bizArgInfos": [
    { "argName": "时间", "argLabel": "time", "argDesc": "2026年12月01日 10:00:00", "argType": 1 },
    { "argName": "用户名", "argLabel": "userName", "argDesc": "张三", "argType": 1 }
  ]
}
```

### 事件2：认证驳回

```json
{
  "eventInfo": {
    "moduleId": 25,
    "mallIds": "13373",
    "isCustom": 1,
    "showType": 0,
    "moduleName": "定制业务",
    "moduleLabel": "custombusiness",
    "eventName": "OneXTD周边办公认证驳回",
    "eventLabel": "oneXtdAuthReject",
    "mallIdss": [13373]
  },
  "redirectInfo": {
    "title": "团购>团购列表",
    "funcId": 923384
  },
  "bizArgInfos": [
    { "argName": "时间", "argLabel": "time", "argDesc": "2026年12月01日 10:00:00", "argType": 1 },
    { "argName": "用户名", "argLabel": "userName", "argDesc": "张三", "argType": 1 },
    { "argName": "驳回原因", "argLabel": "rejectReason", "argDesc": "材料不全", "argType": 1 }
  ]
}
```

---

## 五、后端代码对应

事件创建后，后端通过 `MessageCenterClient.sendMessage` 发送通知：

```java
SendMessageRequest sendRequest = new SendMessageRequest();
sendRequest.Module = "custombusiness";          // 固定值
sendRequest.Event = "oneXtdAuthSuccess";        // ← 与事件配置的 eventLabel 一致
sendRequest.MallId = mallId;

Map<String, String> parameters = new HashMap<>();
parameters.put("time", LocalDateTime.now().format(DTF));       // ← argLabel 必须一致
parameters.put("userName", auth.getUserName());                 // ← argLabel 必须一致
parameters.put("rejectReason", rejectReason);                   // ← 驳回事件才有
sendRequest.Parameters = parameters;

UserAuth userAuth = new UserAuth();
userAuth.UserId = userId;
userAuth.UserType = 1;
sendRequest.UserAuth = userAuth;

messageCenterClient.sendMessage(sendRequest);
```

### 关键对应关系

| 消息中心配置 | 后端代码 | 说明 |
|-------------|---------|------|
| `eventLabel` | `sendRequest.Event` | 必须完全一致 |
| `argLabel` | `parameters` Map 的 key | 必须完全一致 |
| `moduleLabel` | `sendRequest.Module` | 固定 `custombusiness` |
| 商场 ID | `sendRequest.MallId` | 必须在事件配置的 mallIds 范围内 |

---

## 六、通过 API 创建事件

除了在 mp 后台界面操作，也可以通过 API 创建：

### 接口

| 接口 | 用途 |
|------|------|
| `POST /api/msg2/module/getModules` | 获取业务模块列表（moduleId/name，测试和生产不同） |
| `POST /api/msg2/event/getEvents` | 获取事件列表（分页查询） |
| `POST /api/msg2/bizEventConfig/saveBizEventConfig` | 创建/更新事件配置 |

> **重要**：测试和生产的 moduleId 不同！创建前必须先调 `getModules` 确认 `custombusiness` 对应的 moduleId。
>
> - 测试环境：定制业务 moduleId = 41
> - 生产环境：定制业务 moduleId = 25

```
POST https://mp-t.mallcoo.cn/api/msg2/bizEventConfig/saveBizEventConfig   # 测试
POST https://mp.mallcoo.cn/api/msg2/bizEventConfig/saveBizEventConfig     # 生产
Content-Type: application/json
```

### 请求体结构

```json
{
  "eventInfo": {
    "moduleId": 25,
    "moduleName": "定制业务",
    "moduleLabel": "custombusiness",
    "eventName": "事件展示名",
    "eventLabel": "事件标签英文",
    "mallIds": "13373",
    "mallIdss": [13373],
    "isCustom": 1,
    "showType": 0
  },
  "redirectInfo": {
    "title": "跳转标题",
    "funcId": 923384
  },
  "bizArgInfos": [
    {
      "argName": "参数中文名",
      "argLabel": "参数英文标签",
      "argDesc": "参数示例值",
      "argType": 1
    }
  ]
}
```

### 认证

需要携带 mp 后台登录的 cookie，至少包含：
- `mp_session`
- `_mallcoo_t_dev_token`
- `login_param`

---

## 七、Checklist

创建事件配置时，按以下清单确认：

- [ ] moduleId 正确（测试和生产不同，先调 `getModules` 确认）
- [ ] 事件标签（eventLabel）与后端代码 `Event` 字段一致
- [ ] 每个参数的 `argLabel` 与后端 `Parameters` Map 的 key 一致
- [ ] 参数的 `argType` 选择正确（文本用 `thing`，时间用 `time`）
- [ ] 事件已关联目标商场
- [ ] 事件配置已配置消息模板和发送渠道（在消息中心后台完成）
- [ ] 后端 `Module = "custombusiness"`，`UserType = 1`
