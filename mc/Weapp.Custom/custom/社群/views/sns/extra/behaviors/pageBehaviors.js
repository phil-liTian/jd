import common from '../../../../utils/common'
import { debounce } from '../extraUtils/extraUtils'
export default Behavior({
  data: {
    top: 0,
    opacity: 0,
    backgroundValue: 'rgba(255, 255, 255, 0)',
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
  },
  methods: {
    async onPullDownRefresh() {
      try {
        await this.init(this.options)
        setTimeout(() => {
          wx.stopPullDownRefresh()
        }, 500)
      } catch (e) {
        setTimeout(() => {
          wx.stopPullDownRefresh()
        }, 500)
      }
    },
    onPageScroll: debounce(function(e) {
      const { scrollTop } = e
      const { top, navigationBarHeight } = this.data
      if (scrollTop > top - navigationBarHeight) {
        let backgroundValue = common.hexToRgba('#ffffff', 2.4)
        this.setData({
          backgroundValue: `${backgroundValue}!important`,
          isFixed: true,
          isScrollTop: true,
          opacity: 1,
        })
      } else {
        let opacity = (scrollTop / 44) * 0.6
        let backgroundValue = common.hexToRgba('#ffffff', opacity)
        this.setData({
          backgroundValue: `${backgroundValue}!important`,
          isFixed: false,
          opacity,
        })
      }
      if (scrollTop < 60) {
        let backgroundValue = common.hexToRgba('#ffffff', 0)
        this.setData({
          backgroundValue: `${backgroundValue}!important`,
          opacity: 0,
        })
      }
    }, 50),
  },
})
