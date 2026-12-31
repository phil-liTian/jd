const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      qrCode: '',
      userInfo: null,
      time: null, //倒计时时间
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '', //定时器
      maxTime: 30,
      levelClass: ''
    },
    onLoad: function() {},
    onShow: function() {
      if (this.data.intervalStarted) {
        this.setData({
          intervalStarted: false,
        })
        clearInterval(this.data.setTimeInterval)
      }
      this.getExMallCard()
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      if (this.data.intervalStarted) {
        this.setData({
          intervalStarted: false,
        })
        clearInterval(this.data.setTimeInterval)
      }
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      if (this.data.intervalStarted) {
        this.setData({
          intervalStarted: false,
        })
        clearInterval(this.data.setTimeInterval)
      }
    },
    getExMallCard: function() {
      let _this = this
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      var postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
      }
      common.invokeAPI(
        getApp().globalData.domain + 'api/custom/BFC/GetExMallCard',
        postData,
        {
          successCallback: function(res) {
            wx.hideLoading()
            var recordInfo = res.d
            let reg = /(\d{3})\d{4}(\d{4})/
            if (recordInfo.Mobile) {
              recordInfo.Mobile = recordInfo.Mobile.replace(reg, '$1****$2')
            }

            if (recordInfo.CardLevel == 1){
              _this.setData({
                levelClass: 'levebg1'
              })
            }else if (recordInfo.CardLevel == 2){
              _this.setData({
                levelClass: 'levebg2'
              })
            }else if (recordInfo.CardLevel == 3){
              _this.setData({
                levelClass: 'levebg3'
              })
            }else{
              _this.setData({
                levelClass: 'levebg3'
              })
            }
            var userAvatar = common.getAvatar(recordInfo.Avatar, 130, 130)
            _this.setData({
              userInfo: {
                CardNo: recordInfo.CardNo,
                Avatar: userAvatar,
                Bonus: recordInfo.Bonus || 0,
                Mobile: recordInfo.Mobile,
                CardTitle: recordInfo.CardTitle,
                CardLevel: recordInfo.CardLevel,
                UserName: recordInfo.UserName,
                RefID: recordInfo.RefID,
              },
            })
            // 倒计时
            _this.timeInterval()
          },
          errorCallback: function(res) {
            wx.hideLoading()
            if (res.Code == 320) {
              let pageUrl = this.pageUrl
              common.goAuthPage(encodeURIComponent(pageUrl))
              return false
            }
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1
      )
    },
    /**
     * 开启定时器
     */
    timeInterval: function() {
      var _this = this
      if (_this.data.intervalStarted) {
        return
      }
      var setTimeInterval = setInterval(function() {
        _this.countdown()
      }, 1000)
      _this.setData({
        setTimeInterval: setTimeInterval,
        intervalStarted: true,
      })
    },
    countdown: function() {
      var time = this.data.time == null ? -1 : this.data.time
      //console.log(time, 'time')
      if (time > 1) {
        time--
        this.setData({
          time: time,
        })
      } else {
        time = this.data.maxTime
        this.setData({
          time: time,
          qrCode: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Common/ExQrCode?qr=${this.data.userInfo.CardNo}&ran=${Math.random()}`,
        })
      }
    },
    refresh: function() {
      if (this.data.intervalStarted) {
        this.setData({
          intervalStarted: false,
        })
        clearInterval(this.data.setTimeInterval)
      }
      this.setData({
        time:this.data.maxTime,
        qrCode: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Common/ExQrCode?qr=${this.data.userInfo.CardNo}&ran=${Math.random()}`,
      })
      this.timeInterval()
    },
  })
)
