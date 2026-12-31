# 欢迎语 1010 组件替换为 huiju-welcome 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 将消费助手2.0 中 mcType 1010 欢迎语由 `welcome-message` 组件替换为 `huiju-welcome` 组件，组件数据改为从 chat 页面 onShow 时请求 carousel 接口并通过 prop 传入。

**Architecture:** chat.js 在 onShow 中调用 `fetchWelcomeCarousel()`，将结果存为 `welcomeCarouselData`；通过模板链（chat.wxml → chat-item.wxml → word.wxml → mc.wxml）逐层透传；mc.wxml 中 1010 block 挂载 `<huiju-welcome>`，组件内部移除 API 调用，`carouselData` 改为 property。

**Tech Stack:** 微信小程序原生组件、WXML 模板、chat.js invokeAPI 回调模式

---

## 文件改动一览

| 文件 | 操作 |
|---|---|
| `views/consumeAssistant2.0/components/huiju-welcome/` | 新建目录（从 miniprogram-2 复制） |
| `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.js` | 修改（carouselData 改为 prop，移除 attached API 调用） |
| `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.wxml` | 复制，不修改 |
| `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.wxss` | 复制，不修改 |
| `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.json` | 复制，不修改 |
| `views/consumeAssistant2.0/pages/chat/chat.js` | 修改（data 加初始值、onShow 调用、新增方法） |
| `views/consumeAssistant2.0/pages/chat/chat.json` | 修改（注册 huiju-welcome） |
| `views/consumeAssistant2.0/modules/chat-page/mc.wxml` | 修改（1010 block 替换标签） |
| `views/consumeAssistant2.0/modules/chat-page/chat-item.wxml` | 修改（透传 welcomeCarouselData） |
| `views/consumeAssistant2.0/modules/chat-page/word.wxml` | 修改（透传 welcomeCarouselData） |

---

### Task 1：复制 huiju-welcome 组件到项目

**Files:**
- Create: `views/consumeAssistant2.0/components/huiju-welcome/`

- [ ] **Step 1: 复制组件目录**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/huiju-welcome \
  /Users/yangbinbin18/Desktop/mcProjectybb/Mallcoo.Weapp.Mall/views/consumeAssistant2.0/components/huiju-welcome
```

- [ ] **Step 2: 验证文件存在**

```bash
ls /Users/yangbinbin18/Desktop/mcProjectybb/Mallcoo.Weapp.Mall/views/consumeAssistant2.0/components/huiju-welcome/
```

预期输出：`huiju-welcome.js  huiju-welcome.json  huiju-welcome.wxml  huiju-welcome.wxss`（以及 README.md 等）

---

### Task 2：改造 huiju-welcome.js — carouselData 改为 prop

**Files:**
- Modify: `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.js`

当前 `huiju-welcome.js` 中 `data` 块和 `attached()` 需要替换。

- [ ] **Step 1: 将 `data.carouselData` 改为 property，并移除 `attached()`**

将文件中：

```js
  data: {
    carouselData: null,
  },

  attached() {
    wx.request({
      url: 'https://m-t.mallcoo.cn/api/assistant2/mini/huiju/home/carousel',
      method: 'POST',
      header: { 'content-type': 'application/json' },
      data: { mallId: 808 },  // demo 阶段写死，后续从外部传入
      success: (res) => {
        if (res.data.bizCode === 0) {
          this.setData({ carouselData: res.data.data })
        }
      },
      fail: (err) => {
        console.error('[huiju-welcome] carousel 请求失败', err)
      }
    })
  },
```

替换为（在 `properties` 块末尾的 `},` 之后，`methods:` 之前插入，同时删除上面整段）：

在 `properties` 最后一个属性（`activity: { ... }`）的结束 `},` 后、`methods:` 之前，添加 `carouselData` property：

最终 `properties` 块末尾和 `methods` 之间的结构为：

```js
    // ========== 轮播装饰：荟聚活动 ==========
    activity: {
      type: Object,
      value: {
        // ... 保持原有值不变 ...
      },
    },

    // ========== 业务数据（由父层传入）==========
    carouselData: {
      type: Object,
      value: null,
    },
  },

  methods: {
```

`data: { carouselData: null }` 整块删除，`attached()` 整块删除。

- [ ] **Step 2: 验证文件结构正确**

```bash
grep -n "carouselData\|attached\|wx.request\|data:" \
  /Users/yangbinbin18/Desktop/mcProjectybb/Mallcoo.Weapp.Mall/views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.js
```

预期：
- `carouselData` 出现在 `properties` 块内（行号靠近 `activity` property 之后）
- `attached`、`wx.request`、`data:` 均不再出现

---

### Task 3：chat.json 注册 huiju-welcome 组件

**Files:**
- Modify: `views/consumeAssistant2.0/pages/chat/chat.json`

- [ ] **Step 1: 在 `usingComponents` 中添加 huiju-welcome**

在 `chat.json` 的 `usingComponents` 对象中，在 `"welcome-message"` 行之后添加一行（保留 `welcome-message` 不删除）：

```json
    "welcome-message": "/views/consumeAssistant2.0/components/welcome-message/welcome-message",
    "huiju-welcome": "/views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome",
```

- [ ] **Step 2: 验证 JSON 合法**

```bash
node -e "require('/Users/yangbinbin18/Desktop/mcProjectybb/Mallcoo.Weapp.Mall/views/consumeAssistant2.0/pages/chat/chat.json'); console.log('OK')"
```

预期输出：`OK`

---

### Task 4：chat.js — data 初始值 + onShow 调用 + 新增方法

**Files:**
- Modify: `views/consumeAssistant2.0/pages/chat/chat.js`

- [ ] **Step 1: 在 `data` 对象中添加 `welcomeCarouselData` 初始值**

在 `data` 对象中（约第 36–160 行），找到 `functionConfigObj: {},` 这一行，在其后添加：

```js
      functionConfigObj: {},
      welcomeCarouselData: null,
```

- [ ] **Step 2: 在 onShow 末尾调用 fetchWelcomeCarousel**

`onShow` 当前最后一行是 `this.eventTrigger()`（约第 450 行），在其后添加：

```js
      // 触发欢迎语
      this.eventTrigger()
      this.fetchWelcomeCarousel()
    },
```

- [ ] **Step 3: 新增 fetchWelcomeCarousel 方法**

在 `onShow` 方法之后（或 `eventTrigger` 方法附近），添加新方法：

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
          errorCallback: res => {
            console.log('[chat] fetchWelcomeCarousel error', res)
          },
        }
      )
    },
```

- [ ] **Step 4: 验证语法**

```bash
node --input-type=module --eval "
import('/Users/yangbinbin18/Desktop/mcProjectybb/Mallcoo.Weapp.Mall/views/consumeAssistant2.0/pages/chat/chat.js')
  .catch(e => { if (!e.message.includes('getApp')) process.exit(0); else { console.error(e); process.exit(1); } })
" 2>&1 | head -5
```

预期：无 SyntaxError（getApp 未定义的 ReferenceError 可忽略，说明语法正确）

---

### Task 5：模板链透传 welcomeCarouselData

**Files:**
- Modify: `views/consumeAssistant2.0/modules/chat-page/chat-item.wxml`
- Modify: `views/consumeAssistant2.0/modules/chat-page/word.wxml`

**说明：** `chat.wxml` 的 `<template is="chat-item">` 使用具名 data 传递（`data="{{...}}"`），微信小程序模板 data 只传递显式列出的字段。需要在每一层都显式加上 `welcomeCarouselData`。

- [ ] **Step 1: chat-item.wxml — 在 chat-word 模板的 data 中追加 welcomeCarouselData**

`chat-item.wxml` 第 15 行（`<template is="chat-word" data="{{...}}">`），在 `data` 属性末尾追加 `welcomeCarouselData: welcomeCarouselData`：

当前：
```xml
      <template is="chat-word" data="{{length:length,index:index,message:item,headUrl:item.ui.headUrl,myheaderUrl: myheaderUrl,isMy:item.ui.isMy,showTime:item.ui.showTime,time:item.ui.time,content:item.ui.content,type:item.ui.type,voiceDuration:item.ui.voiceDuration,isPlaying:item.ui.isPlaying,sendStatus:item.ui.sendStatus, ui: item.ui, newMessageId: newMessageId}}" />
```

改为：
```xml
      <template is="chat-word" data="{{length:length,index:index,message:item,headUrl:item.ui.headUrl,myheaderUrl: myheaderUrl,isMy:item.ui.isMy,showTime:item.ui.showTime,time:item.ui.time,content:item.ui.content,type:item.ui.type,voiceDuration:item.ui.voiceDuration,isPlaying:item.ui.isPlaying,sendStatus:item.ui.sendStatus, ui: item.ui, newMessageId: newMessageId, welcomeCarouselData: welcomeCarouselData}}" />
```

- [ ] **Step 2: chat.wxml — 在 chat-item 模板的 data 中追加 welcomeCarouselData**

`chat.wxml` 第 12 行（`<template is="chat-item" data="{{...}}">`），在 data 末尾追加 `welcomeCarouselData: welcomeCarouselData`：

当前：
```xml
      <template is="chat-item" data="{{length:chatItems.length,index:index,item:item, newMessageId: newMessageId, showHistroy: showHistroy, myheaderUrl: userAvatar,tagsList:tagsList,currentCode:currentCode}}" />
```

改为：
```xml
      <template is="chat-item" data="{{length:chatItems.length,index:index,item:item, newMessageId: newMessageId, showHistroy: showHistroy, myheaderUrl: userAvatar,tagsList:tagsList,currentCode:currentCode, welcomeCarouselData: welcomeCarouselData}}" />
```

- [ ] **Step 3: word.wxml — 在 chat-mc 模板的 data 中追加 welcomeCarouselData**

`word.wxml` 第 19 行（`<template is="chat-mc" data="{{ui, index, message, newMessageId}}">`），追加 `welcomeCarouselData`：

当前：
```xml
        <template is="chat-mc" data="{{ui, index, message, newMessageId}}" />
```

改为：
```xml
        <template is="chat-mc" data="{{ui, index, message, newMessageId, welcomeCarouselData}}" />
```

（微信小程序支持简写，`welcomeCarouselData` 等价于 `welcomeCarouselData: welcomeCarouselData`）

---

### Task 6：mc.wxml — 替换 1010 block 标签

**Files:**
- Modify: `views/consumeAssistant2.0/modules/chat-page/mc.wxml`

- [ ] **Step 1: 替换 1010 block**

`mc.wxml` 第 38–40 行：

当前：
```xml
  <block wx:if="{{ui.mcType == 1010}}">
    <welcome-message bind:sendMessageEvent='onSendMessageEvent' message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
```

替换为：
```xml
  <block wx:if="{{ui.mcType == 1010}}">
    <huiju-welcome carouselData="{{welcomeCarouselData}}" />
  </block>
```

- [ ] **Step 2: 验证 mc.wxml 中 1010 block 已替换**

```bash
grep -n "1010\|huiju-welcome\|welcome-message" \
  /Users/yangbinbin18/Desktop/mcProjectybb/Mallcoo.Weapp.Mall/views/consumeAssistant2.0/modules/chat-page/mc.wxml
```

预期：`1010` 行包含 `huiju-welcome`，不再包含 `welcome-message`

---

### Task 7：验证整体改动

- [ ] **Step 1: 验证模板链三个文件都包含 welcomeCarouselData**

```bash
grep -n "welcomeCarouselData" \
  /Users/yangbinbin18/Desktop/mcProjectybb/Mallcoo.Weapp.Mall/views/consumeAssistant2.0/pages/chat/chat.wxml \
  /Users/yangbinbin18/Desktop/mcProjectybb/Mallcoo.Weapp.Mall/views/consumeAssistant2.0/modules/chat-page/chat-item.wxml \
  /Users/yangbinbin18/Desktop/mcProjectybb/Mallcoo.Weapp.Mall/views/consumeAssistant2.0/modules/chat-page/word.wxml \
  /Users/yangbinbin18/Desktop/mcProjectybb/Mallcoo.Weapp.Mall/views/consumeAssistant2.0/modules/chat-page/mc.wxml \
  /Users/yangbinbin18/Desktop/mcProjectybb/Mallcoo.Weapp.Mall/views/consumeAssistant2.0/pages/chat/chat.js
```

预期：每个文件都至少有 1 行包含 `welcomeCarouselData`

- [ ] **Step 2: 验证 huiju-welcome 组件目录完整**

```bash
ls /Users/yangbinbin18/Desktop/mcProjectybb/Mallcoo.Weapp.Mall/views/consumeAssistant2.0/components/huiju-welcome/
```

预期：至少包含 `huiju-welcome.js`、`huiju-welcome.wxml`、`huiju-welcome.wxss`、`huiju-welcome.json`

- [ ] **Step 3: 验证 huiju-welcome.js 不含 attached/wx.request**

```bash
grep -n "attached\|wx\.request\|data:" \
  /Users/yangbinbin18/Desktop/mcProjectybb/Mallcoo.Weapp.Mall/views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.js
```

预期：无输出（或无 `attached`/`wx.request`/独立 `data:` 块）

- [ ] **Step 4: 验证 chat.json 注册正确**

```bash
node -e "
  const j = require('/Users/yangbinbin18/Desktop/mcProjectybb/Mallcoo.Weapp.Mall/views/consumeAssistant2.0/pages/chat/chat.json');
  console.log('huiju-welcome:', j.usingComponents['huiju-welcome']);
  console.log('welcome-message:', j.usingComponents['welcome-message']);
"
```

预期：
```
huiju-welcome: /views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome
welcome-message: /views/consumeAssistant2.0/components/welcome-message/welcome-message
```
