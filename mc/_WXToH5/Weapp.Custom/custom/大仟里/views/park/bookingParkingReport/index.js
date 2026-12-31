import master from '../../../utils/app/master.js'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import {reserveOrderList} from '../apis/bookings'
Page(master.build({
  behaviors: [paginationBehaviors],
  data: {
    ...(function (){
      const {domain, mallId} = getApp().globalData
      return {
        reportDetailUrl: `${domain}a/custom/${mallId}/bookingParking/detail?id=`,
      }
    }()),
  },
  onLoad () {
    this.getList()
  },
  async getListApi (params) {
    const res = await reserveOrderList({
      pageInfo: params,
    })
    return res.d
  },

}))
