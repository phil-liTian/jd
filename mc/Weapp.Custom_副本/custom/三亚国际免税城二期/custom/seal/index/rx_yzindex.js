const app = getApp()
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const siteCommon = require('../../../utils/config/site.js')
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    hidepoprule: true,
    hidepopmypri: true,
    hidepopinfo: true,
    hidepoptip: true,
    deadline: 1,
    topimg: "http://sta.weishangqi.com/up/glyz/v1/topimg.png",
    musicpic: "http://sta.weishangqi.com/up/glyz/v1/btn-musicon.png",
    btnmyprize: "http://sta.weishangqi.com/up/glyz/v1/btn-myprize.png",
    btnrule: "http://sta.weishangqi.com/up/glyz/v1/btn-rule.png",
    btnclose: "http://sta.weishangqi.com/up/hqg/dt/v1/popimages/btn-close.png",
    storeimg: "http://sta.weishangqi.com/up/hqg/ge/v1/exmpleImg.png",
    address: "http://sta.weishangqi.com/up/glyz/v1/address.png",
    btngz: "http://sta.weishangqi.com/up/glyz/v1/btn-gz.png",
    geticon: "http://sta.weishangqi.com/up/glyz/v1/icon.png",
    //rule:''
    myprizeWrapStyle:'top:' + (app.globalData.statusBarHeight + 44+15) + 'px;'
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    var that = this;
   
    this.api_GetMallEchossConfig()
    wx.request({
      url: 'https://app.h5m3.com/index/yzsignup/getplayer',
      data: {
        mallcoo_id:common.getCookie(siteCommon.Cookie_Mobile)
      },
      success: function(re) {
        console.log(re.data)
      
      }
    })

  
  },
  onShow: function() {
    var that = this;
    wx.request({
      url: 'https://app.h5m3.com/index/yzsignup/shoplist',
      data: {
        mallcoo_id: common.getCookie(siteCommon.Cookie_Mobile)
      },
      success: function(re) {
        console.log(re.data)
        that.setData({
          shoplist: re.data,
         
        });
        
      }
    })

  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {

  },
  checktask: function() {
    wx.request({
      url: 'https://app.h5m3.com/index/yzsignup/checktask',
      data: {
        mallcoo_id: common.getCookie(siteCommon.Cookie_Mobile)
      },
      success: function(res) {
        wx.showModal({
          title: '提示',
          content: res.data.mes
        })
      }
    })
  },
  signup: function(event) {
    var shopid = event.currentTarget.dataset.id;
    // wx.navigateTo({
    //   url: '../signup/stest?shopid=' + shopid
    // })
    common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/lyh/sealSignUp?shopid=${shopid}`)
  },
  changeMusic: function(e) {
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
  godetail: function() {
    wx.navigateTo({
      url: '../detail/detail',
    })
  },
  onPopruleOn: function() {
    this.setData({
      hidepoprule: false,
    })
  },
  onPopmyprizeOn: function() {
    // this.setData({
    //   hidepopmypri: false,
    // })
    common.goRoutePage(`${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`)
  },
  btnclose: function() {
    this.setData({
      hidepoprule: true,
      hidepopmypri: true,
      hidepopinfo: true,
      hidepoptip: true
    })
  },
  api_GetMallEchossConfig: function() {
    wx.request({
      url: 'https://m.mallcoo.cn/api/echoss/Echoss/EchossConfig/v1/GetMallEchossConfig',
      data: {
        MallID: getApp().globalData.mallId
      },
      success: function(res) {
        console.log("api_GetMallEchossConfig")
        console.log(res.data);
        if(res.data.m==1){
          wx.setStorageSync("rx_EchossConfigLicenseID", res.data.d.LicenseID)

          console.log(wx.getStorageSync("rx_EchossConfigLicenseID"),"LicenseID")
        }
      }
    })
  },

}))