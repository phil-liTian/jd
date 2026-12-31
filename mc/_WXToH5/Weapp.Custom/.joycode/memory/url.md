---
name: 通用 H5 跳转 URL 规范
description: >-
  项目内 H5 URL 统一用 getPageUrl 拼装(pre/next→domain/a/pre/mallId/next)，query 后置；源头
  Mall/utils/route/routeConfig.js
type: project
---

`getPageUrl(paths)` 来自 `custom/<项目>/extra/extraUtils/extraUtils.js`：内部 `url = ${domain}a/${pre}/${mallId}/${next}`（next 空省略），返回 `{ [name]Url }`。`domain`/`mallId` 来自 `getApp().globalData`，业务代码不直接写 `${domain}a/...`。**Why:** 项目内 158+ 处用法，事实标准。`pre`/`next` 合法值源自 [`Mall/utils/route/routeConfig.js`](Mall/utils/route/routeConfig.js) 各业务数组条目（含 `rule` H5 正则、`path`、`meta.businessSrcKey` query 主键）。调用：`getPageUrl([{ name: 'detail', pre: 'home', next: 'shop/detail' }])` → `{ detailUrl }`；跳转 `goRoutePage(\`${detailUrl}?id=${shopId}\`)`。

## 常用 pre/next

店铺 home/shop/detail/id；文章详情 content/article/detail/id；文章列表 content/article/List（大写 L）/categoryId；优惠 hui/promotion/detail/id；活动 V2 hui/activity/detailV2/id；换礼 gift/detail/id；换礼列表 gift/''（空）/-；团购 tuan/tuan/detail/id；商品 shopping/product/detail/id。实际以 routeConfig.js 为准。