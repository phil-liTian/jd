const common = require('../../../../utils/common.js')
Component({
  properties: {
    // 满赠信息
    incentiveInfo: {
      type: Object,
      required: true,
    },
  },

  data: {
    href: `${getApp().globalData.domain}a/incentive/${getApp().globalData.mallId}/IncentiveInfo/detail?ibrID=`,
  },

  methods: {
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
  }
})