var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const app = getApp()
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    headTitle: '停车缴费',
    msg: '',
    isShowPhone: false,
    phone: '',
    //埋点信息
    _st_data: {
      _cp: 'Error/Error',
      _tit: '错误信息',
    },
    shareData: {
      ShareTitle: '错误信息',
    },
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    const curHandle = this
    curHandle.setData({
      mallID: getApp().globalData.mallId,
      msg: decodeURIComponent(options.msg || ''),
      pid: parseInt(options.pid || curHandle.data.pidD),
    })
    this.getTel()
  },
  getTel () {
    const curHandle = this
    let postData = {
      MallID: curHandle.data.mallID,
      ParkID: curHandle.data.pid,
    }
    util.invokeAPI_Util(util.apiPrefix('/Park/GetParkTel'), postData).then(res => {
      if (res != null && res.d != null && res.d.Tel != null && res.d.Tel != '') {
        curHandle.setData({
          phone: res.d.Tel,
        })
      }
    })
  },
  showPhoneBox (e) {
    this.setData({
      isShowPhone: true,
    })
  },
  closePhoneBox (e) {
    this.setData({
      isShowPhone: false,
    })
  },
  gotoPage_Park (e) {
    let url = e.currentTarget.dataset.url, routetype = e.currentTarget.dataset.routetype
    util.newGoToPage(url, routetype)
    return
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

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {
    let shareUrl = this.shareUrl
    return {
      path: shareUrl,
    }
  },
  onShareTimeline: function () {
    return {
      title: this.data.shareData.ShareTitle,
    }
  },
}))
