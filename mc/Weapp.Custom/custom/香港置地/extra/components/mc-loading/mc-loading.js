// components/mc-share/mc-share.js
import common from '../../../utils/common'
let timer = null
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    logo: {
      type: String,
      observer (value) {
        if (value) {
          this.setData({
            localLogo:value ?  common.formatImgUrl(value, null, null, 1, 100, '_raw') : '',
          })
        }
      },
    },

    isShow: {
      type: Boolean,
      value: true,
      observer (value) {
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
  observers: {
    localShow (value) {
      if(!value) {
        this.animate('.mask', [{ opacity: 1 }, { opacity: 0 }], 500, () => {
          this.setData({
            localHidden: true,
          })
          this.clearAnimation('.mask')
        })
      }
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    timerDistance: 2000,
    showTime: '',
    localShow: null,
    showImage: false,
  },
  ready () {
    this.setData({
      localShow: true,
    })
    setTimeout(() => {
      this.data.showTime = Date.now()
      this.setData({
        localShow: false,
      })
      this.triggerEvent('hide')
    }, 2000)
  },
  /**
   * 组件的方法列表
   */
  methods: {
    loop () { },
    loadedImage () {
      this.data.showTime = Date.now()
      this.setData({
        showImage: true,
      })
    },
  },
})
