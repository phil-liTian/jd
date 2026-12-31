# jifenFangshi 描述文本改用 chat-text 渲染

## 背景

`jifenFangshi` 组件在 `item.pointWays` 为空时，用纯文本 `<view class="cardDesc">{{item.desc}}</view>` 展示描述。
参考 `parking-payment` 的写法 `<chat-text wx:if="{{descUi}}" ui='{{descUi}}' onlyText='{{true}}'></chat-text>`，将其改为 `chat-text` 渲染，以获得手机号/链接/富文本的统一解析能力，内容仍是 `item.desc`。

## 关键约束

- `chat-text` 的 `ui` prop 必须是 `{ content: <字符串> }` 结构（observer 检查 `newVal.content`）。
- 参考里 `descUi` 是单个顶层字段；jifenFangshi 遍历 `ui.mcObj.list`，每个 item 都有自己的 `desc`，需要逐项构造 `descUi`。
- 外层 `cardDesc` 的字号(28rpx)/行高/下边距(32rpx) 要保留，`chat-text` 是独立 Component，外部 class 不穿透内部，因此需保留外层 `<view class="cardDesc">` 包裹。
- `chat-text` 已在 `jifenFangshi.json` 的 `usingComponents` 注册，无需改 json。

## 设计

### 1. jifenFangshi.js — `handleMessageObj` 改造

遍历 `mcObj.list`，给每项预挂 `descUi: { content: item.desc || '' }`，原 `title/pointWays/desc` 等字段全部保留。

```js
handleMessageObj(message) {
  const mcObj = message.ui.mcObj
  const list = (mcObj.list || []).map((it) => ({
    ...it,
    descUi: { content: it.desc || '' },
  }))
  this.setData({
    ui: { ...message.ui, mcObj: { ...mcObj, list } },
  })
},
```

### 2. jifenFangshi.wxml — 第32行替换

原：

```xml
<view wx:else class="cardDesc">{{item.desc}}</view>
```

改为：

```xml
<view wx:else class="cardDesc">
    <chat-text wx:if="{{item.descUi}}" ui='{{item.descUi}}' onlyText='{{true}}'></chat-text>
</view>
```

- `wx:else` 仍在外层 view 上，保留与 `item.pointWays.length` 的分支逻辑。
- 内层 `chat-text` 用 `wx:if="{{item.descUi}}"` 守卫空 desc。
- `cardDesc` 字号/行高/边距由外层 view 承担，视觉与现状一致。

### 3. wxss — 不动

`cardDesc` 已移除三行省略相关样式，符合需求，本次不改。

## 实施范围

先改 `dist/` 三处文件验证效果，确认 OK 后同步到 `custom/荟聚/consumeAssistant2.0/components/jifenFangshi/` 对应源文件（仅 .js 和 .wxml，.wxss 与 .json 不变）。

## 验证

- 进入积分方式卡片，描述文本正常显示。
- 描述含手机号/链接时，可点击拨号/跳转。
- 多个 list 项各自 desc 独立渲染，互不影响。
