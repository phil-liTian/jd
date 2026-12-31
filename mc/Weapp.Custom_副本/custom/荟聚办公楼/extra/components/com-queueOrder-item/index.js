const common = require('../../../utils/common.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    item:{
      type:Object,
    },
    orderList: {
      type: Array,
      value: [],
    },
  },

  /**
   * 组件的初始数据
   */
  data: {},

  attached () {},

  /**
   * 组件的方法列表
   */
  methods: {
    goDetail (e) {
      const { id } = e.currentTarget.dataset
      const {domain, mallId} = getApp().globalData
      const url = `${domain}a/custom/${mallId}/queueResult?id=${id}`
      console.log(url)
      common.goRoutePage(url)
    },
  },
})
