import master  from '../../../utils/app/master'
import common from '../../../utils/common'
import commonBehavior from '../../../extra/components/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
Page(
  master.build({
    behaviors: [commonBehavior, paginationBehaviors],
    data: {
        ...(function () {
            const {domain, mallId} = getApp().globalData
            return {
                couponListUrl: `${domain}a/coupon/${mallId}`,
            }
        }()),
    },
    onLoad () {
        const currentDate = new Date()
        currentDate.setDate(0)
        this.setData({
            time: common.dateFormat(currentDate, 'yyyy-MM-dd'),
        })
        this.selectComponent('#rankList').getData()
    },
      onReachBottom () {
          this.selectComponent('#rankList').getMore()
      },
  })
)
