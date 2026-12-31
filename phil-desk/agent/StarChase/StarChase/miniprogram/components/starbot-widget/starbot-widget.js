// StarBot Widget组件
const util = require('../../utils/util.js')

Component({
  properties: {
    greeting: {
      type: String,
      value: '今天也要加油哦！💪'
    }
  },

  data: {
    isAnimating: false
  },

  lifetimes: {
    attached() {
      // 定期动画
      this.animationTimer = setInterval(() => {
        this.setData({ isAnimating: true })
        setTimeout(() => {
          this.setData({ isAnimating: false })
        }, 1000)
      }, 3000)
    },

    detached() {
      if (this.animationTimer) {
        clearInterval(this.animationTimer)
      }
    }
  },

  methods: {
    // navigateToStarbot() {
    //   wx.switchTab({
    //     url: '/pages/starbot/starbot'
    //   })
    // }
  }
})
