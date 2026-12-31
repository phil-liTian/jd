const app = getApp()
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      myprizeWrapStyle: 'top:' + (app.globalData.statusBarHeight + 44 + 15) + 'px;',
      potop: app.globalData.statusBarHeight + 44,
      IDNumber:'',
      CouponCode:'',
      isLoading:false,
      CouponRebateConfig:null,
      isfocus:false,
      txtInput: '', 
      windowHeight: '',
      navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    },
    bindfocus(){
      this.setData({
        isfocus: true,
      })
    },
    bindblur(e){
      var txtInput = e.detail.value
      if (!txtInput) {
        this.setData({
          isfocus: false,
        })
      }
    },
    bindInputChange: function(e) {
      this.setData({
        IDNumber: e.detail.value,
      })
    },
    GetCouponCount: function() {
      let self = this
      if(common.isNullOrEmpty(self.data.IDNumber)){
         common.showToast('居民身份证不能为空')
          return false
      }
      if (common.isNullOrEmpty(self.data.CouponCode)) {
        common.showToast('可领券配置错误')
        return false
      } 

      var reg = /(^\d{15}$)|(^\d{18}$)|(^\d{17}(\d|X|x)$)/
      if (reg.test(self.data.IDNumber) === false) {
        common.showToast('居民身份证输入不合法')
        return false
      }
      if(self.data.isLoading){
        return false
      }
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      self.setData({
        isLoading: true
      })
      var postData = {
        MallID: getApp().globalData.mallId,
        Mobile: common.getCookie(siteCommon.Cookie_Mobile),//"13346210898",
        IDNumber: self.data.IDNumber,
        CouponCode: self.data.CouponCode
    };
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Coupon/GetCouponCount', postData, {
        successCallback: function(res) {
          wx.hideLoading()
          self.setData({
            isLoading: false
          })
          var url = getApp().globalData.domain + 'a/coupon/' + getApp().globalData.mallId //跳转链接
          common.goRoutePage(url)
        },
        errorCallback: function(res) {
          wx.hideLoading()
          self.setData({
            isLoading: false
          })
          common.showToast(res.e)
        },
      })
    },
    
    getMallExtentionConfig: function() {
      var postData = {
        MallId: getApp().globalData.mallId,
        ConfigKey: 'SYGJMSC_CouponCode',
      }
      let that = this
      common.invokeAPI(this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function(res) {
          let configValue = res.d.ConfigValue
          if (!common.isNullOrEmpty(configValue)) {

            that.setData({
              CouponCode: configValue
            })

          } 
        },
        errorCallback: function(res) {

        },
      })
    },

    GetCouponRebateConfig: function() {
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      let that = this
      common.invokeAPI(getApp().globalData.domain + 'api/custom/LYH/GetCouponRebateConfig', postData, {
        successCallback: function(res) {
          if(res.d){
            var config = res.d
            if(!common.isNullOrEmpty(res.d.BGImage)){
              config.BGImage = common.formatImgUrl(res.d.BGImage)
            }
            if(!common.isNullOrEmpty(res.d.PhotoImage)){
              config.PhotoImage = common.formatImgUrl(res.d.PhotoImage,400, 200, 3, 100, "_raw")
            }
            that.setData({
              CouponRebateConfig: res.d
            })
          }

        },
        errorCallback: function(res) {

        },
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      var that = this;
      this.getMallExtentionConfig()
      this.GetCouponRebateConfig()
      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function (res) {
          that.setData({
            windowHeight: res.windowHeight - that.data.navigationBarHeight
          })
        },
      })
    },
    onShow: function() {},
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},
  })
)
