const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')

Page(
  master.build({
    data:{
      homeUrl:`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/jghgc/myCoupon`,
      myOrderUrl:`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/jghgc/myCoupon?actType=2`,
    },
  })
)
