const common = require('../../../utils/common.js')

//此页面只做第三方小程序跳转
var showError = function(str, callback) {
  wx.showModal({
    title: '提示',
    content: str,
    showCancel: false,
    confirmText: '确认',
    complete: function(res) {
      callback && callback(res)
    },
  })
}

var redirect = function(options) {
  //跳转第三方小程序
  wx.navigateToMiniProgram({
    appId: options.appId,
    path: decodeURIComponent(options.path) || '',
    extraData: decodeURIComponent(options.params) || {},
    fail: function(res) {
      console.log(res)
      showError('跳转小程序失败', function() {
        wx.navigateBack({
          delta: 1,
        })
      })
    },
    success: function() {
      wx.navigateBack({
        delta: 1,
      })
    },
  })
}

var showNavigator = function(page, options) {
  page.setData({
    appId: options.appId, //"wxdce05c1655ba15bd"
    path: options.path || '', //""
    params: options.params || {}, //{}
  })
}

const navigateToMiniProgram = 'navigateToMiniProgram'
const app = getApp()
Page({
  data: {
    appId: '',
    path: '',
    extraData: '',
    envVersion: '',
    topCard: -1,
    centerUrl: app.globalData.domain + '/a/user/' + app.globalData.mallId + '/center',
    wrapStyle: 'padding-top:' + (app.globalData.statusBarHeight + 44) + 'px;',
    isSiconIime:false,//倒计时是否显示
    time:5,//倒计时时间
    intervalStarted: false, //定时器是否开启
    setTimeInterval: "",//定时器
  },
onShow:function(){
      var _this = this
      _this.setData({
        time: 5,
      })
},
  onLoad: function(_options) {
    var _this = this
    if (_options && _options.appId) {
      var options = _options

      showNavigator(this, options) //显示页面按钮
      _this.getMallCardList()

    } else {
      showError('参数不正确', function() {
        wx.navigateBack({})
      })
      return false
    }
  },
  getMallCardList: function() {
    var _this = this
    var n = {
      MallID: app.globalData.mallId,
    }
    common.invokeAPI(app.globalData.domain + 'api/user/User/GetMemberRaidersCard', n, {
      successCallback: function(n) {
        if (n != null && n.d != null) {
          var cid = n.d.MenberCardConfigID

          for (var i in n.d.MemberCardConfigList) {
            var cardid = n.d.MemberCardConfigList[i].ID
            if (cid == cardid) {
              if (i == n.d.MemberCardConfigList.length - 1) {
                //顶级卡
                _this.setData({
                  topCard: 1,
                })
                return
              }
            }
          }
          //其他卡
          _this.setData({
            topCard: 0,
          })
          _this.timeInterval()
        }
      },
      errorCallback: function(res) {},
    })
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
  /**
   * 倒计时
   */
  countdown: function() {
    let _this = this
    let time = _this.data.time
    time--
    if(time <= 0){
      // time = 5
      _this.setData({
        time: time,
        intervalStarted: false,
      })
      clearInterval(_this.data.setTimeInterval)
      common.goRoutePage(_this.data.centerUrl);
    }else{
      this.setData({
        time: time,
      })
    }
  },

})
