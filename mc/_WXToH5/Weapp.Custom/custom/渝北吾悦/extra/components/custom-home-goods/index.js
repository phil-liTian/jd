import commonBehavior from '../commonBehavior'

Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    item: {
      type: Object,
    },
  },
  data: {
    jifen: getApp().globalData.jifen,
  },
  ready() {},

  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {},
})
