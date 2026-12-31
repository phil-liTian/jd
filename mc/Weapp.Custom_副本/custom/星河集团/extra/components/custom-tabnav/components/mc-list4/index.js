const common = require('../../../../../utils/common.js')
import baseBehavior from '../../../../../utils/behavior/baseBehavior'

Component({
  behaviors: [baseBehavior],

  /**
   * 组件的属性列表
   */
  properties: {
    config: {
      type: Object,
      default: {},
      observer (val) {
        if (Object.keys(val).length) {
          this.setData({
            list: val.list,
            hdtit:val.hdtit,
            photo:val.photo,
          })
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    jifen: getApp().globalData.jifen,
    url: `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/list`,
  },
  methods: {
    gotoPage (e) {
      common.goRoutePage(e.currentTarget.dataset.url, 'navigateTo', false, true)
    },
  },
})
