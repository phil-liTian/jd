import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getQueueActivityDetail} from './apis'
import {getShopDetail} from '../../../extra/apis/shop'
Page(master.build({
  data: {
    remain: 1,
    hasQueue: true,
    ...(function (){
      const {domain, mallId} = getApp().globalData
      return {
        formUrl: `${domain}a/custom/${mallId}/queueForm`,
      }
    }()),
  },
  onLoad () {
    this.getQueueActivityDetail()
  },
  getShopDetail (shopId) {
    getShopDetail({
      ID: shopId,
      Source: 1,
    }).then(async res => {
      if(res.d){
        const getMapUrl = await require.async('../../shop/detail_c/map')
        const {FloorID,ID} = res.d
        this.setData({
          shopDetail: {
            ...res.d,
            mapUrl: getMapUrl.default(FloorID,ID),
          },
        })
      }
    })
  },
  getQueueActivityDetail () {
    getQueueActivityDetail().then(res => {
      if(res.bizCode!== 1){
        return
      }
      const {dailyStartTime,dailyEndTime,openQueue, shopID,remainCount} = res.data
      const now = common.dateFormat(new Date(), 'HH:mm')
      if(shopID) {
        this.getShopDetail(shopID)
      }

      this.setData({
        hasStarted: now > dailyStartTime && now < dailyEndTime,
        shopId: shopID,
        detail: res.data,
        hasQueue: openQueue,
        remain: remainCount,
      })
    })
  },
}))
