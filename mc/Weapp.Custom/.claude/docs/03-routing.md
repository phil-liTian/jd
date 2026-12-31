# 路由系统

路由规则在 `custom/{商场}/config/route.js` 中定义，构建时与标准版 `Mall/utils/route/routeConfig.js` 合并：

```javascript
module.exports = [
  { rule: 'mallcoo.cn\\/a\\/home\\/\\d*$', path: '/custom/home/index/index', isHome: true },
  { rule: 'mallcoo.cn\\/a\\/newpage\\/\\d*$', path: '/newpage/index', isNew: true, subpackage: 'newPackage' },
  { rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center', path: '/center_c/center', subpackage: 'views/user', auth: true },
]
```

| 属性 | 说明 |
|------|------|
| `isHome` | 替换首页 |
| `isNew` | 新增页面（不清空已有页面） |
| `retain` | 保留老页面内容 |
| `subpackage` | 指定分包路径 |
| `auth` | 是否需要登录 |

## 路径解析关键规则

**代码中的相对路径是相对于 `dist/` 中的最终位置，而非源码位置。**

页面在 `dist/` 中的位置 = `dist/{subpackage}{path}`（由 `route.js` 决定）

| 引入目标 | dist 中位置 | 典型相对路径（从分包页面） |
|---------|------------|--------------------------|
| 核心工具 common.js | `dist/utils/common.js` | 视层级而定 |
| 扩展工具 extraUtils | `dist/extra/extraUtils/extraUtils.js` | `../../extra/extraUtils/extraUtils.js` |
| 自定义 API | `dist/extra/apis/*.js` | `../../extra/apis/instance.js` |
| Behaviors | `dist/extra/behaviors/*.js` | `../../extra/behaviors/pageBehaviors` |
| 基础组件（JSON） | `dist/components/` | 用绝对路径 `/components/{名}/{名}` |
| 扩展组件（JSON） | `dist/extra/components/` | 用绝对路径 `/extra/components/{名}/index` |
| extraComponents（JSON） | `dist/extraComponents/` | 用绝对路径 `/extraComponents/{名}/index` |

快速查找命令：
```bash
find . -name "*.js" -path "*/apis/*" -not -path "*/node_modules/*" -not -path "*/dist/*"
cat custom/{商场}/config/route.js
```

组件 JSON 中始终使用**绝对路径**引入，避免相对路径在 dist 层级错误。
