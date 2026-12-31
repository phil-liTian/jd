// components/card/card.js
const common = require('../../../utils/common')
import commonBehavior from '../commonBehavior'
Component({
  /**
   * 组件的属性列表
   */
   behaviors: [commonBehavior],
  properties: {
    pageName: {
      type:String,
      value:"center"
    },
    card: Object,
  },
  attached() {
    console.log('card', this.data.card)
  },

  /**
   * 组件的初始数据
   */
  data: {},

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
  },
})
