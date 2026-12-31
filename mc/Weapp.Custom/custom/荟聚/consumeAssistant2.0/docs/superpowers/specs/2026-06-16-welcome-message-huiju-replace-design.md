# 设计文档：欢迎语 1010 组件替换为 huiju-welcome

**日期：** 2026-06-16  
**分支：** feat/hj20260608  
**状态：** 待实现

---

## 背景

消费助手2.0 聊天页面的欢迎语（mcType 1010）目前由 `welcome-message` 组件渲染，数据来自 IM 消息流（getHistory 返回的 1010 消息）。

需要替换为已开发好的 `huiju-welcome` 组件，该组件展示更丰富的荟聚欢迎内容（用户信息、新品、资讯、活动），数据来源改为独立接口 `api/assistant2/mini/huiju/home/carousel`，每次进入页面时请求一次。

---

## 目标

1. 用 `huiju-welcome` 替换 mc.wxml 中 `ui.mcType == 1010` 对应的 `<welcome-message>` 标签
2. `huiju-welcome` 组件内部不再自行发请求，数据改为从父层 prop 传入
3. chat 页面在 `onShow` 时请求 carousel 接口，结果透传到 mc.wxml

---

## 数据流

```
chat.js onShow
  └─ fetchWelcomeCarousel()
       └─ invokeAPI: POST api/assistant2/mini/huiju/home/carousel { mallId }
            └─ setData({ welcomeCarouselData: res.d.data })
                 └─ 模板链透传
                      chat.wxml
                        └─ chat-item.wxml
                             └─ word.wxml
                                  └─ mc.wxml
                                       └─ <huiju-welcome carouselData="{{welcomeCarouselData}}">
```

`mallId` 从 `getApp().globalData.mallId` 获取。

---

## 改动范围

### 1. 复制组件

将 `/Users/yangbinbin18/WeChatProjects/miniprogram-2/components/huiju-welcome/` 整体复制到：
`views/consumeAssistant2.0/components/huiju-welcome/`

### 2. huiju-welcome 组件改造

**huiju-welcome.js**

- 将 `data.carouselData` 改为 `properties.carouselData`（type: Object, value: null）
- 移除 `attached()` 内的 `wx.request` 调用（包含硬编码 mallId 808 的那段）
- 保留所有装饰性图片 props（`cardBg`、`avatarImg`、`pointsIcon`、`memberCardIcon`、`store`、`news`、`activity`）
- 保留所有事件方法（`memberTap`、`storeMoreTap`、`newsMoreTap`、`activityMoreTap`、`inviteTap`）

**huiju-welcome.wxml / huiju-welcome.wxss**

- 零改动

### 3. chat.js

在 `onShow` 里调用 `this.fetchWelcomeCarousel()`，新增方法：

```js
fetchWelcomeCarousel() {
  const mallId = getApp().globalData.mallId
  common.invokeAPI(
    getApp().globalData.domain + 'api/assistant2/mini/huiju/home/carousel',
    { mallId },
    {
      method: 'POST',
      successCallback: res => {
        if (res.m == 1 && res.d && res.d.bizCode == 1) {
          this.setData({ welcomeCarouselData: res.d.data })
        }
      },
      errorCallback: res => { console.log('carousel fetch error', res) },
    }
  )
},
```

`data` 初始值加：`welcomeCarouselData: null`

### 4. 模板链透传

逐层在 `data="{{...}}"` 里追加 `welcomeCarouselData`：

| 文件 | 位置 | 改动 |
|---|---|---|
| chat.wxml | `<template is="chat-item" data="{{...}}">` | 加 `welcomeCarouselData` |
| chat-item.wxml | `<template is="chat-word" data="{{...}}">` | 加 `welcomeCarouselData` |
| word.wxml | `<template is="chat-mc" data="{{...}}">` | 加 `welcomeCarouselData` |
| mc.wxml | mcType == 1010 的 block | 替换标签，见下方 |

### 5. mc.wxml 替换标签

```xml
<!-- 改前 -->
<block wx:if="{{ui.mcType == 1010}}">
  <welcome-message bind:sendMessageEvent='onSendMessageEvent' message='{{message}}' newMessageId='{{newMessageId}}' />
</block>

<!-- 改后 -->
<block wx:if="{{ui.mcType == 1010}}">
  <huiju-welcome carouselData="{{welcomeCarouselData}}" />
</block>
```

事件 bind（`memberTap` 等）按实际业务需要决定是否接入，本次可先不 bind（组件内部 triggerEvent 不影响渲染）。

### 6. chat.json 组件注册

移除 `welcome-message` 注册，添加 `huiju-welcome`：

```json
{
  "usingComponents": {
    "huiju-welcome": "../../components/huiju-welcome/huiju-welcome"
  }
}
```

---

## 不在本次范围内

- `welcome-message` 组件本身不删除（保留备用）
- huiju-welcome 事件（memberTap 等）的业务跳转逻辑
- 1010 消息的 IM 消息流逻辑（mcObj、commonData 注入等）保持不变

---

## 文件改动清单

| 文件 | 类型 |
|---|---|
| `views/consumeAssistant2.0/components/huiju-welcome/` | 新增（复制） |
| `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.js` | 修改（移除 API 调用，carouselData 改为 prop） |
| `views/consumeAssistant2.0/pages/chat/chat.js` | 修改（onShow + fetchWelcomeCarousel + data 初始值） |
| `views/consumeAssistant2.0/pages/chat/chat.json` | 修改（注册新组件） |
| `views/consumeAssistant2.0/modules/chat-page/mc.wxml` | 修改（替换标签） |
| `views/consumeAssistant2.0/modules/chat-page/chat.wxml` | 修改（透传 welcomeCarouselData） |
| `views/consumeAssistant2.0/modules/chat-page/chat-item.wxml` | 修改（透传 welcomeCarouselData） |
| `views/consumeAssistant2.0/modules/chat-page/word.wxml` | 修改（透传 welcomeCarouselData） |
