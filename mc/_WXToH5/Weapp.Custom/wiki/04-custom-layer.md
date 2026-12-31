# 04 · custom 定制层

> **商场定制开发的主战场**。所有定制都在这里做，禁止改 `Mall/`。

## 1. 单商场目录结构

以最活跃的 `custom/新天地V3/` 为样本（近 12 个月 2178 个文件改动）：

```
custom/新天地V3/
├── config/                     # 构建元数据（唯一必需目录）
│   ├── route.js                #   主入口，聚合子模块
│   ├── shop.js                 #   ├ 路由子模块(店铺)
│   ├── memberRights.js         #   ├ 路由子模块(会员权益)
│   ├── communityAuth.js        #   └ 路由子模块(社群认证)
│   ├── ext.json                #   商场 ID / 域名 / 开关
│   ├── package_config.json     #   发布配置(MallID/AppID/plugins)
│   └── bin.js                  #   构建钩子 act
├── extra/                      # → dist/extra/（整体复制）
│   ├── _variables.scss         #   主题变量
│   ├── apis/                   #   接口层
│   ├── components/             #   29 个定制组件
│   │   ├── home-explore/       #     └ 组件内可再分子组件目录
│   │   │   ├── explore-food/
│   │   │   └── explore-brand/
│   │   ├── home-new-shops/
│   │   ├── card-level-swiper/
│   │   └── mc-*/               #     通用型组件用 mc- 前缀
│   ├── templates/
│   ├── utilsv3/                #   该商场专有工具（避开 extra/utils 搬运陷阱）
│   └── page/
├── views/                      # 页面（按 route.js 逐条搬运）
│   ├── home/index/
│   ├── user/
│   └── shop/
└── svgs/                       # iconfont 源
```

### 每层职责与合并去向

| 层级 | 职责 | 合并去向 |
|---|---|---|
| `config/` | 只被构建脚本读取，**不进 dist 业务代码** | `ext.json`→`dist/ext.json`；`route.js`→`dist/utils/route/routeConfig.js` + `dist/app.json` |
| `extra/` | 跨页面共享代码 | **整体** → `dist/extra/`（排除 `.ts`） |
| `views/{mod}/{page}/` | 单页面 | **仅当在 `route.js` 中声明**才被复制 ★ |
| `custom/` | 首页等根级页面 | → `dist/custom/`，落主包 |
| `pages/` | 根包页面覆盖 | → `dist/pages/` |
| `newPackage/` | 商场自建分包 | → `dist/newPackage/` |
| `{分包}/components/` | 分包私有组件 | → `dist/{分包}/components/` |

### 活跃商场结构对比

| | 新天地V3 | 西岸中環 | 招商集团PAAS | 天环广场 |
|---|---|---|---|---|
| `config/` | ✅ 拆 4 文件 | ✅ 含 `bin.js` | ✅ | ✅ |
| `extra/` | ✅ 29 组件 | ✅ 26 组件 | ✅ | ✅ |
| `views/` | ✅ | ✅ | ✅ | ✅ |
| `custom/` | — | ✅ | ✅ | ✅ |
| `newPackage/` | — | ✅ | ✅ | — |
| `extra/customapp.js` | — | — | — | ✅ |
| `extra/customStruts.js` | — | — | — | ✅ |

## 2. `config/` 三件套 + 钩子

### 2.1 `route.js`

详见 [05-routing.md](05-routing.md)。**最重要的一条：新增页面必须在这里登记，否则不进 dist。**

### 2.2 `ext.json`

178 个商场有此文件。**mallId 的唯一权威来源**（不进目录名）。

模板（`custom/定制通用文件夹/config/ext.json`）：

```json
{
  "extEnable": true,
  "extAppid": "wxad887edaac0c7a37",
  "directCommit": false,
  "ext": {
    "mallId": 10008,
    "appId": "wxad887edaac0c7a37",
    "homePageUrl": "https://m-t.mallcoo.cn/a/home/10008",
    "homePageRoute": "/custom/home/index/index",
    "authPageRoute": "/pages/identity/identity",
    "needLogin": false,
    "domain": "https://m-t.mallcoo.cn/",
    "needAuth": false,
    "domain_res": "https://res.mallcoo.net/",
    "domain_dynamicImagePath": "https://i1-t.mallcoo.cn/",
    "appName": "艾逛测试07",
    "appVersion": "1.0.0",
    "isGroup": false,
    "identity": { "authGetUserInfo": false },
    "currentVersion": "2.3.1",
    "jifen": "积分",
    "goldParadise": false
  },
  "navigateToMiniProgramAppIdList": ["wx12e08615b315e107", "wx3207ea5333ed52dc"]
}
```

**字段覆盖率（178 个文件统计）**

| 字段 | 覆盖 | 说明 |
|---|---|---|
| `ext.mallId` | 178 | 商场 ID |
| `ext.appId` | 178 | 小程序 appid |
| `ext.homePageUrl` | 178 | H5 首页 |
| `ext.homePageRoute` | 178 | 小程序首页路由 |
| `ext.authPageRoute` | 178 | 授权页路由 |
| `ext.needLogin` | 178 | 全局强登录 |
| `ext.domain` | 178 | 接口域名 |
| `ext.domain_res` | 178 | 静态资源域名 |
| `ext.domain_dynamicImagePath` | 178 | 动态图域名 |
| `ext.appName` | 178 | 小程序名 |
| `ext.identity` | 178 | `{ authGetUserInfo }` |
| `ext.jifen` | 145 | **积分文案**（各商场叫法不同：积分/星点/…） |
| `ext.needAuth` | 139 | 是否需实名 |
| `ext.isGroup` | 134 | 是否集团版 |
| `ext.currentVersion` | 120 | 业务版本 |
| `ext.appVersion` | 117 | 小程序版本号 |
| `ext.goldParadise` | 102 | 金币乐园开关 |
| `ext.notGetWXLocation` | 41 | 禁用微信定位 |
| `ext.domain_upload` | 13 | 上传域名 |
| `navigateToMiniProgramAppIdList` | 176 | 跳转白名单 |
| `plugins` | 3 | 罕见，通常走 `package_config.json` |
| 低频 | — | `customTracingUrl(4)` `apiurl_hui(3)` `apiurl_tuan(3)` `groupId(3)` `notSwitchMallByLocation(3)` `machine(1)` `qcrgMainMallId(1)` |

> ⚠️ **`npm run ext <mallId>` 写的是 `dist/ext.json`，不回写 `custom/{商场}/config/ext.json`**。三条写入路径的优先级见 [02 §5](02-build-pipeline.md)。要持久化改动就改 `custom/{商场}/config/ext.json`。

### 2.3 `package_config.json`

178 个商场有。发布流程读它的 `configs[0]`（`MallID` / `AppID` / `plugins`）覆写 `dist/ext.json`，并按 `plugins` 名字从 `plugins_config.json` 注入 `dist/app.json`。

### 2.4 `bin.js`（可选钩子）

见 [02 §6](02-build-pipeline.md)。**商场级只导出 `act`，通用层导出 `act2`，必须返回 Promise。**

## 3. 通用层 `custom/定制通用文件夹/` — 新商场模板 ★

**全部 46 个文件：**

```
custom/定制通用文件夹/
├── config/
│   ├── bin.js                          # 构建钩子(导出 act2)
│   ├── ext.json                        # ext 模板(mallId 10008 测试环境)
│   └── route.js                        # 空数组骨架
├── extra/                              # → dist/extra/
│   ├── _variables.scss                 # ⚠️ 空文件(0 字节)
│   ├── apis/
│   │   ├── apiConfig.js                #   接口地址常量
│   │   ├── common.js  + common.d.ts    #   通用接口
│   │   ├── instance.js + instance.d.ts #   请求实例封装(所有 apis 的基座)
│   │   ├── upload.js                   #   上传
│   │   └── userApi.js                  #   用户接口
│   ├── behaviors/
│   │   ├── pageBehaviors.js            #   页面生命周期混入
│   │   └── paginationBehaviors.js      #   分页混入
│   ├── components/
│   │   ├── commonBehavior.js           #   组件公共 Behavior(被大量组件 import)
│   │   ├── mc-confirm/                 #   mc-confirm.{js,json,scss,wxml} ← 文件名非 index
│   │   ├── mc-image/                   #   index.{js,json,scss,wxml}
│   │   └── mc-switch/                  #   index.{js,json,scss,wxml}
│   ├── extraUtils/
│   │   ├── auth.js                     #   授权/登录
│   │   ├── coupon.js                   #   券逻辑
│   │   ├── drawProcessCircle.js        #   canvas 环形进度
│   │   ├── extraUtils.js               #   工具聚合入口
│   │   ├── getDataByTemplate.js        #   配置中心模板取数
│   │   ├── getDataByTemplate2.js       #   同上 v2
│   │   ├── getLocation.js              #   定位
│   │   ├── parseTemplate.js            #   模板解析
│   │   ├── polyfill.js                 #   兼容补丁
│   │   ├── setImageTemplate.js         #   图片模板
│   │   └── uploadTask.js               #   上传任务
│   └── wxs/
│       └── common.wxs                  #   WXS 公共过滤器
└── extraComponents/                    # ⚠️ 与 extra/ 平级 → dist/extraComponents/
    ├── mc-popup/                       #   index.{js,json,scss,wxml}
    └── memberQrcode/                   #   index.{js,json,scss,wxml}
```

### 公共能力清单与引用路径 ★

| 类别 | 能力 | dist 引用路径 |
|---|---|---|
| 组件（extra） | `mc-image` 图片（懒加载/占位） | `/extra/components/mc-image/index` |
| | `mc-switch` 开关 | `/extra/components/mc-switch/index` |
| | `mc-confirm` 确认弹窗 | `/extra/components/mc-confirm/mc-confirm` ⚠️ 非 index |
| | `commonBehavior` 组件公共行为 | `/extra/components/commonBehavior.js`（import 引） |
| 组件（extraComponents） | `mc-popup` 通用弹层 | `/extraComponents/mc-popup/index` |
| | `memberQrcode` 会员码 | `/extraComponents/memberQrcode/index` |
| API | `instance.js` 请求封装 | `/extra/apis/instance` |
| | `apiConfig` / `common` / `userApi` / `upload` | `/extra/apis/*` |
| Behavior | `pageBehaviors` 页面生命周期 | `/extra/behaviors/pageBehaviors` |
| | `paginationBehaviors` 分页 | `/extra/behaviors/paginationBehaviors` |
| 工具 | 11 个 `extraUtils/*` | `/extra/extraUtils/*` |
| WXS | `common.wxs` | `/extra/wxs/common.wxs` |
| 样式 | `_variables.scss` | **空文件，仅占位** |

### 三条关于通用层的关键事实

1. **它不是"可选参考模板"，是每次构建都无条件叠加的一层**（`gulpfile.js:16` 硬编码 `baseDir = '定制通用文件夹'`）。
2. **通用层已有的能力不要往商场目录复制副本**（`mc-image` / `instance.js` / `commonBehavior.js` 等）。想覆盖只需在商场同名路径放文件（商场优先，`copyWithoutOverwrite` 会跳过）。
3. **它的 `config/` 也被铺进 `dist/config/`，`extraComponents/` 铺进 `dist/extraComponents/`** —— 这些"多余"目录是既有行为，别清理。

## 4. 主题变量与三种注入机制

### 4.1 `_variables.scss`

159 个商场有 `custom/*/extra/_variables.scss`。变量命名为 `$` + kebab-case，典型：`$primary-color` `$main-color` `$text-color` `$bg-color` `$btn-color` `$border-color`。

| | 定制通用文件夹 | 新天地V3 | 天环广场 |
|---|---|---|---|
| 状态 | **空文件（0 字节）** | 有内容 | 有内容 |
| 角色 | 占位，保证 prepend 不炸 | 完整主题 token | 完整主题 token |

> **通用层 `_variables.scss` 为空 → 主题变量没有可继承的基线。新建商场必须从零列全部变量，这是最容易漏的一步。**

### 4.2 四种注入机制对照 ★

| 机制 | 触发时机 | 目标 | 失败表现 |
|---|---|---|---|
| `extra/_variables.scss` | 构建期 prepend `@import "../../extra/variables";` | `dist/static/asset/_variables.scss` | 变量未定义 → sass 编译报错 |
| `extra/extra.scss` | 构建期 prepend `@import "../../extra/extra";` | `dist/static/asset/reset.scss` | 样式不生效 |
| `extra/customapp.js` | 构建期读内容 prepend，**源文件随后被 `fs.unlinkSync` 删除** | `dist/app.js` 头部 | 代码没跑；重复构建时源已不在 |
| `extra/customStruts.js` | **运行时** `require('../../extra/customStruts.js')` | `dist/utils/struts/struts.js` 内 | **`try/catch` 静默返回 `[]`，无任何报错，最难排查** |

`customStruts.js` 的用法见 [06 §2](06-runtime.md)。

**实测分布（`ls custom/*/extra/{文件}`）—— 用来判断某机制是"主流"还是"个别定制"：**

| 文件 | 商场数 | 具体商场 |
|---|---|---|
| `_variables.scss` | **153** | 绝大多数商场（主流，几乎必备） |
| `customStruts.js` | **14** | `新天地V2` `天环广场` `星河集团` `珠光集团` `金地集团` `前滩太古里` `南京建邺吾悦广场` + 大悦城系 7 个（`朝阳大悦城` / `朝阳大悦城(NoChooseHabit)` / `海淀大悦城` / `西安大悦城` / `西安熙地港_bak` / `丰台大悦春风里` / `成都天府大悦城`） |
| `extra.scss` | **7** | `银泰` `吉宝PAC` `光环集团` `北京国贸` `西岸中環` `香港置地` `珠海环宇城` |
| `customapp.js` | **5** | `天环广场` `南翔印象城` `南通印象城` `阿拉丁埋点` `上海七宝万科广场` |

> 找 `customStruts.js` 的参考写法优先看大悦城系（7 个商场同构，最能看出通用模式）或 `custom/天环广场/extra/` —— 后者是**唯一同时有 `customapp.js` + `customStruts.js`** 的商场，还额外有个 `customMiniLaunch.js`（非上述四种机制，属该商场自建）。

## 5. 命名与覆写约定（实证）

| 约定 | 规模 | 实证路径 | 用途 |
|---|---|---|---|
| **`mc-*` 前缀** | 624 个目录 | `custom/定制通用文件夹/extra/components/mc-image/` `mc-switch/` `mc-confirm/`、`extraComponents/mc-popup/` | **通用型/基础型**组件。业务组件用语义名（`home-explore` `card-level-swiper`） |
| **`*_c` 目录后缀** | 广泛 | `custom/荟聚/views/home/index_c/`；`custom/西岸中環` route 指向 `/center_c/center` `/list_c/list` | 标准页的**定制覆盖版** |
| **`*_c` 文件后缀** | 较少 | `find custom -name '*_c.js'` 有命中 | 同上（文件级） |
| **park `*_1` 后缀** | 少量 | `custom/吾悦集团/views/park/Park_1/`、`custom/银泰/views/park/index_1/` | park 模块定制，**必须与 park 同层级**（`views/park/` 之下） |
| **`newPackage/`** | 43 个商场 | `custom/西岸中環/newPackage/`、`custom/招商集团PAAS/newPackage/` | 商场自建分包 |

## 6. `usingComponents` 路径写法普查

全 custom JSON 共 ~12861 处引用：

| 写法 | 数量 | 占比 |
|---|---|---|
| 绝对路径（`/` 开头） | ~11.2k | **87%** |
| 相对路径（`./` `../`） | ~1.5k | 12% |
| 插件 `plugin://` / 裸名 | 少量 | 1% |

绝对路径首段集中在 `/extra`、`/extraComponents`、`/components`、`/views`、`/custom`。

```json
{
  "component": true,
  "usingComponents": {
    "mc-image": "/extra/components/mc-image/index"
  }
}
```

**为什么必须绝对路径**：见 [01 §6](01-architecture.md)。

## 7. JS import 相对路径基准表 ★

`extra/**` 内部互引，以 `custom/{商场}/` 为根：

| 源文件位置 | 目标 | 正确前缀 |
|---|---|---|
| `extra/components/<comp>/index.js` | `extra/apis/<x>.js` | `../../apis/<x>` |
| `extra/components/<group>/<comp>/index.js` | `extra/apis/<x>.js` | `../../../apis/<x>` |
| `extra/components/<comp>/index.js` | `extra/components/commonBehavior.js` | `../commonBehavior` |
| `extra/components/<group>/<comp>/index.js` | `extra/components/commonBehavior.js` | `../../commonBehavior` |
| `extra/components/<group>/<comp>/index.js` | `extra/components/<other>/<file>.js` | `../<other>/<file>` |
| `extra/views/<page>/index.js` | `extra/apis/<x>.js` | `../../apis/<x>` |
| `extra/views/<page>/components/<comp>/index.js` | `extra/apis/<x>.js` | `../../../apis/<x>` |

> `custom/新天地V3/extra/components/` 下同时存在**扁平组件**（`home-new-shops/index.js`，深度 2）和**分组组件**（`home-explore/explore-food/index.js`，深度 3）—— 两者到 `extra/apis/` 的层数**差一层**。抄错就是构建期 `module 'xxx.js' is not defined`。

**规则：写 import 前必须 `ls` 确认目标文件真实位置，不允许照抄"层级看起来差不多"的其他文件。**

### 找不到模块时的定位策略

`commonBehavior` / `apis/instance` / `utils/common` 这类基础依赖，custom 目录通常**没有本地副本**，运行时走 dist 基座。

```
1. 先确认 custom/{商场}/ 下有没有该文件
2. 没有 → 去 dist/ 相同相对路径找基座源码参考
3. 都没有 → 再去外部探索或考虑新增

❌ 不要在 custom 目录下创建同名副本"补全" —— 会污染覆写语义
```

## 8. `custom/AGENTS.md` 与实测的偏差

`custom/AGENTS.md`（146 行）内容可参考，但以下几处需修正：

| AGENTS.md 表述 | 实测结论 |
|---|---|
| 结构树未提 `extraComponents/` | 与 `extra/` 平级，落 `dist/extraComponents/`，引用 `/extraComponents/mc-popup/index` |
| 给出 `$primary-color: #1890ff` 等主题示例 | 通用层 `_variables.scss` 是 **0 字节空文件**，无任何基线变量 |
| 未提 `retain` 的破坏性 | 缺省时构建会**清空** dist 中被覆盖的标准页面文件内容 |
| 未提 `config/bin.js` 钩子 | `act` / `act2` 真实存在并串进流水线 |
| 未提 `extra/utils` 搬运特例 | `extra/utils/` → `dist/utils/`，且 `dist/extra/utils` 被删 |
| 未提 `views/` 按 route 声明搬运 | **页面不在 route.js 里就不进 dist** |
| 说"180+ 商场" | 实测 200 个目录，197 个可构建，含 2 个 `_bak` 归档与 ~14 个非商场功能模块 |

## 9. custom 层最容易犯的 5 个错误

### ① 新建页面后忘记写进 `config/route.js` → 页面在 dist 里凭空消失

构建通过、**无任何报错**、`dist/views/foo/bar/` 不存在、页面 404。因为 `custom()` 只整体复制 `extra/`，`views/` / `custom/` / `newPackage/` 是遍历 `customRoute` 逐条搬运的。

**新增页面必须同时改 route.js；新增组件放 `extra/components/` 则不需要。**

### ② `usingComponents` 写相对路径 → 被 dist 层级重排打爆

见 §6 和 [01 §6](01-architecture.md)。注意 `mc-popup` 在 dist **根**（`/extraComponents/...`），`mc-confirm` 文件名不是 `index`。

### ③ JS `import` 相对路径少写/多写一层

见 §7。扁平组件与分组组件深度差一层，必须先 `ls`。

### ④ 覆盖标准页面时漏掉 `retain` → 把标准页内容清空

`bin/a.js` 在匹配到同 `rule` 且 `!c.retain` 时，会把 dist 中标准页面的 `.wxml/.scss/.wxss` **写成空串**、`.js` **写成 `Page({data:{}})`**。

| 意图 | 正确写法 |
|---|---|
| 只改路由属性（如加 `auth: true`） | `replaceattr: true`（跳过文件复制） |
| 想部分复用标准页内容 | `retain: true` |
| 完整替换标准页 | 默认（不写 retain） |

**只加 `auth: true` 却没加 `replaceattr: true` → 标准页被清空 + 定制页没实现 → 白屏。**

### ⑤ 把 `extra/utils/`、通用层、`dist/ext.json` 当成"看起来该有的样子"

三个静默失败点，见 [01 §2](01-architecture.md)、§3、[02 §5](02-build-pipeline.md)。

### 附：两个高危命名陷阱

- `custom/Mall/` 是**真实可构建的商场目录**（只有 3 个 config 文件），与根级 `Mall/` 子模块同名不同物。
- `荟聚集团_bak`（327 文件）、`西安熙地港_bak` 带完整 `route.js`，**能被 `.env.local` 误选中构建**。
- `新天地V3` 大写 V、`恒隆集团v2` 小写 v —— `.env.local` 的 `MALL` 必须逐字符精确。
