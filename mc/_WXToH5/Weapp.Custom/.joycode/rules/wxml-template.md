# WXML / Template 编码规范

本文档汇总项目中所有 WXML 模板书写相关的硬性规范。

---

## 1. 禁止使用 `<text>` 标签

在 WXML 中**禁止使用** `<text>` 标签,统一改用 `<view>` 标签。

**Why:** 项目规范统一,避免 text 标签在某些场景下的样式差异与行为不一致问题。

**How to apply:** 每次写 WXML 时,所有文本节点一律使用 `<view>` 包裹,不得出现 `<text>` 标签。

---

## 2. WXML `{{}}` 模板表达式限制

WXML 的 `{{}}` 模板表达式**不支持方法调用**,以下写法均会报错或无效:

```wxml
<!-- ❌ 禁止 -->
class="{{arr.indexOf(item) > -1 ? 'active' : ''}}"
wx:if="{{list.filter(x => x.id === id).length}}"
```

**解决方案:预计算 map 对象,在 JS 中维护,WXML 只做属性访问。**

```javascript
// JS 中维护 map
_toMap(arr) {
  const map = {}
  arr.forEach(name => { map[name] = true })
  return map
},

onTagTap(e) {
  // ...
  this.setData({ tempSelected: temp, tempSelectedMap: this._toMap(temp) })
},
```

```wxml
<!-- ✅ 正确:属性访问 -->
class="{{tempSelectedMap[item.name] ? 'tag-item-active' : ''}}"
wx:if="{{tempSelectedMap[item.name]}}"
```

**Why:** 微信小程序 WXML 模板引擎仅支持基本运算符和属性访问,不执行 JS 方法调用。

**How to apply:** 凡是需要在 WXML 中判断"某项是否在数组中",都在 JS 里同步维护一个 `xxxMap` 对象,WXML 用 `map[key]` 访问。

**首次修复位置:** `custom/光环集团/views/user/pet/components/pet-tag-select/index.wxml` — 标签选中高亮判断从 `tempSelected.indexOf(item.name) > -1` 改为 `tempSelectedMap[item.name]`。

---

## 3. 模板策略模式(代替 switch)

**用策略模式配合 `template` 代替 `switch` 写法。**

---

## 4. 横滑列表结构规范

后续处理横向滚动列表时,应参考以下结构模式(来源:home-member-zone 组件调整)。

**Why:** 当一个面板容器内需要根据 Tab/条件切换多个横滑列表时,把滚动职责统一放在外层容器,内部各列表只负责内容排布,结构更清晰、避免每个列表都单独维护滚动属性。

**How to apply:**

**WXML 结构:**
- 外层滚动容器用 `scroll-view`,加 `scroll-x enhanced show-scrollbar="{{false}}"` 承担横向滚动。
- 内部各个列表(可用 `wx:if` 切换)用普通 `view`,不再自己滚动。

**SCSS 结构:**
- 外层滚动容器:`white-space: nowrap; box-sizing: border-box;`,并隐藏滚动条 `&::-webkit-scrollbar { display: none; }`。
- 内部列表:`display: inline-block; white-space: nowrap; box-sizing: border-box;`,作为内联内容随外层滚动。

**左右边界处理(前后 pad block 方案):**

用真实占位 view 而非 `padding-left` / `&::after` 伪元素处理左右边界,避免 `:last-child` / `:last-of-type` 等伪类在小程序 wxss 中不可靠的问题。

**WXML 结构:** scroll-view 内首尾各放一个占位 view,中间是 `wx:for` 的 item:

```xml
<scroll-view class="list" scroll-x enhanced show-scrollbar="{{false}}">
  <view class="list-pad-left"></view>
  <view class="list-item" wx:for="{{list}}" wx:key="id">...</view>
  <view class="list-pad-right"></view>
</scroll-view>
```

**SCSS 结构:**
- 左 pad:宽度 = 左边距(如 `32rpx`)。
- 右 pad:宽度 = 右边距 - item 的 `margin-right`(如右边距 32rpx、item margin-right 16rpx,则右 pad = 16rpx)。
- item:统一 `margin-right` 做项间距,**无需** `:last-child { margin-right: 0 }`(因末尾始终是 pad block,伪类选不中最后一个 item)。
- 两个 pad 与 item 均 `display: inline-block; vertical-align: top;`。

**Why:** 小程序 wxss 对 `:last-child` / `:last-of-type` 等结构伪类支持不稳定,当列表前后有占位元素时伪类会选错目标。用前后 pad block 承担边界留白,所有 item 统一 margin 间距,不依赖任何伪类,渲染稳定可靠。右 pad 宽度减去 margin-right 是为了与左 pad 视觉对称(左 32,右 = pad16 + margin16 = 32)。

**How to apply:** 凡横滑列表需要左右等距留白,一律用前后 pad block,不要用 `padding-left` + `&::after` + `:last-child` 组合。