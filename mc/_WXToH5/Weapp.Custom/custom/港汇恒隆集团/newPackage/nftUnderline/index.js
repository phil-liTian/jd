const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
Page(
  master.build({
    data:{
    },
    onLoad () {
      console.log('onload')
      this._getuserInfo()
    
    },
    onShow () {
      console.log('onshow')
     
    },

    _getuserInfo () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      const pageUrl = `${getApp().globalData.domain}a/custom/HL/nftUnderline`
      common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`,params,{
        successCallback:res => {
          console.log('res',res)
          const cardNo = res.d.CardNo;
          if (cardNo) {
            wx.setStorageSync('underLine', true)
            const url = `https://grandgateway66nft-hanglung-com-cn.mallcoo.co/nft/info?deviceCode=${this.options.deviceCode}&cardno=${cardNo}&underLine=1`
            common.goRoutePage(url)
          }  else {
            let obcUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(this.pageUrl);
            common.goRoutePage(obcUrl, 'reLaunch')
          }
        }
      })
    },
  })
)