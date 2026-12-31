// views/general/comingsoon.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')

let timer = null
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      errMsg: '',
      isSuccess: false,
      code: '',
      successMsg: '',
      rewardNeedAudit: true,
      downTimes: 5,
      showPage: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      if (!options.from) {
        const code = options.code
        const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/scan/regiFront?code=${code}`
        common.goRoutePage(url, 'reLaunch')
        return
      }
      if (options.code) {
        this.setData({
          code: options.code,
        })
      }

      this._memberReward()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},
    goCardLevel() {
      const url = `${getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/center'}`
      common.goRoutePage(url)
    },
    goDetail() {
      const url = `${getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/Point/List'}`
      common.goRoutePage(url)
    },
    goCoupon() {
      const url = `${getApp().globalData.domain + 'a/coupon/' + getApp().globalData.mallId}`
      common.goRoutePage(url)
    },
    _memberReward() {
      var wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
      const postData = {
        mallID: getApp().globalData.mallId,
        code: this.data.code,
        uuid: wxMNPOpenID,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/taikooli/ChannelCode/MemberReward`, postData, {
        successCallback: res => {
          this.setData({
            isSuccess: true,
            showPage: true,
            rewardNeedAudit: res.d.rewardNeedAudit, //  false 展示按钮
            successMsg: res.d.message,
          })
          if (res.d.rewardNeedAudit) {
            //不展示3个按钮，开始倒计时
            this._cutTime()
          }
        },
        errorCallback: err => {
          // common.showToast(err.e)
          this.setData({
            showPage: true,
            errMsg: err.e,
            isSuccess: false,
          })
          this._cutTime()
        },
      })
    },
    _cutTime() {
      let times = 5
      timer = setInterval(() => {
        console.log('interval')
        if (times == 1) {
          clearInterval(timer)
          common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
          return
        }
        times--
        this.setData({
          downTimes: times,
        })
      }, 1000)
    },
    goHome() {
      if (timer) {
        clearInterval(timer)
      }
      common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      if (timer) {
        clearInterval(timer)
      }
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  }),
)
