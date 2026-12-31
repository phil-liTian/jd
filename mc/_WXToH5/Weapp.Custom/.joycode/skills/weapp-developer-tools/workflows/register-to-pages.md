# Workflow: Register to Pages

将组件模板 import 到目标页面，使配置中心 pageJson 可以调用。

## 每个目标页面需同时修改两个文件

| 文件 | 修改内容 |
|------|----------|
| `{page}/index.json` | `usingComponents` 新增组件绝对路径 |
| `{page}/index.wxml` | 顶部新增 `<import src="/extra/templates/{name}.wxml" />` |

**json 和 wxml 必须同步修改，缺一不可。**

## 常用页面路径

| 页面 | 路径（custom 层） |
|------|-----------------|
| 首页 | `views/home/index_c/`（或 `index/`，以 route.js 为准） |
| 个人中心 | `views/user/center/` |
| 自定义页 | `views/index/` |

## JSON 注册格式

```json
"usingComponents": {
  "customSwiperPeek": "/extra/components/customSwiperPeek/index",
  "customTabSns":     "/extra/components/customTabSns/index"
}
```

> 路径必须以 `/extra/components/` 开头，**禁止** 写 `/custom/{商场}/extra/...`

## WXML import 格式

```xml
<include src="/utils/page/templates.wxml" />
<import src="/extra/templates/customSwiperPeek.wxml" />
<import src="/extra/templates/customTabSns.wxml" />
```

## 多页面批量注册时的检查清单

- [ ] 首页 json + wxml 均已修改
- [ ] 个人中心 json + wxml 均已修改
- [ ] 自定义页 json + wxml 均已修改（参考 `workflows/override-page.md`）
