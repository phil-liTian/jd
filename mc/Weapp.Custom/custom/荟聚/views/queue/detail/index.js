import master from '../../../utils/app/master'
import {getQueueActivityDetail} from './apis'
import {getShopDetail} from '../../../extra/apis/shop'
Page(master.build({
  data: {
    remain: 1,
    hasQueue: true,
    hasStarted: true,
    ...(function (){
      const {domain, mallId} = getApp().globalData
      return {
        formUrl: `${domain}a/custom/${mallId}/queueForm`,
        orderUrl: `${domain}a/custom/${mallId}/wxhj/myOrder?tab=${1}`,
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
      if(res.bizCode !== 1){
        return
      }
      const {openQueue, shopID,remainCount, endQueue} = res.data
      if(shopID) {
        this.getShopDetail(shopID)
      }

      this.setData({
        hasStarted: !endQueue,
        hasQueue: openQueue,
        shopId: shopID,
        detail: res.data,
        remain: remainCount,
      })
    })
  },
  async checkBlack (e) {
    const res = await this.selectComponent('#blackPopup').fetchBlackInfo()
    if(res) {
      this.setData({
        showBlacklistPopup: true,
      })
      return
    }
    this.gotoPage(e)
  },
  // 黑名单弹窗事件处理
  onBlacklistPopupClose () {
    this.setData({
      showBlacklistPopup: false,
    })
  },
}))
