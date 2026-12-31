---
name: create-page
description: 为微信小程序商场项目新增功能页面，含文件四件套创建、路由配置、埋点注册全流程。
---

# Create Page

## 前置确认

- 功能名：如 `smartFindCar`
- 目标商场：读取 `.env.local` 的 `MALL` 值

## 步骤

> 🛠 **工具优先**：骨架用 `node bin/wxa.js scaffold page <feature>` 一键生成（四件套 + 路由占位 + import 路径已固化），再按步骤 4-5 引入主路由 + 跑埋点流程；本文步骤供手写/理解参考。

1. **读取 `.env.local`** 确认当前 `MALL` 值

2. **创建页面四件套** `views/{featureName}/index.{js,wxml,scss,json}`

   ```js
   // index.js
   const master = require('../../../utils/app/master.js')
   Page(master.build({}))
   ```

   ```xml
   <!-- index.wxml -->
   <mc-head backdelta="1" homeurl="123123" title="{功能}" />
   <view class="page-container"></view>
   ```

   ```scss
   // index.scss
   @import "../../../extra/_variables";
   .page-container { width: 100vw; min-height: 100vh; }
   ```

   ```json
   // index.json
   {
     "usingComponents": {
       "mc-head": "/components/mc-head/mc-head",
       "mc-image": "/extra/components/mc-image/index"
     }
   }
   ```

3. **创建功能路由** `custom/{project}/config/{feature}.js`

   ```js
   module.exports = [{
     rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/{feature}',
     path: '/index/index',
     subpackage: 'views/{feature}',
     isNew: true,
     meta: {
       businessSrc: 5,
       mrk: '',   // 第4步填入
     },
   }]
   ```

4. **引入主路由** `config/route.js`

   ```js
   const feature = require('./{feature}')
   module.exports = [...feature, ...otherRoutes]
   ```

5. **埋点配置**（顺序不能错）

   ```
   1. shell-mcp query_projects  → 获取 projectID
   2. shell-mcp add_track_mark  → 添加埋点
   3. shell-mcp query_track_marks → 获取 mrk 值
   4. 更新 config/{feature}.js 的 meta.mrk
   ```

   **add_track_mark 参数：**
   ```json
   {
     "marks": [{
       "name": "页面名称",
       "trackType": "page",
       "scope": "CUSTOMIZED",
       "firstModule": 26
     }],
     "projects": [projectID]
   }
   ```

   **query_track_marks 参数：**
   ```json
   {
     "keyword": "页面名称",
     "trackType": "Page",
     "scope": "CUSTOMIZED"
   }
   ```

---

## 路由正则验证

`rule` 的正则必须能匹配 `subpackage + path` 的完整模式，手动验证后再填写。

## 检查清单

- [ ] 四件套齐全（js / json / wxml / scss，**不是 wxss**）
- [ ] 功能路由已创建
- [ ] 主路由已引入
- [ ] 埋点流程：`query_projects` → `add_track_mark` → `query_track_marks` → 更新 `meta.mrk`
- [ ] 路由正则可匹配目标 URL
- [ ] `node bin/wxa.js audit --path custom/{商场}/views/{feature}` exit 0（自动校验四件套/绝对路径/原生 image/wxss/分号）
