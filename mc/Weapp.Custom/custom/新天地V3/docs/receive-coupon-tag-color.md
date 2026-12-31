`guide-skip-tap` 

# 领取券 SubTitle 标签显示逻辑说明

## 背景

`views/coupon/mycoupon`（我的优惠券）中"领取优惠券"Tab 的卡片左上角标签（`receive-coupon-item__tag`），
显示逻辑与 `views/activity/list` → `extra/components/activity-item` 中的标签保持一致：
**命中专享前缀时显示对应 icon 图片，否则显示三色循环文字标签。**

---

## 优先级规则

| 条件                                             | 渲染方式                                          |
| ------------------------------------------------ | ------------------------------------------------- |
| `item.SubTitle` 前 2 字命中 `LABEL_ICON_MAP` | `<image>` 显示对应专享图标                      |
| `item.SubTitle` 存在但未命中                   | `<view>` + `tag-color-{index%3}` 三色文字标签 |
| `item.SubTitle` 为空                           | 不渲染                                            |

---

## 专享图标映射（LABEL_ICON_MAP）

与 `extra/utilsv3/common.js` 中的同名常量保持同步：

| 前缀（前2字） | 图标 URL                                                                   |
| ------------- | -------------------------------------------------------------------------- |
| 业主          | `https://i1.mallcoo.cn/sp_mall/81c4h0d6-e54e-4670-a698-03c4acb34ed6.png` |
| 办公          | `https://i1.mallcoo.cn/sp_mall/84c0hca3-9446-4300-ac2e-6e958af48a9c.png` |
| 黑金          | `https://i1.mallcoo.cn/sp_mall/8ac9h4b5-f6f1-4fc9-b5a0-c2de91a3ec08.png` |
| 白金          | `https://i1.mallcoo.cn/sp_mall/87c2h5c2-6d80-4773-85db-15ae213a6e7d.png` |
| 金卡          | `https://i1.mallcoo.cn/sp_mall/88c0h865-aa71-47e2-b772-726d18edb847.png` |

---

## 三色循环规则（普通文字标签）

背景色按列表下标对 3 取模循环：

| `index % 3` | 背景色      | 说明 |
| ------------- | ----------- | ---- |
| 0             | `#F7BF89` | 深橙 |
| 1             | `#F7D0A9` | 中橙 |
| 2             | `#FEE8D3` | 浅米 |

文字色统一为 `#8D4C0D`。

---

## 实现方式

### JS（`views/coupon/mycoupon/index.js`）

`getReceiveList()` 处理每条数据时，用 `SubTitle` 前两字查映射表预计算 `subTitleIcon`：

```js
// 文件顶部定义映射（与 extra/utilsv3/common.js 保持同步）
var LABEL_ICON_MAP = {
  '业主': '...',
  '办公': '...',
  // ...
}

// getReceiveList 处理循环中
proList[i].subTitleIcon = LABEL_ICON_MAP[(proList[i].SubTitle || '').substring(0, 2)] || ''
```

> 计算在 JS 中完成，避免在 WXML 中做字符串切片操作。

### WXML（`views/coupon/mycoupon/index.wxml`）

```wxml
<image wx:if="{{item.SubTitle && item.subTitleIcon}}" class="receive-coupon-item__tag-icon" src="{{item.subTitleIcon}}" mode="widthFix" />
<view wx:elif="{{item.SubTitle}}" class="receive-coupon-item__tag tag-color-{{index % 3}}">{{item.SubTitle}}</view>
```

### SCSS（`views/coupon/mycoupon/index.scss`）

```scss
// 专享图标图片（与 act-tag-icon 同规格）
&__tag-icon {
  position: absolute;
  top: 28rpx;
  left: 30rpx;
  display: block;
  width: 130rpx;
  height: auto;
  z-index: 1;
}

// 普通文字标签
&__tag {
  position: absolute;
  top: 32rpx;
  left: 30rpx;
  padding: 0 14rpx;
  font-size: 20rpx;
  line-height: 32rpx;
  border-radius: 20rpx;
  color: #8D4C0D;
  z-index: 1;
}

// 三色循环
.tag-color-0 { background: #F7BF89; }
.tag-color-1 { background: #F7D0A9; }
.tag-color-2 { background: #FEE8D3; }
```

---

## 与 activity-item 的对比

| 维度           | activity-item                        | mycoupon                        |
| -------------- | ------------------------------------ | ------------------------------- |
| 数据来源       | `item.ActLabels`（字符串数组）     | `item.SubTitle`（单个字符串） |
| icon 判断      | `formatLabels` 在 JS 中处理        | JS 中预计算 `subTitleIcon`    |
| typeIndex 来源 | `formatLabels` 按 `idx % 3` 计算 | WXML 直接用 `index % 3`       |
| 颜色变量       | 定义在 `activity-item/index.scss`  | 定义在 `mycoupon/index.scss`  |

---

## 涉及文件

| 文件                                 | 改动内容                                                                         |
| ------------------------------------ | -------------------------------------------------------------------------------- |
| `views/coupon/mycoupon/index.js`   | 文件顶部新增 `LABEL_ICON_MAP`；`getReceiveList` 中追加 `subTitleIcon` 字段 |
| `views/coupon/mycoupon/index.wxml` | 专享 icon 图片 + 普通三色标签的条件分支渲染                                      |
| `views/coupon/mycoupon/index.scss` | 新增 `&__tag-icon`；`&__tag` 补充 `padding`/`color`/`border-radius`    |
