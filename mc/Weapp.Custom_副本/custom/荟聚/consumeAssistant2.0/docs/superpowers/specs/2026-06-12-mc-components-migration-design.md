# 消费助手 2.0 定制组件接入设计文档

> 日期：2026-06-12
> 作者：JoyCode
> 状态：已确认

---

## 背景

为某客户做定制化消费助手 2.0，新增了一批业务组件，放置于 `/Users/yangbinbin18/WeChatProjects/miniprogram-2/components/`。需要将这些组件迁移并接入主项目（消费助手 2.0）。

---

## 接入范围

### 不接入

- `huiju-welcome`（mcType 1010/1011）：暂不接入，主项目 `welcome-message` 和 `chat-recommend` 保持原有逻辑不变。

### 辅助组件（无 mcType，需先于业务组件完成迁移）

| 组件                  | 操作                                      |
| --------------------- | ----------------------------------------- |
| `park-confirm-dialog` | 新增迁移                                  |
| `PlateKeyBoard`       | 主项目已有，用 miniprogram-2 版本覆盖更新 |

> `park-pop` 主项目已有最新版，无需更新。

### 业务组件（共 17 个）

| 组件名                 | mcType | 操作类型              |
| ---------------------- | ------ | --------------------- |
| `parking-payment`      | 1004   | 新增 + 替换旧渲染逻辑 |
| `discover-shop`        | 1006   | 新增 + 替换旧渲染逻辑 |
| `activity-display`     | 1007   | 新增 + 替换旧渲染逻辑 |
| `public-facilities`    | 1008   | 覆盖主项目现有版本    |
| `rental-card`          | 1018   | 新增                  |
| `new-shop-checkin`     | 1020   | 新增                  |
| `parking-bind-plate`   | 1021   | 新增                  |
| `parking-unbind-plate` | 1022   | 新增                  |
| `parking-input-plate`  | 1023   | 新增                  |
| `parking-find-car`     | 1024   | 新增                  |
| `activity-record`      | 1025   | 新增                  |
| `huiju-baby`           | 4002   | 新增                  |
| `huiju-news`           | 4003   | 新增                  |
| `receive-card`         | 4005   | 新增                  |
| `refund-exchange`      | 4006   | 新增                  |
| `points-exchange-gift` | 4007   | 新增                  |
| `jifenFangshi`         | 4011   | 新增                  |

---

## 迁移规则

### 1. 文件迁移

直接拷贝 miniprogram-2 组件目录下所有文件（`.js` / `.json` / `.wxml` / `.wxss`）到主项目：

```
views/consumeAssistant2.0/components/<组件名>/
```

### 2. utils 路径修复

每个迁移组件的 `.js` 文件中，将 utils 引用路径更新为主项目路径：

```js
// 修改前（miniprogram-2）
../../utils/util.js

// 修改后（主项目）
../../../../utils/common.js
```

### 3. chat-text 集成（每个业务组件必须添加）

每个迁移过来的业务组件需要展示 AI 总结文案，接入方式：

**`index.json`** 添加：

```json
{
  "usingComponents": {
    "chat-text": "../chat-text/chat-text"
  }
}
```

**`index.wxml`** 底部添加（在最外层容器内）：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

---

## 四个关键文件的修改策略

### 1. `messageConfig.js`

路径：`views/consumeAssistant2.0/wfc/client/messageConfig.js`

**已注册**（1004/1006/1007/1008/1009/1010/1011/1012）无需改动。

**新增注册**（追加到 MessageContents 数组末尾）：

```js
{ name: 'mc18', flag: PersistFlag.Persist_And_Count, type: 1018, contentClazz: mcMessageContent },
{ name: 'mc20', flag: PersistFlag.Persist_And_Count, type: 1020, contentClazz: mcMessageContent },
{ name: 'mc21', flag: PersistFlag.Persist_And_Count, type: 1021, contentClazz: mcMessageContent },
{ name: 'mc22', flag: PersistFlag.Persist_And_Count, type: 1022, contentClazz: mcMessageContent },
{ name: 'mc23', flag: PersistFlag.Persist_And_Count, type: 1023, contentClazz: mcMessageContent },
{ name: 'mc24', flag: PersistFlag.Persist_And_Count, type: 1024, contentClazz: mcMessageContent },
{ name: 'mc25', flag: PersistFlag.Persist_And_Count, type: 1025, contentClazz: mcMessageContent },
{ name: 'mc4002', flag: PersistFlag.Persist_And_Count, type: 4002, contentClazz: mcMessageContent },
{ name: 'mc4003', flag: PersistFlag.Persist_And_Count, type: 4003, contentClazz: mcMessageContent },
{ name: 'mc4005', flag: PersistFlag.Persist_And_Count, type: 4005, contentClazz: mcMessageContent },
{ name: 'mc4006', flag: PersistFlag.Persist_And_Count, type: 4006, contentClazz: mcMessageContent },
{ name: 'mc4007', flag: PersistFlag.Persist_And_Count, type: 4007, contentClazz: mcMessageContent },
{ name: 'mc4011', flag: PersistFlag.Persist_And_Count, type: 4011, contentClazz: mcMessageContent },
```

> 注意：messageConfig.js 现有 mc18/mc20/mc21 等 name 已被其他类型占用（1008/1010/1011），name 字段不影响功能，仅做标识。新增时使用上述 name 值即可。

### 2. `chat.json`

路径：`views/consumeAssistant2.0/pages/chat/chat.json`

在 `usingComponents` 中追加所有新业务组件及辅助组件：

```json
"park-confirm-dialog": "/views/consumeAssistant2.0/components/park-confirm-dialog/park-confirm-dialog",
"parking-payment": "/views/consumeAssistant2.0/components/parking-payment/parking-payment",
"discover-shop": "/views/consumeAssistant2.0/components/discover-shop/discover-shop",
"activity-display": "/views/consumeAssistant2.0/components/activity-display/activity-display",
"rental-card": "/views/consumeAssistant2.0/components/rental-card/rental-card",
"new-shop-checkin": "/views/consumeAssistant2.0/components/new-shop-checkin/new-shop-checkin",
"parking-bind-plate": "/views/consumeAssistant2.0/components/parking-bind-plate/parking-bind-plate",
"parking-unbind-plate": "/views/consumeAssistant2.0/components/parking-unbind-plate/parking-unbind-plate",
"parking-input-plate": "/views/consumeAssistant2.0/components/parking-input-plate/parking-input-plate",
"parking-find-car": "/views/consumeAssistant2.0/components/parking-find-car/parking-find-car",
"activity-record": "/views/consumeAssistant2.0/components/activity-record/activity-record",
"huiju-baby": "/views/consumeAssistant2.0/components/huiju-baby/huiju-baby",
"huiju-news": "/views/consumeAssistant2.0/components/huiju-news/huiju-news",
"receive-card": "/views/consumeAssistant2.0/components/receive-card/receive-card",
"refund-exchange": "/views/consumeAssistant2.0/components/refund-exchange/refund-exchange",
"points-exchange-gift": "/views/consumeAssistant2.0/components/points-exchange-gift/points-exchange-gift",
"jifenFangshi": "/views/consumeAssistant2.0/components/jifenFangshi/jifenFangshi"
```

> 注意：具体组件入口文件名（index vs 组件同名）需在迁移时以实际文件名为准。

### 3. `mc.wxml`

路径：`views/consumeAssistant2.0/modules/chat-page/mc.wxml`

**替换旧渲染逻辑**（1004/1006/1007）：删除原有 `<template is="chat-parking">` / `<template is="chat-merchant">` / `<template is="chat-activity">` 相关分支，以及原有 `wx:if="{{!ui.mcObj.version}}"` 和 `wx:if="{{ui.mcObj.version == '2.0'}}"` 的写法，统一改为：

```xml
<block wx:if="{{ui.mcType == 1004}}">
  <parking-payment message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<block wx:if="{{ui.mcType == 1006}}">
  <discover-shop message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<block wx:if="{{ui.mcType == 1007}}">
  <activity-display message='{{message}}' newMessageId='{{newMessageId}}' />
</block>
```

**替换 1008 标签**（`pub-facilities` → `public-facilities`，同时移除旧事件绑定）：

```xml
<block wx:if="{{ui.mcType == 1008}}">
  <public-facilities message='{{message}}' newMessageId='{{newMessageId}}' />
</block>
```

**追加新组件渲染块**（在最后一个 `</block>` 之前）：

```xml
<block wx:if="{{ui.mcType == 1018}}">
  <rental-card message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<block wx:if="{{ui.mcType == 1020}}">
  <new-shop-checkin message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<block wx:if="{{ui.mcType == 1021}}">
  <parking-bind-plate message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<block wx:if="{{ui.mcType == 1022}}">
  <parking-unbind-plate message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<block wx:if="{{ui.mcType == 1023}}">
  <parking-input-plate message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<block wx:if="{{ui.mcType == 1024}}">
  <parking-find-car message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<block wx:if="{{ui.mcType == 1025}}">
  <activity-record message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<block wx:if="{{ui.mcType == 4002}}">
  <huiju-baby message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<block wx:if="{{ui.mcType == 4003}}">
  <huiju-news message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<block wx:if="{{ui.mcType == 4005}}">
  <receive-card message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<block wx:if="{{ui.mcType == 4006}}">
  <refund-exchange message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<block wx:if="{{ui.mcType == 4007}}">
  <points-exchange-gift message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<block wx:if="{{ui.mcType == 4011}}">
  <jifenFangshi message='{{message}}' newMessageId='{{newMessageId}}' />
</block>
```

> **事件绑定策略**：所有新组件暂不绑定任何业务事件（`bind:xxx`），待交互逻辑确定后再补充。

### 4. `chat.js` handleMcData

路径：`views/consumeAssistant2.0/pages/chat/chat.js`

在 `handleMcData` 方法 `return item` 之前，追加以下图片处理逻辑：

```js
// discover-shop / new-shop-checkin logo & banner 处理
if (item.mcType == 1006 || item.mcType == 1020) {
  if (item.mcObj.shops) {
    item.mcObj.shops = item.mcObj.shops.map(s => ({
      ...s,
      logo: this.formatImgUrl(s.logo),
      banner: this.formatImgUrl(s.banner),
    }))
  }
}

// huiju-baby 图片处理
if (item.mcType == 4002) {
  if (item.mcObj.image) item.mcObj.image = this.formatImgUrl(item.mcObj.image)
  if (item.mcObj.shopLogo) item.mcObj.shopLogo = this.formatImgUrl(item.mcObj.shopLogo)
}

// huiju-news 封面图处理
if (item.mcType == 4003) {
  if (item.mcObj.list) {
    item.mcObj.list = item.mcObj.list.map(n => ({
      ...n,
      photo: this.formatImgUrl(n.photo),
    }))
  }
}

// points-exchange-gift 礼品图处理
if (item.mcType == 4007) {
  if (item.mcObj.list) {
    item.mcObj.list = item.mcObj.list.map(g => ({
      ...g,
      giftImage: this.formatImgUrl(g.giftImage),
    }))
  }
}
```

---

## 注意事项

1. **chat.json 中组件路径**：需根据实际迁移后的入口文件名（`index` 或 `组件同名`）调整路径
2. **park-confirm-dialog 依赖**：`parking-bind-plate` 和 `parking-unbind-plate` 内部依赖此辅助组件，需优先迁移
3. **PlateKeyBoard 依赖**：`parking-input-plate` 和 `parking-bind-plate` 内部依赖，已在主项目存在但需覆盖更新
4. **import 语句**：miniprogram-2 中各组件可能有独立 import，迁移时检查并更新路径
5. **事件绑定后续**：所有业务组件的 `bind:xxx` 事件均待确认后补充，当前只传 `message` 和 `newMessageId`
