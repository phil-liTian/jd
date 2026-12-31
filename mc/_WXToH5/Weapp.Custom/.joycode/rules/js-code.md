# JS / 模块编码规范

本文档汇总项目中所有与 JS、组件文件拆分相关的硬性规范。

---

## 1. 条件判断层数

**`if` 嵌套不超过 3 层。**

---

## 2. 减少重复属性访问,优先解构

在方法体内需要多次读取同一对象的多个属性时,**优先在方法顶部一次性解构为局部变量**,再使用局部变量。

**适用范围(不限于):**
- `this.data.xxx` → `const { xxx } = this.data`
- `e.currentTarget.dataset.xxx` → `const { xxx } = e.currentTarget.dataset`
- `getApp().globalData.xxx` → 视情况:若只用一次可不抽;若多次使用或与 `getApp()` 守卫一起出现,建议抽常量

**Why:** 微信小程序 `this.data` 是 getter 代理,每次访问都会触发一次代理查找;`e.currentTarget.dataset` 同理。一次性解构为局部变量既减少属性查找次数,也降低方法对实例状态的耦合,提升可读性。

**How to apply:** 在方法首行写 `const { a, b } = obj`,后续分支直接用 `a`、`b`。

**反例:**

```javascript
onMoreTap () {
  if (this.data.activeTab === 'activity') { ... }
  if (this.data.activeTab === 'food' || this.data.activeTab === 'brand') { ... }
  if (this.data.activeTab === 'service') { ... }
}
```

**正例:**

```javascript
onMoreTap () {
  const { activeTab } = this.data
  if (activeTab === 'activity') { ... }
  if (activeTab === 'food' || activeTab === 'brand') { ... }
  if (activeTab === 'service') { ... }
}
```

---

## 2. 内部依赖引入方式(ESM)

组件/模块引入项目内部依赖(如 `utils/route/route.js`、`extraUtils` 等)**必须使用 ESM `import`**,禁止使用 `const x = require('...')`。

**Why:** 用户明确要求依赖统一走 ESM 协议,保持模块引入风格一致(项目其他 import 如 `getPageUrl` / `getHomeConfig` 均为 ESM)。`route.js` 虽是 CommonJS `module.exports = { goRoutePage, ... }`,但具名导出可被 ESM `import { goRoutePage } from '...'` 正常解构,构建工具支持。

**How to apply:** 在任何自定义组件/JS 里引用内部模块时,一律在文件顶部写 `import { xxx } from '相对路径'`,不要在方法体内 `require`。

示例:

```javascript
import { goRoutePage } from '../../../utils/route/route.js'
```

---

## 3. 每个 import 依赖地址必须先确认再写入

写任何 `import xxx from '<相对路径>'` 之前,**必须先在终端用 `ls` / `find` 确认目标文件实际位置**,再按「源文件目录 → 目标文件目录」逐层点 `../` 写路径,不允许凭"看起来差不多"或照搬其它文件的 import。

**Why:** 项目是 build-merge 机制,custom 目录嵌套不一,目录层级多/少一层就直接构建报错 `module 'xxx.js' is not defined, require args is '<相对路径>'`,错误信息不会指明"应该往哪走",靠肉眼修不靠谱。例:`custom/新天地V3/extra/components/home-new-shops/index.js` 曾把 `import { getShopExtraFieldList } from '../../../apis/shop'` 多写一层,实际跑到 `custom/新天地V3/apis/shop`(不存在),必须改为 `../../apis/shop`。

**How to apply:**

1. 写 import 之前,在终端确认目标文件存在。例如:
   - `ls /Users/liuyong84/Desktop/weapp/custom/新天地V3/extra/apis/`
   - `find /Users/liuyong84/Desktop/weapp/custom/<商场名>/extra -name 'instance.js'`
2. 常规基准(以 `custom/<商场名>/` 为根,`extra/**` 内部互引):
   - `extra/components/<group>/<comp>/index.js` → `extra/apis/<name>.js`:`../../apis/<name>`
   - `extra/components/<group>/<comp>/index.js` → `extra/components/<other>/<file>.js`:`../<other>/<file>`
   - `extra/components/<group>/<comp>/index.js` → `extra/components/commonBehavior.js`:`../commonBehavior`
   - `extra/views/<page>/index.js` → `extra/apis/<name>.js`:`../../apis/<name>`
   - `extra/views/<page>/components/<comp>/index.js` → `extra/apis/<name>.js`:`../../../apis/<name>`
3. **不要复制「目录嵌套看似相同的其它文件」中的 import 字符串**,必须按当前文件实际位置重新算。
4. 仍然找不到时,走下一条「缺失模块的定位策略(dist 基座优先)」。

### 3.1 报错表象映射:组件 JS 加载失败伪装成 "Component is not found"

**踩坑案例(珠光集团 identityIcon):** `extra/components/identityIcon/index.js` 照搬 `commonBehavior.js` 的 `import common from '../../utils/common'`,但 identityIcon 比 commonBehavior 多一层目录(3 层深),应为 `../../../utils/common`。路径错误导致 JS 模块加载失败,微信报:

```
Component is not found in path "extra/components/identityIcon/index" (using by "views/user/center/center")
```

**误导点:** 报错指向「组件找不到」,实际文件四件套(wxml/wxss/js/json)都在 dist 里,只是 **JS 模块解析失败**导致整个组件注册失败。`mc-head` 等引用该组件的页面会连锁报同样错误。

**排查要点:** 看到 "Component is not found" 且文件确实存在时,优先检查该组件 JS 的 `import` 相对路径是否按 dist 最终位置算对层数。

---

## 4. 缺失模块的定位策略(dist 基座优先)

当 `import` 的相对路径在当前 `custom/<商场名>/` 目录下**找不到文件**时,**先去 `dist/` 同级目录找基座**,再去外部探索。

**Why:** 项目采用 build-merge 机制,运行时实际以 `dist/` 为准。`custom/<商场名>/` 仅放"定制覆写"。"基础依赖"(如 `commonBehavior`、`apis/instance.js`、`utils/common.js` 等)属于基座,custom 目录通常**没有本地副本**,直接复用 dist。`commonBehavior` 是基座行为,custom 目录无副本时,运行时走 dist/extra/components/commonBehavior.js。

**How to apply:**
- 看到 `import xxx from '../commonBehavior'` / `'../../utils/common'` / `'../apis/instance'` 等相对路径,先确认 custom 目录有无该文件
- 找不到时,去 `dist/` 相同相对路径找基座源码参考(基座内大部分行为是相同商场的所有项目共享的)
- **不要在 custom 目录下创建同名副本去"补全"**——运行时本来就走 dist 基座,创建副本会污染覆写语义
- 仅当 dist 也找不到时,再去外部(其它项目 / 文档)探索,或考虑新增基座

---

## 5. 组件文件拆分规范

### 4.1 `template` 拆分

- `template` 应在同级目录下拆分文件。
- **例外:** 首页、个人中心、`view/index/index` 中的 `template` 需要共用,**不拆分**。

### 4.2 功能私有方法拆分

工具函数、策略模式对象、配置等应拆分到同级目录。

**拆分类别:**

| 后缀 | 用途 | 示例 |
|------|------|------|
| `*.util.js` | 通用工具函数 | `pickImage`、`formatDateRange` |
| `*.strategy.js` | 策略模式配置 | `normalizeStrategies`、`fetchStrategies` |
| `*.config.js` | 配置常量 | `typeAliasMap` |
| `*.normalize.js` | 数据归一化函数 | — |

**拆分原则:** 被多处引用的功能**必须拆分**,仅当前组件使用的可保留。