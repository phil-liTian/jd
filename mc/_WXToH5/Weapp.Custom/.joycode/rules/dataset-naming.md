# dataset 命名规范

本文档规定 WXML `data-*` 属性写法与 JS `e.currentTarget.dataset` 字段命名约定。

---

## 1. 规则

**WXML 中 `data-*` 属性名 与 JS 端 `e.currentTarget.dataset.xxx` 读取的字段名 一律使用小驼峰(camelCase)。**

```wxml
<!-- ✅ 正确 -->
<view
  bindtap="onTap"
  data-shopId="{{item.shopId}}"
  data-hasDiscount="{{item.hasDiscount}}"
  data-openingTime="{{item.openingTime}}"
/>
```

```javascript
// ✅ 正确:取出来就是小驼峰
onTap (e) {
  const { shopId, hasDiscount, openingTime } = e.currentTarget.dataset
}
```

```wxml
<!-- ❌ 错误:data-* 用 kebab-case 写,JS 端会被强行转为小驼峰,容易写错/踩坑 -->
<view
  bindtap="onTap"
  data-shop_id="{{item.shopId}}"
  data-has_discount="{{item.hasDiscount}}"
/>
```

```javascript
// ❌ 错误:同一字段在 WXML 用下划线、JS 用驼峰,两边对不上
onTap (e) {
  const { shop_id, hasDiscount } = e.currentTarget.dataset
}
```

---

## 2. 与其他命名规则的差异

| 场景 | 命名风格 | 示例 |
|------|----------|------|
| 组件 prop / 数据字段 / 变量 / 函数 | **小驼峰** | `shopId`、`hasDiscount` |
| WXML 普通属性(如 `class`、`bindtap`) | **kebab-case** | `bindtap`、`scroll-y` |
| WXML 自定义组件 prop 绑定 | **kebab-case** | `shop-id="{{x}}"`、`opening-time="{{x}}"` |
| **WXML `data-*` 属性 / JS dataset 字段** | **小驼峰** | `data-shopId`、`e.currentTarget.dataset.shopId` |
| SCSS class | **kebab-case** | `card-item`、`tab-line` |

注意:**普通 prop 绑定** 在 WXML 上必须写成 kebab-case(`shop-id="..."`),这是小程序硬性要求;**`data-*` 属性不受此限制**,应保持小驼峰,以便与 JS 端字段名直接对齐。

---

## 3. Why

**Why:** WXML 的 `data-*` 属性在 JS 端被读取时,小程序会按规则转换:连字符 `-` 会被忽略并把后续字符转大写(等价于自动转 camelCase)。因此**WXML 写 `data-shop-id`,JS 端取到的是 `dataset.shopId`**,而**WXML 写 `data-shop_id` 则不会自动转换**,JS 端必须老老实实写 `dataset.shop_id`,两边一旦不一致就会拿不到值。

**How to apply:**
- WXML 写 `data-*` 时,直接用小驼峰名(如 `data-shopId="..."`)。
- JS 读取时同步用小驼峰(`e.currentTarget.dataset.shopId`)。
- 遇到「WXML 写 kebab-case + JS 写小驼峰」的历史代码,统一改为两端都小驼峰。

---

## 4. 首次修复位置

`custom/新天地V3/extra/components/home-explore/explore-food/index.wxml` —— 原写法 `data-shop-id/data-has-discount/data-opening-time` + JS 端 `e.currentTarget.dataset.shopId/hasDiscount/openingTime`,虽然能跑通(小程序会自动转),但违反本规则,统一改为 `data-shopId/data-hasDiscount/data-openingTime`。