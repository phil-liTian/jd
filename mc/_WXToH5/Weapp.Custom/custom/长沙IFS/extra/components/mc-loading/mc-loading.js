// components/mc-share/mc-share.js
let timer = null
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: true,
      observer: function(value) {
        const { timerDistance, showTime } = this.data
        if (!value && this.data.localShow) {
          const now = Date.now()
          /* 小于两秒 */
          const distance = now - showTime
          if (distance < timerDistance) {
            clearTimeout(timer)
            timer = setTimeout(() => {
              this.data.showTime = Date.now()
              this.setData({
                localShow: false,
              })
              this.triggerEvent('hide')
            }, timerDistance - distance + 1000)
          } else {
            this.data.showTime = Date.now()
            timer = setTimeout(() => {
              this.data.showTime = Date.now()
              this.setData({
                localShow: false,
              })
              this.triggerEvent('hide')
            }, 1000)
          }
          return
        }
        if (value && this.data.localShow) {
          this.data.showTime = Date.now()
        }
        this.setData({
          localShow: value,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    timerDistance: 2000,
    showTime: '',
    localShow: true,
    showImage: false,
  },
  ready() {
    setTimeout(() => {
      this.data.showTime = Date.now()
      this.setData({
        localShow: false,
      })
      this.triggerEvent('hide')
    }, 5000)
  },
  /**
   * 组件的方法列表
   */
  methods: {
    loop() {},
    loadedImage() {
      this.data.showTime = Date.now()
      this.setData({
        showImage: true,
      })
    },
  },
})
