var util = require('../../utils/util.js')
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      headTitle: '缴费说明',
      payDesc: '',
      //埋点信息
      _st_data: {
        _cp: 'home/index',
        _tit: '缴费说明',
      },
      shareData: {
        ShareTitle: '缴费说明',
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      if (!this.options.parkType) {
        this.options.parkType = 0
      }
      this.setData({
        mallID: getApp().globalData.mallId,
        pid: parseInt(options.pid || 0),
        parkType: +this.options.parkType,
      })
      //测试用
      const curHandle = this
      if (false && curHandle.data.env) {
        common.setCookie(curHandle.data.mFwsName, '', curHandle.data.mFwsExp)
      }
      this.getOrder()
    },
    getOrder() {
      const postData = {
        mallID: getApp().globalData.mallId,
        uuid: common.getLigthUID(),
        parkID: this.data.pid,
        parkType: this.options.parkType,
      }
      const api = getApp().globalData.domain + 'api/taikooli/Park/ParkInfo'
      common.invokeAPI(api, postData, {
        successCallback: res => {
          const data = res.d
          this.setData({
            payDesc: data.remark,
          })
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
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
    // gotoBack(e) {
    //   wx.navigateBack({
    //     delta: 1
    //   })
    //   return;
    // }
  }),
)
