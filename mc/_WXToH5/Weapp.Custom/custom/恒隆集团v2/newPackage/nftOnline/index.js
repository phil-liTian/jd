const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
Page(
  master.build({
    data:{
    },
    onShow () {
      console.log('onshow')
      // this._getuserInfo()

    },
    onLoad() {
      console.log('this',this)
      this._getuserInfo()
    },
    _getuserInfo () {
      wx.showLoading({
        title:'加载中',
        mask:true
      })
      const params = {
        MallID: getApp().globalData.mallId,
      }
      const pageUrl = `${getApp().globalData.domain}a/custom/HL/nftOnline`
      common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`,params,{
        successCallback:res => {
          console.log('用户信息',res)
          wx.hideLoading()
          const cardNo = res.d.CardNo;
          if (cardNo) {
            wx.setStorageSync('onLine', true)
            const url = `https://grandgateway66nft-hanglung-com-cn.mallcoo.co/nft/index?cardno=${cardNo}&onLine=1`
            common.goRoutePage(url)
          } else {
            wx.hideLoading()
            let obcUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(this.pageUrl);
            common.goRoutePage(obcUrl, 'reLaunch')
          }
        },
        errorCallback :(error) =>  {
          wx.hideLoading()
        }
      })
    },
    
  })
)