const common = require('../../../../utils/common.js')
Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal, oldVal) {
        console.log(newVal)
        if (newVal?.ui?.mcObj) {
          this.handleMessageObj(newVal)
        }
      },
    },
    newMessageId: {
      type: String | Number,
      value: 0,
    },
  },
  data: {
    mcObj: {},
    expand: true,
    type: ['', '活动', '优惠', '团购', '拼团', '秒杀'],
  },
  methods: {
    gotoPage(e) {
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },
    gotoMT(e) {
      let index = e.currentTarget.dataset.index
      let obj = this.data.mcObj.shops[index]?.thirdShop
      if (!obj.appId) return
      wx.openEmbeddedMiniProgram({
        appId: obj?.appId,
        path: obj?.path,
      })
    },
    handleMessageObj(message) {
      console.log(message, '>>>>>商户')
      if (message.ui.mcObj.shops.length > 0) {
        message.ui.mcObj = this.handlePromotionsData(message.ui.mcObj)
      }
      this.setData({
        mcObj: message.ui.mcObj,
      })
    },
    handlePromotionsData(mcObj) {
      mcObj.shops = mcObj.shops.map(pItem => {
        if (pItem.hasPromotion) {
          let arrayType1 = pItem.promotions?.filter(item => {
            item.thumbnail = item.thumbnail ? common.formatImgUrl(item.thumbnail) : 'sp_mall/79/od/3a/3b-bf26-4748-b95c-60d6f0e98992.png'
            return item.promotionType == 3 || item.promotionType == 4 || item.promotionType == 5
          })
          let arrayType2 = pItem.promotions?.filter(item => {
            item.thumbnail = item.thumbnail ? common.formatImgUrl(item.thumbnail) : 'sp_mall/79/od/3a/3b-bf26-4748-b95c-60d6f0e98992.png'
            return item.promotionType == 1 || item.promotionType == 2
          })
          pItem.arrayType1 = arrayType1 || []
          pItem.arrayType2 = arrayType2 || []
        }
        return pItem
      })
      if (mcObj?.shops?.length > 3) {
        this.setData({
          expand: false,
        })
      }
      return mcObj
    },
    changeExpand() {
      this.setData({
        expand: true,
      })
    },
  },
})
