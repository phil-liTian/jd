import common from '../../../utils/common.js'
import baseBehavior from '../../../utils/behavior/baseBehavior'

Component({
  behaviors: [baseBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    config: {
      type: Object,
      default: {},
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    jifen: getApp().globalData.jifen,
    isLogin: false,
  },
  ready () {},
  /**
   * 组件的方法列表
   */
  methods: {
    gotoLogin () {
      let currentPage = getCurrentPages().length ? getCurrentPages()[getCurrentPages().length - 1] : ''
      common.goAuthPage(currentPage.pageUrl)
    },
    gotoPage (e) {
      common.goRoutePage(e.currentTarget.dataset.url, 'navigateTo', false, true)
    },
  },
})
