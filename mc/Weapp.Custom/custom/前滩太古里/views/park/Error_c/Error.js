var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      headTitle: '错误信息',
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
      parkType: 0,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        parkType: options.parkType,
      })
      const curHandle = this
      curHandle.setData({
        mallID: getApp().globalData.mallId,
        msg: decodeURIComponent(options.msg || ''),
        pid: parseInt(options.pid || curHandle.data.pidD),
      })
      this.getTel()
    },
    getTel() {
      const postData = {
        mallID: this.data.mallID,
        parkType: this.options.parkType,
        parkID: this.data.pid,
      }
      const api = getApp().globalData.domain + 'api/taikooli/Park/ParkInfo'
      common.invokeAPI(api, postData, {
        successCallback: res => {
          const data = res.d
          this.setData({
            phone: data.contractTel,
          })
        },
        errorCallback: err => {},
      })
    },
    showPhoneBox(e) {
      this.setData({
        isShowPhone: true,
      })
    },
    closePhoneBox(e) {
      this.setData({
        isShowPhone: false,
      })
    },
    gotoPage_Park(e) {
      let url = e.currentTarget.dataset.url,
        routetype = e.currentTarget.dataset.routetype
      util.newGoToPage(url, routetype)
      return
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl
      return {
        path: `${shareUrl.includes('?') ? shareUrl + '&' : shareUrl + '?'}parkType=${this.options.parkType}`,
      }
    },
    onShareTimeline: function() {
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
  }),
)
