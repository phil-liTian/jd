const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
import {getMallCard} from '../../extra/apis/user/index'
Page(
  master.build({
    data:{
      backPreShow: false,
      btnDisabled:false,
      actType:1,
      cardDetail:{
        salesAmount: 100,
        marketPrice: 100,
      },
      hasEnd:false,
      tabsData:[{
        name:'购卡页面',
        type:1,
      },{
        name:'我的卡包',
        type:2,
      }],
      btnDesc:'立即抢购',
      priceList: [],
      notFirst: false,
    },
    autologinCallback () {
      this.getMallCard()
    },
    onShow () {
      if(!this.data.notFirst){
        this.data.notFirst = true
        return
      }
      if(common.isLogin()){
        this.getMallCard()
      }
      
    },
    onLoad () {
      const cardActivityNo = this.options.cardActivityNo
      this._getCardDetail(cardActivityNo)
      const {jifen} = getApp().globalData
      this.setData({
        jifen,
      })
    },
    getMallCard () {
      getMallCard().then(res=>{
        if(!res.d) {
          return
        }
        const {CardTitle,Bonus} = res.d
        this.setData({
          bonus: Bonus,
          CardTitle: CardTitle.substring(0,2),
        })
      })
    },
    _getCardDetail (cardActivityNo) {
      const params = {
        MallID: getApp().globalData.mallId,
        cardActivityNo,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/GetStoredCardDetail`,params,{
        successCallback:res => {
          const {data} = res.d
          if (data) {
            data.cardImage = common.formatImgUrl(data.cardImage,750,420,1,100,'_raw')
            const endTime = +new Date(data.endTime.replace(/-/g,'/')).getTime()
            const nowTime = new Date().getTime()
            console.log('endTime: ',endTime)
            console.log('nowTime: ',nowTime)
            const salesCount = data.salesCount
            const storeCount = data.storeCount
            if (salesCount >= storeCount) {
              this.setData({
                btnDisabled:true,
                btnDesc:'已售罄',
              })
            }
            if (endTime < nowTime) {
              this.setData({
                btnDisabled:true,
                btnDesc:'已结束',
              })
            } 

            this.setData({
              cardDetail:data,
            })
          } else {

            // common.showToast(res.d.msg)
            this.setData({
              btnDisabled:true,
              backPreShow:true,
            })
          }
        },
      })
    },
    changeTab (e) {
      const {type } = e.currentTarget.dataset
      if (type === 2) {
        const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/jghgc/myCoupon?actType=2`
        common.goRoutePage(url)
      }
    },
    buyCard () {
      const {btnDisabled,bonus} = this.data
      if (btnDisabled) {
        return
      }
      const cardActivityNo = this.options.cardActivityNo
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/jghgc/confirmOrder?cardActivityNo=${cardActivityNo}&bonus=${bonus}`
      common.goRoutePage(url)

    },
    onShareAppMessage () {
      let shareUrl = this.shareUrl
      console.log('shareUrl', shareUrl)
      return {
        title:this.data.cardDetail.cardName,
        path: shareUrl,
        imageUrl:this.data.cardDetail.cardImage,
      }
    },
    backToPre () {
      if (getCurrentPages().length > 1) {
        if (getCurrentPages()[getCurrentPages().length - 2].route == 'pages/index/index') {
          common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
        }else{
          wx.navigateBack()
        }
      }else{
        common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
      }
    },
  })
)
