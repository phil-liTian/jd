# huiju-welcome 欢迎语富文本渲染 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 将 `huiju-welcome` 组件第 19 行的纯文本 `{{carouselData.welcome}}` 替换为 `chat-text` 组件，支持 Markdown/HTML 富文本渲染。

**Architecture:** 在 `carouselData` property 上添加 observer，将 `welcome` 字段包装成 `{ content: welcome }` 存入 `data.welcomeUi`；WXML 用 `<chat-text ui="{{welcomeUi}}" onlyText="{{true}}">` 替换纯文本插值；`chat-text` 已在 `huiju-welcome.json` 中注册，无需额外操作。

**Tech Stack:** 微信小程序原生组件、chat-text 组件（mp-html-mini 富文本渲染）

---

## 文件改动一览

| 文件 | 操作 |
|---|---|
| `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.js` | 修改：给 carouselData property 加 observer，添加 data.welcomeUi |
| `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.wxml` | 修改：line 19 替换为 chat-text 标签 |
| `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.json` | 已有 chat-text 注册，仅验证 |

---

### Task 1：huiju-welcome.js — 添加 observer 和 data.welcomeUi

**Files:**
- Modify: `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.js`

当前 `carouselData` property（第 74–78 行）：

```js
    // ========== 业务数据（由父层传入）==========
    carouselData: {
      type: Object,
      value: null,
    },
```

当前文件中 `properties` 块后紧跟 `methods`，中间没有 `data` 块。

- [ ] **Step 1: 给 carouselData 添加 observer**

将第 74–78 行替换为：

```js
    // ========== 业务数据（由父层传入）==========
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

- [ ] **Step 2: 在 properties 块和 methods 块之间添加 data 块**

在第 79 行（`},` — properties 结束）和第 81 行（`methods: {`）之间插入：

```js
  data: {
    welcomeUi: null,
  },
```

最终结构：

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
  },

  data: {
    welcomeUi: null,
  },

  methods: {
```

- [ ] **Step 3: 验证改动**

Read lines 74–90 of the file and confirm:
- `carouselData` property has `observer` method
- `data: { welcomeUi: null }` block exists between properties and methods
- `methods:` block starts after data

---

### Task 2：huiju-welcome.wxml — 替换 line 19

**Files:**
- Modify: `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.wxml`

当前第 19 行：

```xml
                <view class="descText">{{carouselData.welcome}}</view>
```

- [ ] **Step 1: 替换为 chat-text 标签**

将第 19 行替换为：

```xml
                <view class="descText">
                    <chat-text wx:if="{{welcomeUi}}" ui="{{welcomeUi}}" onlyText="{{true}}"></chat-text>
                </view>
```

- [ ] **Step 2: 验证改动**

Read lines 17–22 of the file and confirm:
- `{{carouselData.welcome}}` 不再出现
- `<chat-text` 标签存在，带 `wx:if="{{welcomeUi}}"` `ui="{{welcomeUi}}"` `onlyText="{{true}}"`

---

### Task 3：验证 huiju-welcome.json 已注册 chat-text

**Files:**
- Verify: `views/consumeAssistant2.0/components/huiju-welcome/huiju-welcome.json`

- [ ] **Step 1: 读取 JSON 文件确认注册**

Read the file. Expected content:

```json
{
  "component": true,
  "usingComponents": {
    "chat-text": "../chat-text/chat-text"
  }
}
```

如果 `chat-text` 已注册（路径为 `../chat-text/chat-text`），则 ✅ 无需改动。

如果未注册，添加该条目。
