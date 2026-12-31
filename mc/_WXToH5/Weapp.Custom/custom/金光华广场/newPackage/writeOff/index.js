const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
let timer = null;
let timers = null
let timerCount = null
Page(
  master.build({
    data:{
      currentTime: 60,
      detail:{},
      storecardInfo:{},
      cardInfo:{},
      qrCodeUrl:'',
      errMsg:''
    },
    onLoad () {
      const detail =this.options.detail ? JSON.parse(this.options.detail):{}
      console.log('detail',detail)
      this.setData({
        detail
      })
      this._getpayInfo()
      this._getcardBalance()
      timers = setInterval(() => {
        console.log('getPayInfo')
       this._getcardBalance()
      },5000)
      this.countDown()

    },
    onHide () {
      clearInterval(timer)
      clearInterval(timers)
      clearInterval(timerCount)
    },
    onUnload () {
      clearInterval(timer)
      clearInterval(timers)
      clearInterval(timerCount)
    },
    countDown () {
      let currentTime = this.data.currentTime;
      timerCount = setInterval(() =>{
        currentTime--
        this.setData({
          currentTime
        })
        console.log('currentTime',currentTime)
        if (currentTime == 1) {
          this._getpayInfo()
        }
        if (currentTime <= 0) {
          this.refreshTime()
        }
      },1000)
    },
    refreshTime() {
        let that = this;
        clearInterval(timerCount)
        that.setData({
          currentTime:60
        })
        that.countDown()
      },
      _getcardBalance () {
        const {detail} = this.data;
        const params = {
          MallID: getApp().globalData.mallId,
          tradeNo:detail.cardorderno,
          storeCardNo:detail.storecardno,
          userId:common.getUid(),
        }
        common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/GetStoreCardInfo`,params,{
          successCallback: res => {
            const storecardInfo = res.d.data;
            if (storecardInfo) {
             
              this.setData({
                storecardInfo
              })
            }
          }
        })
      },
    _getpayInfo () {
      const {detail} = this.data;
      const params = {
        MallID: getApp().globalData.mallId,
        tradeNo:detail.cardorderno,
        storeCardNo:detail.storecardno,
        userId:common.getUid(),
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/GetStorePayBarCode`,params,{
        successCallback: res => {
          console.log('支付二维吗',res)
          const cardInfo = res.d.data;
          if (cardInfo) {
            const qrCode = encodeURIComponent(cardInfo.payBarCode);
            let qrCodeUrl = cardInfo.payBarCode;
            if (!common.isNullOrEmpty(qrCode)) {
              qrCodeUrl =  getApp().globalData.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateQrCode?code=" + qrCode + "&w=440&h=440";
            }
            this.setData({
              qrCodeUrl,
              cardInfo
            })

          } else {
            this.setData({
              errMsg:'二维码调取失败，请联系客服82611026处理'
            })
          }
        }
      })
    }
  })
)