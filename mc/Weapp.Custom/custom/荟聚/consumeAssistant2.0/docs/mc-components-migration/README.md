# 消费助手 2.0 定制组件接入总结

> 本次迁移：将 `miniprogram-2/components/` 下的定制业务组件批量接入主项目消费助手 2.0

---

## 一、接入组件清单

### 辅助组件（公共依赖）

| 组件名                | 目标路径                                             | 说明                           |
| --------------------- | ---------------------------------------------------- | ------------------------------ |
| `card-title`          | `components/card-title/card-title`                   | 卡片标题，多个业务组件依赖     |
| `park-confirm-dialog` | `components/park-confirm-dialog/park-confirm-dialog` | 停车确认弹窗，parking 组件依赖 |
| `PlateKeyBoard`       | `components/PlateKeyBoard/`                          | 车牌键盘，覆盖更新             |

### 业务组件（mcType 路由）

| 组件名                 | mcType   | 标签名                 | 入口文件                           |
| ---------------------- | -------- | ---------------------- | ---------------------------------- |
| `parking-payment`      | 1004     | `parking-payment`      | parking-payment.wxml               |
| `discover-shop`        | **4001** | `discover-shop`        | discover-shop.wxml                 |
| `activity-display`     | 1007     | `activity-display`     | activity-display.wxml              |
| `public-facilities`    | 1008     | `public-facilities`    | public-facilities.wxml（覆盖更新） |
| `rental-card`          | 1018     | `rental-card`          | rental-card.wxml                   |
| `new-shop-checkin`     | 1020     | `new-shop-checkin`     | new-shop-checkin.wxml              |
| `parking-bind-plate`   | 1021     | `parking-bind-plate`   | parking-bind-plate.wxml            |
| `parking-unbind-plate` | 1022     | `parking-unbind-plate` | parking-unbind-plate.wxml          |
| `parking-input-plate`  | 1023     | `parking-input-plate`  | parking-input-plate.wxml           |
| `parking-find-car`     | 1024     | `parking-find-car`     | parking-find-car.wxml              |
| `activity-record`      | 1025     | `activity-record`      | activity-record.wxml               |
| `huiju-baby`           | 4002     | `huiju-baby`           | huiju-baby.wxml                    |
| `huiju-news`           | 4003     | `huiju-news`           | huiju-news.wxml                    |
| `receive-card`         | 4005     | `receive-card`         | **index**.wxml（入口特殊）         |
| `refund-exchange`      | 4006     | `refund-exchange`      | refund-exchange.wxml               |
| `points-exchange-gift` | 4007     | `points-exchange-gift` | points-exchange-gift.wxml          |
| `jifenFangshi`         | 4011     | `jifenFangshi`         | jifenFangshi.wxml                  |

> **注意**：`huiju-welcome`（mcType 1010/1011）本次**不接入**，保留原有逻辑。

---

## 二、接入规则（每个组件必须执行）

### 1. 文件迁移

```bash
cp -r /Users/yangbinbin18/WeChatProjects/miniprogram-2/components/<组件名> \
  views/consumeAssistant2.0/components/<组件名>
```

### 2. utils 路径修复

miniprogram-2 中引用路径为：

```js
../../utils/util.js
```

主项目对应路径为：

```js
../../../../utils/common.js
```

批量替换命令：

```bash
sed -i '' 's|../../utils/util.js|../../../../utils/common.js|g' \
  views/consumeAssistant2.0/components/<组件名>/<文件>.js
```

### 3. 组件 .json 文件标准格式

每个组件的 `.json` 文件必须包含：

```json
{
  "component": true,
  "usingComponents": {
    "card-title": "../card-title/card-title",
    "chat-text": "../chat-text/chat-text"
  }
}
```

> 如果原 json 中有子组件使用**绝对路径**（如 `/components/xxx`），需改为相对路径 `../xxx`。

### 4. chat-text 集成（AI 总结文案）

每个组件 `.wxml` 最外层 `</view>` **之前**插入：

```xml
<view class="bottom_text">
  <chat-text ui='{{message.ui}}' message='{{message}}'></chat-text>
</view>
```

> **停车三件套特殊结构**：`parking-bind-plate` / `parking-unbind-plate` / `parking-input-plate` 的
> `park-pop` / `park-confirm-dialog` 是最外层 view 的**兄弟节点**，chat-text 需插入最外层 `</view>`
> 之前，弹窗标签保留在外层不变。

### 5. 暂不绑定业务事件

所有新组件在 `mc.wxml` 中**暂不添加 `bind:xxx` 事件**，等后续确认交互逻辑后补充。

---

## 三、需修改的四个核心文件

### 3.1 messageConfig.js

**路径**：`views/consumeAssistant2.0/wfc/client/messageConfig.js`

追加注册新的 mcType（本次新增 14 个）：

```js
{
  flag: PersistFlag.Persist_And_Count,
  name: 'mc4001',
  encrypt: false,
  type: 4001,
  clazz: mcMessageContent,
},
// 依此类推：1018 / 1020 / 1021 / 1022 / 1023 / 1024 / 1025
// 4002 / 4003 / 4005 / 4006 / 4007 / 4011
```

### 3.2 chat.json

**路径**：`views/consumeAssistant2.0/pages/chat/chat.json`

在 `usingComponents` 中追加所有新组件标签，路径格式：

```json
"组件标签名": "/views/consumeAssistant2.0/components/<组件目录>/<入口文件名>"
```

完整已注册列表见文件末尾（card-title 至 jifenFangshi，共 19 个新增）。

### 3.3 mc.wxml

**路径**：`views/consumeAssistant2.0/modules/chat-page/mc.wxml`

每个新 mcType 新增一个渲染块：

```xml
<block wx:if="{{ui.mcType == 4001}}">
  <discover-shop message='{{message}}' newMessageId='{{newMessageId}}' />
</block>
```

**特殊处理**：

- `mcType 1006`：保留旧 template 逻辑（无 version 字段时走旧模板）
- `mcType 1004/1007/1008`：替换为新组件（`parking-payment` / `activity-display` / `public-facilities`）

### 3.4 chat.js（handleMcData 图片处理）

**路径**：`views/consumeAssistant2.0/pages/chat/chat.js`

对有图片字段的 mcType 在 `handleMcData` 中追加 `formatImgUrl` 处理：

| mcType                      | 处理的图片字段           |
| --------------------------- | ------------------------ |
| 4001 (discover-shop)        | `shopLogo`、`shopImages` |
| 1020 (new-shop-checkin)     | `shopLogo`、`shopImages` |
| 4002 (huiju-baby)           | `shopLogo`               |
| 4003 (huiju-news)           | `coverImg`               |
| 4007 (points-exchange-gift) | `giftImage`              |

---

## 四、关键决策记录

| 决策                    | 内容                                                                            |
| ----------------------- | ------------------------------------------------------------------------------- |
| discover-shop 的 mcType | 使用 **4001**，不使用 1006（1006 保留旧商户逻辑）                               |
| huiju-welcome           | mcType 1010/1011 **本次不接入**，保留原有 welcome-message 和 chat-recommend     |
| 业务事件                | 所有新组件暂不绑定 bind:xxx，等交互逻辑确认后补充                               |
| chat-text               | 每个组件必须集成，承接 AI 总结文案，支持 markdown 和 loading 状态               |
| 路径规范                | 组件内部子组件引用一律用相对路径（`../xxx`），禁止绝对路径（`/components/xxx`） |
| 提交方式                | 所有变更统一一次性 commit，禁止逐步提交                                         |

---

## 五、待办事项

- [ ] 在微信开发者工具中编译验证，检查所有组件路径解析正常
- [ ] 逐一确认各组件的业务事件交互逻辑（bind:xxx），补充 mc.wxml 事件绑定
- [ ] 在 chat.js / chat.wxml 中补充对应事件处理方法
- [ ] huiju-welcome（mcType 1010/1011）接入排期
- [ ] 执行统一 commit：`git add . && git commit -m "feat: 定制组件批量迁移接入消费助手2.0"`

---

## 六、组件目录结构参考

```
views/consumeAssistant2.0/components/
├── card-title/               # 辅助：卡片标题
├── park-confirm-dialog/      # 辅助：停车确认弹窗
├── PlateKeyBoard/            # 辅助：车牌键盘（覆盖更新）
├── parking-payment/          # mcType 1004
├── discover-shop/            # mcType 4001
├── activity-display/         # mcType 1007
├── public-facilities/        # mcType 1008（覆盖更新）
├── rental-card/              # mcType 1018
├── new-shop-checkin/         # mcType 1020
├── parking-bind-plate/       # mcType 1021
├── parking-unbind-plate/     # mcType 1022
├── parking-input-plate/      # mcType 1023
├── parking-find-car/         # mcType 1024
├── activity-record/          # mcType 1025
├── huiju-baby/               # mcType 4002
├── huiju-news/               # mcType 4003
├── receive-card/             # mcType 4005（入口为 index）
├── refund-exchange/          # mcType 4006
├── points-exchange-gift/     # mcType 4007
└── jifenFangshi/             # mcType 4011
```
