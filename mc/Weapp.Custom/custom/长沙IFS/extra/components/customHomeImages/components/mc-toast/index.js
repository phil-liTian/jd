import common from '../../../../../utils/common.js'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    toastMessage: {
      type: Object,
      value: {},
    },
  },

  /**
   * 组件的初始数据
   */
  data: {},
  /**
   * 组件的方法列表
   */
  methods: {
    stopPageScroll () {
      return
    },
    gotoPageUrl (e) {
      const pageUrl = e.currentTarget.dataset.url
      common.goRoutePage(pageUrl)
    },
  },
})
