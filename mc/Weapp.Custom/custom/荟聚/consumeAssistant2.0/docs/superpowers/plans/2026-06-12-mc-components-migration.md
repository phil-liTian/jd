# 消费助手 2.0 定制组件迁移接入 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 将 miniprogram-2 中的 17 个定制业务组件和 2 个辅助组件迁移接入消费助手 2.0 主项目，并完成 messageConfig.js / chat.json / mc.wxml / chat.js 四个关键文件的注册与渲染配置。

**Architecture:** 每个组件从 `/Users/yangbinbin18/WeChatProjects/miniprogram-2/components/` 拷贝到主项目 `views/consumeAssistant2.0/components/`，修复 utils 路径引用，更新内部子组件路径，添加 chat-text 集成；然后统一更新四个关键注册文件。

**Tech Stack:** 微信小程序 WXML/WXSS/JS，无外部依赖

---

## 文件地图

### 修改的文件

- `views/consumeAssistant2.0/wfc/client/messageConfig.js` — 追加 13 个新 mcType 注册
- `views/consumeAssistant2.0/pages/chat/chat.json` — 追加 17 个组件标签注册
- `views/consumeAssistant2.0/modules/chat-page/mc.wxml` — 替换 1004/1006/1007/1008 旧渲染，追加 13 个新渲染块
- `views/consumeAssistant2.0/pages/chat/chat.js` — 追加 4 段图片处理逻辑

### 新建/覆盖的目录（共 19 个）

- `views/consumeAssistant2.0/components/park-confirm-dialog/` — 新建
- `views/consumeAssistant2.0/components/PlateKeyBoard/` — 覆盖
- `views/consumeAssistant2.0/components/parking-payment/` — 新建
- `views/consumeAssistant2.0/components/discover-shop/` — 新建
- `views/consumeAssistant2.0/components/activity-display/` — 新建
- `views/consumeAssistant2.0/components/public-facilities/` — 覆盖
- `views/consumeAssistant2.0/components/rental-card/` — 新建
- `views/consumeAssistant2.0/components/new-shop-checkin/` — 新建
- `views/consumeAssistant2.0/components/parking-bind-plate/` — 新建
- `views/consumeAssistant2.0/components/parking-unbind-plate/` — 新建
- `views/consumeAssistant2.0/components/parking-input-plate/` — 新建
- `views/consumeAssistant2.0/components/parking-find-car/` — 新建
- `views/consumeAssistant2.0/components/activity-record/` — 新建
- `views/consumeAssistant2.0/components/huiju-baby/` — 新建
- `views/consumeAssistant2.0/components/huiju-news/` — 新建
- `views/consumeAssistant2.0/components/receive-card/` — 新建
- `views/consumeAssistant2.0/components/refund-exchange/` — 新建
- `views/consumeAssistant2.0/components/points-exchange-gift/` — 新建
- `views/consumeAssistant2.0/components/jifenFangshi/` — 新建

---

### Task 1: 迁移辅助组件 park-confirm-dialog 和 PlateKeyBoard

**Files:**

- Create: `views/consumeAssistant2.0/components/park-confirm-dialog/`（4 files）
- Modify: `views/consumeAssistant2.0/components/PlateKeyBoard/`（覆盖 5 files）

- [ ] **Step 1: 拷贝 park-confirm-dialog**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/park-confirm-dialog \
  views/consumeAssistant2.0/components/park-confirm-dialog
```

- [ ] **Step 2: 拷贝 PlateKeyBoard（覆盖主项目现有版本）**

```bash
cp /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/PlateKeyBoard/PlateKeyBoard.js \
   /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/PlateKeyBoard/PlateKeyBoard.json \
   /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/PlateKeyBoard/PlateKeyBoard.wxml \
   /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/PlateKeyBoard/PlateKeyBoard.wxss \
  views/consumeAssistant2.0/components/PlateKeyBoard/
```

- [ ] **Step 3: 验证文件已到位**

```bash
ls views/consumeAssistant2.0/components/park-confirm-dialog/
ls views/consumeAssistant2.0/components/PlateKeyBoard/
```

预期输出：`park-confirm-dialog.js park-confirm-dialog.json park-confirm-dialog.wxml park-confirm-dialog.wxss`

- [ ] **Step 4: Commit**

```bash
git add views/consumeAssistant2.0/components/park-confirm-dialog views/consumeAssistant2.0/components/PlateKeyBoard
git commit -m "feat: 迁移辅助组件 park-confirm-dialog，更新 PlateKeyBoard"
```

---

### Task 2: 迁移 parking-payment（mcType 1004）

**Files:**

- Create: `views/consumeAssistant2.0/components/parking-payment/`
- Modify: `views/consumeAssistant2.0/components/parking-payment/parking-payment.js`（路径修复）
- Modify: `views/consumeAssistant2.0/components/parking-payment/parking-payment.json`（添加 chat-text，更新 card-title 路径）
- Modify: `views/consumeAssistant2.0/components/parking-payment/parking-payment.wxml`（添加 chat-text）

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/parking-payment \
  views/consumeAssistant2.0/components/parking-payment
```

- [ ] **Step 2: 修复 .js 中的 utils 路径**

打开 `views/consumeAssistant2.0/components/parking-payment/parking-payment.js`，将第 1 行：

```js
const common = require('../../utils/util.js')
```

替换为：

```js
const common = require('../../../../utils/common.js')
```

- [ ] **Step 3: 更新 .json 中的子组件路径，并添加 chat-text**

将 `views/consumeAssistant2.0/components/parking-payment/parking-payment.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "card-title": "../card-title/card-title",
    "chat-text": "../chat-text/chat-text"
  }
}
```

注意：`card-title` 在主项目中还不存在，需要先确认是否已迁移。本任务暂保留路径，card-title 在 Task 19 统一迁移。

- [ ] **Step 4: 在 .wxml 底部（最外层容器内）添加 chat-text**

打开 `views/consumeAssistant2.0/components/parking-payment/parking-payment.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 5: Commit**

```bash
git add views/consumeAssistant2.0/components/parking-payment
git commit -m "feat: 迁移 parking-payment 组件(mcType 1004)"
```

---

### Task 3: 迁移 discover-shop（mcType 1006）

**Files:**

- Create: `views/consumeAssistant2.0/components/discover-shop/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/discover-shop \
  views/consumeAssistant2.0/components/discover-shop
```

- [ ] **Step 2: 修复 .js 中的 utils 路径**

打开 `views/consumeAssistant2.0/components/discover-shop/discover-shop.js`，将第 1 行：

```js
const common = require('../../utils/util.js')
```

替换为：

```js
const common = require('../../../../utils/common.js')
```

- [ ] **Step 3: 更新 .json，添加 chat-text**

将 `views/consumeAssistant2.0/components/discover-shop/discover-shop.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "card-title": "../card-title/card-title",
    "chat-text": "../chat-text/chat-text"
  }
}
```

- [ ] **Step 4: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/discover-shop/discover-shop.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 5: Commit**

```bash
git add views/consumeAssistant2.0/components/discover-shop
git commit -m "feat: 迁移 discover-shop 组件(mcType 1006)"
```

---

### Task 4: 迁移 activity-display（mcType 1007）

**Files:**

- Create: `views/consumeAssistant2.0/components/activity-display/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/activity-display \
  views/consumeAssistant2.0/components/activity-display
```

- [ ] **Step 2: 修复 .js 中的 utils 路径**

打开 `views/consumeAssistant2.0/components/activity-display/activity-display.js`，将第 1 行：

```js
const common = require('../../utils/util.js')
```

替换为：

```js
const common = require('../../../../utils/common.js')
```

- [ ] **Step 3: 更新 .json，添加 chat-text**

将 `views/consumeAssistant2.0/components/activity-display/activity-display.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "card-title": "../card-title/card-title",
    "chat-text": "../chat-text/chat-text"
  }
}
```

- [ ] **Step 4: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/activity-display/activity-display.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 5: Commit**

```bash
git add views/consumeAssistant2.0/components/activity-display
git commit -m "feat: 迁移 activity-display 组件(mcType 1007)"
```

---

### Task 5: 覆盖更新 public-facilities（mcType 1008）

**Files:**

- Modify: `views/consumeAssistant2.0/components/public-facilities/`（覆盖）

- [ ] **Step 1: 覆盖拷贝组件文件**

```bash
cp /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/public-facilities/public-facilities.js \
   /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/public-facilities/public-facilities.json \
   /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/public-facilities/public-facilities.wxml \
   /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/public-facilities/public-facilities.wxss \
  views/consumeAssistant2.0/components/public-facilities/
```

- [ ] **Step 2: 修复 .js 中的 utils 路径**

打开 `views/consumeAssistant2.0/components/public-facilities/public-facilities.js`，将第 1 行：

```js
const common = require('../../utils/util.js')
```

替换为：

```js
const common = require('../../../../utils/common.js')
```

- [ ] **Step 3: 更新 .json，添加 chat-text**

将 `views/consumeAssistant2.0/components/public-facilities/public-facilities.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "chat-text": "../chat-text/chat-text"
  }
}
```

- [ ] **Step 4: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/public-facilities/public-facilities.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 5: Commit**

```bash
git add views/consumeAssistant2.0/components/public-facilities
git commit -m "feat: 覆盖更新 public-facilities 组件(mcType 1008)"
```

---

### Task 6: 迁移 rental-card（mcType 1018）

**Files:**

- Create: `views/consumeAssistant2.0/components/rental-card/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/rental-card \
  views/consumeAssistant2.0/components/rental-card
```

- [ ] **Step 2: 修复 utils 路径**

打开 `views/consumeAssistant2.0/components/rental-card/rental-card.js`，将第 1 行：

```js
const common = require('../../utils/util.js')
```

替换为：

```js
const common = require('../../../../utils/common.js')
```

- [ ] **Step 3: 更新 .json，添加 chat-text**

将 `views/consumeAssistant2.0/components/rental-card/rental-card.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "card-title": "../card-title/card-title",
    "chat-text": "../chat-text/chat-text"
  }
}
```

- [ ] **Step 4: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/rental-card/rental-card.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 5: Commit**

```bash
git add views/consumeAssistant2.0/components/rental-card
git commit -m "feat: 迁移 rental-card 组件(mcType 1018)"
```

---

### Task 7: 迁移 new-shop-checkin（mcType 1020）

**Files:**

- Create: `views/consumeAssistant2.0/components/new-shop-checkin/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/new-shop-checkin \
  views/consumeAssistant2.0/components/new-shop-checkin
```

- [ ] **Step 2: 修复 utils 路径**

打开 `views/consumeAssistant2.0/components/new-shop-checkin/new-shop-checkin.js`，将第 1 行：

```js
const common = require('../../utils/util.js')
```

替换为：

```js
const common = require('../../../../utils/common.js')
```

- [ ] **Step 3: 更新 .json，添加 chat-text**

将 `views/consumeAssistant2.0/components/new-shop-checkin/new-shop-checkin.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "card-title": "../card-title/card-title",
    "chat-text": "../chat-text/chat-text"
  }
}
```

- [ ] **Step 4: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/new-shop-checkin/new-shop-checkin.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 5: Commit**

```bash
git add views/consumeAssistant2.0/components/new-shop-checkin
git commit -m "feat: 迁移 new-shop-checkin 组件(mcType 1020)"
```

---

### Task 8: 迁移 parking-bind-plate（mcType 1021）

**Files:**

- Create: `views/consumeAssistant2.0/components/parking-bind-plate/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/parking-bind-plate \
  views/consumeAssistant2.0/components/parking-bind-plate
```

- [ ] **Step 2: 更新 .json 中的子组件路径，添加 chat-text**

将 `views/consumeAssistant2.0/components/parking-bind-plate/parking-bind-plate.json` 改为：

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

- [ ] **Step 3: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/parking-bind-plate/parking-bind-plate.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 4: Commit**

```bash
git add views/consumeAssistant2.0/components/parking-bind-plate
git commit -m "feat: 迁移 parking-bind-plate 组件(mcType 1021)"
```

---

### Task 9: 迁移 parking-unbind-plate（mcType 1022）

**Files:**

- Create: `views/consumeAssistant2.0/components/parking-unbind-plate/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/parking-unbind-plate \
  views/consumeAssistant2.0/components/parking-unbind-plate
```

- [ ] **Step 2: 更新 .json 中的子组件路径，添加 chat-text**

将 `views/consumeAssistant2.0/components/parking-unbind-plate/parking-unbind-plate.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "park-confirm-dialog": "../park-confirm-dialog/park-confirm-dialog",
    "chat-text": "../chat-text/chat-text"
  }
}
```

- [ ] **Step 3: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/parking-unbind-plate/parking-unbind-plate.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 4: Commit**

```bash
git add views/consumeAssistant2.0/components/parking-unbind-plate
git commit -m "feat: 迁移 parking-unbind-plate 组件(mcType 1022)"
```

---

### Task 10: 迁移 parking-input-plate（mcType 1023）

**Files:**

- Create: `views/consumeAssistant2.0/components/parking-input-plate/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/parking-input-plate \
  views/consumeAssistant2.0/components/parking-input-plate
```

- [ ] **Step 2: 更新 .json 中的子组件路径，添加 chat-text**

将 `views/consumeAssistant2.0/components/parking-input-plate/parking-input-plate.json` 改为：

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

- [ ] **Step 3: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/parking-input-plate/parking-input-plate.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 4: Commit**

```bash
git add views/consumeAssistant2.0/components/parking-input-plate
git commit -m "feat: 迁移 parking-input-plate 组件(mcType 1023)"
```

---

### Task 11: 迁移 parking-find-car（mcType 1024）

**Files:**

- Create: `views/consumeAssistant2.0/components/parking-find-car/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/parking-find-car \
  views/consumeAssistant2.0/components/parking-find-car
```

- [ ] **Step 2: 更新 .json，添加 chat-text**

将 `views/consumeAssistant2.0/components/parking-find-car/parking-find-car.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "chat-text": "../chat-text/chat-text"
  }
}
```

- [ ] **Step 3: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/parking-find-car/parking-find-car.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 4: Commit**

```bash
git add views/consumeAssistant2.0/components/parking-find-car
git commit -m "feat: 迁移 parking-find-car 组件(mcType 1024)"
```

---

### Task 12: 迁移 activity-record（mcType 1025）

**Files:**

- Create: `views/consumeAssistant2.0/components/activity-record/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/activity-record \
  views/consumeAssistant2.0/components/activity-record
```

- [ ] **Step 2: 修复 utils 路径**

打开 `views/consumeAssistant2.0/components/activity-record/activity-record.js`，将第 1 行：

```js
const common = require('../../utils/util.js')
```

替换为：

```js
const common = require('../../../../utils/common.js')
```

- [ ] **Step 3: 更新 .json，添加 chat-text**

将 `views/consumeAssistant2.0/components/activity-record/activity-record.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "card-title": "../card-title/card-title",
    "chat-text": "../chat-text/chat-text"
  }
}
```

- [ ] **Step 4: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/activity-record/activity-record.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 5: Commit**

```bash
git add views/consumeAssistant2.0/components/activity-record
git commit -m "feat: 迁移 activity-record 组件(mcType 1025)"
```

---

### Task 13: 迁移 huiju-baby（mcType 4002）

**Files:**

- Create: `views/consumeAssistant2.0/components/huiju-baby/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/huiju-baby \
  views/consumeAssistant2.0/components/huiju-baby
```

- [ ] **Step 2: 修复 utils 路径**

打开 `views/consumeAssistant2.0/components/huiju-baby/huiju-baby.js`，将第 1 行：

```js
const common = require('../../utils/util.js')
```

替换为：

```js
const common = require('../../../../utils/common.js')
```

- [ ] **Step 3: 更新 .json 中的 card-title 路径，添加 chat-text**

将 `views/consumeAssistant2.0/components/huiju-baby/huiju-baby.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "card-title": "../card-title/card-title",
    "chat-text": "../chat-text/chat-text"
  }
}
```

- [ ] **Step 4: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/huiju-baby/huiju-baby.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 5: Commit**

```bash
git add views/consumeAssistant2.0/components/huiju-baby
git commit -m "feat: 迁移 huiju-baby 组件(mcType 4002)"
```

---

### Task 14: 迁移 huiju-news（mcType 4003）

**Files:**

- Create: `views/consumeAssistant2.0/components/huiju-news/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/huiju-news \
  views/consumeAssistant2.0/components/huiju-news
```

- [ ] **Step 2: 更新 .json，添加 chat-text（card-title 使用相对路径）**

将 `views/consumeAssistant2.0/components/huiju-news/huiju-news.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "card-title": "../card-title/card-title",
    "chat-text": "../chat-text/chat-text"
  }
}
```

- [ ] **Step 3: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/huiju-news/huiju-news.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 4: Commit**

```bash
git add views/consumeAssistant2.0/components/huiju-news
git commit -m "feat: 迁移 huiju-news 组件(mcType 4003)"
```

---

### Task 15: 迁移 receive-card（mcType 4005）

**Files:**

- Create: `views/consumeAssistant2.0/components/receive-card/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/receive-card \
  views/consumeAssistant2.0/components/receive-card
```

- [ ] **Step 2: 修复 utils 路径**

打开 `views/consumeAssistant2.0/components/receive-card/index.js`，将第 1 行：

```js
const common = require('../../utils/util.js')
```

替换为：

```js
const common = require('../../../../utils/common.js')
```

- [ ] **Step 3: 更新 .json，添加 chat-text**

将 `views/consumeAssistant2.0/components/receive-card/index.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "chat-text": "../chat-text/chat-text"
  }
}
```

- [ ] **Step 4: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/receive-card/index.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 5: Commit**

```bash
git add views/consumeAssistant2.0/components/receive-card
git commit -m "feat: 迁移 receive-card 组件(mcType 4005)"
```

---

### Task 16: 迁移 refund-exchange（mcType 4006）

**Files:**

- Create: `views/consumeAssistant2.0/components/refund-exchange/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/refund-exchange \
  views/consumeAssistant2.0/components/refund-exchange
```

- [ ] **Step 2: 修复 utils 路径**

打开 `views/consumeAssistant2.0/components/refund-exchange/refund-exchange.js`，将第 1 行：

```js
const common = require('../../utils/util.js')
```

替换为：

```js
const common = require('../../../../utils/common.js')
```

- [ ] **Step 3: 更新 .json，添加 chat-text**

将 `views/consumeAssistant2.0/components/refund-exchange/refund-exchange.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "chat-text": "../chat-text/chat-text"
  }
}
```

- [ ] **Step 4: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/refund-exchange/refund-exchange.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 5: Commit**

```bash
git add views/consumeAssistant2.0/components/refund-exchange
git commit -m "feat: 迁移 refund-exchange 组件(mcType 4006)"
```

---

### Task 17: 迁移 points-exchange-gift（mcType 4007）

**Files:**

- Create: `views/consumeAssistant2.0/components/points-exchange-gift/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/points-exchange-gift \
  views/consumeAssistant2.0/components/points-exchange-gift
```

- [ ] **Step 2: 修复 utils 路径**

打开 `views/consumeAssistant2.0/components/points-exchange-gift/points-exchange-gift.js`，将第 1 行：

```js
const common = require('../../utils/util.js')
```

替换为：

```js
const common = require('../../../../utils/common.js')
```

- [ ] **Step 3: 更新 .json 中的 card-title 路径，添加 chat-text**

将 `views/consumeAssistant2.0/components/points-exchange-gift/points-exchange-gift.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "card-title": "../card-title/card-title",
    "chat-text": "../chat-text/chat-text"
  }
}
```

- [ ] **Step 4: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/points-exchange-gift/points-exchange-gift.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 5: Commit**

```bash
git add views/consumeAssistant2.0/components/points-exchange-gift
git commit -m "feat: 迁移 points-exchange-gift 组件(mcType 4007)"
```

---

### Task 18: 迁移 jifenFangshi（mcType 4011）

**Files:**

- Create: `views/consumeAssistant2.0/components/jifenFangshi/`

- [ ] **Step 1: 拷贝组件文件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/jifenFangshi \
  views/consumeAssistant2.0/components/jifenFangshi
```

- [ ] **Step 2: 修复 utils 路径**

打开 `views/consumeAssistant2.0/components/jifenFangshi/jifenFangshi.js`，将第 1 行：

```js
const common = require('../../utils/util.js')
```

替换为：

```js
const common = require('../../../../utils/common.js')
```

- [ ] **Step 3: 更新 .json，添加 chat-text**

将 `views/consumeAssistant2.0/components/jifenFangshi/jifenFangshi.json` 改为：

```json
{
  "component": true,
  "usingComponents": {
    "card-title": "../card-title/card-title",
    "chat-text": "../chat-text/chat-text"
  }
}
```

- [ ] **Step 4: 在 .wxml 底部添加 chat-text**

打开 `views/consumeAssistant2.0/components/jifenFangshi/jifenFangshi.wxml`，在最外层 `</view>` 之前添加：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

- [ ] **Step 5: Commit**

```bash
git add views/consumeAssistant2.0/components/jifenFangshi
git commit -m "feat: 迁移 jifenFangshi 组件(mcType 4011)"
```

---

### Task 19: 迁移辅助组件 card-title（多个业务组件依赖

**Files:**

- Create: `views/consumeAssistant2.0/components/card-title/`

- [ ] **Step 1: 拷贝 card-title 组件**

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/card-title \
  views/consumeAssistant2.0/components/card-title
```

- [ ] **Step 2: 验证文件**

```bash
ls views/consumeAssistant2.0/components/card-title/
```

预期：`card-title.js card-title.json card-title.wxml card-title.wxss`

- [ ] **Step 3: Commit**

```bash
git add views/consumeAssistant2.0/components/card-title
git commit -m "feat: 迁移辅助组件 card-title"
```

---

### Task 20: 修改 messageConfig.js — 注册新 mcType

**Files:**

- Modify: `views/consumeAssistant2.0/wfc/client/messageConfig.js`

- [ ] **Step 1: 找到 MessageContents 数组末尾**

在文件中找到最后一个 `contentClazz: mcMessageContent` 的条目（当前是 type: 1012 附近），在其闭合 `},` 之后、在下一个注释（`// 客服转接`）之前插入以下内容：

```js
    // 停车缴费新版
    {
      name: 'mc1018',
      flag: PersistFlag.Persist_And_Count,
      type: 1018,
      contentClazz: mcMessageContent,
    },
    // 新店入驻
    {
      name: 'mc1020',
      flag: PersistFlag.Persist_And_Count,
      type: 1020,
      contentClazz: mcMessageContent,
    },
    // 绑车牌列表
    {
      name: 'mc1021',
      flag: PersistFlag.Persist_And_Count,
      type: 1021,
      contentClazz: mcMessageContent,
    },
    // 解绑车牌列表
    {
      name: 'mc1022',
      flag: PersistFlag.Persist_And_Count,
      type: 1022,
      contentClazz: mcMessageContent,
    },
    // 寻车车牌列表
    {
      name: 'mc1023',
      flag: PersistFlag.Persist_And_Count,
      type: 1023,
      contentClazz: mcMessageContent,
    },
    // 寻车详情
    {
      name: 'mc1024',
      flag: PersistFlag.Persist_And_Count,
      type: 1024,
      contentClazz: mcMessageContent,
    },
    // 活动报名记录
    {
      name: 'mc1025',
      flag: PersistFlag.Persist_And_Count,
      type: 1025,
      contentClazz: mcMessageContent,
    },
    // 荟聚宝贝
    {
      name: 'mc4002',
      flag: PersistFlag.Persist_And_Count,
      type: 4002,
      contentClazz: mcMessageContent,
    },
    // 荟聚快讯
    {
      name: 'mc4003',
      flag: PersistFlag.Persist_And_Count,
      type: 4003,
      contentClazz: mcMessageContent,
    },
    // 物品领用列表
    {
      name: 'mc4005',
      flag: PersistFlag.Persist_And_Count,
      type: 4005,
      contentClazz: mcMessageContent,
    },
    // 退换货
    {
      name: 'mc4006',
      flag: PersistFlag.Persist_And_Count,
      type: 4006,
      contentClazz: mcMessageContent,
    },
    // 积分商城礼品
    {
      name: 'mc4007',
      flag: PersistFlag.Persist_And_Count,
      type: 4007,
      contentClazz: mcMessageContent,
    },
    // 积分方式
    {
      name: 'mc4011',
      flag: PersistFlag.Persist_And_Count,
      type: 4011,
      contentClazz: mcMessageContent,
    },
```

具体插入位置：在 `messageConfig.js` 约第 222 行（`type: 1012` 条目结束的 `},` 之后）。

- [ ] **Step 2: Commit**

```bash
git add views/consumeAssistant2.0/wfc/client/messageConfig.js
git commit -m "feat: messageConfig.js 注册新 mcType 1018/1020-1025/4002/4003/4005-4007/4011"
```

---

### Task 21: 修改 chat.json — 注册所有新组件标签

**Files:**

- Modify: `views/consumeAssistant2.0/pages/chat/chat.json`

- [ ] **Step 1: 在 usingComponents 末尾追加所有新组件**

打开 `views/consumeAssistant2.0/pages/chat/chat.json`，在 `"tracingFile": "..."` 这一行之后（`}` 之前）追加：

```json
    "card-title": "/views/consumeAssistant2.0/components/card-title/card-title",
    "park-confirm-dialog": "/views/consumeAssistant2.0/components/park-confirm-dialog/park-confirm-dialog",
    "parking-payment": "/views/consumeAssistant2.0/components/parking-payment/parking-payment",
    "discover-shop": "/views/consumeAssistant2.0/components/discover-shop/discover-shop",
    "activity-display": "/views/consumeAssistant2.0/components/activity-display/activity-display",
    "public-facilities": "/views/consumeAssistant2.0/components/public-facilities/public-facilities",
    "rental-card": "/views/consumeAssistant2.0/components/rental-card/rental-card",
    "new-shop-checkin": "/views/consumeAssistant2.0/components/new-shop-checkin/new-shop-checkin",
    "parking-bind-plate": "/views/consumeAssistant2.0/components/parking-bind-plate/parking-bind-plate",
    "parking-unbind-plate": "/views/consumeAssistant2.0/components/parking-unbind-plate/parking-unbind-plate",
    "parking-input-plate": "/views/consumeAssistant2.0/components/parking-input-plate/parking-input-plate",
    "parking-find-car": "/views/consumeAssistant2.0/components/parking-find-car/parking-find-car",
    "activity-record": "/views/consumeAssistant2.0/components/activity-record/activity-record",
    "huiju-baby": "/views/consumeAssistant2.0/components/huiju-baby/huiju-baby",
    "huiju-news": "/views/consumeAssistant2.0/components/huiju-news/huiju-news",
    "receive-card": "/views/consumeAssistant2.0/components/receive-card/index",
    "refund-exchange": "/views/consumeAssistant2.0/components/refund-exchange/refund-exchange",
    "points-exchange-gift": "/views/consumeAssistant2.0/components/points-exchange-gift/points-exchange-gift",
    "jifenFangshi": "/views/consumeAssistant2.0/components/jifenFangshi/jifenFangshi"
```

注意：`receive-card` 的入口文件是 `index`，路径末尾为 `/index`。

- [ ] **Step 2: Commit**

```bash
git add views/consumeAssistant2.0/pages/chat/chat.json
git commit -m "feat: chat.json 注册所有新业务组件标签"
```

---

### Task 22: 修改 mc.wxml — 替换旧逻辑 + 追加新渲染块

**Files:**

- Modify: `views/consumeAssistant2.0/modules/chat-page/mc.wxml`

- [ ] **Step 1: 替换 mcType 1004 的渲染逻辑**

找到以下内容（约第 16-19 行）：

```xml
  <block wx:if="{{ui.mcType == 1004}}">
    <template is="chat-parking" wx:if="{{!ui.mcObj.version}}" data="{{ui, index, message}}" />
    <parking message='{{message}}' wx:if="{{ui.mcObj.version == '2.0'}}" bind:sendMsg='onSendMessageEvent' bind:parkpopshow='changeParkPopStatus' newMessageId='{{newMessageId}}' />
  </block>
```

替换为：

```xml
  <block wx:if="{{ui.mcType == 1004}}">
    <parking-payment message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
```

- [ ] **Step 2: 替换 mcType 1006 的渲染逻辑**

找到以下内容（约第 23-26 行）：

```xml
  <block wx:if="{{ui.mcType == 1006}}">
    <template is="chat-merchant" wx:if="{{!ui.mcObj.version}}" data="{{ui, index, message}}" />
    <shop message='{{message}}' wx:if="{{ui.mcObj.version == '2.0'}}" bind:sendMsg='onSendMessageEvent' newMessageId='{{newMessageId}}' />
  </block>
```

替换为：

```xml
  <block wx:if="{{ui.mcType == 1006}}">
    <discover-shop message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
```

- [ ] **Step 3: 替换 mcType 1007 的渲染逻辑**

找到以下内容（约第 27-30 行）：

```xml
  <block wx:if="{{ui.mcType == 1007}}">
    <template is="chat-activity" wx:if="{{!ui.mcObj.version}}" data="{{ui, index, message}}" />
    <activity message='{{message}}' wx:if="{{ui.mcObj.version == '2.0'}}" bind:sendMsg='onSendMessageEvent' newMessageId='{{newMessageId}}' />
  </block>
```

替换为：

```xml
  <block wx:if="{{ui.mcType == 1007}}">
    <activity-display message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
```

- [ ] **Step 4: 替换 mcType 1008 的渲染逻辑**

找到以下内容（约第 34-36 行）：

```xml
  <block wx:if="{{ui.mcType == 1008}}">
    <pub-facilities bind:setTop='onInputFocus' bind:sendMsg='onSendMessageEvent' message='{{message}}' newMessageId='{{newMessageId}}'></pub-facilities>
  </block>
```

替换为：

```xml
  <block wx:if="{{ui.mcType == 1008}}">
    <public-facilities message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
```

- [ ] **Step 5: 在最后 `</template>` 之前追加所有新组件渲染块**

在文件末尾 `</template>` 之前添加：

```xml
  <block wx:if="{{ui.mcType == 1018}}">
    <rental-card message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
  <block wx:if="{{ui.mcType == 1020}}">
    <new-shop-checkin message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
  <block wx:if="{{ui.mcType == 1021}}">
    <parking-bind-plate message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
  <block wx:if="{{ui.mcType == 1022}}">
    <parking-unbind-plate message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
  <block wx:if="{{ui.mcType == 1023}}">
    <parking-input-plate message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
  <block wx:if="{{ui.mcType == 1024}}">
    <parking-find-car message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
  <block wx:if="{{ui.mcType == 1025}}">
    <activity-record message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
  <block wx:if="{{ui.mcType == 4002}}">
    <huiju-baby message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
  <block wx:if="{{ui.mcType == 4003}}">
    <huiju-news message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
  <block wx:if="{{ui.mcType == 4005}}">
    <receive-card message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
  <block wx:if="{{ui.mcType == 4006}}">
    <refund-exchange message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
  <block wx:if="{{ui.mcType == 4007}}">
    <points-exchange-gift message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
  <block wx:if="{{ui.mcType == 4011}}">
    <jifenFangshi message='{{message}}' newMessageId='{{newMessageId}}' />
  </block>
```

- [ ] **Step 6: Commit**

```bash
git add views/consumeAssistant2.0/modules/chat-page/mc.wxml
git commit -m "feat: mc.wxml 替换旧组件渲染逻辑，追加新组件渲染分发"
```

---

### Task 23: 修改 chat.js — 添加 handleMcData 图片处理

**Files:**

- Modify: `views/consumeAssistant2.0/pages/chat/chat.js`

- [ ] **Step 1: 找到 handleMcData 方法中的 return item**

在 `chat.js` 中搜索 `handleMcData` 方法，找到其中 `return item` 这一行。

- [ ] **Step 2: 在 return item 之前插入图片处理逻辑**

```js
// discover-shop / new-shop-checkin logo & banner 处理
if (item.mcType == 1006 || item.mcType == 1020) {
  if (item.mcObj.shops) {
    item.mcObj.shops = item.mcObj.shops.map(s => ({
      ...s,
      logo: this.formatImgUrl(s.logo),
      banner: this.formatImgUrl(s.banner),
    }))
  }
}
// huiju-baby 图片处理
if (item.mcType == 4002) {
  if (item.mcObj.image) item.mcObj.image = this.formatImgUrl(item.mcObj.image)
  if (item.mcObj.shopLogo) item.mcObj.shopLogo = this.formatImgUrl(item.mcObj.shopLogo)
}
// huiju-news 封面图处理
if (item.mcType == 4003) {
  if (item.mcObj.list) {
    item.mcObj.list = item.mcObj.list.map(n => ({
      ...n,
      photo: this.formatImgUrl(n.photo),
    }))
  }
}
// points-exchange-gift 礼品图处理
if (item.mcType == 4007) {
  if (item.mcObj.list) {
    item.mcObj.list = item.mcObj.list.map(g => ({
      ...g,
      giftImage: this.formatImgUrl(g.giftImage),
    }))
  }
}
```

- [ ] **Step 3: Commit**

```bash
git add views/consumeAssistant2.0/pages/chat/chat.js
git commit -m "feat: chat.js handleMcData 添加图片 CDN 处理逻辑"
```

---

## 注意事项（执行时参考）

1. Task 19（card-title）应在 Task 2-18 之前执行，因为多个业务组件的 `.json` 引用了它
2. Task 1（park-confirm-dialog）应在 Task 8/9/10 之前执行，因为停车三个组件依赖它
3. `receive-card` 的入口文件是 `index`，而非 `receive-card`，chat.json 中路径已按此处理
4. 各组件 `.wxml` 中 chat-text 插入位置：**最外层容器的最后一个子元素**，需手动找到文件最外层闭合 `</view>` 的位置
