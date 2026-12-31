const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: getApp().globalData.windowHeight,
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    pointData:{},
    verifyLoading: true,
  },

  consumeVerify: function () {
    let self = this
    common.invokeAPI(`${self.domain}a/p/api/Consume/Verify`, this.data.postData, {
      successCallback: function (res) {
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
          options.redirectUrl = `${decodeURIComponent(options.redirectUrl)}&opsdata=${options._ops_data}`
          fixurl = `${fixurl.substring(0, fixurl.indexOf('?') + 1)}redirectUrl=${encodeURIComponent(options.redirectUrl)}`
          data.JumpUrl = fixurl
        }

        if (state == 3 || state == 4 || state == 7 || state == 8 || state == 9 || state == 10){
          wx.redirectTo({
            url: `/views/user/pointresult/index?state=${state}&id=${res.d.ID}`,
          })
        }else if (state == 1 || state == 2 || state == 5 || state == 6){
          //let jumpUrl = data.JumpUrl;
          self.setData({
            pointData: data,
            verifyLoading: false,
          })
        }else{
          // 异常 State：兜底跳结果页，避免页面空白
          self.setData({ verifyLoading: false })
          wx.redirectTo({
            url: `/views/user/pointresult/index?state=-100&id=${res.d.ID || ''}&errMsg=${encodeURIComponent('领取失败，请稍后重试')}`,
          })
        }
      },
      errorCallback: function (res) {
        self.setData({ verifyLoading: false })
        var msg = res.e ? res.e : (res.errMsg || '领取失败，请稍后重试')
        // 兜底：跳转结果页展示错误，避免页面永久空白
        wx.redirectTo({
          url: `/views/user/pointresult/index?state=-100&id=${(res.d && res.d.ID) || ''}&errMsg=${encodeURIComponent(msg)}`,
        })
      },
    })
  },

  getBonus: function () {
    let self = this
    let postdata = {
      MallID: getApp().globalData.mallId,
      PprID: this.data.pointData.ID,
    }
    wx.showLoading({
      title: '加载中',
      mask: true,
    })
    common.invokeAPI(`${self.domain}a/p/api/Consume/GetBonus`, postdata, {
      successCallback: function (res) {
        wx.hideLoading()
        if(res.m == 1) {
          let state = res.d.State
          wx.redirectTo({
            url: `/views/user/pointresult/index?state=${state}&id=${res.d.ID}`,
          })
        }else if(res.m == 299){
          common.goRoutePage(`${self.domain}a/newPoints/${getApp().globalData.mallId}/newPoints/risk`, 'redirectTo')
        }
        
      }, 
      errorCallback: function (res) {
        wx.hideLoading()
        if(res.m == 299){
          common.goRoutePage(`${self.domain}a/newPoints/${getApp().globalData.mallId}/newPoints/risk`, 'redirectTo')
          return
        }
        // wx.showToast({
        //   icon: 'none',
        //   duration: 2000,
        //   title: res.e ? res.e : res.errMsg
        // });
        let msg = res.e ? res.e : res.errMsg
        wx.redirectTo({
          url: `/views/user/pointresult/index?state=-100&id=${res.d.ID}&errMsg=${msg}`,
        })
      },
    })
  },


  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let postData = {}
    for (var key in options){
      if (key != 'pageUrl'){
        postData[key] = options[key]
      }
    }
    // 优先从 pageUrl（encodeURIComponent 的原始完整 URL）还原 z，
    // 避免经过 goRoutePage 未编码拼接后，base64 中的 +/= 被 query 解析损坏
    if (options.pageUrl) {
      try {
        let rawUrl = decodeURIComponent(options.pageUrl)
        let queryStr = rawUrl.split('?')[1] || ''
        queryStr.split('&').forEach(function (pair) {
          if (!pair) return
          let idx = pair.indexOf('=')
          let k = idx > -1 ? pair.substring(0, idx) : pair
          let v = idx > -1 ? pair.substring(idx + 1) : ''
          if (k === 'z') {
            postData.z = v
          }
        })
      } catch (e) {
        // pageUrl 解析失败时保留 options.z 兜底
      }
    }
    this.setData({
      postData: postData,
      jifen: getApp().globalData.jifen,
    })
    // consumeVerify 移至 autologinCallback：待登录态就绪后再发起，
    // 避免冷启动时 Verify 先于 auth 链发出而失败导致空白。
    // 兜底：auth.js 静默登录在 LoginForThird 业务码非 1 时不会回调 autologinCallback，
    // 超时后仍发起 Verify，避免页面卡在 loading；5s 足以覆盖正常静默登录耗时，不会与正常回调竞态。
    setTimeout(() => {
      if (!this._verifyCalled) {
        this._verifyCalled = true
        this.consumeVerify()
      }
    }, 5000)
  },

  // 静默登录成功后回调（由 auth.js 触发）：登录态就绪后再发起 Verify
  autologinCallback () {
    if (this._verifyCalled) return
    this._verifyCalled = true
    this.consumeVerify()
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