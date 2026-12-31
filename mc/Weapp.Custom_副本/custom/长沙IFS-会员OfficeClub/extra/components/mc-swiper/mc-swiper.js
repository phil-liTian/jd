import common from '../../../utils/common.js'
// components/mc-swiper/mc-swiper.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    list: {
      type: JSON,
      value: null,
    },
    autoplay: {
      type: Boolean,
      value: false,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    swipercurrent: 0,
    swiperurrent2: 0,
    ua_page: 'home',
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url, this.data._needReLaunch ? 'reLaunch' : 'navigateTo')
      }
    },
    tapProxy(e) {
      if (e.currentTarget.dataset.eventargs) {
        try {
          common.saAddEventArg(e.currentTarget.dataset.eventargs)
        } catch (ex) {}
      }
      var tap = e.currentTarget.dataset.tap
      this[tap].call(this, e)
    },
    swiperChangeHandle(evt) {
      let { current: swipercurrent } = evt.detail
      // if (source === 'autoplay') {
      //   return
      // }
      setTimeout(() => {
        this.setData({
          swipercurrent,
        })
      }, 300)
    },
    stepHandler(e) {
      const { step } = e.currentTarget.dataset
      const { swipercurrent } = this.data
      const { list } = this.properties
      console.log(
        step,
        swipercurrent,
        step === 'left' ? (swipercurrent === 0 ? list.length - 1 : swipercurrent - 1) : swipercurrent === list.length - 1 ? 0 : swipercurrent + 1,
      )
      const swiperurrent2 =
        step === 'left' ? (swipercurrent === 0 ? list.length - 1 : swipercurrent - 1) : swipercurrent === list.length - 1 ? 0 : swipercurrent + 1
      this.setData({
        swiperurrent2,
        swipercurrent: swiperurrent2,
      })
    },
  },
})
