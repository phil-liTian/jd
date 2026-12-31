import commonBehavior from '../commonBehavior'

// tab 与其在 tab-list 中的水平锚点映射(装饰图中心对准每个 tab 的文字中心)
// tab-list 为 space-between 排布,单个 tab 文字宽约 72rpx(半宽 36rpx)
// social 靠左:左边缘 + 半宽;office 居中:50%;life 靠右:右边缘 - 半宽
const TAB_DECO_POSITION_MAP = {
  social: '36rpx',
  office: '50%',
  life: 'calc(100% - 36rpx)',
}

Component({
  behaviors: [commonBehavior],
  properties: {
    tabType: {
      type: String,
      value: 'social',
      observer(val) {
        this.updateDecoPosition(val)
      },
    },
    decoIcon: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/80b5h2c4-d100-4982-8cb1-ecd6eebab6a7.png',
    },
  },
  data: {
    decoLeft: '36rpx',
  },
  lifetimes: {
    attached() {
      this.updateDecoPosition(this.data.tabType)
    },
  },
  methods: {
    onTabTap(e) {
      const type = e.currentTarget.dataset.type
      // 切换业态前先滚回页面顶部，避免新业态内容停留在旧业态的滚动位置
      wx.pageScrollTo({ scrollTop: 0, duration: 300 })
      this.triggerEvent('tabchange', { tabType: type })
    },
    // 根据当前高亮 tab 更新装饰图的水平位置
    updateDecoPosition(tabType) {
      const decoLeft = TAB_DECO_POSITION_MAP[tabType] || '36rpx'
      this.setData({ decoLeft })
    },
  },
})
