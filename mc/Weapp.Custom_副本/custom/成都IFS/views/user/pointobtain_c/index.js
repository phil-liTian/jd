const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight,
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      pointData: {},
    },

    consumeVerify: function() {
      let self = this
      common.invokeAPI(self.domain + 'a/p/api/Consume/Verify', this.data.postData, {
        successCallback: function(res) {
          let data = res.d
          let state = data.State
          var fixurl = data.JumpUrl
          if (!common.isNullOrEmpty(fixurl)) {
            if (fixurl.indexOf('callbackUrl') > -1) {
              fixurl = fixurl.replace('callbackUrl', 'redirectUrl')
            }
            var options = {}
            var parametsArr = []
            if (fixurl.indexOf('?') > 0) {
              parametsArr = fixurl.substring(fixurl.indexOf('?') + 1).split('&')
              if (parametsArr.length > 0) {
                for (var i in parametsArr) {
                  options[parametsArr[i].split('=')[0]] = parametsArr[i].split('=')[1]
                }
              }
            }
            options.redirectUrl = decodeURIComponent(options.redirectUrl) + '&opsdata=' + options._ops_data
            fixurl = fixurl.substring(0, fixurl.indexOf('?') + 1) + 'redirectUrl=' + encodeURIComponent(options.redirectUrl)
            data.JumpUrl = fixurl
          }

          if (state == 3 || state == 4 || state == 5 || state == 6 || state == 7 || state == 8 || state == 9 || state == 10) {
            let point = common.isNullOrEmpty(data.Points) ? '' : data.Points
            let hasRecord = state == 5 || state == 6 ? 1 : 0
            common.goRoutePage(
              self.domain +
                'a/user/' +
                getApp().globalData.mallId +
                '/pointresult?state=' +
                state +
                '&id=' +
                res.d.ID +
                '&point=' +
                point +
                '&hasRecord=' +
                hasRecord,
            )
          } else {
            //let jumpUrl = data.JumpUrl;
            self.setData({
              pointData: data,
            })
          }
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
          // wx.redirectTo({
          //   url: "/views/user/pointresult_c/index?state=-100&id=" + res.d.ID + "&errMsg=" + res.e ? res.e : res.errMsg
          // })
        },
      })
    },

    getBonus: function() {
      let self = this
      let postdata = {
        MallID: getApp().globalData.mallId,
        PprID: this.data.pointData.ID,
      }
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      common.invokeAPI(self.domain + 'a/p/api/Consume/GetBonus', postdata, {
        successCallback: function(res) {
          wx.hideLoading()
          let state = res.d.State
          let point = res.d.Points
          if (common.isNullOrEmpty(point)) {
            point = res.d.Point
          }
          if (common.isNullOrEmpty(point)) {
            point = self.data.pointData.Points
          }
          if (common.isNullOrEmpty(point)) {
            point = ''
          }
          common.goRoutePage(
            self.domain +
              'a/user/' +
              getApp().globalData.mallId +
              '/pointresult?state=' +
              state +
              '&id=' +
              res.d.ID +
              '&point=' +
              point,
          )
        },
        errorCallback: function(res) {
          wx.hideLoading()
          // wx.showToast({
          //   icon: 'none',
          //   duration: 2000,
          //   title: res.e ? res.e : res.errMsg
          // });
          let msg = res.e ? res.e : res.errMsg
          // wx.redirectTo({
          //   url: '/views/user/pointresult_c/index?state=-100&id=' + res.d.ID + '&errMsg=' + msg,
          // })
          common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + '/pointresult?state=-100&id=' + res.d.ID + '&errMsg=' + msg)
        },
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let postData = {}
      for (var key in options) {
        if (key != 'pageUrl') {
          postData[key] = options[key]
        }
      }
      this.setData({
        postData: postData,
        jifen: getApp().globalData.jifen,
      })
      this.consumeVerify()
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
  }),
)
