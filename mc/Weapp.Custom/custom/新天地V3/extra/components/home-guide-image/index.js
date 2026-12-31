import commonBehavior from '../commonBehavior'

// 图片版新手引导：每步一张整帧烘焙图（含 App 截图背景 + 遮罩 + 编号文案 + 按钮视觉）
// 组件只负责翻页与关闭，「下一步/确定」「跳过指引」用透明热区叠加在图上对应位置
const GUIDE_IMAGES = [
  'https://i1.mallcoo.cn/sp_mall/88e8x92f-5192-4762-9288-19b9e9b2de25.jpg',
  'https://i1.mallcoo.cn/sp_mall/82eexd4d-4c58-47bd-96fe-0ecd567044ae.jpg',
  'https://i1.mallcoo.cn/sp_mall/8ae3x95c-cdb2-44c4-ab70-c245b1ee9fd3.jpg',
  'https://i1.mallcoo.cn/sp_mall/8ee3xcbe-8284-4f06-9c68-d065fdd252ae.jpg',
]

// 各屏「下一步/确定」按钮中心点（rpx，375 设计稿 ×2；热区用 translate(-50%,-50%) 居中到该点）
// 步1: 按钮(56,211)+116×38 → 中心(114,230)px = (228,460)rpx
// 步2: 按钮(57,655) → 中心(115,674)px = (230,1348)rpx
// 步3: 按钮(57,625) → 中心(115,644)px = (230,1288)rpx
// 末屏: 按钮(128,570) → 中心(186,589)px ≈ (375,1178)rpx（水平居中）
const GUIDE_BTN_POS = [
  { cx: 228, cy: 460 },
  { cx: 230, cy: 1348 },
  { cx: 230, cy: 1288 },
  { cx: 375, cy: 1178 },
]

// 各屏「跳过指引」热区中心点（rpx，375 设计稿 ×2；热区用 translate(-50%,-50%) 居中到该点）
// 按 Figma UI：跳过指引文本 48×18，累加父节点坐标后取中心
// 步1: 跳过(298,221) → 中心(322,230)px = (644,460)rpx
// 步2: 跳过(298,665) → 中心(322,674)px = (644,1348)rpx
// 步3: 跳过(298,635) → 中心(322,644)px = (644,1288)rpx
// 末屏无跳过
const GUIDE_SKIP_POS = [
  { cx: 644, cy: 460 },
  { cx: 644, cy: 1348 },
  { cx: 644, cy: 1288 },
  null,
]

Component({
  behaviors: [commonBehavior],
  properties: {
    // 是否显示引导
    show: { type: Boolean, value: false },
  },
  data: {
    images: GUIDE_IMAGES,
    // 当前步骤索引（0 ~ images.length-1）
    current: 0,
    // 当前屏按钮热区定位样式（中心点 + translate 居中）
    btnStyle: '',
    // 当前屏「跳过指引」热区定位样式（中心点 + translate 居中；末屏为空 → 不渲染）
    skipStyle: '',
    // 需要预加载的图片列表（第二张起，通过隐藏 mc-image 预渲染进缓存）
    preloadSrcs: [],
  },
  observers: {
    show (val) {
      if (val) {
        this.setData({ current: 0 })
        this._updateBtnStyle(0)
        this._updateSkipStyle(0)
        this._preloadImages()
      }
    },
  },
  methods: {
    // 根据当前步骤计算按钮热区定位（中心点 + translate 居中）
    _updateBtnStyle (index) {
      const pos = GUIDE_BTN_POS[index] || GUIDE_BTN_POS[GUIDE_BTN_POS.length - 1]
      this.setData({
        btnStyle: `left: ${pos.cx}rpx; top: ${pos.cy}rpx; transform: translate(-50%, -50%);`,
      })
    },

    // 根据当前步骤计算「跳过指引」热区定位（中心点 + translate 居中；末屏返回空串）
    _updateSkipStyle (index) {
      const pos = GUIDE_SKIP_POS[index] || null
      this.setData({
        skipStyle: pos
          ? `left: ${pos.cx}rpx; top: ${pos.cy}rpx; transform: translate(-50%, -50%);`
          : '',
      })
    },

    // 预加载引导图：用隐藏的 mc-image 预渲染后续图片进缓存，避免翻页白屏
    _preloadImages () {
      if (this._preloaded) return
      this._preloaded = true
      this.setData({ preloadSrcs: this.data.images.slice(1).filter(Boolean) })
    },

    // 下一步 / 完成（末屏点击同样走这里 → next 越界 → 关闭）
    onNext () {
      const next = this.data.current + 1
      if (next >= this.data.images.length) {
        this._close()
        return
      }
      this.setData({ current: next })
      this._updateBtnStyle(next)
      this._updateSkipStyle(next)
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
