// components/mc-share/mc-share.js
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    text: {
      type: String,
    },
    isGrayTheme: {
      type: Boolean,
      value: false,
    },
    isShow: {
      type: Boolean,
      value: true,
      observer: function (newVal, oldVal) {},
    },
  },

  /**
   * 组件的初始数据
   */
  data: {},

  /**
   * 组件的方法列表
   */
  methods: {},
})
