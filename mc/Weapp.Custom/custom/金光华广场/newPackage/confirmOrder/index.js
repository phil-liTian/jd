const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')

Page(
  master.build({
    data:{
      cardDetail:{},
      buyCount:1,
      minLimit:1,
      maxLimit:5,
      payButtonStatus:false,
      isShow:false,
      totalMoney:0,
      showAgree:false,
      agreement:'',
      isConfirm: false,
    },
    confirmCallBack () {
      this.createOrder()
    },
    cancelCallBack () {
      this.setData({
        isConfirm: false,
      })
    },
    onLoad () {
      const cardActivityNo = this.options.cardActivityNo
      this._getCardDetail(cardActivityNo)
      this._getAgreement()
      const {jifen} = getApp().globalData
      this.setData({
        jifen,
        bonus: this.options.bonus,
      })
    },
    onReady () {
      this.popPay = this.selectComponent('#popPay')
    },
    checkAgree () {
      this.setData({
        showAgree:true,
      })
    },
    closeAgree  () {
      this.setData({
        showAgree:false,
      })
    },
    _getAgreement () {
      const params = {
        MallID:getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/getStoredCardAgreement`,params,{
        successCallback:res => {
          console.log('协议',res)
          this.setData({
            agreement:res.d?.data||'',
          })
        },
      })
    },
    _getCardDetail (cardActivityNo) {
      const params = {
        MallID: getApp().globalData.mallId,
        cardActivityNo,
      }
      const {options: { bonus } } = this
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/GetStoredCardDetail`,params,{
        successCallback:res => {
          if(!res.d) {
            return
          }
          const {data} = res.d
          if (data) {
            data.cardImage = common.formatImgUrl(data.cardImage)
            data.rewardCount = data.limitcount
            const {salesAmount,rewardCount, storeCount } = data
            const totalMoney = (salesAmount * this.data.buyCount).toFixed(2)
            const max = data.cardType !== 0 ? Math.floor(bonus / salesAmount) : 999999999
            this.setData({
              cardDetail:data,
              totalMoney,
              maxCount: rewardCount ? Math.min(max, rewardCount, storeCount) : Math.min(max,storeCount, 9999),
            })
          }
        },
      })
    },
    callbackA: function (e) {
      let self = this
      var count = e.detail.count
      const salesAmount = this.data.cardDetail.salesAmount
      if (salesAmount) {
        const totalMoney = (salesAmount * count).toFixed(2)
        self.setData({
          buyCount: count,
          totalMoney,
        })
      }
      if(count === this.data.maxCount && count !== 1) {
        common.showToast(`您当前最多可购买${count}张`)
      }
    },
    closepal () {
      console.log('e')
      this.setData({
        payButtonStatus:false,
      })
    },
    createOrder () {
      if (this.data.payButtonStatus) {
        return
      }
      const {isConfirm, cardDetail: {cardType}} = this.data
      if(!isConfirm && cardType === 1) {
        this.setData({
          isConfirm: true,
        })
        return
      }
      this.setData({
        payButtonStatus:true,
      })
      const params = {
        num:this.data.buyCount,
        callbackUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/jghgc/payResult?orderNo=`, // 支付成功或失败跳转页面
        MallID: getApp().globalData.mallId,
        cardActivityNo:this.options.cardActivityNo,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/CreateStoredSaleOrder`,params,{
        successCallback: res => {
          if (res.d.msg) {
            common.showToast(res.d.msg)
            this.setData({
              payButtonStatus:false,
            })
          } else {
            const payOrderID = res.d.data?.payOrderID
            const {cardDetail: {cardType}} = this.data
            if(cardType === 0) {
              this.popPay.accquireOrderInfo(payOrderID)
              this.setData({
                isShow:true,
              })
            }else {
              const {mallId,domain} = getApp().globalData
              common.goRoutePage(`${domain}a/custom/${mallId}/jghgc/payResult`, 'redirectTo')
            }
          }
        },
        errorCallback: error => {
          common.showToast(error.e)
          this.setData({
            payButtonStatus:false,
          })
        },
      })
      this.setData({
        isConfirm: false,
      })
    },
  })
)
