# Workflow: Create Page

新增功能页面，含路由和埋点配置。

## 步骤

1. **创建页面四件套** `views/{featureName}/index.{js,wxml,scss,json}`
   → 代码模板：Read `workflows/implementation.md`

2. **创建功能路由** `custom/{project}/config/{feature}.js`

   ```js
   module.exports = [{
     rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/{feature}',
     path: '/index/index',
     subpackage: 'views/{feature}',
     isNew: true,
     meta: { businessSrc: 5 },
   }]
   ```

3. **引入主路由** `config/route.js`

   ```js
   const feature = require('./{feature}')
   module.exports = [...feature, ...otherRoutes]
   ```

4. **埋点配置**（顺序不能错）

   ```
   query_projects(商场名)
     → add_track_mark(marks, [projectID])
     → query_track_marks(页面名)
     → 更新 route meta.mrk = 查询结果
   ```

   → MCP 参数详情：Read `workflows/mcp-params.md`

## 路由正则验证

`rule` 的正则必须能匹配 `subpackage + path` 的完整模式。

## 检查清单

- [ ] 四件套齐全（js/json/wxml/scss，不是 wxss）
- [ ] 功能路由已创建
- [ ] 主路由已引入
- [ ] 埋点流程：query_projects → add → query → 更新 meta.mrk
