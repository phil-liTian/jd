---
name: route-link-finder
description: Use when needing to find or build a page jump link (跳转链接) for a WeChat mini-program component or "查看更多" entry. Triggers include "跳转链接", "更多链接", "查找路由", "getPageUrl参数", "routeConfig", "goRoutePage", "跳到哪个页面", "H5链接换算小程序页面", or when a component needs a data-url for navigation.
---

# 获取跳转链接 (Route Link Finder)

本 Skill 说明在本项目中如何为组件/「查看更多」入口 **查找并构造跳转链接**,以及读到目标页面文件后 **如何确认它接收哪些参数**。

## 核心机制:H5 URL → 小程序页面

项目统一使用「H5 风格 URL」驱动跳转,再由 `routeConfig.js` 的正则规则映射到真实小程序页面路径。

```
getPageUrl([{name, pre, next}])  →  生成 H5 URL
        ↓  作为 data-url 传给点击事件
goRoutePage(url)                 →  用 routeConfig.js 的 rule 正则匹配
        ↓
navigateTo(该 rule 对应的 path)  →  完成跳转
```

### 1. getPageUrl:生成 H5 URL

源码:`custom/{项目}/extra/extraUtils/extraUtils.js`

```js
export const getPageUrl = (paths) => {
  const{ domain, mallId } = getApp().globalData
  return paths.reduce((res, item) => {
    // domain + a/ + pre + / + mallId + (/next?)
    res[`${item.name}Url`] = `${domain}a/${item.pre}/${mallId}${item.next ? `/${item.next}` : ''}`
    return res
  }, {})
}
```

用法:
```js
const urls = getPageUrl([{ name: 'detail', pre: 'content', next: 'article/detail' }])
// urls.detailUrl === `${domain}a/content/${mallId}/article/detail`
urls.detailUrl + `?id=${id}`  // 追加 query 参数
```

- `name`:返回对象里的 key 前缀,得到 `${name}Url`
- `pre`:模块段(对应 URL 中 `a/<pre>/`),常见值 `content` / `user` / `custom` / `shopping` 等
- `next`:模块内的子路径(对应 `/<mallId>/<next>`)

### 2. 如何确定 pre / next 参数

> 商场层（覆盖/新增）路由可先 `node bin/wxa.js status` 查（已解析 `config/route.js` 条目）；**全局标准路由**仍需查 `Mall/utils/route/routeConfig.js`。

去 **`Mall/utils/route/routeConfig.js`** 查:该文件按 module 分段导出
(如 `content` / `user` / `article` / `home` / `shopping` ...),每一项形如:

```js
{
  // 中文注释说明这是什么页面
  rule: '/a\\/content\\/\\d*\\/article\\/detail',   // H5 地址正则(\\d* 是 mallId)
  path: '/views/article/classify_detail/index',      // 真实小程序页面路径
  meta: { businessSrc: 14 },                          // 埋点
}
```

**换算方法:** 把 `rule` 里 `\\d*`(即 mallId)前后拆开:
- `/a/<pre>/<mallId>/<next>` → `pre` 是 mallId 前那段,`next` 是 mallId 后剩余段。
- 例:`/a\/content\/\d*\/article\/detail` → `pre: 'content'`,`next: 'article/detail'`。

**⚠️ 大文件搜索技巧(routeConfig.js 约 50KB):**
`grep_search` 工具对该文件可能因编码返回 0 匹配。请改用终端 `grep -n`:
```bash
grep -n "article" Mall/utils/route/routeConfig.js
grep -n "文章" Mall/utils/route/routeConfig.js   # 也可搜中文注释
```
或用 `read_file` 按 module 分段读取(先找到 `xxx: [` 段起始行)。

### 3. 常用文章/资讯路由(article 段)

| 页面 | rule | getPageUrl 参数 |
|------|------|-----------------|
| 文章分类 | `/a/content/{mallId}/category/List` | `{pre:'content', next:'category/List'}` |
| 文章列表 | `/a/content/{mallId}/article/List` | `{pre:'content', next:'article/List'}` |
| 文章详情 | `/a/content/{mallId}/article/detail` | `{pre:'content', next:'article/detail'}` |
| 服务列表 | `/a/content/{mallId}/service/index` | `{pre:'content', next:'service/index'}` |
| 服务详情 | `/a/content/{mallId}/service/detail` | `{pre:'content', next:'service/detail'}` |

### 4. goRoutePage:执行跳转

源码:`custom/{项目}/extra/utils/route/route.js`(即组件里 `../../../utils/route/route.js`)

组件里的两种标准写法:

**写法 A(推荐,直接 import):**
```js
import { goRoutePage } from '../../../utils/route/route.js'
// ...
onMoreTap () {
  const { moreUrl } = getPageUrl([{ name: 'more', pre: 'content', next: 'article/List' }])
  goRoutePage(moreUrl)
}
```

**写法 B(wxml data-url + 事件):**
```xml
<view bindtap="gotoPage" data-url="{{item.path}}">...</view>
```
```js
gotoPage (e) {
  const route = require('../../../utils/route/route.js')
  route.goRoutePage(e.currentTarget.dataset.url)
}
```
> 注:项目规范优先用 ESM `import`(见 `.joycode/rules/js-code.md`)。

## 读到目标页面文件后:如何确认接收哪些参数

拿到 `path`(如 `/views/article/classify_index/index`)后,打开该页面的 `index.js`,
查看 `onLoad(options)` / `properties`,确认它接收哪些 query 参数,再把参数拼到 URL 后:

```bash
# 定位页面 onLoad,看它读取哪些 options 字段
grep -n "onLoad\|options\." <path去掉开头斜杠>.js
```

常见参数:文章列表/分类页多用 `cid`(一级分类) / `scid`(二级分类) / `id`;
文章详情页用 `id`。拼接示例:`${listUrl}?cid=338&scid=339`。

## 完整实践链路(以「查看更多」跳文章列表为例)

1. 在 `routeConfig.js` 找到文章列表:`path: /views/article/classify_index/index`,rule 含 `content/.../article/List`。
2. `getPageUrl([{name:'more', pre:'content', next:'article/List'}])` → `moreUrl`。
3. 打开 `/views/article/classify_index/index.js` 的 `onLoad`,确认接收 `cid` / `scid`。
4. `goRoutePage(`${moreUrl}?cid=${cid}&scid=${scid}`)` 完成跳转。