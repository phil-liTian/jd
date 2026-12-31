const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    title: '奖品结果',
    url: '',
    options: {},
    configUrl: [
      {
        name: 'dan',
        url: `${getApp().globalData.domain}a/game/dan?mallId=${getApp().globalData.mallId}&id=`,
        // url: 'http://test.m-t.mallcoo.cn:9000/' + 'a/game/dan?mallId=' + getApp().globalData.mallId + '&id='
        // url: 'http://test.m-t.mallcoo.cn:9000/' + 'a/game/eggTwisting?mallId=' + getApp().globalData.mallId + '&id=' + 1
      },
      {
        name: 'eggTwisting',
        url: `${getApp().globalData.domain}a/game/eggTwisting?mallId=${getApp().globalData.mallId}&id=`,
        // url: 'http://test.m-t.mallcoo.cn:9000/' + 'a/game/dan?mallId=' + getApp().globalData.mallId + '&id='
        // url: 'http://test.m-t.mallcoo.cn:9000/' + 'a/game/eggTwisting?mallId=' + getApp().globalData.mallId + '&id='
      },
    ],
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    wx.setNavigationBarColor({
      frontColor: '#ffffff',
      backgroundColor: '#1F686A',
    })
    // 微信小程序环境中特有的埋点参数传递给H5（地理位置、场景值）
    const trackOpts = encodeURIComponent(JSON.stringify({
      _lo: common.saTrackOpts.location.longitude,
      _la: common.saTrackOpts.location.latitude,
      sc: common.saTrackOpts.visit.scene,
    }))
    const mid = options.mallId
    if (+mid !== getApp().globalData.mallId) {
      getApp().setMallId(mid)
      common.switchMall()
      common.setCookie('selectMallId', mid)
    }
    if (options.gameName) {
      let str = ''
      for (let [k, v] of Object.entries(options)) {
        if (k != 'pageUrl' && k != 'isShare' && k != 'isLogin') {
          str += `${k}=${v}&`
        }
      }
      if (options.helpGameName == 'taskhelp') {
        options.gameName = options.helpGameName
      }
      // 获取appid
      const accountInfo = wx.getAccountInfoSync()
      let url = `${getApp().globalData.domain}a/game/${options.gameName}?${str}isLogin=${common.isLogin() ? 1 : 2}&isShare=${options.isShare}&appid=${accountInfo.miniProgram.appId}&trackOpts=${trackOpts}`
      // let url = `${'http://test.m-t.mallcoo.cn:9000/'}a/game/${options.gameName}?${str}isLogin=${common.isLogin() ? 1 : 2}&isShare=${options.isShare}&appid=${accountInfo.miniProgram.appId}`
      this.setData({
        options,
        url,
      })
    } else {
      this.setData({
        options,
        url: `${getApp().globalData.domain}a/game/play.html?ID=${options.ID}&points=${options.points}&mallId=${getApp().globalData.mallId}&isShare=${options.isShare}&trackOpts=${trackOpts}`,
      })
    }
  },
  bindmessage (options) {

    this.data.options = options
  },
  loadError (error) {
    console.log(error)
  },
  bindload () {

  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    // 设置页面栈
    var pages = getCurrentPages() // 当前页面  

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    var options = this.data.options
    if (this.data.url.includes('play')) {
      // this.setData({
      //   url: this.data.url + '&time=' + new Date().getTime()
      // })
    }
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () { },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () { },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () { },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function (options) {

    let str = `${getApp().globalData.domain}a/lipstickmachine/${getApp().globalData.mallId}/webview/index?`

    if (options.webViewUrl && options.webViewUrl.indexOf('wheel') > 0) {
      str = `${getApp().globalData.domain}a/game?`
    }

    if (options.webViewUrl) {
      str += `${options.webViewUrl.split('?')[1]}&isShare=share`
    }

    let index = this.data.options.detail.data.findIndex(item => {

      return typeof item === 'object'

    })

    this.data.options.detail.data.map((item, index2) => {

      if (options.webViewUrl.indexOf(item.gameName) > -1 && options.webViewUrl.indexOf(`id=${item.id}`) > -1) {
        index = index2
      }

    })

    // 判断是否带有uid
    if (this.data.options.detail.data[index].uid) {
      str += `&uid=${this.data.options.detail.data[index].uid}`
    }

    // 判断是否带有helpGameName
    if (this.data.options.detail.data[index].helpGameName != 'noHelp') {
      str += `&helpGameName=${this.data.options.detail.data[index].helpGameName}`
    }
    return {
      title: this.data.options.detail.data[index].title,
      imageUrl: this.data.options.detail.data[index].photo,
      path: common.getShareUrl(str),
    }

  },
}))
