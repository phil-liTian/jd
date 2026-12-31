import common from '../../../../extra/components/common'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    list: {
      type: Array,
      value: [],
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    current: 0,
  },

  ready() {
    this.setRoute()
  },
  /**
   * 组件的方法列表
   */
  methods: {
    ...common.methods,
    setRoute() {
      this.setData({
        route: getCurrentPages()[0]?.route,
      })
    },
    swiperChange(e) {
      this.setData({
        current: e.detail.current,
      })
    },
  },
})
