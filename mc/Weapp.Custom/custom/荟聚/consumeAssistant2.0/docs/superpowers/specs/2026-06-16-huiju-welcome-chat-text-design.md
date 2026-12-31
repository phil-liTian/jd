# 设计文档：huiju-welcome 欢迎语用 chat-text 渲染富文本

**日期：** 2026-06-16  
**分支：** feat/hj20260608  
**状态：** 待实现

---

## 背景

`huiju-welcome` 组件第 19 行的 `{{carouselData.welcome}}` 目前是纯文本插值，无法渲染富文本（Markdown / HTML）。需要替换为 `chat-text` 组件来支持富文本展示。

---

## 目标

将 `huiju-welcome.wxml` 第 19 行从纯文本插值改为 `chat-text` 组件渲染，同时在 JS 中构造所需的 `ui` 对象。

---

## 改动范围

### 1. huiju-welcome.js

给 `carouselData` property 添加 observer，提取 `welcome` 字段构造 `welcomeUi`：

```js
carouselData: {
  type: Object,
  value: null,
  observer(newVal) {
    if (newVal && newVal.welcome) {
      this.setData({ welcomeUi: { content: newVal.welcome } })
    }
  },
},
```

`data` 对象中加初始值：

```js
data: {
  welcomeUi: null,
},
```

### 2. huiju-welcome.wxml — line 19

```xml
<!-- 改前 -->
<view class="descText">{{carouselData.welcome}}</view>

<!-- 改后 -->
<view class="descText">
  <chat-text wx:if="{{welcomeUi}}" ui="{{welcomeUi}}" onlyText="{{true}}"></chat-text>
</view>
```

- 保留 `descText` 外层 view（样式不变）
- `onlyText="{{true}}"` 关掉 loading spinner
- `message` prop 省略（spinner 关闭后不读 message）

### 3. huiju-welcome.json — 注册 chat-text

```json
{
  "component": true,
  "usingComponents": {
    "chat-text": "/views/consumeAssistant2.0/components/chat-text/chat-text"
  }
}
```

---

## 文件改动清单

| 文件 | 改动 |
|---|---|
| `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.js` | 加 observer + data.welcomeUi |
| `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.wxml` | line 19 替换为 chat-text |
| `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.json` | 注册 chat-text |

---

## 不在本次范围内

- chat-text 组件本身不改动
- descText 的 WXSS 样式不改动
