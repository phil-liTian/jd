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

  ready () {
    this.setData({
      url: `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/list`,
    })
  },

  /**
   * 组件的初始数据
   */
  data: {
    jifen: getApp().globalData.jifen,
    url: '',
  },
  methods: {
    gotoPage (e) {
      let url = e.currentTarget.dataset.url
      if (this.data.hdtit) {
        url += `${url.indexOf('?') > -1 ? '&' : '?'}stagName=${encodeURIComponent(this.data.hdtit)}`
      }
      common.goRoutePage(url, 'navigateTo', false, true)
    },
  },
})
