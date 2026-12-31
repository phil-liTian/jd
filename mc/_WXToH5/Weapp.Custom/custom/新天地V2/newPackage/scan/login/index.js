const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      homeUrl: '',
      exitApp: false,
      deviceNo: '',
      tradeSerialNo: '',
      loading: false,
      avatar:"https://i1.mallcoo.cn/sp_mall/68jdj106-84ad-43e4-afeb-0a2ad609ae5e.png",
      name:"请确认"

    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      var deviceno = ''
      var tradeserialno = ''
      if (options) {
        for (let key in options) {
          if (key.toLowerCase() == 'deviceno') {
            console.log(options[key], 'deviceno')
            deviceno = options[key]
          } else if (key.toLowerCase() == 'tradeserialno') {
            console.log(options[key], 'tradeserialno')
            tradeserialno = options[key]
          }
        }
      }
      var _this = this
      _this.setData({
        homeUrl: `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`,
        deviceNo: deviceno,
        tradeSerialNo: tradeserialno,
      })
      wx.getSystemInfo({
        success: function(res) {
          if (res.SDKVersion >= '2.1.0') {
            _this.setData({
              exitApp: true, //data中的初始化变量
            })
          }
        },
      })
      this.getUserAndMallCard()
    },
    scanLogin: function() {
      if (this.data.loading) {
        return
      }
      var _this = this
      _this.setData({
        loading: true,
      })
      let postData = {
        MallID: getApp().globalData.mallId,
        DeviceNo: this.data.deviceNo,
        TradeSerialNo: this.data.tradeSerialNo,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/XTD/XTDBigScreenLogin', postData, {
        successCallback: function(res) {
          common.goRoutePage(_this.data.homeUrl,"reLaunch")
          _this.setData({
            loading: false,
          })
        },
        errorCallback: function(res) {
          common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          _this.setData({
            loading: false,
          })
        },
      })
    },
    //用户和会员卡信息
    getUserAndMallCard: function() {
      let _this = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetUserAndMallCard', postData, {
        successCallback: function(res) {
           var userInfo=res.d
           if(userInfo.Avatar){
            _this.setData({
              avatar:common.formatImgUrl(userInfo.Avatar, 164, 164, 1, 100, '_raw'),
              name:userInfo.NickName||""
            })
           }else{
              _this.setData({
                name:userInfo.NickName||""
              })
           }
        },
        errorCallback: function(res) {
          if (res.m == 320) {
            let pageUrl = _this.pageUrl
            common.goAuthPage(encodeURIComponent(pageUrl))
          } else {
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          }
        },
      })
    },
  })
)
