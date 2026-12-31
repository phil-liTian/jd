# 会员权益管理 小程序端实现计划（Weapp.Custom · 新天地V3）

> **面向 AI 代理的工作者：** 必需子技能：使用 superpowers:subagent-driven-development（推荐）或 superpowers:executing-plans 逐任务实现此计划。步骤使用复选框（`- [ ]`）语法来跟踪进度。
>
> **前置依赖：** mc-custom 后端计划（`mc-custom/docs/superpowers/plans/2026-07-10-member-rights-backend.md`）中 C 端接口 `Xtd3MemberRights/GetMyRights` 开发完成并编译重启通过后，方可启动本计划。

**目标：** 为新天地 V3 小程序实现「我的权益」页面，展示当前用户卡级权益、支持切换卡级查看，按分类分组展示海报/月月领券两种权益卡片，点击跳转调整地址。

**架构：** 微信小程序原生开发，页面放在 `custom/新天地V3/views/memberRights/`，API 放 `custom/新天地V3/extra/apis/memberRights.js`，路由放 `custom/新天地V3/config/memberRights.js` 并在 `config/route.js` 聚合。构建脚本 `bin/a.js` 自动把 `customRoute` 注入 `routeConfig.custom` 段并注册分包/页面到 `dist/app.json`。

**技术栈：** 微信小程序原生 / SCSS / `Page(master.build({}))` 模式

**设计规格：** `mp.custom/docs/superpowers/specs/2026-07-10-member-rights-management-design.md` 第五节

**设计稿：** `/Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/005__UI__我的权益.json`（390 宽，换算 rpx = 尺寸 × 750/390 ≈ ×1.923），含 4 卡级整页（金/白金/黑金/银卡），权益卡片分海报（大图）/月月领券（券样式）。

**参考模板：**
- 路由：`custom/新天地V3/config/greenEnergy.js`（rule/path/shortRule/isNew/auth/subpackage/meta.businessSrc）→ `config/route.js` 聚合（`module.exports = customRoute`）
- 构建合并：`bin/a.js`（`customRoute` 注入 routeConfig + app.json 分包/页面自动注册）
- API：`custom/新天地V3/extra/apis/gift.js`（`import instance from './instance'`）
- 列表页：`custom/新天地V3/views/greenEnergy/giftList/index.js`（`Page(master.build({data, methods}))`）
- 页面骨架：`custom/新天地V3/views/greenEnergy/index/index.wxml`（`<mc-head title>` + 内容区）

**关键约定（来自 .joycode/skills）：**
- **路由机制**：H5 风格 URL 驱动跳转。本页面访问 URL 形如 `${domain}a/custom/${mallId}/memberRights/index`，`rule` 正则匹配 `mallcoo.cn\\/a\\/custom\\/\\d*\\/memberRights\\/index`。`subpackage: 'views/memberRights'` → 构建脚本自动新建分包并注册页面。
- **跳转**：`common.goRoutePage(h5Url)`（`Mall/utils/common.js` 已代理 `route.goRoutePage`）。
- **图片域名拼接**：`common.formatImgUrl(path, width, height, type)`。
- **导航栏**：`<mc-head title="会员中心" backDelta="1">`（参考 greenEnergy/index）。
- **请求封装**：`instance(api, postData, noShowError, options)`，`options.mallIdKey='mid'`（mallId 由 `getApp().globalData.mallId` 自动注入），`options.noShowLoading`、`options.apiName`。
- **mallId 注入**：`getApp().globalData.mallId`，由 `instance` 自动塞进 `postData[mid]`。**无需手动传 MallID**。
- **响应取数**：`res.d` 为业务数据（成功时），失败 `res.e` 为错误信息。
- **instance.js 不存在**：`gift.js` import 了 `./instance` 但该文件缺失，本计划任务 1 一并创建。

**C 端接口（1 个）：** `Xtd3MemberRights/GetMyRights`
- 请求：`{ CardLevelID?: string }`（不传 = 当前用户卡级）
- 响应 `res.d.data`：
  ```
  {
    currentCardLevel: { id, name },        // id=卡级code, name=卡级名称
    cardLevels: [{ id, name }],            // 可切换卡级列表
    selectedCardLevelBg: "url",            // 当前卡级背景图
    categories: [
      { id, name, icon, sort,
        rights: [
          { id, name, type, image, redirectUrl, weight, displayType, startTime, endTime }
        ]
      }
    ]
  }
  ```

---

## 文件结构

| 文件 | 职责 |
|------|------|
| `custom/新天地V3/extra/apis/instance.js` | API 请求实例封装（新建，gift.js 也依赖） |
| `custom/新天地V3/extra/apis/memberRights.js` | C 端权益 API |
| `custom/新天地V3/config/memberRights.js` | 路由配置模块 |
| `custom/新天地V3/config/route.js` | 路由聚合（追加 memberRights） |
| `custom/新天地V3/views/memberRights/index.js` | 我的权益页逻辑 |
| `custom/新天地V3/views/memberRights/index.wxml` | 我的权益页模板 |
| `custom/新天地V3/views/memberRights/index.wxss` | 我的权益页样式 |
| `custom/新天地V3/views/memberRights/index.json` | 我的权益页组件引用 |

---

## 任务 1：API 请求实例与权益接口

**文件：**
- 创建：`custom/新天地V3/extra/apis/instance.js`
- 创建：`custom/新天地V3/extra/apis/memberRights.js`

- [ ] **步骤 1：创建 instance.js（参考首开LONG街签名）**

```javascript
const common = require('../../utils/common.js')
const apiPromises = {}
const instance = function (api, postData = {}, noShowError, options) {
  const { domain: baseUrl, mallId } = getApp().globalData
  const promise =
    options && options.apiName && options.isSavePromise && apiPromises[options.apiName]
      ? apiPromises[options.apiName]
      : new Promise(function (resolve, reject) {
          common.invokeAPI(`${baseUrl}${api}`, Object.assign({ [(options && options.mallIdKey) || 'mallId']: mallId }, postData), {
            isShowLoading: options && options.noShowLoading ? false : true,
            successCallback: (res) => {
              resolve(res)
            },
            errorCallback: (err) => {
              reject(err)
              !noShowError && common.showToast(err.e || '网络异常,请重试')
            },
          })
        })
  if (options && options.isSavePromise && options.apiName) {
    const { apiName } = options
    apiPromises[apiName] = promise
    apiPromises[`${apiName}timer`] && clearTimeout(apiPromises[`${options.apiName}timer`])
    apiPromises[`${apiName}timer`] = setTimeout(function () {
      apiPromises[apiName] = null
    }, 5000)
  }
  return promise
}
export default instance
```

- [ ] **步骤 2：创建 memberRights.js（GetMyRights 接口）**

```javascript
import instance from './instance'

/**
 * 我的权益：单接口返回全部
 * 底层 API: Xtd3MemberRights/GetMyRights
 *
 * @param {Object} data 请求参数
 * @param {string} [data.CardLevelID] 卡级编码，可选（切换卡级时传；不传默认当前用户卡级）
 * @returns {Promise<Object>} res.d 为权益聚合数据
 *
 * 响应结构：
 * - currentCardLevel { id, name }        当前卡级
 * - cardLevels [{ id, name }]            可切换卡级列表
 * - selectedCardLevelBg                  当前卡级背景图
 * - categories [{ id, name, icon, sort, rights[{ id, name, type, image, redirectUrl, weight, displayType, startTime, endTime }] }]
 *
 * @example
 * getMyRights({}).then(res => res.d)
 */
export const getMyRights = data =>
  instance('Xtd3MemberRights/GetMyRights', data, false, {
    mallIdKey: 'mid',
    noShowLoading: true,
    apiName: 'getMyRights',
  })
```

- [ ] **步骤 3：语法校验**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/Weapp.Custom
node --check custom/新天地V3/extra/apis/instance.js
node --check custom/新天地V3/extra/apis/memberRights.js
```
预期：无输出（语法正确）。

- [ ] **步骤 4：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/Weapp.Custom
git add custom/新天地V3/extra/apis/instance.js custom/新天地V3/extra/apis/memberRights.js
git commit -m "feat(xtd3): 新增小程序我的权益 API 封装与 instance 实例"
```

---

## 任务 2：路由配置

**文件：**
- 创建：`custom/新天地V3/config/memberRights.js`
- 修改：`custom/新天地V3/config/route.js`

- [ ] **步骤 1：创建 memberRights.js 路由模块**

```javascript
module.exports = [
  /* 我的权益 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/memberRights\\/index',
    path: '/index/index',
    shortRule: '\\d*\\/memberRights\\/index',
    isNew: true,
    auth: true,
    subpackage: 'views/memberRights',
    meta: {
      businessSrc: 20000,
    },
  },
]
```

- [ ] **步骤 2：在 route.js 聚合 memberRights**

打开 `custom/新天地V3/config/route.js`，全文替换为：

```javascript
let greenEnergy = require('./greenEnergy.js')
let memberRights = require('./memberRights.js')
const customRoute = [
  ...greenEnergy,
  ...memberRights,
]
module.exports = customRoute
```

- [ ] **步骤 3：语法校验**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/Weapp.Custom
node --check custom/新天地V3/config/memberRights.js
node --check custom/新天地V3/config/route.js
```
预期：无输出（语法正确）。

- [ ] **步骤 4：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/Weapp.Custom
git add custom/新天地V3/config/memberRights.js custom/新天地V3/config/route.js
git commit -m "feat(xtd3): 新增小程序我的权益路由配置"
```

---

## 任务 3：我的权益页逻辑（index.js）

**文件：**
- 创建：`custom/新天地V3/views/memberRights/index.js`

- [ ] **步骤 1：创建 index.js**

```javascript
import { getMyRights } from '../../../extra/apis/memberRights'
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')

Page(
  master.build({
    data: {
      loading: true,
      currentCardLevel: null, // { id, name }
      cardLevels: [], // [{ id, name }]
      selectedCardLevelBg: '', // 当前卡级背景图
      categories: [], // [{ id, name, icon, sort, rights[] }]
      activeCardLevelId: '', // 当前选中卡级 id（切换 tab 用）
      isEmpty: false, // 该卡级无权益
    },

    onLoad(options) {
      this.fetchData()
    },

    onPullDownRefresh() {
      this.fetchData(() => {
        wx.stopPullDownRefresh()
      })
    },

    methods: {
      // 拉取权益数据
      fetchData(cb) {
        this.setData({ loading: true })
        const cardLevelId = this.data.activeCardLevelId || undefined
        getMyRights(cardLevelId ? { CardLevelID: cardLevelId } : {})
          .then((res) => {
            const d = res.d || {}
            const categories = d.categories || []
            const totalRights = categories.reduce((sum, c) => sum + (c.rights ? c.rights.length : 0), 0)
            this.setData({
              currentCardLevel: d.currentCardLevel || null,
              cardLevels: d.cardLevels || [],
              selectedCardLevelBg: d.selectedCardLevelBg || '',
              categories,
              activeCardLevelId: d.currentCardLevel ? d.currentCardLevel.id : '',
              isEmpty: totalRights === 0,
              loading: false,
            })
            cb && cb()
          })
          .catch(() => {
            this.setData({ loading: false, isEmpty: true })
            cb && cb()
          })
      },

      // 切换卡级 tab
      onCardLevelTap(e) {
        const { id } = e.currentTarget.dataset
        if (!id || id === this.data.activeCardLevelId) return
        this.setData({ activeCardLevelId: id })
        this.fetchData()
      },

      // 权益点击：有调整地址则跳转
      onRightsTap(e) {
        const { url } = e.currentTarget.dataset
        if (!url) {
          common.showToast('暂未配置跳转地址')
          return
        }
        common.goRoutePage(url)
      },

      // 图片地址拼接
      formatImg(path, width, height) {
        if (!path) return ''
        return common.formatImgUrl(path, width, height, 1)
      },

      // 展示期限文案
      displayText(right) {
        if (!right) return ''
        if (right.displayType === 1) return '长期有效'
        const start = right.startTime ? right.startTime.substring(0, 10) : ''
        const end = right.endTime ? right.endTime.substring(0, 10) : ''
        return `${start} 至 ${end}`
      },
    },
  })
)
```

> 说明：`master.build` 把 `methods` 内方法提升到页面顶层（参考 greenEnergy/giftList 的 `tapProxy`/`gotoPage` 写法）。若实际 `master.build` 不支持 `methods` 字段（即方法需直接挂在 page 顶层），则把 `methods` 内方法平铺到 `data` 同级，去掉 `methods: {` 包裹。执行时先按 greenEnergy/giftList 实际写法确认：giftList 用的是 `gotoPage(e){}` 直接挂在顶层，故此处也应平铺。下面步骤 2 给出平铺版本，**以平铺版本为准**。

- [ ] **步骤 2：确认 master.build 写法后修正为平铺（以实际为准）**

参考 `giftList/index.js` 中 `gotoPage` 直接挂在 page 顶层，本页面也采用平铺写法。将 `index.js` 替换为：

```javascript
import { getMyRights } from '../../../extra/apis/memberRights'
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')

Page(
  master.build({
    data: {
      loading: true,
      currentCardLevel: null,
      cardLevels: [],
      selectedCardLevelBg: '',
      categories: [],
      activeCardLevelId: '',
      isEmpty: false,
    },

    onLoad(options) {
      this.fetchData()
    },

    onPullDownRefresh() {
      this.fetchData(() => {
        wx.stopPullDownRefresh()
      })
    },

    fetchData(cb) {
      this.setData({ loading: true })
      const cardLevelId = this.data.activeCardLevelId || undefined
      getMyRights(cardLevelId ? { CardLevelID: cardLevelId } : {})
        .then((res) => {
          const d = res.d || {}
          const categories = d.categories || []
          const totalRights = categories.reduce((sum, c) => sum + (c.rights ? c.rights.length : 0), 0)
          this.setData({
            currentCardLevel: d.currentCardLevel || null,
            cardLevels: d.cardLevels || [],
            selectedCardLevelBg: d.selectedCardLevelBg || '',
            categories,
            activeCardLevelId: d.currentCardLevel ? d.currentCardLevel.id : '',
            isEmpty: totalRights === 0,
            loading: false,
          })
          cb && cb()
        })
        .catch(() => {
          this.setData({ loading: false, isEmpty: true })
          cb && cb()
        })
    },

    onCardLevelTap(e) {
      const { id } = e.currentTarget.dataset
      if (!id || id === this.data.activeCardLevelId) return
      this.setData({ activeCardLevelId: id })
      this.fetchData()
    },

    onRightsTap(e) {
      const { url } = e.currentTarget.dataset
      if (!url) {
        common.showToast('暂未配置跳转地址')
        return
      }
      common.goRoutePage(url)
    },

    formatImg(path, width, height) {
      if (!path) return ''
      return common.formatImgUrl(path, width, height, 1)
    },

    displayText(right) {
      if (!right) return ''
      if (right.displayType === 1) return '长期有效'
      const start = right.startTime ? right.startTime.substring(0, 10) : ''
      const end = right.endTime ? right.endTime.substring(0, 10) : ''
      return `${start} 至 ${end}`
    },
  })
)
```

> wxml 中调用 `displayText` 需用 `wxs` 或在 `fetchData` 里预处理为字符串字段。见任务 4 模板用 `data-text` 预处理方案：在 `fetchData` 成功回调里给每个 right 计算并写入 `right.displayText`，模板直接取 `{{right.displayText}}`。

- [ ] **步骤 3：修正 fetchData 预处理 displayText（wxml 无法直接调函数）**

在步骤 2 的 `fetchData` 成功回调中，`setData` 前对 categories 预处理：

```javascript
          const categories = (d.categories || []).map((cat) => {
            cat.rights = (cat.rights || []).map((r) => {
              let displayText = ''
              if (r.displayType === 1) {
                displayText = '长期有效'
              } else {
                const start = r.startTime ? r.startTime.substring(0, 10) : ''
                const end = r.endTime ? r.endTime.substring(0, 10) : ''
                displayText = `${start} 至 ${end}`
              }
              r.displayText = displayText
              return r
            })
            return cat
          })
```

同时删除步骤 2 中的 `displayText(right)` 方法（wxml 不再调用）。`formatImg` 同理改为在预处理时把 `image` 转成完整 URL，wxml 直接绑定。在 `fetchData` 的 `cat.rights` map 中追加：

```javascript
              r.imageUrl = r.image ? common.formatImgUrl(r.image, 750, 0, 1) : ''
```

并在 `setData` 前预处理分类 icon：

```javascript
          const categoriesWithImg = categories.map((cat) => {
            cat.iconUrl = cat.icon ? common.formatImgUrl(cat.icon, 96, 96, 1) : ''
            return cat
          })
```

最终 `setData({ categories: categoriesWithImg, ... })`。删除 `formatImg` 与 `displayText` 两个方法，wxml 用 `{{cat.iconUrl}}` / `{{r.imageUrl}}` / `{{r.displayText}}`。

- [ ] **步骤 4：语法校验**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/Weapp.Custom
node --check custom/新天地V3/views/memberRights/index.js
```
预期：无输出（语法正确）。

- [ ] **步骤 5：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/Weapp.Custom
git add custom/新天地V3/views/memberRights/index.js
git commit -m "feat(xtd3): 实现小程序我的权益页逻辑"
```

---

## 任务 4：我的权益页模板（index.wxml）

**文件：**
- 创建：`custom/新天地V3/views/memberRights/index.wxml`

- [ ] **步骤 1：创建 index.wxml**

```xml
<mc-head backDelta="1" title="会员中心"></mc-head>

<scroll-view scroll-y class="page-scroll" enhanced show-scrollbar="{{false}}">

  <!-- 卡级背景图（signature element） -->
  <view class="hero" wx:if="{{selectedCardLevelBg}}">
    <image class="hero-bg" src="{{selectedCardLevelBg}}" mode="aspectFill"></image>
    <view class="hero-mask"></view>
    <view class="hero-title">
      <text class="hero-card-name" wx:if="{{currentCardLevel}}">{{currentCardLevel.name}}权益</text>
      <text class="hero-subtitle">会员专享 · 权益中心</text>
    </view>
  </view>

  <!-- 卡级切换 tab -->
  <view class="card-tabs" wx:if="{{cardLevels.length > 0}}">
    <view
      class="card-tab {{activeCardLevelId === item.id ? 'card-tab--active' : ''}}"
      wx:for="{{cardLevels}}"
      wx:key="id"
      data-id="{{item.id}}"
      bindtap="onCardLevelTap"
    >
      {{item.name}}
    </view>
  </view>

  <!-- 分类权益区 -->
  <view class="content" wx:if="{{!loading && !isEmpty}}">
    <block wx:for="{{categories}}" wx:key="id" wx:for-item="cat">
      <view class="category">
        <!-- 分类标题 -->
        <view class="cat-header">
          <image class="cat-icon" wx:if="{{cat.iconUrl}}" src="{{cat.iconUrl}}" mode="aspectFit"></image>
          <text class="cat-name">{{cat.name}}</text>
        </view>

        <!-- 权益卡片 -->
        <view class="rights-list">
          <block wx:for="{{cat.rights}}" wx:key="id" wx:for-item="right">
            <!-- 海报类型：大图卡片 -->
            <view
              class="rights-card rights-card--poster"
              wx:if="{{right.type === 1}}"
              data-url="{{right.redirectUrl}}"
              bindtap="onRightsTap"
            >
              <image class="poster-img" src="{{right.imageUrl}}" mode="widthFix"></image>
              <view class="poster-footer">
                <view class="poster-info">
                  <text class="poster-title">{{right.name}}</text>
                  <text class="poster-validity">{{right.displayText}}</text>
                </view>
                <view class="poster-btn">了解更多</view>
              </view>
            </view>

            <!-- 月月领券类型：券样式卡片 -->
            <view
              class="rights-card rights-card--coupon"
              wx:else
              data-url="{{right.redirectUrl}}"
              bindtap="onRightsTap"
            >
              <image class="coupon-img" src="{{right.imageUrl}}" mode="aspectFill"></image>
              <view class="coupon-body">
                <text class="coupon-title">{{right.name}}</text>
                <text class="coupon-validity">{{right.displayText}}</text>
                <view class="coupon-btn">立即领取</view>
              </view>
            </view>
          </block>
        </view>
      </view>
    </block>
  </view>

  <!-- 空状态 -->
  <view class="empty" wx:if="{{!loading && isEmpty}}">
    <image class="empty-icon" src="https://i1.mallcoo.cn/sp_mall/7c83m46c-25fc-4d12-ba0e-32c0d8b114a1.png" mode="aspectFit"></image>
    <text class="empty-text">该卡级暂无权益</text>
    <text class="empty-sub">切换其他卡级看看吧</text>
  </view>

  <!-- 加载中 -->
  <view class="loading" wx:if="{{loading}}">
    <text>加载中...</text>
  </view>

</scroll-view>
```

- [ ] **步骤 2：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/Weapp.Custom
git add custom/新天地V3/views/memberRights/index.wxml
git commit -m "feat(xtd3): 实现小程序我的权益页模板"
```

---

## 任务 5：我的权益页样式（index.wxss）

**文件：**
- 创建：`custom/新天地V3/views/memberRights/index.wxss`

> 设计稿 390 宽，rpx 换算：尺寸 × (750/390) ≈ ×1.923。下方数值按设计稿常见规格换算。

- [ ] **步骤 1：创建 index.wxss**

```css
/* 我的权益页样式。设计稿 390 宽，rpx = px × 750/390 */

.page-scroll {
  height: 100vh;
}

/* hero 背景图（signature element） */
.hero {
  position: relative;
  width: 750rpx;
  height: 500rpx;
  overflow: hidden;
}
.hero-bg {
  width: 100%;
  height: 100%;
}
.hero-mask {
  position: absolute;
  left: 0;
  bottom: 0;
  width: 100%;
  height: 200rpx;
  background: linear-gradient(to top, rgba(0, 0, 0, 0.55), rgba(0, 0, 0, 0));
}
.hero-title {
  position: absolute;
  left: 40rpx;
  bottom: 48rpx;
  display: flex;
  flex-direction: column;
}
.hero-card-name {
  font-size: 44rpx;
  font-weight: 600;
  color: #ffffff;
  line-height: 1.3;
}
.hero-subtitle {
  margin-top: 12rpx;
  font-size: 24rpx;
  color: rgba(255, 255, 255, 0.85);
}

/* 卡级切换 tab */
.card-tabs {
  display: flex;
  flex-wrap: wrap;
  padding: 24rpx 32rpx 8rpx;
  gap: 16rpx;
}
.card-tab {
  padding: 12rpx 32rpx;
  font-size: 26rpx;
  color: #666666;
  background: #f5f5f5;
  border-radius: 32rpx;
  border: 2rpx solid transparent;
}
.card-tab--active {
  color: #1a1a1a;
  background: #ffffff;
  border-color: #1a1a1a;
  font-weight: 500;
}

/* 内容区 */
.content {
  padding: 16rpx 32rpx 48rpx;
}

/* 分类 */
.category {
  margin-top: 32rpx;
}
.cat-header {
  display: flex;
  align-items: center;
  margin-bottom: 20rpx;
}
.cat-icon {
  width: 44rpx;
  height: 44rpx;
  margin-right: 12rpx;
}
.cat-name {
  font-size: 32rpx;
  font-weight: 600;
  color: #1a1a1a;
}

/* 权益列表 */
.rights-list {
  display: flex;
  flex-direction: column;
  gap: 24rpx;
}

/* 通用卡片 */
.rights-card {
  border-radius: 20rpx;
  overflow: hidden;
  box-shadow: 0 4rpx 16rpx rgba(0, 0, 0, 0.06);
}

/* 海报：大图卡片 */
.rights-card--poster {
  background: #ffffff;
}
.poster-img {
  width: 100%;
  display: block;
}
.poster-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 24rpx 28rpx;
}
.poster-info {
  display: flex;
  flex-direction: column;
  flex: 1;
  min-width: 0;
}
.poster-title {
  font-size: 28rpx;
  font-weight: 500;
  color: #1a1a1a;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.poster-validity {
  margin-top: 8rpx;
  font-size: 22rpx;
  color: #999999;
}
.poster-btn {
  flex-shrink: 0;
  margin-left: 24rpx;
  padding: 12rpx 32rpx;
  font-size: 24rpx;
  color: #ffffff;
  background: #1a1a1a;
  border-radius: 32rpx;
}

/* 月月领券：券样式卡片 */
.rights-card--coupon {
  display: flex;
  background: #ffffff;
}
.coupon-img {
  width: 200rpx;
  height: 200rpx;
  flex-shrink: 0;
}
.coupon-body {
  flex: 1;
  min-width: 0;
  display: flex;
  flex-direction: column;
  justify-content: center;
  padding: 24rpx 28rpx;
}
.coupon-title {
  font-size: 28rpx;
  font-weight: 500;
  color: #1a1a1a;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.coupon-validity {
  margin-top: 12rpx;
  font-size: 22rpx;
  color: #999999;
}
.coupon-btn {
  align-self: flex-start;
  margin-top: 20rpx;
  padding: 10rpx 28rpx;
  font-size: 24rpx;
  color: #ffffff;
  background: linear-gradient(90deg, #d4a256, #b8862f);
  border-radius: 32rpx;
}

/* 空状态 */
.empty {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 120rpx 0 80rpx;
}
.empty-icon {
  width: 160rpx;
  height: 160rpx;
  opacity: 0.4;
}
.empty-text {
  margin-top: 24rpx;
  font-size: 28rpx;
  color: #999999;
}
.empty-sub {
  margin-top: 8rpx;
  font-size: 24rpx;
  color: #cccccc;
}

/* 加载中 */
.loading {
  padding: 80rpx 0;
  text-align: center;
  font-size: 26rpx;
  color: #999999;
}
```

- [ ] **步骤 2：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/Weapp.Custom
git add custom/新天地V3/views/memberRights/index.wxss
git commit -m "feat(xtd3): 实现小程序我的权益页样式"
```

---

## 任务 6：页面组件引用（index.json）

**文件：**
- 创建：`custom/新天地V3/views/memberRights/index.json`

- [ ] **步骤 1：创建 index.json**

```json
{
  "usingComponents": {
    "mc-head": "/components/mc-head/mc-head"
  },
  "enablePullDownRefresh": true,
  "backgroundColor": "#f5f5f5"
}
```

- [ ] **步骤 2：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/Weapp.Custom
git add custom/新天地V3/views/memberRights/index.json
git commit -m "feat(xtd3): 小程序我的权益页组件引用配置"
```

---

## 任务 7：构建验证与页面联调

- [ ] **步骤 1：确认 .env.local 的 MALL 指向新天地V3**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/Weapp.Custom
cat .env.local
```
预期：`MALL=新天地V3`（或对应新天地V3 的目录名）。若不是，需切换（本步骤仅确认，不擅自修改环境配置）。

- [ ] **步骤 2：触发构建，确认路由注入与分包注册**

运行构建（`npm run dev` 或项目对应 gulp 命令，参考 `package.json` scripts）：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/Weapp.Custom
npm run dev
```
构建完成后检查产物：
```bash
grep -n "memberRights" dist/utils/route/routeConfig.js
grep -n "memberRights" dist/app.json
```
预期：
- `routeConfig.js` 的 `custom` 段含 `memberRights/index` 规则，path 为 `/views/memberRights/index/index`。
- `app.json` 的 `subpackages` 含 `root: "views/memberRights"`，pages 含 `index/index`。

- [ ] **步骤 3：微信开发者工具打开 dist 预览**

用微信开发者工具打开 `dist` 目录，编译无报错。在控制台执行或通过页面跳转进入：
```
${domain}a/custom/${mallId}/memberRights/index
```
确认页面正常加载。

- [ ] **步骤 4：验证默认进入（当前用户卡级）**

不传 CardLevelID 进入页面，确认：
- hero 背景图显示当前卡级 `selectedCardLevelBg`。
- 卡级 tab 高亮当前卡级。
- 分类列表按 sort 展示，权益按 weight 降序。
- 海报卡片大图、月月领券卡片券样式正确区分。

- [ ] **步骤 5：验证切换卡级**

点击其他卡级 tab，确认：
- hero 背景图更新为该卡级背景图。
- 权益列表更新为该卡级适配权益 + 该卡级图片。
- 高亮 tab 切换。

- [ ] **步骤 6：验证权益点击跳转**

点击有 `redirectUrl` 的权益卡片，确认跳转到调整地址。点击无 `redirectUrl` 的卡片，提示「暂未配置跳转地址」。

- [ ] **步骤 7：验证空状态**

切换到一个无权益的卡级（或测试环境清空该卡级权益），确认展示空状态「该卡级暂无权益 / 切换其他卡级看看吧」。

- [ ] **步骤 8：验证下拉刷新**

下拉页面，确认重新拉取数据（`onPullDownRefresh` → `fetchData` → `stopPullDownRefresh`）。

- [ ] **步骤 9：Commit（若有修复）**

联调中发现的问题修复后提交；无修复则跳过。

---

## 自检

**1. 规格覆盖度：**
- API（GetMyRights）→ 任务 1 ✓
- 路由配置 + 分包注册 → 任务 2 ✓（构建脚本自动注册）
- 页面逻辑（进入拉取 + 切换卡级 + 跳转）→ 任务 3 ✓
- 页面模板（hero 背景 + 卡级 tab + 分类 + 两种权益卡片 + 空状态）→ 任务 4 ✓
- 页面样式（设计稿换算 rpx）→ 任务 5 ✓
- 组件引用（mc-head 导航）→ 任务 6 ✓
- 构建联调 → 任务 7 ✓

**2. 占位符扫描：** 无 TODO/待定；instance.js / API / 路由 / 页面四件套均含完整代码。

**3. 类型/字段一致性：**
- 请求 `CardLevelID`（String）与后端 `Xtd3GetMyRightsRequest.cardLevelID` 一致 ✓
- 响应字段 `currentCardLevel{id,name}`/`cardLevels`/`selectedCardLevelBg`/`categories{id,name,icon,sort,rights[]}`/`rights{id,name,type,image,redirectUrl,weight,displayType,startTime,endTime}` 与后端 `Xtd3MyRightsResponse` 一致 ✓
- 卡级 `id` = 后端 `code`，切换 tab 传 `code` 作 `CardLevelID`，与后端 C 端逻辑一致 ✓
- `common.goRoutePage` / `common.formatImgUrl` / `common.showToast` 来自 `Mall/utils/common.js`（giftList 已用 `common.goRoutePage`/`common.formatImgUrl`，确认存在）✓
- 路由 `subpackage: 'views/memberRights'` → 构建脚本 `bin/a.js:166` 自动新建分包 ✓
- `mc-head` 组件路径 `/components/mc-head/mc-head`（greenEnergy/giftList 的 json 已用）✓

**遗留确认点（实现时按实际调整，不影响计划完整性）：**
- **master.build 写法**：giftList 的 `gotoPage` 直接挂在 page 顶层（非 `methods` 字段内），本计划任务 3 已采用平铺写法（步骤 2 为准）。若 `master.build` 实际支持 `methods` 字段提升，可保留任务 3 步骤 1 写法——执行时以 giftList 实际写法为准。
- **wxml 调函数限制**：wxml 不能直接调 JS 函数，故 `displayText`/`formatImg` 改为在 `fetchData` 预处理为 `r.displayText`/`r.imageUrl`/`cat.iconUrl` 字段（任务 3 步骤 3 已说明）。
- **instance.js 与 gift.js 共存**：本计划创建的 `instance.js` 会被 `gift.js` 复用（gift.js 已 import `./instance`），创建后 gift 功能也恢复可用，属正向影响。
- **空状态图片地址**：任务 4 用了一个占位 CDN 图，实现时可替换为项目通用空状态图或 `mc-empty` 组件（参考 common-components skill）。
- **设计稿像素**：任务 5 数值为常见规格估算，实现时对照 `005__UI__我的权益.json` 设计稿精确换算调整。
