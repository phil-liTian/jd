# 07 · 编码规范（硬性约束 + 工具配置真相）

> 基准：2026-09-11 · commit `469a2be66`。
> 规范原文在 `.joycode/rules/`（9 个文件）。本文是**给 agent 用的可执行版**：把规则、`.eslintrc.js`、`.prettierrc.js` 三方对照，并标出**冲突处**。
> 相关：[04-custom-layer.md](04-custom-layer.md) · [08-recipes.md](08-recipes.md) · [10-tooling.md](10-tooling.md)

---

## 1. 规范原文清单（`.joycode/rules/`）

| 文件 | 主题 | 强度 |
|---|---|---|
| `README.md` | 总索引 + 与 memory 的边界 | 元 |
| `naming.md` | 变量/函数小驼峰；class kebab-case | 硬 |
| `dataset-naming.md` | `data-*` 与 `dataset` 用小驼峰 | 硬 |
| `image-component.md` | 禁 `<image>`，用 `mc-image` 且必须 `view` 包裹 | 硬 |
| `wxml-template.md` | 禁 `<text>`；`{{}}` 不能调方法；模板策略模式；横滑列表结构 | 硬 |
| `css-style.md` | 嵌套 ≤3 层；**禁 flex `gap`**；只写 `.scss`；类名缩短表 | 硬 |
| `js-code.md` | `if` ≤3 层；优先解构；**内部依赖必须 ESM `import`**；import 路径必须先核实；组件文件拆分 | 硬 |
| `no-auto-build.md` | **AI 不得执行任何编译/构建命令** | 红线 |
| `CODING_RULES.md` | Store List 组件历史专题（命名） | 局部 |

> `.joycode/rules/` 是**项目级规则**，会被自动注入 agent 上下文。`.joycode/memory/` 放项目上下文与踩坑，两者边界见 `README.md`。

---

## 2. 三条红线（违反即返工）

### 红线 1 —— 不许自动构建

`no-auto-build.md` 明确禁止 agent 执行：

```
npm run gulp / gulp:dev / gulp:ts / gulp:ts:dev
npm run build / release / build2 / release2 / gulp2
npm run clean / ext / iconfont / iconfont2
npx gulp <任何 task>
node-sass / gulp-sass / tsc（不带 --noEmit）直接调用
nvm use 14 && <任何构建命令>
```

四条理由（原文）：node-sass@4 绑定 Node 14 自动切版本有副作用；构建会覆盖 `dist/`（微信开发者工具正开着它）；`gulp build` 是交互式确认，管道喂 `y` 不安全；构建时机应由开发者掌控。

**允许的只读操作**：`cat`/`ls`/`find`/`rg`、`npx eslint <path>`、`npx tsc --noEmit`、SCSS 人工 review、`node bin/wxa.js audit <path>`。

改完源码的正确收尾：**列出已修改文件 → 提示开发者手工 `npm run gulp` 或 `npm run build` → 停下等反馈。**

### 红线 2 —— 图片只能用 `mc-image` 且必须 `view` 包裹

```json
"usingComponents": { "mc-image": "/extra/components/mc-image/index" }
```

```xml
<!-- ✅ -->
<view class="banner-img">
  <mc-image src="{{url}}" mode="widthFix" lazy-load="{{true}}" />
</view>

<!-- ❌ 原生 image -->
<image src="{{url}}" mode="widthFix" />
<!-- ❌ 裸 mc-image（部分场景布局异常） -->
<mc-image src="{{url}}" mode="widthFix" />
```

> ⚠️ **`mc-image` 不在 `Mall/` 基座里，而且基座根本没有图片展示组件**（`mc-img` 不存在；`mc-uploadImg` 是上传用的）。
> 基座自己在 **311 个文件**里用原生 `<image>` —— **那是历史代码，不要去改，也不要当范例**。
> `mc-image` 由 `custom/定制通用文件夹/extra/components/mc-image/` 提供，
> 所以 `usingComponents` 路径是 `/extra/components/mc-image/index`。详见 [04-custom-layer.md](04-custom-layer.md) §6。

### 红线 3 —— WXML 禁用 `<text>`

所有文本节点一律 `<view>`。理由是统一规范、避免 `text` 在部分场景的样式/行为差异。

---

## 3. 命名规范（四套并存，别混）

| 场景 | 风格 | 示例 |
|---|---|---|
| JS 变量 / 函数 / 数据字段 / 组件 `properties` | **小驼峰** | `categoryName` `storeList` `loadStores` |
| SCSS class | **kebab-case** | `card-item` `tag-item-active` |
| WXML 自定义组件 prop 绑定 | **kebab-case**（小程序硬性要求） | `shop-id="{{x}}"` `opening-time="{{x}}"` |
| WXML `data-*` / JS `dataset` | **小驼峰** | `data-shopId` → `dataset.shopId` |

`naming.md` 补充：**变量不许 `_` 开头**（`_categoryName` ❌）、不许大驼峰（`StoreName` ❌）、不许下划线（`category_id` ❌）。

### 3.1 为什么 `data-*` 用小驼峰而不是 kebab

小程序对 `data-*` 的转换规则：**连字符 `-` 被忽略并把后一字符转大写**（等价 auto-camelCase），而**下划线不转换**。

```
WXML data-shop-id   → JS dataset.shopId    （能用，但两边写法不一致）
WXML data-shop_id   → JS dataset.shop_id   （不转换）
WXML data-shopId    → JS dataset.shopId    （✅ 两边字面一致，最不易错）
```

所以规范选第三种。首次修复点：`custom/新天地V3/extra/components/home-explore/explore-food/index.wxml`。

### 3.2 ⚠️ 基座例外：`tapProxy` 的四个 dataset 全小写

`pageExt.js` / `baseBehavior.js` 里读的是 **`eventarg` / `eventargs` / `msgkey` / `tap`**，必须写成：

```xml
<view bindtap="tapProxy" data-tap="onRealTap" data-eventarg="标记" data-msgkey="xxx" />
```

这是基座既有约定，**不受 §3 小驼峰规则约束**。同理 `gotoPage` 读 `data-url` 与 `data-routeType`（`routetype` 也兼容）。

### 3.3 目录/组件命名（详见 [01-architecture.md](01-architecture.md)）

```
组件目录前缀     mc-*
定制覆写后缀     *_c（文件） / *_c/（目录）
park 模块定制    *_1
基座组件入口     与目录同名（mc-navbar/mc-navbar.js）
custom 层组件入口 index.js（例外 mc-confirm/mc-confirm.js）
```

---

## 4. 代码风格（`.eslintrc.js` 实测）

### 4.1 必须记住的 6 条

| 规则 | 值 | 说明 |
|---|---|---|
| `semi` | `['error','never']` | **无分号**（`beforeStatementContinuationChars: 'always'`） |
| `quotes` | `['error','single']` | 单引号 |
| `indent` | `['warn', 2]` | 2 空格（warn 级） |
| `eqeqeq` | `error` | 必须 `===` / `!==` |
| `camelcase` | `['error',{properties:'always', allow:['ua_page']}]` | 唯一白名单 `ua_page` |
| `comma-dangle` | 数组/对象 `always-multiline`；import/export/function `never` | 多行字面量**必须**带尾逗号 |

```js
// ✅
const store = {
  categoryName: '餐饮',
  categoryId: '123',      // ← 多行对象最后一项要有逗号
}
import { getPageUrl } from '../../extra/extraUtils/extraUtils'   // ← import 不带尾逗号

// ❌ 分号、双引号、== 、下划线属性
const s = { category_id: "123" };
if (a == b) {}
```

### 4.2 其余分组（原文注释里标了「级别」）

- 符号规约 3 条：`space-before-function-paren` / `space-infix-ops` / `space-unary-ops` 全 `error`
  → **`function ()` 与 `foo ()` 之间必须有空格**（这也是项目里 `onMoreTap () {` 这种写法的原因）
- 变量声明 4 条：`no-delete-var` / `no-shadow-restricted-names` / `no-undef` = error；**`no-unused-vars: 'off'`**（改由 TS 规则管）
- 逻辑错误 18 条：含 `default-case`（switch 必须有 default）、`require-await`（async 必须有 await）、`no-alert`、`no-fallthrough`
- ES6 7 条：含 `no-duplicate-imports`
- TypeScript 8 条：`@typescript-eslint/no-unused-vars: 'error'`、`no-non-null-assertion: 'warn'`、**`no-var-requires: 'off'`**（所以基座的 `require` 不报错）

### 4.3 全局变量白名单

```
wx  App  Page  getApp  Component  getCurrentPages  Behavior  requirePlugin
```

用到白名单外的全局（如 `requireMiniProgram`）会触发 `no-undef: error`。

### 4.4 overrides

```
__tests__/*、tests/unit/**/*.spec.*  → env.jest = true（但项目无测试，形同虚设）
*-test.js、*.spec.js                → rules: {}
*.wxs                               → prefer-template: 0
```

---

## 5. ⚠️ Prettier 与 ESLint 三处硬冲突 —— **不要跑 Prettier**

`.prettierrc.js` 与 `.eslintrc.js` 在以下三点直接对撞：

| 项 | ESLint | Prettier | 后果 |
|---|---|---|---|
| 引号 | `quotes: single` | 未设 `singleQuote`（默认 `false` = 双引号） | Prettier 会把单引号全改成双引号 → ESLint 报错 |
| 尾逗号 | `comma-dangle` 对 import/export/function 是 `never` | `trailingComma: 'all'` | Prettier 给 import/函数参数加尾逗号 → ESLint 报错 |
| 箭头括号 | 无约束 | `arrowParens: 'avoid'` | 会去掉单参括号，与既有代码风格不一致 |

另外 `.prettierrc.js` 里 **`trailingComma` 被写了两次**（`"es5"` 后又 `"all"`），后者生效。

**`package.json` 的 `prettier` script 能跑**（Prettier 已安装，devDep `^1.16.4`，`node_modules/.bin/prettier` 存在）——
**正因为能跑才危险**：`--write` 会批量制造上述 ESLint error。
**结论：agent 不要执行 Prettier，格式按 ESLint 规则手写。**

Prettier 唯一有用的部分是 `overrides` 声明了 `.wxml`→html / `.wxss`→css / `.wxs`→babel 的 parser 映射（仅供 IDE 参考）。

---

## 6. JS 结构规范（`js-code.md`）

### 6.1 `if` 嵌套 ≤ 3 层

### 6.2 优先解构，减少重复属性访问

`this.data` 是 getter 代理，`e.currentTarget.dataset` 同理，每次访问都有查找开销。

```js
// ❌
onMoreTap () {
  if (this.data.activeTab === 'activity') {}
  if (this.data.activeTab === 'food' || this.data.activeTab === 'brand') {}
}

// ✅
onMoreTap () {
  const { activeTab } = this.data
  if (activeTab === 'activity') {}
  if (activeTab === 'food' || activeTab === 'brand') {}
}
```

适用：`this.data.*`、`e.currentTarget.dataset.*`、多次用的 `getApp().globalData.*`。

### 6.3 内部依赖必须 ESM `import`，禁止方法体内 `require`

```js
// ✅
import { goRoutePage } from '../../../utils/route/route.js'
import { getPageUrl } from '../../extra/extraUtils/extraUtils'

// ❌
const route = require('../../../utils/route/route.js')
```

> `route.js` 是 CommonJS（`module.exports = { goRoutePage, ... }`），但具名导出可被 ESM `import { }` 正常解构，构建工具支持。
> **注意**：`Mall/` 基座内部大量使用 `require`，这是历史代码，**不要去改**；本规则约束你**新写的 custom 代码**。

### 6.4 每个 import 路径必须先用工具核实

项目是 build-merge，custom 目录层级深浅不一，多一层少一层就会构建报
`module 'xxx.js' is not defined, require args is '<相对路径>'`，且错误不提示正确路径。

**写 import 前先 `ls` / `find` 确认目标文件真实存在。** 常规基准（以 `custom/{商场}/` 为根，`extra/**` 内互引）：

| 源 | 目标 | 相对路径 |
|---|---|---|
| `extra/components/{组}/{组件}/index.js` | `extra/apis/{name}.js` | `../../apis/{name}` |
| `extra/components/{组}/{组件}/index.js` | `extra/components/{其它}/{file}.js` | `../{其它}/{file}` |
| `extra/components/{组}/{组件}/index.js` | `extra/components/commonBehavior.js` | `../commonBehavior` |
| `extra/views/{页}/index.js` | `extra/apis/{name}.js` | `../../apis/{name}` |
| `extra/views/{页}/components/{组件}/index.js` | `extra/apis/{name}.js` | `../../../apis/{name}` |

真实事故：`custom/新天地V3/extra/components/home-new-shops/index.js` 曾写 `../../../apis/shop`（多一层）→ 指向不存在的 `custom/新天地V3/apis/shop`，须改 `../../apis/shop`。

**不要复制"层级看起来差不多"的其它文件的 import 字符串**，按当前文件位置重新数。

### 6.5 缺失模块 → 先看 `dist/` 基座，不要造副本

`commonBehavior`、`apis/instance.js`、`utils/common.js` 等属**基座**，custom 目录通常没有本地副本，运行时直接复用 `dist/` 里 `Mall` 铺下来的那份。

```
import xxx from '../commonBehavior'   在 custom 找不到？
  → 去 dist/ 相同相对路径找基座源码（能读、能参考）
  → ❌ 不要在 custom 下创建同名副本"补全" —— 会污染覆写语义
  → dist 也没有 → 再去外部/文档探索，或考虑新增基座
```

### 6.6 组件文件拆分

**template 拆分**：应在同级目录拆文件。
**例外**：首页、个人中心、`views/index/index` 里的 template 需要共用，**不拆**。

**私有逻辑拆分后缀约定**：

| 后缀 | 用途 | 例 |
|---|---|---|
| `*.util.js` | 通用工具函数 | `pickImage` `formatDateRange` |
| `*.strategy.js` | 策略模式配置 | `normalizeStrategies` `fetchStrategies` |
| `*.config.js` | 配置常量 | `typeAliasMap` |
| `*.normalize.js` | 数据归一化 | — |

原则：**被多处引用的必须拆**；只当前组件用的可保留在 `index.js`。

---

## 7. WXML 规范（`wxml-template.md`）

### 7.1 `{{}}` 不支持方法调用

```xml
<!-- ❌ 会报错或静默无效 -->
class="{{arr.indexOf(item) > -1 ? 'active' : ''}}"
wx:if="{{list.filter(x => x.id === id).length}}"
```

**解法：JS 里维护 `xxxMap` 对象，WXML 只做属性访问。**

```js
toMap (arr) {
  const map = {}
  arr.forEach(name => { map[name] = true })
  return map
},
onTagTap (e) {
  this.setData({ tempSelected: temp, tempSelectedMap: this.toMap(temp) })
}
```

```xml
<!-- ✅ -->
class="{{tempSelectedMap[item.name] ? 'tag-item-active' : ''}}"
```

首次修复点：`custom/光环集团/views/user/pet/components/pet-tag-select/index.wxml`。

> WXML 支持的仅：基本运算符、三元、属性/下标访问、`wx:for`/`wx:if` 指令。复杂逻辑放 JS 或 `.wxs`。

### 7.2 用 `template` 策略模式代替 `switch`

### 7.3 横滑列表标准结构

**滚动职责集中在外层容器**，内部各列表只排布内容。

```xml
<scroll-view scroll-x enhanced show-scrollbar="{{false}}" class="hs-scroll">
  <view wx:if="{{tab === 'a'}}" class="hs-list">...</view>
  <view wx:if="{{tab === 'b'}}" class="hs-list">...</view>
</scroll-view>
```

```scss
.hs-scroll {
  white-space: nowrap;
  box-sizing: border-box;
  &::-webkit-scrollbar { display: none; }
}
.hs-list {
  display: inline-block;
  white-space: nowrap;
  box-sizing: border-box;
  padding: 20rpx 0 20rpx 20rpx;              // 左边界
  &::after { content: ''; display: inline-block; width: 20rpx; }   // 右边界
  .hs-item { margin-right: 16rpx; &:last-child { margin-right: 0; } }
}
```

参考实现：`home-member-zone`（多列表切换）、`home-new-shops`（左右边界处理）。

---

## 8. SCSS / CSS 规范（`css-style.md`）

1. **嵌套 ≤ 3 层。**
2. **禁止 `gap` / `row-gap` / `column-gap`** —— 微信低版本基础库 flex gap 兼容性不足。改用 `margin-*`。
3. **只写 `.scss`，不生成 `.wxss`** —— 构建自动转。校验时人工 review scss 语法即可，**不要手动跑 sass**。
4. **单位用 `rpx`**（基座设计稿 750 宽）；`wrapStyle` 等系统尺寸例外用 `px`。

### 类名缩短体系（`card-level-swiper` 已验证，新天地V3 会员权益模块统一使用）

| 前缀 | 含义 |
|---|---|
| `cs-` | card-swiper 卡片轮播区 |
| `lv-` | level 等级导航栏 |
| `cs-up-` | card-swiper upgrade 升级区 |
| `cs-pv-` | card-swiper privilege 权益区 |

| 短 | 长 |
|---|---|
| `--cur` / `--past` / `--fut` | `--current` / `--past` / `--future` |
| `-txt` / `-img` / `-prog` | `-text` / `-image` / `-progress` |
| `-w` / `-f` | `-wrap` / `-fill` |

理由：类名会编译进包体积，短名减小包大小、动态拼接更简洁。**其它模块可参考但不强制。**

---

## 9. 主题变量与样式注入（回顾）

```
custom/{商场}/extra/_variables.scss   → prepend 到 static/asset/_variables.scss
custom/{商场}/extra/extra.scss        → prepend 到 reset.scss
```

所以**商场颜色/字号只改 `_variables.scss`，不要去改基座 wxss**。
`custom/定制通用文件夹/extra/_variables.scss` 是 **0 字节占位**，别以为里面有默认值。详见 [04-custom-layer.md](04-custom-layer.md) §4。

---

## 10. Agent 自检清单（提交前逐条过）

```
□ 无分号、单引号、2 空格、多行字面量带尾逗号、function 后有空格
□ 变量/函数小驼峰无下划线；class kebab-case；data-* 小驼峰（tapProxy 四字段除外）
□ 无 <text>；无原生 <image>；mc-image 外层有 view 包裹
□ 无 flex gap；scss 嵌套 ≤3 层；只改 .scss
□ {{}} 里没有方法调用
□ 每个 import 路径已用 ls/find 核实过存在
□ 内部依赖用 ESM import，没在方法体里 require
□ 新增页面已在 custom/{商场}/config/route.js 登记（含 meta.mrk）
□ usingComponents 用绝对路径
□ 已跑 npx eslint <改动路径>（可选 npx tsc --noEmit、node bin/wxa.js audit）
□ 没有执行任何构建命令，已提示开发者手工编译
```
