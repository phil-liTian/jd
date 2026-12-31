# 停车弹窗提升到页面级 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 将 `park-pop` 和 `park-confirm-dialog` 从三个子组件中移出，提升到 `chat.wxml` 页面级，通过分包内 `dialog-bus.js` 实现子组件与页面的弹窗通信，修复 `position: fixed` 在自定义组件内失效的问题。

**Architecture:** 新建 `utils/dialog-bus.js` 作为分包内通信总线，子组件调用 `dialogBus.requestParkPop` / `requestConfirmDialog` 传入回调，bus 通过已有 `notifyCurrentPage` 通知 chat.js，chat.js 控制弹窗显示，弹窗结束后调用 `dialogBus.reply*` 触发子组件回调。

**Tech Stack:** 微信小程序原生组件，`views/consumeAssistant2.0/utils/notify.js`（已有）

---

## 文件清单

| 文件 | 操作 |
|------|------|
| `views/consumeAssistant2.0/utils/dialog-bus.js` | 新建 |
| `views/consumeAssistant2.0/pages/chat/chat.js` | 修改 |
| `views/consumeAssistant2.0/pages/chat/chat.wxml` | 修改 |
| `views/consumeAssistant2.0/components/parking-bind-plate/parking-bind-plate.js` | 修改 |
| `views/consumeAssistant2.0/components/parking-bind-plate/parking-bind-plate.json` | 修改 |
| `views/consumeAssistant2.0/components/parking-bind-plate/parking-bind-plate.wxml` | 修改 |
| `views/consumeAssistant2.0/components/parking-unbind-plate/parking-unbind-plate.js` | 修改 |
| `views/consumeAssistant2.0/components/parking-unbind-plate/parking-unbind-plate.json` | 修改 |
| `views/consumeAssistant2.0/components/parking-unbind-plate/parking-unbind-plate.wxml` | 修改 |
| `views/consumeAssistant2.0/components/parking-input-plate/parking-input-plate.js` | 修改 |
| `views/consumeAssistant2.0/components/parking-input-plate/parking-input-plate.json` | 修改 |
| `views/consumeAssistant2.0/components/parking-input-plate/parking-input-plate.wxml` | 修改 |

---

### Task 1: 新建 dialog-bus.js

**Files:**
- Create: `views/consumeAssistant2.0/utils/dialog-bus.js`

- [ ] **Step 1: 创建 dialog-bus.js**

```js
import { notifyCurrentPage } from './notify'

const _callbacks = new Map()
let _seq = 0

function genId() {
  _seq += 1
  return String(_seq)
}

function requestParkPop(callerId, callback) {
  _callbacks.set(callerId, callback)
  notifyCurrentPage({ name: 'onRequestParkPop', value: { callerId } })
}

function requestConfirmDialog(callerId, { title }, callback) {
  _callbacks.set(callerId, callback)
  notifyCurrentPage({ name: 'onRequestConfirmDialog', value: { callerId, title } })
}

function replyParkPop(callerId, data) {
  const cb = _callbacks.get(callerId)
  _callbacks.delete(callerId)
  if (typeof cb === 'function') cb(data)
}

function replyConfirmDialog(callerId, confirmed) {
  const cb = _callbacks.get(callerId)
  _callbacks.delete(callerId)
  if (typeof cb === 'function') cb(confirmed)
}

export const dialogBus = { genId, requestParkPop, requestConfirmDialog, replyParkPop, replyConfirmDialog }
```

- [ ] **Step 2: 确认文件存在且无语法错误**

在微信开发者工具中查看 `views/consumeAssistant2.0/utils/dialog-bus.js`，确认文件已创建，无红色报错。

---

### Task 2: 修改 chat.wxml — 弹窗提升到页面级

**Files:**
- Modify: `views/consumeAssistant2.0/pages/chat/chat.wxml`

当前 chat.wxml 第 23-26 行：
```xml
<!-- 车牌弹窗 -->
<view class="pop">
  <park-pop show='{{parkPopShow}}' bind:sendData='onSendMessageEvent' />
</view>
```

- [ ] **Step 1: 替换车牌弹窗区域，并新增 park-confirm-dialog**

将上述 4 行替换为：

```xml
<!-- 车牌弹窗 -->
<park-pop show='{{parkPopShow}}' bind:sendData='onParkPopSendData' bind:close='onParkPopClose' />
<park-confirm-dialog show='{{confirmDialogShow}}' title='{{confirmDialogTitle}}' bindcancel='onConfirmDialogCancel' bindconfirm='onConfirmDialogConfirm' />
```

- [ ] **Step 2: 确认 chat.wxml 渲染无报错**

在微信开发者工具模拟器中打开聊天页面，确认页面正常加载，控制台无 `park-confirm-dialog component not found` 类报错（因为 chat.json 已注册该组件）。

---

### Task 3: 修改 chat.js — 新增 data、observers 和 handlers

**Files:**
- Modify: `views/consumeAssistant2.0/pages/chat/chat.js`

- [ ] **Step 1: 在文件顶部 import 区域新增 dialogBus 引入**

在 chat.js 已有 import 最后一行之后（当前第 24 行 `const imClient = require('../../utils/im-client')` 之后）插入：

```js
import { dialogBus } from '../../utils/dialog-bus'
```

- [ ] **Step 2: 在 data 对象内新增弹窗相关字段**

在 `data` 对象中，`parkPopShow: false` 所在行（第 114 行）后面追加：

```js
confirmDialogShow: false,
confirmDialogTitle: '',
parkPopCallerId: '',
confirmDialogCallerId: '',
```

- [ ] **Step 3: 在 page 对象中新增 observers 属性**

在 `master.build({` 内，与 `data` 平级，新增 `observers` 属性（放在 `data` 属性之后）：

```js
observers: {
  onRequestParkPop({ callerId }) {
    this.setData({ parkPopShow: true, parkPopCallerId: callerId })
  },
  onRequestConfirmDialog({ callerId, title }) {
    this.setData({ confirmDialogShow: true, confirmDialogTitle: title, confirmDialogCallerId: callerId })
  },
},
```

- [ ] **Step 4: 新增 onParkPopSendData、onParkPopClose、onConfirmDialogConfirm、onConfirmDialogCancel 四个 handler**

找到 `changeParkPopStatus()` 方法（当前第 1495 行），在其**之前**插入：

```js
onParkPopSendData(e) {
  const { parkPopCallerId } = this.data
  this.setData({ parkPopShow: false, parkPopCallerId: '' })
  if (parkPopCallerId) {
    dialogBus.replyParkPop(parkPopCallerId, e.detail)
  } else {
    this.onSendMessageEvent(e)
  }
},
onParkPopClose() {
  const { parkPopCallerId } = this.data
  this.setData({ parkPopShow: false, parkPopCallerId: '' })
  if (parkPopCallerId) {
    dialogBus.replyParkPop(parkPopCallerId, null)
  }
},
onConfirmDialogConfirm() {
  const { confirmDialogCallerId } = this.data
  this.setData({ confirmDialogShow: false, confirmDialogCallerId: '' })
  dialogBus.replyConfirmDialog(confirmDialogCallerId, true)
},
onConfirmDialogCancel() {
  const { confirmDialogCallerId } = this.data
  this.setData({ confirmDialogShow: false, confirmDialogCallerId: '' })
  dialogBus.replyConfirmDialog(confirmDialogCallerId, false)
},
```

- [ ] **Step 5: 确认 chat.js 无语法报错**

在微信开发者工具中确认 chat.js 无红色报错，聊天页面正常加载。

---

### Task 4: 修改 parking-bind-plate

**Files:**
- Modify: `views/consumeAssistant2.0/components/parking-bind-plate/parking-bind-plate.wxml`
- Modify: `views/consumeAssistant2.0/components/parking-bind-plate/parking-bind-plate.json`
- Modify: `views/consumeAssistant2.0/components/parking-bind-plate/parking-bind-plate.js`

#### wxml

- [ ] **Step 1: 删除 wxml 中的两个弹窗节点**

当前 parking-bind-plate.wxml 第 24-25 行：
```xml
<park-pop show="{{showParkPop}}" bind:sendData="onParkPopSendData" bind:close="onParkPopClose" />
<park-confirm-dialog show="{{dialogShow}}" title="确定解绑此车辆？" bindcancel="onDialogCancel" bindconfirm="onDialogConfirm" />
```

删除这两行，文件结尾变为：
```xml
    <view class="bottom_text">
        <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
    </view>
</view>
```

#### json

- [ ] **Step 2: 删除 json 中的 park-pop 和 park-confirm-dialog 注册**

当前 parking-bind-plate.json：
```json
{
  "component": true,
  "usingComponents": {
    "park-pop": "../park-pop/index",
    "park-confirm-dialog": "../park-confirm-dialog/park-confirm-dialog",
    "chat-text": "../chat-text/chat-text"
  }
}
```

修改为：
```json
{
  "component": true,
  "usingComponents": {
    "chat-text": "../chat-text/chat-text"
  }
}
```

#### js

- [ ] **Step 3: 在文件顶部引入 dialogBus**

在 parking-bind-plate.js 第 1 行前插入：
```js
import { dialogBus } from '../../utils/dialog-bus'
```

- [ ] **Step 4: 替换 data 中的弹窗相关字段**

将 data 中的：
```js
showParkPop: false,
dialogShow: false,
pendingIndex: -1,
```
全部删除，data 变为：
```js
data: {
  vehicleList: [{ plateNo: "沪B GV902" }, { plateNo: "沪B GV905" }],
  selectedIndex: -1,
},
```

- [ ] **Step 5: 替换 handleUnbindTap、onDialogCancel、onDialogConfirm、handleAddVehicle、onParkPopSendData、onParkPopClose**

删除这 6 个方法，用以下两个替换：

```js
handleUnbindTap(e) {
  const index = e.currentTarget.dataset.index
  const callerId = dialogBus.genId()
  dialogBus.requestConfirmDialog(callerId, { title: '确定解绑此车辆？' }, (confirmed) => {
    if (confirmed) {
      this.triggerEvent('unbind', { index, item: this.data.vehicleList[index] })
    }
  })
},

handleAddVehicle() {
  const callerId = dialogBus.genId()
  dialogBus.requestParkPop(callerId, (data) => {
    if (data) this.triggerEvent('addvehicle', { plateNo: data.value })
  })
},
```

- [ ] **Step 6: 确认组件无报错**

在微信开发者工具中触发 mcType=1021 的消息，确认 parking-bind-plate 正常渲染，无 `park-pop` / `park-confirm-dialog` 相关报错。

---

### Task 5: 修改 parking-unbind-plate

**Files:**
- Modify: `views/consumeAssistant2.0/components/parking-unbind-plate/parking-unbind-plate.wxml`
- Modify: `views/consumeAssistant2.0/components/parking-unbind-plate/parking-unbind-plate.json`
- Modify: `views/consumeAssistant2.0/components/parking-unbind-plate/parking-unbind-plate.js`

#### wxml

- [ ] **Step 1: 删除 wxml 中的 park-confirm-dialog 节点**

当前 parking-unbind-plate.wxml 第 17 行：
```xml
<park-confirm-dialog show="{{dialogShow}}" title="确定解绑此车辆？" bindcancel="onDialogCancel" bindconfirm="onDialogConfirm" />
```

删除该行。

#### json

- [ ] **Step 2: 删除 json 中的 park-confirm-dialog 注册**

当前 parking-unbind-plate.json：
```json
{
  "component": true,
  "usingComponents": {
    "park-confirm-dialog": "../park-confirm-dialog/park-confirm-dialog",
    "chat-text": "../chat-text/chat-text"
  }
}
```

修改为：
```json
{
  "component": true,
  "usingComponents": {
    "chat-text": "../chat-text/chat-text"
  }
}
```

#### js

- [ ] **Step 3: 在文件顶部引入 dialogBus**

在 parking-unbind-plate.js 第 1 行前插入：
```js
import { dialogBus } from '../../utils/dialog-bus'
```

- [ ] **Step 4: 替换 data 中的弹窗相关字段**

将 data 中的：
```js
dialogShow: false,
pendingIndex: -1,
```
全部删除，data 变为：
```js
data: {
  vehicleList: [{ plateNo: "沪B GV902" }, { plateNo: "沪B GV905" }],
},
```

- [ ] **Step 5: 替换 handleUnbindTap、onDialogCancel、onDialogConfirm**

删除这 3 个方法，用以下一个替换：

```js
handleUnbindTap(e) {
  const index = e.currentTarget.dataset.index
  const callerId = dialogBus.genId()
  dialogBus.requestConfirmDialog(callerId, { title: '确定解绑此车辆？' }, (confirmed) => {
    if (confirmed) {
      this.triggerEvent('unbind', { index, item: this.data.vehicleList[index] })
    }
  })
},
```

- [ ] **Step 6: 确认组件无报错**

在微信开发者工具中触发 mcType=1022 的消息，确认 parking-unbind-plate 正常渲染。

---

### Task 6: 修改 parking-input-plate

**Files:**
- Modify: `views/consumeAssistant2.0/components/parking-input-plate/parking-input-plate.wxml`
- Modify: `views/consumeAssistant2.0/components/parking-input-plate/parking-input-plate.json`
- Modify: `views/consumeAssistant2.0/components/parking-input-plate/parking-input-plate.js`

#### wxml

- [ ] **Step 1: 删除 wxml 中的两个弹窗节点**

当前 parking-input-plate.wxml 第 27-28 行：
```xml
<park-pop show="{{showParkPop}}" bind:sendData="onParkPopSendData" bind:close="onParkPopClose" />
<park-confirm-dialog show="{{dialogShow}}" title="确定解绑此车辆？" bindcancel="onDialogCancel" bindconfirm="onDialogConfirm" />
```

删除这两行。

#### json

- [ ] **Step 2: 删除 json 中的 park-pop 和 park-confirm-dialog 注册**

当前 parking-input-plate.json：
```json
{
  "component": true,
  "usingComponents": {
    "park-pop": "../park-pop/index",
    "park-confirm-dialog": "../park-confirm-dialog/park-confirm-dialog",
    "chat-text": "../chat-text/chat-text"
  }
}
```

修改为：
```json
{
  "component": true,
  "usingComponents": {
    "chat-text": "../chat-text/chat-text"
  }
}
```

#### js

- [ ] **Step 3: 在文件顶部引入 dialogBus**

在 parking-input-plate.js 第 1 行前插入：
```js
import { dialogBus } from '../../utils/dialog-bus'
```

- [ ] **Step 4: 替换 data 中的弹窗相关字段**

将 data 中的：
```js
dialogShow: false,
pendingIndex: -1,
pendingPlate: '',
```
全部删除，data 变为：
```js
data: {
  plateList: [],
  selectedIndex: -1,
},
```

- [ ] **Step 5: 替换 onUnbindTap、onDialogCancel、onDialogConfirm、onInputPlateTap**

删除这 4 个方法，用以下两个替换：

```js
onUnbindTap(e) {
  const { index, plate } = e.currentTarget.dataset
  const callerId = dialogBus.genId()
  dialogBus.requestConfirmDialog(callerId, { title: '确定解绑此车辆？' }, (confirmed) => {
    if (confirmed) {
      this.triggerEvent('unbind', { index, plateNo: plate })
    }
  })
},

onInputPlateTap() {
  const callerId = dialogBus.genId()
  dialogBus.requestParkPop(callerId, (data) => {
    if (data) this.triggerEvent('parkpopconfirm', { data })
  })
},
```

- [ ] **Step 6: 确认组件无报错**

在微信开发者工具中触发 mcType=1023 的消息，确认 parking-input-plate 正常渲染。

---

### Task 7: 端到端验证

- [ ] **Step 1: 验证 park-confirm-dialog 正常全屏显示**

触发任意一个有解绑按钮的组件（mcType=1021/1022/1023），点击"解绑"按钮，确认：
- 弹窗遮罩铺满全屏（不只是组件区域）
- 弹窗卡片居中显示
- 点"取消"弹窗关闭，不触发解绑事件
- 点"确定"弹窗关闭，触发解绑逻辑

- [ ] **Step 2: 验证 park-pop 正常全屏显示（bind-plate 和 input-plate）**

触发 mcType=1021（binding-plate），点击"添加车辆"，确认：
- park-pop 底部弹出动画正常，遮罩铺满全屏
- 输入车牌并点"确定"，回调数据正确传回子组件（console.log 或业务逻辑触发可验证）
- 点遮罩或关闭按钮，弹窗关闭，回调收到 null

触发 mcType=1023（input-plate），点击"输入车牌号"，重复以上验证。

- [ ] **Step 3: 验证老 parking 组件的 park-pop 兼容**

触发老的 parking 组件相关流程，确认原有 `changeParkPopStatus` 打开的 park-pop 仍然正常工作（`onParkPopSendData` 内 `parkPopCallerId` 为空时走 `onSendMessageEvent` 路径）。
