import common from '../../../utils/common.js'
// views/12/index.js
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
  data: { ua_page: 'home' },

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
  },
})
