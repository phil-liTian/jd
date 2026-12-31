import {getRect, throttle} from '../../../extra/extraUtils/extraUtils'
import master from '../../../utils/app/master'
Page(master.build({
  data: {
    ...(function (){
      const {statusBarHeight} =  getApp().globalData
      return {
        navigationBarHeight: statusBarHeight + 44,
      }
    }()),
  },
  autologinCallback: function () {
    this.setData({
      hasGetLoginStatus: true,
    })
  },
  setShowSubMenu: throttle(function setShowSubMenu (scrollTop) {
    const { navigationBarHeight } = this.data
    if (this.touchDirection === 'reach' && scrollTop <= navigationBarHeight || scrollTop === 0) {
      this.setData({
        showSubMenu: true,
      })
    }
    if(this.touchDirection === 'pull' && scrollTop > navigationBarHeight) {
      this.setData({
        showSubMenu: false,
      })
    }

  }, 50, 50),
  pageTouchmove (e) {
    const clientY = e.touches[0].clientY
    this.touchDirection = clientY >= this.clientY ? 'reach': 'pull'
    this.clientY = clientY
  },
  pageTouchstart (e) {
    const clientY = e.touches[0].clientY
    this.touchDirection = ''
    this.clientY = clientY
  },
  pageTouchend () {
    this.touchDirection = ''
  },
  gotoTop () {
    Promise.all([getRect(this, '.header')]).then(([res]) => {
      const { height } = res
      const { isCategoryContainerSticky } = this.data
      wx.pageScrollTo({
        scrollTop: isCategoryContainerSticky ? height : 0,
        duration: 0,
      })
    })
  },
  onPageScroll: throttle(
    function pageScrollHandler (e) {
      const { navigationBarHeight, categoryTop } = this.data
      const { scrollTop } = e
      this.setShowSubMenu(scrollTop)
      this.data.lastScrollTop = scrollTop
      const contentCategory = this.selectComponent('#contentCategory')

      if(!contentCategory) {
        return
      }
      wx.createSelectorQuery()
        .in(this.selectComponent('#contentCategory'))
        .select('.category-container')
        .boundingClientRect()
        .exec(rect => {
          const top = rect[0]?.top

          if (top <= navigationBarHeight && (categoryTop !== top || top === navigationBarHeight)) {
            this.selectComponent('#contentCategory')?.closeMoreCategory()
          }
          this.data.categoryTop = top
          this.setData({
            isCategoryContainerSticky: scrollTop >= navigationBarHeight,
          })
        })
    },
    50,
    50
  ),

}))
