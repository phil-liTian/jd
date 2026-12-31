# Design: 停车弹窗提升到页面级

**Date:** 2026-06-14  
**Branch:** feat/hj20260608  
**Scope:** `views/consumeAssistant2.0`

## 问题背景

`park-pop` 和 `park-confirm-dialog` 两个弹窗都使用 `position: fixed`，但被嵌套在自定义组件内部。微信小程序中 `fixed` 在自定义组件里会相对父容器定位，导致遮罩和弹窗无法正确全屏覆盖。

受影响的组件：
- `parking-bind-plate` — 使用 `park-pop` + `park-confirm-dialog`
- `parking-unbind-plate` — 使用 `park-confirm-dialog`
- `parking-input-plate` — 使用 `park-pop` + `park-confirm-dialog`

## 方案

将弹窗提升到 `chat.wxml` 页面级，子组件通过分包内 `dialog-bus.js` 通信。

**不使用全局 eventBus**，bus 仅限 `consumeAssistant2.0` 分包内使用。

## 架构

### 新增文件

`views/consumeAssistant2.0/utils/dialog-bus.js`

模块作用域的 Map 存储回调，提供以下接口：

```js
// 子组件调用
dialogBus.requestParkPop(callerId, callback)        // callback(data) — data 为 park-pop sendData 返回的完整数据
dialogBus.requestConfirmDialog(callerId, { title }, callback)  // callback(confirmed: boolean)

// chat.js 调用（弹窗结束后触发）
dialogBus.replyParkPop(callerId, data)
dialogBus.replyConfirmDialog(callerId, confirmed)

// 生成唯一 id
dialogBus.genId()   // 返回自增数字字符串，无随机，无 Date
```

内部结构：
```js
const _callbacks = new Map()    // callerId -> { type, fn }
let _seq = 0

export const dialogBus = { requestParkPop, requestConfirmDialog, replyParkPop, replyConfirmDialog, genId }
```

`requestParkPop` / `requestConfirmDialog` 在存储回调后，通过已有的 `notifyCurrentPage` 通知页面：

```js
notifyCurrentPage({ name: 'onRequestParkPop',      value: { callerId } })
notifyCurrentPage({ name: 'onRequestConfirmDialog', value: { callerId, title } })
```

### chat.wxml 变更

现有：
```xml
<view class="pop">
  <park-pop show='{{parkPopShow}}' bind:sendData='onSendMessageEvent' />
</view>
```

修改为（去掉 `<view class="pop">` 包裹，统一两处 park-pop 的事件 handler）：
```xml
<park-pop show='{{parkPopShow}}' bind:sendData='onParkPopSendData' bind:close='onParkPopClose' />
<park-confirm-dialog show='{{confirmDialogShow}}' title='{{confirmDialogTitle}}' bindcancel='onConfirmDialogCancel' bindconfirm='onConfirmDialogConfirm' />
```

> 注：原有 `bind:sendData='onSendMessageEvent'` 是老 parking 组件的用法，此次统一改为 `onParkPopSendData`，在该 handler 内判断是否有 `parkPopCallerId`：有则走 dialogBus 回调，无则走原有 onSendMessageEvent 逻辑（兼容老组件）。

### chat.js 变更

**data 新增：**
```js
confirmDialogShow: false,
confirmDialogTitle: '',
parkPopCallerId: '',
confirmDialogCallerId: '',
```

**observers 新增：**
```js
onRequestParkPop({ callerId }) {
  this.setData({ parkPopShow: true, parkPopCallerId: callerId })
},
onRequestConfirmDialog({ callerId, title }) {
  this.setData({ confirmDialogShow: true, confirmDialogTitle: title, confirmDialogCallerId: callerId })
},
```

**methods 新增：**
```js
onParkPopSendData(e) {
  const { parkPopCallerId } = this.data
  this.setData({ parkPopShow: false, parkPopCallerId: '' })
  if (parkPopCallerId) {
    dialogBus.replyParkPop(parkPopCallerId, e.detail)
  } else {
    // 兼容老 parking 组件原有逻辑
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

### 三个子组件的变更（每个组件相同模式）

以 `parking-bind-plate` 为例，其余两个同理：

**wxml：** 删除 `<park-pop ...>` 和 `<park-confirm-dialog ...>`

**json `usingComponents`：** 删除 `park-pop` 和 `park-confirm-dialog`（parking-unbind-plate 只删 park-confirm-dialog）

**js data：** 删除 `dialogShow`、`showParkPop`、`pendingIndex`、`pendingPlate`

**js methods：**
- 删除 `onDialogCancel`、`onDialogConfirm`、`onParkPopSendData`、`onParkPopClose`
- `handleUnbindTap` 改为：
  ```js
  handleUnbindTap(e) {
    const { index } = e.currentTarget.dataset
    const callerId = dialogBus.genId()
    dialogBus.requestConfirmDialog(callerId, { title: '确定解绑此车辆？' }, (confirmed) => {
      if (confirmed) {
        this.triggerEvent('unbind', { index, plateNo: this.data.vehicleList[index].plateNo })
      }
    })
  }
  ```
- `handleAddVehicle` / `onInputPlateTap` 改为：
  ```js
  handleAddVehicle() {
    const callerId = dialogBus.genId()
    dialogBus.requestParkPop(callerId, (data) => {
      if (data) this.triggerEvent('parkPopSend', { data })
    })
  }
  ```

## 文件变更清单

| 文件 | 操作 |
|------|------|
| `utils/dialog-bus.js` | 新建 |
| `pages/chat/chat.js` | 修改（新增 data、observers、methods，修改 onParkPopSendData） |
| `pages/chat/chat.wxml` | 修改（移除 pop 包裹层，新增 park-confirm-dialog，统一 handler） |
| `components/parking-bind-plate/parking-bind-plate.wxml` | 修改（删除两个弹窗节点） |
| `components/parking-bind-plate/parking-bind-plate.json` | 修改（删除两个 usingComponents） |
| `components/parking-bind-plate/parking-bind-plate.js` | 修改（改用 dialogBus） |
| `components/parking-unbind-plate/parking-unbind-plate.wxml` | 修改（删除 park-confirm-dialog 节点） |
| `components/parking-unbind-plate/parking-unbind-plate.json` | 修改（删除 park-confirm-dialog） |
| `components/parking-unbind-plate/parking-unbind-plate.js` | 修改（改用 dialogBus） |
| `components/parking-input-plate/parking-input-plate.wxml` | 修改（删除两个弹窗节点） |
| `components/parking-input-plate/parking-input-plate.json` | 修改（删除两个 usingComponents） |
| `components/parking-input-plate/parking-input-plate.js` | 修改（改用 dialogBus） |

## 不变更的内容

- `park-pop` 组件本身不修改
- `park-confirm-dialog` 组件本身不修改
- `notify.js` 不修改
- 老 `parking` 组件的 `parkpopshow` 事件流程兼容保留
