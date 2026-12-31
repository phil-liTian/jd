# 设计规格：天环广场个人中心-升级礼组件

**日期：** 2026-06-04  
**组件：** `custom/天环广场/extra/components/mc-member-level`  
**配置中心 key：** `天环广场-小程序-个人中心-升级礼`（归属 `mcMemberLevel`）

---

## 一、需求概述

在 `mc-member-level` 组件的等级弧线和升级条件文字下方，新增"升级礼"礼品展示区：

- 支持后台按卡等级（CardLevel）配置礼品内容，每项包含图片、文案、跳转链接、排序
- 礼品卡片横向排列，一屏能展示时隐藏横滑条，内容超出时显示
- 当前用户等级与正在查看的等级不符时，礼品卡片不可点击跳转

---

## 二、配置中心数据结构

**key：** `天环广场-小程序-个人中心-升级礼`（随 `mcMemberLevel` 一并下发）

```json
{
  "list": [
    {
      "cardLevel": 2,
      "gifts": [
        { "image": "https://...", "desc": "HR赫莲娜面霜体验装 5ml", "link": "https://...", "sort": 1 },
        { "image": "https://...", "desc": "YSL自由之水体验装5ml", "link": "https://...", "sort": 2 }
      ]
    },
    {
      "cardLevel": 3,
      "gifts": [
        { "image": "https://...", "desc": "CPB肌肤之华体验装", "link": "https://...", "sort": 1 }
      ]
    }
  ]
}
```

**字段说明：**

| 字段 | 类型 | 说明 |
|------|------|------|
| `cardLevel` | number | 卡等级，与接口 `MemberCardConfigList[].CardLevel` 对应 |
| `gifts[].image` | string | 礼品图片 URL |
| `gifts[].desc` | string | 礼品文案，最多两行展示 |
| `gifts[].link` | string | 点击跳转链接（mallcoo 路由） |
| `gifts[].sort` | number | 排序，数字越小越靠前 |

---

## 三、组件数据流

### 3.1 新增 data 字段

```js
{
  upgradeGiftConfig: [],   // 配置中心原始 list
  upgradeGifts: [],        // 当前查看等级对应的礼品列表（已排序）
  currentCardLevel: null,  // 当前用户卡等级（来自 getMemberRaidersCard 接口）
  viewingCardLevel: null,  // 正在查看的卡等级（初始 = 当前，切换后更新）
  showScrollbar: false,    // 是否显示横滑条
  scrollbarThumbWidth: 0,  // 横滑条拇指宽度百分比（0~100）
}
```

### 3.2 初始化流程

```
init()
  ├── 并行请求：getMemberRaidersCard() + getMallCardUpCondition() + 配置中心数据
  ├── _processData()：解析等级、升级条件（现有逻辑保留）
  │     └── 记录 currentCardLevel，初始化 viewingCardLevel = currentCardLevel
  └── _processGiftConfig()：解析礼品配置
        └── 根据 viewingCardLevel 过滤并排序 → upgradeGifts
```

配置中心数据来源：`templateMapping_c.js` 中 `mcMemberLevel` 的 convert 函数接收后台下发数据，其中包含升级礼配置字段。

### 3.3 礼品列表更新时机

每次 `viewingCardLevel` 变化（若未来支持等级切换）时，重新过滤 `upgradeGiftConfig` 更新 `upgradeGifts`。当前版本 `viewingCardLevel` 固定为当前用户等级。

---

## 四、UI 结构

```
mc-member-level
  ├── .canvas-wrapper          现有：等级弧线 Canvas
  ├── .upgrade-info            现有：升级/保级条件文字
  └── .upgrade-gifts           新增：升级礼区域（wx:if="{{upgradeGifts.length > 0}}"）
        ├── scroll-view[scroll-x] .gift-scroll
        │     └── .gift-list
        │           └── .gift-item × N（wx:for="{{upgradeGifts}}"）
        │                 ├── .gift-subtit-wrap  升级礼徽标（背景图）
        │                 │     └── text "升级礼"
        │                 ├── image .gift-img
        │                 └── text .gift-desc（最多两行，line-clamp: 2）
        └── .scrollbar-wrap（wx:if="{{showScrollbar}}"）
              ├── .scrollbar-track
              └── .scrollbar-thumb（width: {{scrollbarThumbWidth}}%）
```

### 礼品卡片尺寸（参照设计稿 255px 换算为 rpx）

| 元素 | 尺寸 |
|------|------|
| 卡片宽 | 255rpx（约 510rpx，设计稿 750px 基准）|
| 卡片高 | 359rpx |
| 卡片间距 | 16rpx |
| 圆角 | 18rpx |
| 徽标背景图 | 115×61rpx，左侧负边距 -15rpx |
| 礼品图 | 宽 144rpx 左右，高自适应 |
| 描述字体 | 26rpx，line-height 1.19，color #030303 |

> 实际 rpx 值以设计稿 750px 宽为基准 ×2 换算。

---

## 五、交互逻辑

### 5.1 滚动条显示

- `scroll-view` 通过 `bindscrolltoupper` + `bindscrolltolower` 不足以判断是否需要滚动
- 改用 `wx.createSelectorQuery` 在 `upgradeGifts` 更新后查询 `.gift-list` 的实际宽度与容器宽度对比
- `listWidth > containerWidth` → `showScrollbar = true`，`scrollbarThumbWidth = containerWidth / listWidth * 100`
- `scroll-view` 的 `bindscroll` 事件更新拇指位置：`thumbLeft = scrollLeft / listWidth * 100`

### 5.2 点击禁用

- 判断条件：`viewingCardLevel !== currentCardLevel`
- 实现：给 `.gift-item` 附加 `gift-item--disabled` 类，该类设置 `pointer-events: none`
- WXML：`class="gift-item {{viewingCardLevel !== currentCardLevel ? 'gift-item--disabled' : ''}}"` 

### 5.3 点击跳转

```js
onGiftTap(e) {
  if (this.data.viewingCardLevel !== this.data.currentCardLevel) return
  const { link } = e.currentTarget.dataset
  if (!link) return
  common.goRoutePage(link)
}
```

---

## 六、配置中心接入方式

`templateMapping_c.js` 中 `mcMemberLevel` 的 `convert` 函数负责将后台配置数据传入组件。组件通过 `properties` 接收外部传入的配置数据，或在 `init()` 中读取页面级配置数据（与现有架构保持一致）。

具体接入方式参考现有 `centerCard` 组件的配置中心接入模式。

---

## 七、不在本期范围内

- 等级 Tab 切换（用户手动切换查看不同等级的升级礼）
- 礼品领取状态展示
- 动画效果
