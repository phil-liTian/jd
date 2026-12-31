---
name: dataset 命名小驼峰规范
description: 微信小程序 WXML data-* 与 JS dataset 字段一律小驼峰，与 prop 的 kebab-case 区分
type: feedback
---

WXML 中 `data-*` 属性与 JS 端 `e.currentTarget.dataset.*` 字段一律使用**小驼峰**（camelCase），与组件 prop 的 kebab-case 区分。

**Why:** 小程序对 `data-*` 做了自动 camelCase 转换（`data-shop-id` → `dataset.shopId`），所以两种写法在 JS 端都能工作。但项目内 `dataset 大对象丢字段` 这个 bug 表明，连字符写法在跨字段归一化时容易走 default 策略导致字段丢失。统一小驼峰可避免该类隐患。

**How to apply:** 写 `data-*` 时直接写 `data-shopId` / `data-hasDiscount` / `data-openingTime`，JS 端通过 `e.currentTarget.dataset.shopId` 取值（不要写成 `ds['shop-id']`）。

详细规则见：[`.joycode/rules/dataset-naming.md`](../rules/dataset-naming.md)
首次落地位置：`custom/新天地V3/extra/components/shop-card/index.wxml`