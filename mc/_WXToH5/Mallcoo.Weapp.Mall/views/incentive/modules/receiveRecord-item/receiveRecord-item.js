const common = require('../../../../utils/common.js')
Component({
  properties: {
    // 领取记录信息
    receiveRecordInfo: {
      type: Object,
      required: true,
    },
  },

  data: {
    href: `${getApp().globalData.domain}a/incentive/${getApp().globalData.mallId}/order/detail?id=`,
  },

  methods: {
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
  }
})