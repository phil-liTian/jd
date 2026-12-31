# Workflow: Override Page

覆盖标准版页面（如 `Mall/views/index/`）以支持新组件或自定义逻辑。

## 两条强制规则

1. **四件套必须齐全**：`index.js`、`index.json`、`index.wxml`、`index.scss`（不是 `.wxss`）
2. **优先用 bin.js copy，不加 route**：覆盖已有路径无需在 `route.js` 新增条目

## bin.js copy（覆盖已有路径）

```js
// custom/{商场}/config/bin.js
async function act () {
  await Promise.all([
    copy('views/user'),
    copy('views/gift'),
    copy('views/index'),   // ← 新增，覆盖 Mall/views/index
  ])
}
```

## route.js 条目（仅新 URL 路径才加）

```js
{
  rule: 'mallcoo.cn\\/a\\/home\\/\\d*/?$',
  path: '/views/home/index_c/index',
  isHome: true,
}
```

## 覆盖 views/index 必须补 isLogin 透传

标准版 template data 可能缺 `isLogin`，覆盖时须在 wxml 中补上：

```xml
<template is="{{item.template}}"
  data="{{data:item, idx:idx, urlJson:urlJson,
         countdown:countdown, IsGrayTheme:IsGrayTheme,
         pageKey:pageKey, isLogin:isLogin}}" />
```

否则依赖 `isLogin` 的组件（升级进度、过期积分等）永远不加载数据。

## 文件优先级

```
custom/{商场}/views/index/   ← 最高（覆盖）
Mall/views/index/            ← 兜底（标准版）
```

## 检查清单

- [ ] 四件套齐全：js / json / wxml / scss
- [ ] bin.js `act()` 中已加 `copy('views/xxx')`
- [ ] wxml 中 template data 有 `isLogin:isLogin`
- [ ] json 中已注册所有需要的组件（参考 `workflows/register-to-pages.md`）
