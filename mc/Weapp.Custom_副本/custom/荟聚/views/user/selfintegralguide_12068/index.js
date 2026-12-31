const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
     pageData:'',//页面数据
     pageLoading: true,
     pageTitle: ''
  },

  getdata:function(){
    let self = this;
    self.setData({
      pageLoading: true
    })
    common.invokeAPI(api.ApiRootUrl_User + "User/GetSelfIntegralGuide", { MallID: getApp().globalData.mallId }, {
      successCallback: function (res) {
        var pageData = '';
        if (res.m == 1) {
          pageData = res.d.BonusGuide == null ? '' : res.d.BonusGuide;
          
        } else {
          pageData = res.e;
        }
        self.setData({
          pageData:pageData,
          pageLoading: false
        })
        
      }
    })
   
  },

  getBonusRules() {
    let self = this;
    self.setData({
      pageLoading: true
    })
    common.invokeAPI(
      getApp().globalData.domain + 'api/photobonus/Ticket/GetBonusRuleContent',
      {
        mallId: getApp().globalData.mallId
      },
      {
        successCallback(res) {
          if(res.d?.data) {
            self.setData({
              pageData: res.d.data,
              pageLoading: false
            })
          }
        },
        errorCallback(res) {
          self.setData({
            pageData: '',
            pageLoading: false
          })
        },
      }
    )
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    const isMiniMall = [12068,12170,12481].includes(getApp().globalData.mallId)
    const jifen = isMiniMall ? '审核' : getApp().globalData.jifen
    this.setData({
      jifen,
    })
    this.setData({ 
      ocrType: options.ocr, 
      pageTitle: options.ocr == '2' ? (jifen + '规则') : ('自助'+jifen+'指南')
    })
    if(!options.ocr) {
      this.getdata()
    }else if(options.ocr == '2') {
      this.getBonusRules()
    }
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

}))