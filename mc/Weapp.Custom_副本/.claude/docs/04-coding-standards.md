# 编码规范

## 页面模式

标准版页面使用 `master.build()` 包装：

```javascript
const master = require('../../../utils/app/master.js')
Page(master.build({ data: {}, onLoad() {} }))
```

定制页面可直接使用 `Page({})`，或引入 `pageBehaviors` 获得下拉刷新、导航栏渐变等能力。

## 核心工具函数

- `common.invokeAPI()` — 统一 API 请求（`Mall/utils/common.js`）
- `common.goRoutePage(url, type)` — **所有页面跳转必须使用此方法**，禁止直接调用 `wx.navigateTo` / `wx.redirectTo` / `wx.switchTab`；`goRoutePage` 内置路由栈溢出处理和登录检查
- `common.formatImgUrl()` / `dealWidthImage()` — 图片处理
- `common.saSetPageData()` / `saAddEventArg()` — 神策埋点
- `common.dateFormat(date, format)` — 日期格式化，禁止自定义实现

## API 响应格式

```typescript
// 标准接口
{ m: number, e: string, d: T }        // m=1 成功

// customv3 接口
{ m: 1, e: '', d: { bizCode: 0, msg: '', data: T } }
```

## WXML 规范

- **禁止使用 `<text>` 标签** — 所有文本统一使用 `<view>` 标签，text 标签仅用于 textarea 的 label
- **禁止使用 gap、flex 属性** — 使用 margin/padding 代替
- **所有图片必须使用 `<mc-image>` 组件** — 禁止直接使用原生 `<image>` 标签；静态图标加 `no-lazy-load` 属性；引入路径 `/extra/components/mc-image/index`
- **`mc-image` 必须用 `<view>` 包裹，class 设置在父级 `<view>` 上**：

```wxml
<!-- 正确 -->
<view class="img-cls"><mc-image src="..." /></view>
<!-- 禁止 -->
<mc-image class="img-cls" />
```

## 组件规范

- **所有定制组件必须引入 commonBehavior**：

```javascript
import behavior from '../commonBehavior'
Component({ behaviors: [behavior] })
```

路径相对于 `extra/components/{组件名}/index.js`，即 `../commonBehavior`。

## SCSS 规范

- 颜色值优先使用变量，查商场 `_variables.scss` → 标准版变量，不硬编码颜色值

## 调试日志格式

```javascript
console.log('%c ===>', 'font-size:20px;color:#5c5c;', data)
```

## 命名规范

- 组件内部属性/方法使用小驼峰命名，禁止下划线前缀后缀和大驼峰

## 配置中心数据规范

- `link` 字段是对象结构，包含 `url` 属性，访问方式：`item.link && item.link.url`
