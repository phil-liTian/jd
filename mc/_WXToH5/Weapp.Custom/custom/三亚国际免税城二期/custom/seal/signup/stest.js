
const app = getApp()
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
var echoss = require('./certificationKit/echoss/echoss-lite-min.js')
var template = require('./certificationKit/template-min.js')
const siteCommon = require('../../../utils/config/site.js')

Page(master.build({
  // 电子印章事件
  echossTouchStart: template.onHandleTouchEvent,
  echossTouchMove: template.echossTouchMove,
  echossTouchEnd: template.echossTouchEnd,
  echossTouchCancel: template.echossTouchCancel,
  echossCkitEvent: template.echossCkitEvent,
  echossIconEvent: template.echossIconEvent,
  echossIconInputEvent: template.echossIconInputEvent,
  callCkitPage: function () {
    template.setBackgroundColor('#000000')
    template.setBackgroundOpacity('0')
    template.setDescription('')
    template.setLoadingYn('N')
    template.setIconYn('N')
    console.log({
      app: this,
      appId: getApp().globalData.appId,
      regionCode: template.REGION_CODE_TYPE.CHINA,
      languageCode: template.LANGUAGE_CODE_TYPE.CHINESE,
      licenseId: wx.getStorageSync("rx_EchossConfigLicenseID"),
      userCode: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      merchantCode: '',
      authKey: '',
      extData: {
        type: "SPM", //业务类型（SPM:Shopping Mall, DPS:Department Store, HTL:Hotel 等）,        猫酷测试环境使用DPS，正式环境使用SPM
        service: "COUPON", //业务(INOUT:出入,POINT:积分,COUPON:卡券,EVENT:活 动,INVOICE:发票),   猫酷使用COUPON
        price: 0, //价格(业务为 POINT、COUPON、INVOICE 时必填)，POINT、INVOICE 时传递积分或者开票金额，COUPON 时，传递卡券面额（无金额卡券为 0 元） 猫酷使用0
      }},"电子印章加密");
    template.showEchossCertificationPage({
      app: this,
      appId: getApp().globalData.appId,
      regionCode: template.REGION_CODE_TYPE.CHINA,
      languageCode: template.LANGUAGE_CODE_TYPE.CHINESE,
      licenseId: wx.getStorageSync("rx_EchossConfigLicenseID"),
      userCode: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      merchantCode: '',
      authKey: '',
      extData: {
        type: "SPM", //业务类型（SPM:Shopping Mall, DPS:Department Store, HTL:Hotel 等）,        猫酷测试环境使用DPS，正式环境使用SPM
        service: "COUPON", //业务(INOUT:出入,POINT:积分,COUPON:卡券,EVENT:活 动,INVOICE:发票),   猫酷使用COUPON
        price: 0, //价格(业务为 POINT、COUPON、INVOICE 时必填)，POINT、INVOICE 时传递积分或者开票金额，COUPON 时，传递卡券面额（无金额卡券为 0 元） 猫酷使用0
      }
    }, function (errorCode, errorMessage) {
      console.log("initError: " + errorMessage + "(" + errorCode + ")");
    });
  },

  /**
   * 页面的初始数据
   */
  data: {
    tt:"向工作人员出示该页面进行盖章",
    hidepoprule: true,
    hidepopmypri: true,
    hidepopinfo: true,
    hidepoptip: true,
    topimg: "http://sta.weishangqi.com/up/glyz/v1/topimg.png",
    musicpic: "http://sta.weishangqi.com/up/glyz/v1/btn-musicon.png",
    btnmyprize: "http://sta.weishangqi.com/up/glyz/v1/btn-myprize.png",
    btnrule: "http://sta.weishangqi.com/up/glyz/v1/btn-rule.png",
    btnclose: "http://sta.weishangqi.com/up/hqg/dt/v1/popimages/btn-close.png",
    bigicon: "http://sta.weishangqi.com/up/glyz/v1/iconbig.png",
    shopid:0,
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var that = this
    this.setData({
      shopid:options.shopid
    })
    wx.request({
      url: 'https://app.h5m3.com/index/yzsignup/shopinfo',
      data: { shopid: options.shopid },
      success: function (re) {
        console.log(re.data)
        that.setData({
          shop: re.data,
         
        });
        
      }
    })
   
   
    this.callCkitPage()
    template.initializeSuccess = function () {
      console.log("initialize success");
    }
    template.onBeforeStamp = function () {
      that.setData({
        tt:"正在识别"
      })
      console.log("onBeforeStamp");
    }
    template.certSuccess = function (result) {
      console.log(result)
      wx.request({
        url: 'https://app.h5m3.com/index/yzsignup/yz',
        data: { token: result.token, shopid: options.shopid, mallcoo_id: common.getCookie(siteCommon.Cookie_Mobile)},
        success: function (re) {
          that.callCkitPage()
          console.log(re.data)
          that.setData({
            tt: re.data.mes
          })
          if(re.data.status==1){
            wx.showToast({
              title: '成功',
              icon: 'success',
              duration: 2000
            })
          } else {
            wx.showToast({
              title: '失败',
              icon: 'none',
              duration: 2000
            })
          }
        }
      })
    
      console.log(result);
    }
    template.certError = function (errorCode, errorMessage) {
   
      console.log("certError: " + errorMessage + "(" + errorCode + ")");
    }
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },
  changeMusic: function (e) {
    if (app.stopmusic() == 1) {
      console.log(111);
      this.setData({
        musicpic: "http://sta.weishangqi.com/up/glyz/v1/btn-musicon.png"
      })
    } else if (app.stopmusic() == 2) {
      console.log(222);
      this.setData({
        musicpic: "http://sta.weishangqi.com/up/glyz/v1/btn-musicoff.png"
      })
    }
  },
  onPopruleOn: function () {
    this.setData({
      hidepoprule: false,
    })
  },
  onPopmyprizeOn: function () {
    this.setData({
      hidepopmypri: false,
    })
  },
  btnclose: function () {
    this.setData({
      hidepoprule: true,
      hidepopmypri: true,
      hidepopinfo: true,
      hidepoptip: true
    })
  },
 


}))