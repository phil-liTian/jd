import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {},
  data: {},
  ready() {
    const { domain, mallId } = getApp().globalData
    this.setData({
      moreUrl: `${domain}a/hui/${mallId}/promotion/index?t=1`,
    })
  },
  /**
   * 组件的初始数据
   data: {

    },

   /**
   * 组件的方法列表
   */
  methods: {},
})
