// views/identity/index/index.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')

Page({
  /**
   * 页面的初始数据
   */
  data: {
    mid: '',
    cid: '',
    url: '',
    NeedStatistic: true,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      mid: options.mid ? options.mid : '',
      cid: options.cid ? options.cid : '',
      NeedStatistic: options.NeedStatistic ? options.NeedStatistic : true,
    })
    this.getLinkDeal()
  },
 
  //获取跳转链接
  getLinkDeal() {
    let self = this;
    let apiurl = getApp().globalData.domain + 'api/home/PQR/PQRLinkDeal'
    let postData = {
      LocationID: this.data.cid,
      MallID: this.data.mid,
      MiniProgramOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      NeedStatistic: this.data.NeedStatistic,
    }
    common.invokeAPI(apiurl, postData, {
      successCallback: function (res) {
        let url = res.d.Url
        self.setData({
          url
        })
        let type = res.d.Type
        if(type == 1) {
          common.goRoutePage(url, 'redirectTo')
        } else {
          if(url.substr(0, 4) == 'http' || url.substr(0, 2) == '//') {
            common.goRoutePage(url, 'redirectTo')
            return
          }
          if(url.substr(0) != '/') {
            url = '/' + url
          }
          wx.redirectTo({
            url: url,
          })
        }
        
      },
      errorCallback: function (err) {
        common.showToast(err.e)
      }
    })
  },
  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {},

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {},

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () { },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () { },
})
