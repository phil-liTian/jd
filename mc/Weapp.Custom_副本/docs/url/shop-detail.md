# 店铺详情 URL 知识

> 本文整理"店铺详情"页在不同商场的 H5 / 小程序页面映射，以及在本项目中的标准跳转拼接方式。
> 数据源参考：`docs/url_knowledge_base.txt`（共 8641 行，按"商场 + H5 链接 + 小程序地址 + Meta"组织）。

## 1. 本项目（新天地V3）的标准跳转

**H5 链接模板**：

```
a/hui/{mallId}/shop/detail?id={shopId}
```

- `{mallId}`：商场 ID，通过 `getApp().globalData.mallId` 获取
- `{shopId}`：店铺 ID，由 `shop-card` 组件点击事件 `cardtap` 的 `detail.shopId` 透出
- `id` 是参数名（**不是 `shopId`**），与项目内 40+ 处历史用法一致

**实际拼接代码**（[`home-explore/index.js`](../../custom/新天地V3/extra/components/home-explore/index.js:42)）：

```js
const shopId = (e && e.detail && e.detail.shopId) || ''
if (shopId) {
  const mallId = (getApp() && getApp().globalData && getApp().globalData.mallId) || ''
  goRoutePage(`a/hui/${mallId}/shop/detail?id=${shopId}`)
}
```

> `goRoutePage` 会自动解析 `a/...` 路径并拼接 `mallcoo` 域名，H5 链接最终为 `https://m.mallcoo.cn/a/hui/{mallId}/shop/detail?id={shopId}`。

## 2. 数据来源（shop-card 自助跳转）

`explore-food` / `home-new-shops` → `shop-card` 统一通过 `item` 业务对象透传，跳转已下沉到 shop-card 内部：

| 层级 | 文件 | 改动 |
|------|------|------|
| 1. 调用方模板 | [`explore-food/index.wxml`](../../custom/新天地V3/extra/components/home-explore/explore-food/index.wxml) [`home-new-shops/index.wxml`](../../custom/新天地V3/extra/components/home-new-shops/index.wxml) | 都只透传一个 `item="{{item}}"` 字段 |
| 2. 组件 JS | [`shop-card/index.js`](../../custom/新天地V3/extra/components/shop-card/index.js) | 接收 `item` prop，`onTap` 内部从 `item.shopId` 拼 URL 调 `goRoutePage`；**无 shopId 时不跳转**（如 `home-new-shops` 暂无店铺 ID） |
| 3. 组件模板 | [`shop-card/index.wxml`](../../custom/新天地V3/extra/components/shop-card/index.wxml) | 渲染时从 `item.image` / `item.title` 取值 |
| 4. 父组件 | [`home-explore/index.js`](../../custom/新天地V3/extra/components/home-explore/index.js) | **不再处理店铺跳转**，`onShopCardTap` 已删除；`bindcardtap` 也已从 wxml 移除 |

**核心收益**：店铺详情跳转逻辑完全封装在 `shop-card` 内，调用方零感知。

**item 数据结构**：`{ image, title, shopId, hasDiscount, openingTime, link }`
- `image` / `title` 必传（用于渲染）
- `shopId` 可选（传入时点击跳店铺详情）
- `hasDiscount` / `openingTime` / `link` 业务字段，按需使用

> ⚠️ 命名规范见[`.joycode/rules/dataset-naming.md`](../../.joycode/rules/dataset-naming.md)：WXML `data-*` / JS dataset 字段一律小驼峰；自定义组件 prop 一律 kebab-case；业务数据对象（`item`）字段一律小驼峰。

## 3. 其它商场的等价映射（来自 url_knowledge_base.txt 节选）

| 商场 | H5 链接 | 小程序地址 | Meta |
|------|---------|------------|------|
| 光环集团 | `https://m.mallcoo.cn/a/home/10008/shop/detail` | `views/shop/detail_c/detail` | `businessSrc=34` |
| 香港置地 | `https://m.mallcoo.cn/a/hui/10008/shop/detail` | `views/shop/detail_c/detail` | （H5 通用） |

> 不同商场的 H5 域名可能为 `a/home/{mallId}/shop/detail` 或 `a/hui/{mallId}/shop/detail`，但**参数都是 `id=...`**，不要写成 `shopId=...`。

## 4. 常见错误对照表

| 错误写法 | 正确写法 | 影响 |
|----------|----------|------|
| `?shopId=${shopId}` | `?id=${shopId}` | 后端 / H5 路由拿不到店铺 ID，跳到错误页或空详情 |
| `data-shop-id` | `data-shopId` | JS 端 `e.currentTarget.dataset.shopId` 仍能工作（小程序自动转），但与项目 dataset 命名规则不一致 |
| `const shopId = ds['shop-id']` | `const shopId = ds.shopId` | dataset 字段一律小驼峰，WXML 中连字符写法只在 WXML 端呈现 |

## 5. 反查路径

- 全量 H5 / 小程序映射：`docs/url_knowledge_base.txt`（8641 行）
- 编码规范（dataset / prop / class 命名）：[`.joycode/rules/`](../../.joycode/rules/README.md)
- 路由工具函数：`Mall/utils/goRoutePage`（自动解析 `a/...` 路径并拼域名）