# mc-head 呼吸灯 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在 mc-head 组件中，当页栈里存在 consumeAssistant2.0/pages/chat/chat 页面时，在返回键左侧显示呼吸灯，点击后通过 wx.navigateBack 回退到该 chat 页。

**Architecture:** 纯组件内逻辑，无需父页面配合。pageLifetimes.show 检测页栈，结果存入 data，WXML 条件渲染呼吸灯 view，点击触发 backToChat 方法计算 delta 并回退。

**Tech Stack:** 微信小程序原生组件，无额外依赖

## Global Constraints

- 不修改任何现有 property 和事件，已有用法不受影响
- 组件路径：`custom/荟聚/components/mc-head/`
- chat 页路由匹配字符串：`consumeAssistant2.0/pages/chat/chat`
- 跳转方式：`wx.navigateBack`，delta 动态计算
- 不添加任何样式（类名 `breath-light` 由后续手动补充）

---

### Task 1: mc-head.js — 新增呼吸灯检测与回退逻辑

**Files:**
- Modify: `custom/荟聚/components/mc-head/mc-head.js`

**Interfaces:**
- Produces: `data.showBreathLight: boolean`，`data.chatPageDelta: number`，方法 `backToChat()`

- [ ] **Step 1: 在 data 中新增两个字段**

打开 `custom/荟聚/components/mc-head/mc-head.js`，找到 `data: {` 块，在末尾加入：

```js
data: {
  statusBarHeight: getApp().globalData.statusBarHeight,
  navigationBarHeight: getApp().globalData.statusBarHeight + 44,
  homeUrl: getApp().globalData.homePageUrl,
  showBreathLight: false,
  chatPageDelta: 0,
},
```

- [ ] **Step 2: 在 pageLifetimes.show 中新增 chat 页检测逻辑**

找到 `pageLifetimes: { show() { ... } }`，将原有内容替换为：

```js
pageLifetimes: {
  show() {
    this.setData({
      homeUrl: getApp().globalData.homePageUrl,
    })

    const pages = getCurrentPages()
    const currentIndex = pages.length - 1
    const chatIndex = pages.findIndex(
      p => p.route && p.route.includes('consumeAssistant2.0/pages/chat/chat')
    )
    if (chatIndex !== -1 && chatIndex !== currentIndex) {
      this.setData({
        showBreathLight: true,
        chatPageDelta: currentIndex - chatIndex,
      })
    } else {
      this.setData({ showBreathLight: false, chatPageDelta: 0 })
    }
  },
},
```

- [ ] **Step 3: 在 methods 中新增 backToChat 方法**

找到 `methods: {`，在末尾（`stopPageScroll` 之后）加入：

```js
backToChat() {
  wx.navigateBack({ delta: this.data.chatPageDelta })
},
```

- [ ] **Step 4: 人工验证 js 逻辑**

在微信开发者工具中：
1. 打开消费助手 chat 页，然后 navigateTo 到任意带 mc-head 的页面
2. 检查 mc-head 组件 data 中 `showBreathLight` 应为 `true`，`chatPageDelta` 应为 `1`（或对应层数）
3. 直接进入带 mc-head 的页面（页栈中无 chat）：`showBreathLight` 应为 `false`

---

### Task 2: mc-head.wxml — 新增呼吸灯渲染节点

**Files:**
- Modify: `custom/荟聚/components/mc-head/mc-head.wxml`

**Interfaces:**
- Consumes: `data.showBreathLight`（Task 1 产出），`backToChat()` 方法（Task 1 产出）

- [ ] **Step 1: 在 wxml 中插入呼吸灯 view**

打开 `custom/荟聚/components/mc-head/mc-head.wxml`，在 `<view class='title-container'>` 内部、所有 capsule view 之前插入：

```xml
<view wx:if="{{showBreathLight}}" class="breath-light" bindtap="backToChat"></view>
```

完整的 `title-container` 结构应如下：

```xml
<view class='title-container'>
  <!-- 呼吸灯：页栈中存在 chat 页时显示 -->
  <view wx:if="{{showBreathLight}}" class="breath-light" bindtap="backToChat"></view>
  <!-- 只有主页键 -->
  <view class="capsule-single" wx:if="{{ homeurl && !backurl && !backdelta && !backshow}}">
    ...
  </view>
  ...
</view>
```

- [ ] **Step 2: 人工验证渲染**

在微信开发者工具中：
1. 页栈有 chat 页时：带 mc-head 的页面导航栏返回键左侧应出现一个空 view（无样式，可在调试器 Elements 面板确认节点存在）
2. 页栈无 chat 页时：该节点不渲染（调试器中找不到 `.breath-light`）
3. 点击呼吸灯区域：应成功回退到 chat 页，chat 页状态保留（不重新加载）
