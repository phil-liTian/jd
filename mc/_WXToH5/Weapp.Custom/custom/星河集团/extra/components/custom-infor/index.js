const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,

      observer: function (newVal) {
        this.setData({
          _isShow: newVal,
          _bottom: !newVal ? '-100%' : '0px',
        })
      },
    },
  },

  observers: {},

  pageLifetimes: {
    show () {},
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _bottom: '-100%',
    isdisabled: true,
  },
  ready () {},
  /**
   * 组件的方法列表
   */
  methods: {
    // 关闭弹框
    closepal () {
      this.setData({
        _isShow: false,
        _bottom: '-100%',
      })
      this.triggerEvent('closeCB')
    },
  },
})
