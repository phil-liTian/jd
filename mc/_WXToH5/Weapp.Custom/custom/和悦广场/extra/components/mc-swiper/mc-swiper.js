import { dealWidthImage } from '../../extraUtils/extraUtils'
// components/mc-swiper/mc-swiper.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    preview: {
      type: Boolean,
    },
    list: {
      type: JSON,
      value: null,
      observer: 'srcChange',
    },
    autoplay: {
      type: Boolean,
      value: false,
    },
    isShowPage: {
      type: Boolean,
      value: false,
    },
    isCustomDot: {
      type: Boolean,
      value: false,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    current: 0,
    indicatorDots: false,
    vertical: false,
    autoplay: false,
    interval: 2000,
    duration: 500,
    maxH: 0,
    loading: true,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    srcChange (value) {
      wx.showLoading()
      let maxH = 562
      let count = 0
      value?.forEach(item => {
        item = dealWidthImage(item)
        wx.getImageInfo({
          src: dealWidthImage(item),
          success: (res) => {
            let rate = res.width / 750
            let height = res.height / rate
            maxH = height > maxH ? height : maxH
            this.setData({
              maxH: maxH > 1000 ? 1000 : maxH,
            })
            count += 1
            this.hideLoading(value.length ,count)
          },
          fail: ()=> {
            count += 1
            this.hideLoading(value.length ,count)
          },
        })
      })
    },
    hideLoading (length, count) {
      if(length === count) {
        this.setData({
          loading: false,
        })
        wx.hideLoading()
      }
      
    },
    swiperChangeHandle (e) {
      this.setData({
        current: e.detail.current,
      })
    },
  },
})
