# mc-member-level 升级礼组件 实现计划

> **面向 AI 代理的工作者：** 必需子技能：使用 superpowers:subagent-driven-development（推荐）或 superpowers:executing-plans 逐任务实现此计划。步骤使用复选框（`- [ ]`）语法来跟踪进度。

**目标：** 在天环广场个人中心的 `mc-member-level` 组件中，新增"升级礼"礼品卡片横滑区，支持后台按卡等级（CardLevel）配置礼品内容，一屏内隐藏滚动条、超出时显示，查看等级与当前等级不符时禁止点击跳转。

**架构：** 组件自行通过 `getAppConfig('THCenterConfig')` 从配置中心读取升级礼配置，与现有接口调用并行发起。礼品区复用已有的 `mc-scrollbar` 组件（`/extra/components/mc-scrollbar/index`），滚动条显示逻辑完全复制自 `mc-home-gift` 的 `checkOverflow()` + `onScroll()` 模式。

**技术栈：** 微信小程序原生组件、WXML/WXSS/JS、`mc-scrollbar` 组件、`getAppConfig` 配置中心工具函数

---

## 文件清单

| 操作 | 文件 | 职责 |
|------|------|------|
| 修改 | `custom/天环广场/extra/apis/commonConfig.js` | 新增 `getCenterConfig` 函数 |
| 修改 | `custom/天环广场/extra/components/mc-member-level/index.js` | 接入配置、礼品数据处理、滚动逻辑、点击跳转 |
| 修改 | `custom/天环广场/extra/components/mc-member-level/index.wxml` | 礼品区 WXML 结构 |
| 修改 | `custom/天环广场/extra/components/mc-member-level/index.json` | 注册 `mc-scrollbar` 组件 |
| 修改 | `custom/天环广场/extra/components/mc-member-level/index.scss` | 礼品卡片样式 |

---

## 任务 1：commonConfig 新增 getCenterConfig

**文件：**
- 修改：`custom/天环广场/extra/apis/commonConfig.js`

**背景：** 现有 `getHomeConfig()` 使用 `getAppConfig('THHomeConfig')` 拉取首页配置。个人中心需要单独的配置 key `THCenterConfig`。`getAppConfig` 已在 `apis/config.js` 中实现，返回 Promise\<object\>（JSON 解析后的结果，失败则返回 `{}`）。

- [ ] **步骤 1：修改 commonConfig.js 新增 getCenterConfig**

将文件改为：

```js
const { getAppConfig } = require('./config')

const CONFIG_KEYS = {
  TH_HOME: 'THHomeConfig',
  TH_CENTER: 'THCenterConfig',
}

const getHomeConfig = () => getAppConfig(CONFIG_KEYS.TH_HOME)
const getCenterConfig = () => getAppConfig(CONFIG_KEYS.TH_CENTER)

module.exports = {
  CONFIG_KEYS,
  getHomeConfig,
  getCenterConfig,
}
```

- [ ] **步骤 2：验证语法**

```bash
node -e "const m = require('./custom/天环广场/extra/apis/commonConfig.js'); console.log(Object.keys(m))"
```

预期输出包含：`CONFIG_KEYS getCenterConfig getHomeConfig`

- [ ] **步骤 3：Commit**

```bash
git add custom/天环广场/extra/apis/commonConfig.js
git commit -m "feat(天环广场): commonConfig 新增 getCenterConfig 个人中心配置读取"
```

---

## 任务 2：index.json 注册 mc-scrollbar

**文件：**
- 修改：`custom/天环广场/extra/components/mc-member-level/index.json`

**背景：** `mc-scrollbar` 已是现成组件，位于 `/extra/components/mc-scrollbar/index`（绝对路径，相对 dist/）。参考 `mc-home-gift/mc-home-gift.json` 的注册方式。

- [ ] **步骤 1：修改 index.json**

```json
{
  "component": true,
  "usingComponents": {
    "mc-scrollbar": "/extra/components/mc-scrollbar/index"
  }
}
```

- [ ] **步骤 2：Commit**

```bash
git add custom/天环广场/extra/components/mc-member-level/index.json
git commit -m "feat(天环广场): mc-member-level 注册 mc-scrollbar 组件"
```

---

## 任务 3：index.js 接入升级礼配置与数据处理

**文件：**
- 修改：`custom/天环广场/extra/components/mc-member-level/index.js`

**背景：**

- 现有 `init()` 通过 `Promise.all([getMemberRaidersCard(), getMallCardUpCondition()])` 初始化，`_processData` 内部会设置 `currentIndex` 和 `levels`。需要在这里同时记录 `currentCardLevel`（数字）。
- 升级礼配置从 `getCenterConfig()` 读取，key 为 `upgradeGiftList`（数组）。
- 礼品列表过滤：找到 `upgradeGiftList` 中 `cardLevel === currentCardLevel` 的项，取其 `gifts` 按 `sort` 升序排序。
- 滚动条逻辑完全复制自 `mc-home-gift`：`checkOverflow()` + `onScroll()`，选择器改为 `.gift-scroll` 和 `.gift-scroll-content`。
- `currentCardLevel` 通过 `_processData` 已有的逻辑推导：`allLevels.find(item => item.ID === currentConfigId).CardLevel`。

- [ ] **步骤 1：修改 index.js**

完整替换文件内容：

```js
const common = require('../../../utils/common.js')
const { getMemberRaidersCard, getMallCardUpCondition, getNewMallCardPreDeCondition } = require('../../apis/user/index')
const { getCenterConfig } = require('../../apis/commonConfig')

Component({
  options: {
    addGlobalClass: true,
  },
  data: {
    levels: [],
    displayLevels: [],
    currentIndex: 0,
    nextCardName: '',
    conditionText: '',
    conditionLabel: '',
    isHighest: false,
    isSecondHighest: false,
    // 升级礼
    currentCardLevel: null,
    viewingCardLevel: null,
    upgradeGifts: [],
    showScrollbar: false,
    scrollProgress: 0,
    thumbWidthPercent: 100,
    thumbTranslateMax: 0,
  },
  lifetimes: {
    ready () {
      if (common.isLogin()) {
        this.init()
      }
    },
  },
  methods: {
    init () {
      Promise.all([getMemberRaidersCard(), getMallCardUpCondition(), getCenterConfig()])
        .then(([cardRes, conditionRes, centerCfg]) => {
          this._processData(cardRes, conditionRes)
          this._processGiftConfig(centerCfg)
        })
        .catch(err => {
          console.warn('[mc-member-level] init failed', err)
        })
    },

    _processData (cardRes, conditionRes) {
      if (cardRes.m !== 1) return
      const cardData = cardRes.d
      const allLevels = cardData.MemberCardConfigList || []
      const currentConfigId = cardData.MenberCardConfigID
      const conditionData = conditionRes.d || {}

      const currentItem = allLevels.find(item => item.ID === currentConfigId)
      const currentCardLevel = currentItem ? currentItem.CardLevel : null

      const levelMap = new Map()
      allLevels.forEach(item => levelMap.set(item.CardLevel, item))
      const levels = [...levelMap.values()].map(item => ({
        CardLevel: item.CardLevel,
        CardName: item.Title,
        ID: item.ID,
      }))

      const nextCardName = conditionData.NextMemberCardName || ''
      const currentIndex = levels.findIndex(l => l.CardLevel === currentCardLevel)
      if (currentIndex < 0) return

      levels[currentIndex].isCurrent = true
      const isHighest = currentIndex === levels.length - 1
      const isSecondHighest = currentIndex === levels.length - 2

      const displayLevels = []
      if (currentIndex > 0) displayLevels.push({ ...levels[currentIndex - 1], position: 'left' })
      displayLevels.push({ ...levels[currentIndex], position: 'center' })
      if (currentIndex < levels.length - 1) displayLevels.push({ ...levels[currentIndex + 1], position: 'right' })

      this.setData({
        levels,
        displayLevels,
        currentIndex,
        nextCardName,
        isHighest,
        isSecondHighest,
        currentCardLevel,
        viewingCardLevel: currentCardLevel,
      })
      this.initCanvas()

      if (isHighest) return
      if (isSecondHighest) {
        this._loadPreDeCondition()
      } else {
        this._processUpCondition(conditionData)
      }
    },

    _processGiftConfig (cfg) {
      const list = cfg.upgradeGiftList
      if (!Array.isArray(list) || list.length === 0) return
      this._upgradeGiftConfig = list
      this._updateGifts(this.data.viewingCardLevel)
    },

    _updateGifts (cardLevel) {
      const list = this._upgradeGiftConfig
      if (!list || cardLevel == null) return
      const matched = list.find(item => item.cardLevel === cardLevel)
      const gifts = matched && Array.isArray(matched.gifts)
        ? matched.gifts.slice().sort((a, b) => (a.sort || 0) - (b.sort || 0))
        : []
      this.setData({ upgradeGifts: gifts }, () => {
        if (gifts.length > 0) this.checkOverflow()
      })
    },

    checkOverflow () {
      setTimeout(() => {
        const query = this.createSelectorQuery()
        query.select('.gift-scroll').boundingClientRect()
        query.select('.gift-scroll-content').boundingClientRect()
        query.exec(([container, content]) => {
          if (!container || !content) return
          this._containerWidth = container.width
          this._contentWidth = content.width
          const thumbWidthPercent = content.width > 0
            ? (container.width / content.width) * 100
            : 100
          const thumbTranslateMax = thumbWidthPercent < 100
            ? ((100 - thumbWidthPercent) / thumbWidthPercent) * 100
            : 0
          this.setData({
            showScrollbar: content.width > container.width,
            thumbWidthPercent,
            thumbTranslateMax,
          })
        })
      }, 300)
    },

    onGiftScroll (e) {
      const { scrollLeft, scrollWidth } = e.detail
      const clientWidth = this._containerWidth || 0
      const maxScroll = scrollWidth - clientWidth
      if (maxScroll > 0) {
        this.setData({ scrollProgress: scrollLeft / maxScroll })
      }
    },

    onGiftTap (e) {
      if (this.data.viewingCardLevel !== this.data.currentCardLevel) return
      const { link } = e.currentTarget.dataset
      if (!link) return
      common.goRoutePage(link)
    },

    _processUpCondition (data) {
      const { GradeConditionList, GradeChangeTime } = data
      if (!GradeConditionList || GradeConditionList.length === 0) return
      const conditionText = this._formatConditionText(GradeConditionList, GradeChangeTime)
      this.setData({
        conditionLabel: `升级 ${this.data.nextCardName} 还需消费：`,
        conditionText,
      })
    },

    _loadPreDeCondition () {
      getNewMallCardPreDeCondition()
        .then(res => {
          if (res.m !== 1) return
          const data = res.d?.data || res.d
          if (!data) return
          const { MallCardPreDeDetailList, TitleBefore } = data
          if (!MallCardPreDeDetailList || MallCardPreDeDetailList.length === 0) return
          const currentName = TitleBefore || this.data.levels[this.data.currentIndex]?.CardName || ''
          const conditionText = this._formatPreDeText(MallCardPreDeDetailList)
          this.setData({
            conditionLabel: `保留 ${currentName} 还需消费：`,
            conditionText,
          })
        })
        .catch(err => {
          console.warn('[mc-member-level] getNewMallCardPreDeCondition failed', err)
        })
    },

    _formatPreDeText (list) {
      const parts = []
      for (const item of list) {
        const needValue = Math.max(0, (item.ConditionValue || 0) - (item.MallCardConditionValue || 0))
        const deadline = item.RunTime
          ? common.dateFormat(item.RunTime, 'yyyy年M月d日')
          : ''
        if (deadline) {
          parts.push(`¥${this._formatNum(needValue)}(${deadline}前)`)
        } else {
          parts.push(`¥${this._formatNum(needValue)}`)
        }
      }
      return parts.join(' 或 ')
    },

    _formatConditionText (list, gradeChangeTime) {
      const parts = []
      for (const item of list) {
        const numStr = (item.ConditionNumberValue || '').replace(/[^0-9.]/g, '')
        const total = parseFloat(numStr) || 0
        const current = parseFloat(item.CurrentValue) || 0
        const needValue = Math.max(0, total - current)

        const title = item.ConditionTitle || ''
        if (title.includes('今日')) {
          parts.push(`¥${this._formatNum(needValue)}(今日内)`)
        } else if (title.includes('一年') || title.includes('年内')) {
          const deadline = gradeChangeTime
            ? common.dateFormat(gradeChangeTime, 'yyyy年M月d日')
            : ''
          parts.push(`¥${this._formatNum(needValue)}(${deadline}前)`)
        } else if (title.includes('本月') || title.includes('当月') || title.includes('财年')) {
          parts.push(`¥${this._formatNum(needValue)}(本月内)`)
        } else {
          parts.push(`¥${this._formatNum(needValue)}`)
        }
      }
      return parts.join(' 或 ')
    },

    _formatNum (num) {
      return num.toLocaleString('en-US')
    },

    initCanvas () {
      wx.createSelectorQuery()
        .in(this)
        .select('#levelBar')
        .fields({ node: true, size: true }, res => {
          if (!res) return
          const { width, height, node: canvas } = res
          const ctx = canvas.getContext('2d')
          const dpr = wx.getSystemInfoSync().pixelRatio
          canvas.width = width * dpr
          canvas.height = height * dpr
          ctx.scale(dpr, dpr)
          this.render(ctx, width, height)
        })
        .exec()
    },

    render (ctx, W, H) {
      const { displayLevels } = this.data
      if (displayLevels.length === 0) return

      const svgW = 752
      const svgH = 139
      const sx = W / svgW
      const sy = H / svgH

      this._drawTrackLine(ctx, sx, sy)
      this._drawLevelDots(ctx, sx, sy, displayLevels)
      this._drawLevelNames(ctx, sx, sy, displayLevels)
      this._drawCurrentLabel(ctx, sx, sy, displayLevels)
    },

    _getPointOnArc (t, sx, sy) {
      const startX = 50
      const endX = 700
      const topY = 45
      const dipY = 78

      const x = startX + (endX - startX) * t
      const y = topY + (dipY - topY) * Math.sin(t * Math.PI)

      return { x: x * sx, y: y * sy }
    },

    _getPositionT (position) {
      if (position === 'left') return 0.08
      if (position === 'right') return 0.928
      return 0.5
    },

    _drawTrackLine (ctx, sx, sy) {
      const steps = 100
      const gradient = ctx.createLinearGradient(76 * sx, 0, 689 * sx, 0)
      gradient.addColorStop(0, 'rgba(255,255,255,0)')
      gradient.addColorStop(0.55, 'rgba(255,255,255,0.6)')
      gradient.addColorStop(1, 'rgba(255,255,255,0)')

      ctx.beginPath()
      for (let i = 0; i <= steps; i++) {
        const t = i / steps
        const pt = this._getPointOnArc(t, sx, sy)
        if (i === 0) ctx.moveTo(pt.x, pt.y)
        else ctx.lineTo(pt.x, pt.y)
      }
      ctx.strokeStyle = gradient
      ctx.lineWidth = 2 * sx
      ctx.stroke()
    },

    _drawLevelDots (ctx, sx, sy, displayLevels) {
      for (let i = 0; i < displayLevels.length; i++) {
        const item = displayLevels[i]
        const t = this._getPositionT(item.position)
        const pt = this._getPointOnArc(t, sx, sy)
        const isCurrent = item.position === 'center'
        const radius = isCurrent ? 12 * sx : 7 * sx

        ctx.save()
        ctx.shadowColor = 'rgba(255,255,255,0.8)'
        ctx.shadowBlur = isCurrent ? 6 * sx : 4 * sx
        ctx.beginPath()
        ctx.arc(pt.x, pt.y, (isCurrent ? 6 : 4) * sx, 0, Math.PI * 2)
        ctx.fillStyle = 'rgba(255,255,255,0.8)'
        ctx.fill()
        ctx.restore()

        ctx.save()
        ctx.globalAlpha = 0.5
        ctx.beginPath()
        ctx.arc(pt.x, pt.y, radius, 0, Math.PI * 2)
        ctx.fillStyle = '#ffffff'
        ctx.fill()
        ctx.restore()

        ctx.save()
        ctx.globalAlpha = 0.5
        ctx.beginPath()
        ctx.arc(pt.x, pt.y, radius * 0.6, 0, Math.PI * 2)
        ctx.fillStyle = 'rgba(255,255,255,1)'
        ctx.fill()
        ctx.restore()
      }
    },

    _drawLevelNames (ctx, sx, sy, displayLevels) {
      ctx.textAlign = 'center'
      ctx.textBaseline = 'middle'

      for (let i = 0; i < displayLevels.length; i++) {
        const item = displayLevels[i]
        const t = this._getPositionT(item.position)
        const pt = this._getPointOnArc(t, sx, sy)
        const isCurrent = item.position === 'center'
        const fontSize = isCurrent ? 26 * sx : 20 * sx

        const dt = 0.01
        const t1 = Math.max(0, t - dt)
        const t2 = Math.min(1, t + dt)
        const p1 = this._getPointOnArc(t1, sx, sy)
        const p2 = this._getPointOnArc(t2, sx, sy)
        const angle = Math.atan2(p2.y - p1.y, p2.x - p1.x)

        const offsetY = -(38 * sy)

        ctx.save()
        ctx.translate(pt.x, pt.y + offsetY)
        ctx.rotate(angle)
        ctx.font = `600 ${fontSize}px PingFang-SC`
        ctx.fillStyle = '#ffffff'
        ctx.fillText(item.CardName, 0, 0)
        ctx.restore()
      }
    },

    _drawCurrentLabel (ctx, sx, sy, displayLevels) {
      const current = displayLevels.find(l => l.position === 'center')
      if (!current) return
      const t = this._getPositionT('center')
      const pt = this._getPointOnArc(t, sx, sy)

      const labelY = pt.y + 34 * sy
      ctx.textAlign = 'center'
      ctx.textBaseline = 'top'
      ctx.font = `600 ${22 * sx}px PingFang-SC`
      ctx.fillStyle = '#ffffff'
      ctx.fillText('当前等级', pt.x, labelY)
    },
  },
})
```

- [ ] **步骤 2：Commit**

```bash
git add custom/天环广场/extra/components/mc-member-level/index.js
git commit -m "feat(天环广场): mc-member-level 接入升级礼配置，新增礼品数据处理与滚动逻辑"
```

---

## 任务 4：index.wxml 新增升级礼 UI 结构

**文件：**
- 修改：`custom/天环广场/extra/components/mc-member-level/index.wxml`

**背景：**

- 礼品卡片样式参照设计稿（Vue 代码已转换为 WXML）：白色圆角卡片，左上角"升级礼"徽标（背景图），礼品图居中，文案最多两行。
- 徽标背景图使用设计稿中的图片地址：`https://img14.360buyimg.com/ling/jfs/t1/445472/20/12241/21642/6a2137bbFc5b15e88/02760e707a5389eb.png`（需替换为 mallcoo CDN 地址，此处先用原图 URL，上线前由运营替换）。
- `gift-item--disabled` 类通过三元表达式注入，`viewingCardLevel !== currentCardLevel` 时添加。
- `scroll-view` 的 `show-scrollbar="{{false}}"` 隐藏系统滚动条，由 `mc-scrollbar` 自定义替代。

- [ ] **步骤 1：修改 index.wxml**

```xml
<view class="member-level" wx:if="{{levels.length > 0}}">
  <!-- Canvas 等级弧线 -->
  <view class="canvas-wrapper">
    <canvas id="levelBar" type="2d" class="level-canvas"></canvas>
  </view>
  <!-- 升级条件 -->
  <view class="upgrade-info" wx:if="{{!isHighest && conditionText}}">
    <text class="upgrade-title">{{conditionLabel}}</text>
    <text class="upgrade-detail">{{conditionText}}</text>
  </view>
  <view class="upgrade-info" wx:if="{{isHighest}}">
    <text class="upgrade-title">邀约制</text>
  </view>

  <!-- 升级礼 -->
  <view class="upgrade-gifts" wx:if="{{upgradeGifts.length > 0}}">
    <scroll-view
      class="gift-scroll"
      scroll-x
      enhanced
      show-scrollbar="{{false}}"
      bindscroll="onGiftScroll"
    >
      <view class="gift-scroll-content">
        <view
          wx:for="{{upgradeGifts}}"
          wx:key="index"
          class="gift-item {{viewingCardLevel !== currentCardLevel ? 'gift-item--disabled' : ''}}"
          data-link="{{item.link}}"
          bindtap="onGiftTap"
        >
          <view class="gift-subtit-wrap">
            <text class="gift-subtit">升级礼</text>
          </view>
          <image class="gift-img" src="{{item.image}}" mode="aspectFit" />
          <text class="gift-desc">{{item.desc}}</text>
        </view>
      </view>
    </scroll-view>
    <mc-scrollbar
      show="{{showScrollbar}}"
      progress="{{scrollProgress}}"
      thumb-width="{{thumbWidthPercent}}"
      thumb-max="{{thumbTranslateMax}}"
      hint-text="向左滑动查看更多"
    />
  </view>
</view>
```

- [ ] **步骤 2：Commit**

```bash
git add custom/天环广场/extra/components/mc-member-level/index.wxml
git commit -m "feat(天环广场): mc-member-level 新增升级礼 WXML 结构"
```

---

## 任务 5：index.scss 新增礼品卡片样式

**文件：**
- 修改：`custom/天环广场/extra/components/mc-member-level/index.scss`

**背景：**

- 设计稿卡片宽 255px（750px 基准），换算为 510rpx。
- 卡片高 359px → 718rpx，间距 16px → 32rpx，圆角 18px → 36rpx。
- 徽标区域：宽 115px → 230rpx，高 61px → 122rpx，左偏 -15px → -30rpx，顶部 8px → 16rpx。
- 徽标文字：20px → 40rpx，左偏 17px → 34rpx，顶偏 -7px → -14rpx，白色。
- 礼品图：宽 144rpx × 2 = 288rpx，高 145rpx × 2 = 290rpx，`mode="aspectFit"`，align-self: center。
- 描述：26px → 52rpx，行高 1.19，颜色 `#030303`，最多两行（-webkit-line-clamp: 2），align-self: center，宽度 = 卡片宽 - 24rpx 边距 = 486rpx，文字居中。
- `gift-item--disabled`：`pointer-events: none; opacity: 0.5`。
- `gift-scroll-content` 使用 `display: flex; flex-direction: row` + `width: max-content`，保证横向延伸。
- `gift-scroll` 宽度 100%（撑满 750rpx），`white-space: nowrap` 防换行。

- [ ] **步骤 1：修改 index.scss**

```scss
.member-level {
  display: flex;
  flex-direction: column;
  align-items: center;
  width: 750rpx;
  padding-bottom: 20rpx;
}

.canvas-wrapper {
  width: 750rpx;
  height: 139rpx;
}

.level-canvas {
  width: 100%;
  height: 100%;
}

.upgrade-info {
  display: flex;
  flex-direction: column;
  align-items: center;
  margin-top: 10rpx;
  max-width: 700rpx;
}

.upgrade-title {
  font-size: 26rpx;
  font-weight: 600;
  color: #fff;
  line-height: 1.54;
}

.upgrade-detail {
  font-size: 26rpx;
  font-weight: 600;
  color: #fff;
  line-height: 1.54;
}

/* 升级礼区域 */
.upgrade-gifts {
  width: 750rpx;
  margin-top: 24rpx;
}

.gift-scroll {
  width: 750rpx;
  white-space: nowrap;
}

.gift-scroll-content {
  display: flex;
  flex-direction: row;
  padding: 0 30rpx;
}

.gift-item {
  position: relative;
  display: flex;
  flex-direction: column;
  align-items: center;
  flex-shrink: 0;
  width: 510rpx;
  height: 718rpx;
  margin-right: 32rpx;
  background-color: #fff;
  border-radius: 36rpx;
  overflow: hidden;

  &:last-child {
    margin-right: 0;
  }

  &--disabled {
    pointer-events: none;
    opacity: 0.5;
  }
}

.gift-subtit-wrap {
  position: absolute;
  top: 16rpx;
  left: -30rpx;
  z-index: 1;
  display: flex;
  align-items: center;
  width: 230rpx;
  height: 122rpx;
  background-image: url(https://img14.360buyimg.com/ling/jfs/t1/445472/20/12241/21642/6a2137bbFc5b15e88/02760e707a5389eb.png);
  background-size: 100% auto;
  background-repeat: no-repeat;
  background-position: center;
}

.gift-subtit {
  margin-top: -14rpx;
  margin-left: 68rpx;
  font-size: 40rpx;
  font-weight: 500;
  line-height: 1;
  color: #fff;
}

.gift-img {
  align-self: center;
  width: 288rpx;
  height: 290rpx;
  margin-top: 80rpx;
}

.gift-desc {
  align-self: center;
  width: 486rpx;
  margin-top: 20rpx;
  font-size: 52rpx;
  font-weight: 500;
  line-height: 1.19;
  color: #030303;
  text-align: center;
  display: -webkit-box;
  overflow: hidden;
  word-break: break-all;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
}
```

- [ ] **步骤 2：运行 SCSS 编译（确保无语法错误）**

```bash
npm run gulp:dev
```

预期：终端无报错，`dist/extra/components/mc-member-level/index.wxss` 文件更新。

- [ ] **步骤 3：Commit**

```bash
git add custom/天环广场/extra/components/mc-member-level/index.scss
git commit -m "feat(天环广场): mc-member-level 新增升级礼卡片样式"
```

---

## 任务 6：验证构建产物正确性

**文件：**
- 读取：`dist/extra/components/mc-member-level/`

**背景：** 微信开发者工具打开的是 `dist/` 目录。需要确认构建产物与源码一致，组件路径、属性名无误。

- [ ] **步骤 1：执行完整构建**

```bash
npm run build
```

预期：构建完成，无报错。

- [ ] **步骤 2：检查 dist 中关键文件**

```bash
# 确认 mc-scrollbar 注册正确
grep -A5 "mc-scrollbar" dist/extra/components/mc-member-level/index.json

# 确认 upgradeGifts 渲染结构存在
grep "upgradeGifts\|gift-scroll\|onGiftTap" dist/extra/components/mc-member-level/index.wxml

# 确认 JS 中 getCenterConfig 已引入
grep "getCenterConfig\|_processGiftConfig\|checkOverflow" dist/extra/components/mc-member-level/index.js
```

预期：三个命令均有匹配输出。

- [ ] **步骤 3：在微信开发者工具中检查**

1. 打开开发者工具（已指向 `dist/`）
2. 进入个人中心页面，登录状态下查看
3. 确认升级礼区域正常渲染（需后台配置 `THCenterConfig` 中 `upgradeGiftList` 数据）
4. 若后台暂未配置，在 JS 的 `_processGiftConfig` 中临时硬编码测试数据验证 UI：

```js
// 临时测试数据（验证后删除）
_processGiftConfig (cfg) {
  const list = cfg.upgradeGiftList || [
    {
      cardLevel: this.data.currentCardLevel,
      gifts: [
        { image: 'https://img14.360buyimg.com/ling/jfs/t1/452262/32/1778/5999/6a2137bbFac3da27b/0276120122c90d1f.jpg', desc: 'HR赫莲娜面霜体验装 5ml', link: '', sort: 1 },
        { image: 'https://img11.360buyimg.com/ling/jfs/t1/447835/6/4971/6659/6a2137bbF8558d8d0/02760a012e78bb6f.jpg', desc: 'YSL自由之水体验装5ml', link: '', sort: 2 },
        { image: 'https://img10.360buyimg.com/ling/jfs/t1/442893/33/12936/67554/6a2137bbF07995773/027611010076efe7.png', desc: 'CPB肌肤之华体验装', link: '', sort: 3 },
      ],
    },
  ]
  // ... 其余逻辑不变
}
```

- [ ] **步骤 4：验证滚动条行为**

- 只有 1 张礼品卡片时：滚动条不显示
- 有 3 张礼品卡片时：滚动条显示，横滑时拇指跟随移动

- [ ] **步骤 5：验证禁用交互（等级不符场景）**

在 `ready()` 后临时执行 `this.setData({ viewingCardLevel: -1 })` 模拟等级不符，确认卡片半透明且点击无响应，恢复后点击跳转正常。

- [ ] **步骤 6：移除临时测试代码，最终 Commit**

```bash
git add custom/天环广场/extra/components/mc-member-level/
git commit -m "feat(天环广场): mc-member-level 升级礼组件完成，验证通过"
```

---

## 自检核对

| 规格章节 | 对应任务 | 状态 |
|----------|----------|------|
| 配置中心 key `THCenterConfig` + `getCenterConfig` | 任务 1 | ✅ |
| 注册 `mc-scrollbar` | 任务 2 | ✅ |
| 接口并行请求 + `currentCardLevel` 记录 | 任务 3 | ✅ |
| 礼品列表按 `cardLevel` 过滤 + `sort` 排序 | 任务 3 `_processGiftConfig` / `_updateGifts` | ✅ |
| 一屏隐藏滚动条 / 超出显示 | 任务 3 `checkOverflow` + 任务 5 | ✅ |
| 滚动时拇指跟随 | 任务 3 `onGiftScroll` | ✅ |
| 等级不符禁止点击 | 任务 3 `onGiftTap` + 任务 4 `gift-item--disabled` | ✅ |
| 升级礼徽标、图片、文案两行截断 | 任务 4 WXML + 任务 5 SCSS | ✅ |
| 构建验证 | 任务 6 | ✅ |
