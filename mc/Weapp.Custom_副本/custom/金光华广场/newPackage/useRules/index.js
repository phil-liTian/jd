const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')

Page(
  master.build({
    data:{
      detail:{},
      shopCategoryList: [],
    },
    onLoad () {
      const {cardActivityNo, cardorderno} = this.options
      this._getRules(cardActivityNo, cardorderno)
      // this.getCardDetail(cardActivityNo)
    },
    // getCardDetail (cardActivityNo = '') {
    //   const params = {
    //     MallID: getApp().globalData.mallId,
    //     cardActivityNo,
    //   }
    //   common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/GetStoredCardDetail`,params,{
    //     successCallback:res => {
    //       const {data} = res.d
    //       this.setData({
    //         shopCategoryList: data?.shopCategoryList,
    //       })
    //     },
    //   })
    // },
    _getRules (cardActivityNo = '',cardorderno) {
      const params = {
        cardActivityNo,
        cardOrderNo: cardorderno,

        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/GetMyStoredCardUseRules`,params,{
        successCallback: res => {
          const {shopCategoryList, ...detail} = res.d?.data || {}
          this.setData({
            detail,
            shopCategoryList,
          })
        },
      })
    },
  })
)
