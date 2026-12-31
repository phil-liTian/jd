# 会员权益 小程序端重构计划（Weapp.Custom · 新天地V3）

> **面向 AI 代理的工作者：** 使用 superpowers:executing-plans 逐任务实现。步骤用复选框（`- [ ]`）跟踪进度。每完成一个任务先 `node --check` 语法校验再提交。
>
> **本计划替代** `docs/superpowers/plans/2026-07-10-member-rights-weapp.md`（旧计划只做了单页面「我的权益」，UI 与设计稿严重不符，且接口指向 localhost 占位）。

**目标：** 按设计稿重构会员权益为**两个页面**：
1. **权益中心**（022 设计稿）—— 会员中心主页，只展示**当前卡级**权益概览。顶部会员卡 + 积分到期提醒 + 分类 Tab（可享 X 项权益）+ 生日礼遇 + 会员专区领券。
2. **我的权益**（005 设计稿）—— 权益详情列表页，**可切换卡级**查看全部（金/白金/银/黑金），按分类分组展示两种权益卡（海报大图 / 月月领券券样式）。

**导航关系：** 权益中心 →「全部」→ 我的权益（携带当前卡级）。

**接口策略（混合方案）：**
- **卡级列表 + 会员卡信息**：复用标准 Mall 接口 `api/memberight/user/getMemberCardConfigsAndPrivilegeStyle2`（返回 `MemberCardConfigs` 卡级列表、当前卡、升级进度）+ `api/user/user/GetUserAndMallCard`（头像/积分/昵称）+ `getGreenUserInfo`（绿心）+ `getMyCouponCount`（券数）。
- **分类分组权益**：新增自定义 V3 接口 `Xtd3MemberRights/GetMemberRights`（需后端配合，字段见下）。
- **会员专区领券**：复用现有 `home-member-zone` 组件的领券逻辑（若领券接口缺失，本计划任务中标注为待后端补充，先用 mock 兜底不阻塞）。

**架构：** 微信原生 `Page(master.build({}))`，页面放 `custom/新天地V3/views/memberRights/`，细粒度组件放**分包内** `custom/新天地V3/views/memberRights/components/`，API 放 `custom/新天地V3/extra/apis/memberRights.js`，路由 `custom/新天地V3/config/memberRights.js` → `config/route.js` 聚合。

**技术栈：** 微信小程序原生 / SCSS / 2 空格缩进 / 单引号 / 无分号 / `mc-*` 前缀。

**设计稿：**
- `custom/新天地V3/temp/UI/022__UI__权益中心.json`（375 宽，rpx = px × 2）
- `custom/新天地V3/temp/UI/005__UI__我的权益.json`（375 宽，rpx = px × 2）
- 图片：`custom/新天地V3/temp/UI/images/{005__我的权益,022__权益中心}/`，用 mp-mcp `uploadImage` 上传后替换为 CDN 地址。

---

## 关键约定（来自 .joycode/skills + 现有代码）

- **路由机制**：H5 风格 URL 驱动。
  - 权益中心 URL：`${domain}a/custom/${mallId}/memberRights/center`，rule 正则 `mallcoo.cn\\/a\\/custom\\/\\d*\\/memberRights\\/center`。
  - 我的权益 URL：`${domain}a/custom/${mallId}/memberRights/index`，rule 正则 `mallcoo.cn\\/a\\/custom\\/\\d*\\/memberRights\\/index`。
  - `subpackage: 'views/memberRights'` → 构建脚本 `bin/a.js` 自动新建分包并注册页面。
- **跳转**：`common.goRoutePage(h5Url)`。
- **图片域名拼接**：`common.formatImgUrl(path, width, height, type)`。
- **导航栏**：`<mc-head backdelta="1" title="会员中心">`（注意属性小写 `backdelta`，参考现有 index.wxml）。
- **请求封装 instance**：`instance(api, postData, noShowError, options)`，`options.mallIdKey` 指定 mallId 字段名，`options.noShowLoading`、`options.apiName`、`options.isSavePromise`。mallId 由 `getApp().globalData.mallId` 自动注入。
- **响应取数**：标准接口 `res.d`；自定义 V3 接口 `res.d.data`（外层 `res.d.bizCode===1` 成功）。
- **instance.js 缺失**：当前被删除（git status `D`），但 6 个 api 文件依赖它。**任务 1 首先恢复。**
- **可复用组件**：`extra/components/home-member-card`（会员卡，含卡级背景配置读取）、`home-member-zone`（会员领券三 Tab）。

---

## 设计稿结构拆解

### 权益中心（022，只展示当前卡级）
自上而下：
1. `mc-head` 导航「会员中心」
2. **会员卡头部**（358×120）：头像+头像框、昵称 Tina、卡级「金卡会员」、「我们已相伴 365 天」、积分 1,226 / 优惠券 3 / 绿心 69、升级进度「去升级 2,500/5,000」、「完善信息」按钮
3. **积分到期提醒条**：「您有 316 积分将于 2028 年 1 月 1 日到期，请尽快使用」
4. **我的权益分类区**（375×158）：卡级图标横排（Group 264~268）+「可享 8 项权益」+「全部」跳转（→ 我的权益页）
5. **生日礼遇**区块
6. **会员专区领券**（Frame 2403，复用 home-member-zone 领券样式）

### 我的权益（005，可切换卡级）
自上而下：
1. `mc-head` 导航
2. **会员卡切换头部**（375×132）：卡级 Tab「银卡/白金卡/金卡/黑金卡」+ 当前卡级卡片（卡名、去升级进度）
3. **分类分组**（黑金卡最全，共 3 组）：
   - **乐享无界**（Frame 2371）：海报大图卡片
   - **出行无界**（Frame 2372）
   - **积分礼遇**（Frame 2368）：列表样式
4. 每组内两种权益卡：
   - **海报**（type=poster）：大图 + 标题 + 有效期 + 「了解更多」
   - **月月领券**（type=coupon）：券样式，左图右信息 + 「立即领取」
5. 空状态 / 加载中
6. 关联「兑换详情页」「领券详情页」（本期先做跳转，详情页不在本计划范围，标注为后续）

---

## 组件拆分（细粒度，放分包内 views/memberRights/components/）

| 组件 | 用于 | 职责 |
|------|------|------|
| `member-card-header/` | 权益中心 | 会员卡头部（头像/昵称/卡级/积分券绿心/升级进度/完善信息）。复用 home-member-card 取数逻辑，样式按 022 重做 |
| `points-expire-tip/` | 权益中心 | 积分到期提醒条 |
| `rights-category-nav/` | 权益中心 | 分类卡级图标横排 +「可享 X 项权益·全部」跳转 |
| `birthday-gift/` | 权益中心 | 生日礼遇区块 |
| `member-coupon-zone/` | 权益中心 | 会员专区领券（复用/改写 home-member-zone 领券 Tab） |
| `card-level-switcher/` | 我的权益 | 卡级 Tab 切换 + 当前卡级卡片展示 |
| `rights-category-group/` | 我的权益 | 单个分类分组容器（标题 + 权益卡列表 slot） |
| `rights-card-poster/` | 我的权益 | 海报大图权益卡 |
| `rights-card-coupon/` | 我的权益 | 月月领券券样式权益卡 |

> 组件规范：`Component({})`，属性小驼峰（遵循项目 CODING_RULES.md），事件用 `triggerEvent`，样式 `.scss` 用 rpx（px×2）。

---

## 文件结构

```
custom/新天地V3/
├── extra/apis/
│   ├── instance.js                    # 恢复（任务1）
│   └── memberRights.js                # 重写：GetMemberRights + 会员卡聚合（任务1）
├── config/
│   ├── memberRights.js                # 两条路由 center + index（任务2）
│   └── route.js                       # 聚合（任务2）
└── views/memberRights/
    ├── center/                        # 权益中心页（任务3-4）
    │   ├── index.{js,wxml,scss,json}
    ├── index/                         # 我的权益页（任务5-6，重构现有）
    │   ├── index.{js,wxml,scss,json}
    └── components/                    # 细粒度组件（任务7-8）
        ├── member-card-header/
        ├── points-expire-tip/
        ├── rights-category-nav/
        ├── birthday-gift/
        ├── member-coupon-zone/
        ├── card-level-switcher/
        ├── rights-category-group/
        ├── rights-card-poster/
        └── rights-card-coupon/
```

---

## 任务 1：恢复 instance.js + 重写 memberRights API

**文件：**
- 恢复：`custom/新天地V3/extra/apis/instance.js`（从 HEAD 恢复）
- 重写：`custom/新天地V3/extra/apis/memberRights.js`

- [ ] **步骤 1：恢复 instance.js**
```bash
cd /Users/liuyong84/Desktop/weapp
git checkout HEAD -- custom/新天地V3/extra/apis/instance.js
```
校验其他依赖文件不再报缺失。

- [ ] **步骤 2：重写 memberRights.js**（去掉 localhost 占位，改用标准 instance）

```javascript
import instance from './instance'
import { getUserAndMallCard, getMyCouponCount } from './user/index'
import { getGreenUserInfo } from './greenEnergy/greenEnergy'

const common = require('../../utils/common.js')

/**
 * 卡级列表 + 当前卡级 + 升级进度（标准 Mall 接口）
 * api/memberight/user/getMemberCardConfigsAndPrivilegeStyle2
 * res.d.data: { MemberCardConfigId(当前卡ID), MemberCardConfigs[{ID,Title,Photo,CardLevel}], GradeConditionList, ... }
 */
export const getMemberCardConfigs = data =>
  instance('api/memberight/user/getMemberCardConfigsAndPrivilegeStyle2', data, false, { mallIdKey: 'MallID' })

/**
 * 分类分组权益（自定义 V3 新接口，需后端配合）
 * api/customv3/Xtd3MemberRights/GetMemberRights
 * @param {Object} data
 * @param {string} [data.CardLevelID] 卡级ID，不传=当前卡级
 * res.d.data: {
 *   selectedCardLevelBg,
 *   categories: [{ id, name, icon, sort, rights: [
 *     { id, name, type(1=poster/2=coupon), image, redirectUrl, weight, displayType(1=长期), startTime, endTime }
 *   ]}]
 * }
 */
export const getMemberRights = data =>
  instance('api/customv3/Xtd3MemberRights/GetMemberRights', data, false, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    apiName: 'getMemberRights',
  })

/**
 * 会员卡聚合信息（头像/昵称/积分/券/绿心/升级进度）
 * 组合 GetUserAndMallCard + GetGreenUserInfo + GetMyCouponCount
 * 返回归一化后的 memberInfo 对象
 */
export const getMemberCardInfo = () => {
  if (!common.isLogin || !common.isLogin()) return Promise.resolve(null)
  const uid = common.getUid && common.getUid()
  return Promise.all([
    getUserAndMallCard().catch(() => null),
    getGreenUserInfo().catch(() => null),
    getMyCouponCount({ UID: uid }).catch(() => null),
  ]).then(([cardRes, greenRes, couponRes]) => {
    const card = (cardRes && cardRes.d) || {}
    const green = (greenRes && greenRes.d && greenRes.d.data) || {}
    const couponCount = couponRes && couponRes.d != null ? couponRes.d : 0
    return {
      name: card.NickName || green.NickName || '',
      cardLevel: card.GradeName || card.CardName || card.MallCardName || '',
      avatar: card.Avatar || green.Avatar || '',
      points: card.Bonus || 0,
      greenHeart: green.UsableIntegral || 0,
      coupon: couponCount || 0,
    }
  })
}
```

- [ ] **步骤 3：语法校验**
```bash
node --check custom/新天地V3/extra/apis/instance.js
node --check custom/新天地V3/extra/apis/memberRights.js
```

- [ ] **步骤 4：Commit** `feat(xtd3): 恢复 instance 并重写会员权益 API 为混合方案`

> **待后端确认点（实现时用 AskUserQuestion 提示）：** `Xtd3MemberRights/GetMemberRights` 后端是否已就绪？若未就绪，先按上述响应结构 mock 数据联调页面，标注 TODO。

---

## 任务 2：路由配置（两个页面）

**文件：**
- 创建：`custom/新天地V3/config/memberRights.js`
- 修改：`custom/新天地V3/config/route.js`

- [ ] **步骤 1：创建 memberRights.js 路由**
```javascript
module.exports = [
  /* 权益中心（会员中心主页，当前卡级） */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/memberRights\\/center',
    path: '/center/index',
    shortRule: '\\d*\\/memberRights\\/center',
    isNew: true,
    auth: true,
    subpackage: 'views/memberRights',
    meta: { businessSrc: 20000 },
  },
  /* 我的权益（切换卡级查看全部） */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/memberRights\\/index',
    path: '/index/index',
    shortRule: '\\d*\\/memberRights\\/index',
    isNew: true,
    auth: true,
    subpackage: 'views/memberRights',
    meta: { businessSrc: 20001 },
  },
]
```

- [ ] **步骤 2：route.js 聚合**（读取现有内容后追加 memberRights，勿覆盖已有 greenEnergy 等）

- [ ] **步骤 3：语法校验** `node --check` 两文件

- [ ] **步骤 4：Commit** `feat(xtd3): 新增权益中心与我的权益路由`

---

## 任务 3：我的权益页组件（005 用）

**文件（分包内组件）：**
- `views/memberRights/components/card-level-switcher/index.{js,wxml,scss,json}`
- `views/memberRights/components/rights-category-group/index.{js,wxml,scss,json}`
- `views/memberRights/components/rights-card-poster/index.{js,wxml,scss,json}`
- `views/memberRights/components/rights-card-coupon/index.{js,wxml,scss,json}`

- [ ] **步骤 1：card-level-switcher**（卡级 Tab + 当前卡片）
  - 属性：`cardLevels`（[{id,name,photo}]）、`activeCardLevelId`、`upgradeText`
  - 事件：`bindchange`（切换卡级，携带 id）
  - 样式按 005「会员卡」区（375×132），卡级 Tab「银卡/白金卡/金卡/黑金卡」
- [ ] **步骤 2：rights-category-group**（分类分组容器）
  - 属性：`categoryName`、`categoryIcon`
  - slot 承载权益卡
- [ ] **步骤 3：rights-card-poster**（海报大图卡）
  - 属性：`right`（{name,imageUrl,displayText,redirectUrl}）
  - 事件：`bindtap`（携带 redirectUrl）
  - 样式：大图 widthFix + 底部标题/有效期/「了解更多」
- [ ] **步骤 4：rights-card-coupon**（月月领券券样式卡）
  - 属性：`right`
  - 样式：左图右信息 + 「立即领取」
- [ ] **步骤 5：各组件 node --check js**
- [ ] **步骤 6：Commit** `feat(xtd3): 我的权益页细粒度组件`

> 命名遵循 CODING_RULES.md：小驼峰属性，无下划线。

---

## 任务 4：我的权益页重构（index）

**文件：**
- 重写：`views/memberRights/index/index.{js,wxml,scss,json}`

- [ ] **步骤 1：index.js**
  - `onLoad(options)`：读 `options.cardLevelId`（从权益中心跳转带入），`getMemberCardConfigs()` 拿卡级列表，`getMemberRights({CardLevelID})` 拿分类权益
  - 预处理：`displayText`（长期有效 / startTime~endTime）、`imageUrl`（formatImgUrl）、`iconUrl`
  - `onCardLevelChange`：切换卡级重新拉 `getMemberRights`
  - `onRightsTap`：`common.goRoutePage(redirectUrl)`，无地址 toast
  - `onPullDownRefresh`
- [ ] **步骤 2：index.wxml**
  - `<mc-head>` + `card-level-switcher` + 分类循环 `rights-category-group` 内嵌 `rights-card-poster`/`rights-card-coupon`（按 `right.type` 区分）+ 空态 + 加载态
- [ ] **步骤 3：index.scss**（375 宽，px×2）
- [ ] **步骤 4：index.json** 引用四个分包组件（相对路径）+ mc-head + `enablePullDownRefresh`
- [ ] **步骤 5：node --check index.js**
- [ ] **步骤 6：Commit** `feat(xtd3): 重构我的权益页按设计稿实现卡级切换`

---

## 任务 5：权益中心页组件（022 用）

**文件（分包内组件）：**
- `member-card-header/`、`points-expire-tip/`、`rights-category-nav/`、`birthday-gift/`、`member-coupon-zone/`

- [ ] **步骤 1：member-card-header**（会员卡头部）
  - 内部调 `getMemberCardInfo()` + `getMemberCardConfigs()` 拿升级进度
  - 展示：头像框/昵称/卡级/相伴天数/积分·券·绿心/去升级进度/完善信息按钮
  - 事件：`bindperfect`（完善信息）、`bindupgrade`（去升级）
- [ ] **步骤 2：points-expire-tip**（积分到期提醒）
  - 属性：`points`、`expireDate`；无到期数据则不渲染
- [ ] **步骤 3：rights-category-nav**（分类概览 +「全部」）
  - 属性：`categories`（图标横排）、`rightsCount`
  - 事件：`bindall`（跳我的权益页，携当前卡级）
- [ ] **步骤 4：birthday-gift**（生日礼遇）
  - 属性：`gift`（图/文/跳转）
- [ ] **步骤 5：member-coupon-zone**（会员专区领券）
  - 参考/复用 `extra/components/home-member-zone` 领券 Tab；领券接口若缺失先 mock，标注 TODO
- [ ] **步骤 6：各组件 node --check**
- [ ] **步骤 7：Commit** `feat(xtd3): 权益中心页细粒度组件`

---

## 任务 6：权益中心页装配（center）

**文件：**
- 创建：`views/memberRights/center/index.{js,wxml,scss,json}`

- [ ] **步骤 1：center/index.js**
  - `onLoad`：`getMemberCardConfigs()` 拿当前卡级 + `getMemberRights({})`（当前卡级）拿分类
  - `onAllTap`：`goRoutePage(我的权益URL + ?cardLevelId=当前)`
  - `onPerfectTap` / `onUpgradeTap`：跳对应页
- [ ] **步骤 2：center/index.wxml** 装配 5 个组件
- [ ] **步骤 3：center/index.scss**
- [ ] **步骤 4：center/index.json** 引用组件 + mc-head
- [ ] **步骤 5：node --check**
- [ ] **步骤 6：Commit** `feat(xtd3): 权益中心页装配`

---

## 任务 7：图片上传与地址替换

- [ ] **步骤 1：清点设计稿图片**：`005__我的权益/`（41 张）、`022__权益中心/`（29 张）。筛出真正用作静态素材的图（卡级背景、分类图标、生日礼遇图、券底图、空态图等），排除纯占位截图。
- [ ] **步骤 2：用 mp-mcp `uploadImage` 上传**每张选定图片，拿到 CDN 地址（i1.mallcoo.cn）。
- [ ] **步骤 3：替换** 各组件 wxml/scss/js 中的本地路径为 CDN 地址。建立「本地哈希名 → CDN URL」映射表记录在提交信息或临时说明里。
- [ ] **步骤 4：Commit** `feat(xtd3): 上传权益页图片素材并替换为 CDN 地址`

> 用户能后台配置的图（卡级背景 memberCardBgMap 等）优先走配置中心，不硬编码；纯装饰性素材才上传硬编码。实现时对每类图判断走配置还是硬编码。

---

## 任务 8：构建验证与联调

- [ ] **步骤 1：确认 .env.local MALL=新天地V3**（只确认不擅改）
- [ ] **步骤 2：构建** `npm run build`（或项目 gulp 命令），检查产物：
  ```bash
  grep -n "memberRights" dist/utils/route/routeConfig.js
  grep -n "memberRights" dist/app.json
  ```
  预期：两条路由（center + index）注入 custom 段，分包 `views/memberRights` 注册 `center/index` 与 `index/index` 两页面。
- [ ] **步骤 3：微信开发者工具打开 dist**，编译无报错。
- [ ] **步骤 4：权益中心页验证**：会员卡数据、积分到期提醒、分类概览、生日礼遇、领券区正常；「全部」跳我的权益并带当前卡级。
- [ ] **步骤 5：我的权益页验证**：默认展示当前卡级；切换卡级 Tab 重新拉数据、背景/权益更新；海报/月月领券两种卡区分正确；点击跳转；空态/下拉刷新。
- [ ] **步骤 6：Commit（若有修复）**

---

## 自检

**规格覆盖：**
- 权益中心（022）：会员卡头部 ✓ 积分到期 ✓ 分类概览 ✓ 生日礼遇 ✓ 领券 ✓ →全部跳转 ✓（任务 5-6）
- 我的权益（005）：卡级切换 ✓ 分类分组 ✓ 海报卡 ✓ 月月领券卡 ✓ 空态/刷新 ✓（任务 3-4）
- 接口混合方案：标准卡级/会员卡接口 ✓ + 自定义 GetMemberRights ✓（任务 1）
- 路由两页面 + 分包注册 ✓（任务 2）
- 组件细粒度拆分到分包 ✓（任务 3、5）
- 图片上传替换 ✓（任务 7）
- 构建联调 ✓（任务 8）

**待确认/待后端点（实现时处理，不阻塞）：**
- `Xtd3MemberRights/GetMemberRights` 后端就绪状态 → 未就绪先 mock。
- 会员专区领券接口 → 缺失先 mock。
- 「兑换详情页」「领券详情页」→ 本计划只做跳转，详情页后续单独排期。
- 卡级图标/背景 → 优先配置中心，装饰素材才硬编码上传。
- 字段命名以 CODING_RULES.md 为准（小驼峰、无下划线）。
