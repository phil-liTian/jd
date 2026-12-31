import commonBehavior from '../commonBehavior'

// 设计稿基准宽度（Figma 引导页帧宽）
const DESIGN_WIDTH = 375

// 引导步骤配置：文案 + 按钮 + 真实组件选择器 + 设计稿高亮框
// selector: 页面上真实组件的选择器，用于滚动使其对齐到设计稿位置
// rect: 设计稿高亮框坐标 { left, top, width, height }（基于 375 设计稿 px）
// needScroll: 是否需要滚动使目标对齐到设计稿位置
// tip: 气泡文案区（序号）顶部位置（设计稿 px）
// textTop: 文案顶部位置（设计稿 px）
const GUIDE_STEPS = [
  {
    step: 1,
    text: '随时随地切换，社交，办公，生活不同状态',
    button: '下一步',
    selector: '#guide-tab',
    rect: { left: 16, top: 99, width: 344, height: 20 },
    needScroll: false,
    tip: 143,
    textTop: 171,
  },
  {
    step: 2,
    text: '全新会员卡升级，从银卡到黑金卡，开启无界新天地',
    button: '下一步',
    selector: '#guide-member-card',
    rect: { left: 8, top: 51, width: 358, height: 64 },
    needScroll: true,
    tip: 143,
    textTop: 171,
  },
  {
    step: 3,
    text: '当季新事，新店一目了然',
    button: '下一步',
    selector: '#guide-new-shops',
    rect: { left: 9, top: 13, width: 359, height: 200 },
    needScroll: true,
    tip: 234,
    textTop: 257,
  },
  {
    step: 4,
    text: '会员专区，轻松管理积分与优惠券，更有绿心活动等你参加',
    button: '下一步',
    selector: '#guide-member-zone',
    rect: { left: 8, top: 32, width: 359, height: 264 },
    needScroll: true,
    tip: 307,
    textTop: 329,
  },
  {
    step: 5,
    text: '各类活动，美食，品牌，服务应有尽有\n搜索矩阵一网打尽新鲜好玩事',
    button: '下一步',
    selector: '#guide-explore',
    rect: { left: 9, top: 32, width: 358, height: 592 },
    needScroll: true,
    tip: 491,
    textTop: 512,
  },
  {
    step: 6,
    text: 'Welcome，欢迎来到新天地！',
    button: '确定',
    welcome: true,
    // 欢迎页 logo（281x83 设计稿）——填入实际 logo 图片地址后展示
    logo: '',
  },
]

Component({
  behaviors: [commonBehavior],
  properties: {
    // 是否显示引导
    show: { type: Boolean, value: false },
  },
  data: {
    steps: GUIDE_STEPS,
    // 当前步骤索引（0 ~ steps.length-1）
    current: 0,
    // 当前步的高亮矩形（px）：{ top, left, width, height }，欢迎页时为 null
    hole: null,
    // 气泡序号区顶部位置（px）
    tipTop: 0,
    // 文案顶部位置（px）
    textTop: 0,
    // 序号显示（补零）
    stepLabel: '01',
    // 设计稿 → 实际屏幕缩放比例
    scale: 1,
  },
  lifetimes: {
    attached () {
      const info = wx.getWindowInfo ? wx.getWindowInfo() : wx.getSystemInfoSync()
      this.setData({ scale: info.windowWidth / DESIGN_WIDTH })
    },
  },
  observers: {
    show (val) {
      if (val) {
        this.setData({ current: 0 }, () => this._locateCurrent())
      }
    },
  },
  methods: {
    // 定位当前步：滚动使真实组件对齐到设计稿位置，再渲染高亮框
    _locateCurrent () {
      const idx = this.data.current
      const step = this.data.steps[idx]
      const stepLabel = String(idx + 1).padStart(2, '0')

      // 欢迎页：无高亮
      if (!step || step.welcome || !step.rect) {
        this.setData({ hole: null, stepLabel })
        return
      }

      this.setData({ stepLabel })

      if (step.needScroll) {
        this._scrollToDesignPos(step, () => this._render(step))
      } else {
        this._render(step)
      }
    },

    // 滚动使真实组件的 top 对齐到设计稿指定位置（rect.top * scale）
    _scrollToDesignPos (step, cb) {
      const scale = this.data.scale
      // 设计稿中高亮框（即目标组件）应处的视口 top
      const designTop = step.rect.top * scale

      wx.createSelectorQuery()
        .select(step.selector)
        .boundingClientRect()
        .selectViewport()
        .scrollOffset()
        .exec(res => {
          const rect = res && res[0]
          const scroll = res && res[1]
          if (!rect || !scroll) {
            cb && cb()
            return
          }
          // 需要滚动的增量：把组件当前 top 移动到 designTop
          const delta = rect.top - designTop
          if (Math.abs(delta) < 1) {
            cb && cb()
            return
          }
          wx.pageScrollTo({
            scrollTop: Math.max(0, scroll.scrollTop + delta),
            duration: 200,
            success: () => setTimeout(() => cb && cb(), 220),
            fail: () => cb && cb(),
          })
        })
    },

    // 按设计稿坐标渲染高亮框与气泡（滚动后组件已对齐设计稿位置）
    _render (step) {
      const scale = this.data.scale
      const r = step.rect
      const hole = {
        left: r.left * scale,
        top: r.top * scale,
        width: r.width * scale,
        height: r.height * scale,
      }
      this.setData({
        hole,
        tipTop: step.tip * scale,
        textTop: step.textTop * scale,
      })
    },

    // 下一步 / 完成
    onNext () {
      const next = this.data.current + 1
      if (next >= this.data.steps.length) {
        this._close()
        return
      }
      this.setData({ current: next }, () => this._locateCurrent())
    },

    // 跳过指引
    onSkip () {
      this._close()
    },

    // 关闭引导：页面滚动条归零并通知父页面
    _close () {
      wx.pageScrollTo({ scrollTop: 0, duration: 0 })
      this.triggerEvent('close')
    },

    // 拦截遮罩点击（防止穿透）
    noop () {
      // 空实现：仅用于阻止触摸滚动穿透
    },
  },
})