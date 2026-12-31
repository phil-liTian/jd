# mc-head 呼吸灯功能设计

**日期**: 2026-06-24  
**组件**: `custom/荟聚/components/mc-head/`

## 需求

在 `mc-head` 导航栏组件中，当页栈里存在 `consumeAssistant2.0/pages/chat/chat` 页面时，在返回键左侧显示呼吸灯。点击呼吸灯后通过 `wx.navigateBack` 回退到该 chat 页。

## 方案

纯组件内逻辑，无需父页面配合。

### mc-head.js

**新增 data 字段：**
```js
showBreathLight: false,
chatPageDelta: 0,
```

**pageLifetimes.show 中新增检测逻辑：**
```js
show() {
  this.setData({ homeUrl: getApp().globalData.homePageUrl })
  
  // 检测页栈中是否存在 chat 页
  const pages = getCurrentPages()
  const currentIndex = pages.length - 1
  const chatIndex = pages.findIndex(p =>
    p.route && p.route.includes('consumeAssistant2.0/pages/chat/chat')
  )
  if (chatIndex !== -1 && chatIndex !== currentIndex) {
    this.setData({
      showBreathLight: true,
      chatPageDelta: currentIndex - chatIndex,
    })
  } else {
    this.setData({ showBreathLight: false, chatPageDelta: 0 })
  }
}
```

**新增方法 backToChat：**
```js
backToChat() {
  wx.navigateBack({ delta: this.data.chatPageDelta })
}
```

### mc-head.wxml

在所有 `capsule` / `capsule-single` view 之前插入：
```xml
<view wx:if="{{showBreathLight}}" class="breath-light" bindtap="backToChat"></view>
```

### mc-head.scss

暂不添加样式，类名 `breath-light` 由后续补充。

## 兼容性

- 不修改任何现有 property 和事件
- 已有使用该组件的页面行为不受影响
- chat 页本身在页栈中时（即当前页就是 chat），不显示呼吸灯（`chatIndex !== currentIndex` 条件保证）
