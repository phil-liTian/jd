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
            console.log(val,'valvalvalvalval')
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
    url: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/index?t=1`,
    ua_page: 'home',
  },
  methods: {
    gotoPage (e) {
      common.goRoutePage(e.currentTarget.dataset.url, 'navigateTo', false, true)
    },
  },
})