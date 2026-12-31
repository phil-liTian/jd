# 停车组件 sendMessageEvent 交互说明

各停车组件通过 `triggerEvent('sendMessageEvent', { value: '...' })` 向上层发送消息，由 chat-page 的 `onSendMessageEvent` 统一处理。

---

## 组件交互汇总

### parking-find-car

文件：`components/parking-find-car/parking-find-car.js`

| 按钮 | 函数 | 发送内容 |
|------|------|----------|
| 绑定车牌 | `onBindTap()` | `我要绑定车辆{plateNo}` |

```js
onBindTap() {
  const plateNo = this.data.ui.mcObj.plateNo
  this.triggerEvent('sendMessageEvent', { value: `我要绑定车辆${plateNo}` })
},
```

---

### parking-input-plate

文件：`components/parking-input-plate/parking-input-plate.js`

| 按钮 | 函数 | 发送内容 |
|------|------|----------|
| 选择（列表中某个车牌） | `onSelectTap(e)` | `我要寻找车辆{plate}` |
| 输入车牌号确认 | `onInputPlateTap()` → dialogBus 回调 | `我要寻找车辆{data.value}` |
| 解绑 | `onUnbindTap(e)` → 二次确认后 | `我要解绑车辆{plate}` |

```js
onSelectTap(e) {
  const { plate } = e.currentTarget.dataset
  this.triggerEvent('sendMessageEvent', { value: `我要寻找车辆${plate}` })
},

onUnbindTap(e) {
  const { plate } = e.currentTarget.dataset
  const callerId = dialogBus.genId()
  dialogBus.requestConfirmDialog(callerId, { title: '确定解绑此车辆？' }, confirmed => {
    if (confirmed) {
      this.triggerEvent('sendMessageEvent', { value: `我要解绑车辆${plate}` })
    }
  })
},

onInputPlateTap() {
  const callerId = dialogBus.genId()
  dialogBus.requestParkPop(callerId, data => {
    if (data) this.triggerEvent('sendMessageEvent', { value: `我要寻找车辆${data.value}` })
  })
},
```

---

### parking-bind-plate

文件：`components/parking-bind-plate/parking-bind-plate.js`

| 按钮 | 函数 | 发送内容 |
|------|------|----------|
| 选择（绑定某个车牌） | `handleSelect(e)` | `我要停车缴费{plateNo}` |
| 解绑 | `handleUnbindTap(e)` → 二次确认后 | `我要解绑车辆{plateNo}` |
| 添加车辆 | `handleAddVehicle()` → dialogBus 回调 | `我要解绑车辆{data.value}` |

```js
handleSelect(e) {
  const index = e.currentTarget.dataset.index
  const plateNo = this.data.vehicleList[index].plateNo
  this.triggerEvent('sendMessageEvent', { value: `我要停车缴费${plateNo}` })
},
```

---

### parking-unbind-plate

文件：`components/parking-unbind-plate/parking-unbind-plate.js`

| 按钮 | 函数 | 发送内容 |
|------|------|----------|
| 解绑 | `handleUnbindTap(e)` → 二次确认后 | `我要解绑车辆{plateNo}` |

---

### parking-payment

文件：`components/parking-payment/parking-payment.js`

| 按钮 | 函数 | 发送内容 |
|------|------|----------|
| 其他车辆缴费（输入车牌确认后） | `onOtherCarTap()` → dialogBus 回调 | `我要停车缴费{data.value}` |

```js
onOtherCarTap() {
  const callerId = dialogBus.genId()
  dialogBus.requestParkPop(callerId, data => {
    if (data) this.triggerEvent('sendMessageEvent', { value: `我要停车缴费${data.value}` })
  })
},
```

---

## 消息接收方

`modules/chat-page/mc.wxml`：

```xml
bind:sendMessageEvent='onSendMessageEvent'
```

最终由 `pages/chat/chat.js` 的 `onSendMessageEvent` 处理，经 `sendMessage()` 路由到 AI 或客服。
