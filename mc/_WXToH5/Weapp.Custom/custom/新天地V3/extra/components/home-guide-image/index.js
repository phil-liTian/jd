import commonBehavior from '../commonBehavior'

// 图片版新手引导：每一步一张全屏图，图片上叠加「跳过引导」「下一步/确定」按钮
// 图片本身承载全部引导内容，组件只负责翻页与关闭
const GUIDE_IMAGES = [
  'https://i1.mallcoo.cn/sp_mall/84cdm87f-089b-4e3e-9358-3732d0f7f36b.png',
  'https://i1.mallcoo.cn/sp_mall/8ec6ma1f-cf09-4cdb-8776-28ca30fa07c1.png',
  'https://i1.mallcoo.cn/sp_mall/81c9m68b-dc26-4d8b-91f8-9f04bdc0c8d1.png',
  'https://i1.mallcoo.cn/sp_mall/8cccmac9-3600-4720-a923-0c1947127b90.png',
  'https://i1.mallcoo.cn/sp_mall/82c3mc8b-d7bc-4f94-90e6-c014f3d865fd.png',
  'https://i1.mallcoo.cn/sp_mall/8acemc64-2d4f-4418-9889-b07e5b085525.png',
]

// 各屏「下一步/确定」按钮位置（对齐 024__UI__引导页.json 设计稿，375×684 基准，rpx = rel_top × 2）
// top: 距屏幕顶部 rpx；center: 是否水平居中（末屏「确定」居中，其余靠右 right=38rpx）
const GUIDE_BTN_POS = [
  { top: 648, center: false },
  { top: 742, center: false },
  { top: 1048, center: false },
  { top: 936, center: false },
  { top: 1300, center: false },
  { top: 1140, center: true },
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
    // 当前屏按钮定位样式（对齐设计稿）
    btnStyle: '',
    // 需要预加载的图片列表（第二张起，通过隐藏 mc-image 预渲染进缓存）
    preloadSrcs: [],
  },
  observers: {
    show (val) {
      if (val) {
        this.setData({ current: 0 })
        this._updateBtnStyle(0)
        this._preloadImages()
      }
    },
  },
  methods: {
    // 根据当前步骤计算「下一步/确定」按钮的定位样式（对齐设计稿每屏位置）
    _updateBtnStyle (index) {
      const pos = GUIDE_BTN_POS[index] || GUIDE_BTN_POS[GUIDE_BTN_POS.length - 1]
      const horizontal = pos.center
        ? 'left: 50%; transform: translateX(-50%);'
        : 'right: 38rpx;'
      this.setData({ btnStyle: `top: ${pos.top}rpx; ${horizontal}` })
    },

    // 预加载引导图：wx.getImageInfo 对部分域名会跨域失败，改用隐藏的 mc-image 预渲染进缓存。
    // 第一张已在显示，只需按翻页顺序预渲染后续图片（第二张起），避免翻页白屏。
    _preloadImages () {
      if (this._preloaded) return
      this._preloaded = true
      this.setData({ preloadSrcs: this.data.images.slice(1).filter(Boolean) })
    },

    // 下一步 / 完成
    onNext () {
      const next = this.data.current + 1
      if (next >= this.data.images.length) {
        this._close()
        return
      }
      this.setData({ current: next })
      this._updateBtnStyle(next)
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