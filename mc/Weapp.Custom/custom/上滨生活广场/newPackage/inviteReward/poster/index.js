const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')
var $mid = getApp().globalData.mallId
var $Domain_custom_API = getApp().globalData.domain + 'api/custom/'
var $Domain_custom_WebSite = getApp().globalData.domain + 'a/custom/'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      inviteUid: '', //邀请人的UID
      inviteFrom: '', //邀请来源
      inViteAid: '', //邀请的活动ID
      inviteUserData: {}, //邀请人的信息
      isShow: false,
      url: '', //二维码链接
      mallTitle:'',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      $mid = getApp().globalData.mallId
      $Domain_custom_API = getApp().globalData.domain + 'api/custom/'
      $Domain_custom_WebSite = getApp().globalData.domain + 'a/custom/'
      if (common.isNullOrEmpty(options.uid) || common.isNullOrEmpty(options.id) || common.isNullOrEmpty(options.from)) {
        wx.showToast({ icon: 'none', duration: 2000, title: '网络异常,请重试' })
        return
      }
      this.setData({
        inviteUid: options.uid,
        inviteFrom: options.from,
        inViteAid: options.id,
      })
      let _this=this
      Promise.all([this.getInvitedUser(), this.getMallLogo()]).then((result) => {
        _this.setData({
          isShow:true
        })
      }).catch((error) => {
        common.showToast(typeof error == 'undefined' ? '网络异常,请重试' : error)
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
    getInvitedUser: function() {
      let _this = this
      var postData = { MallID: $mid, InvitedUID: _this.data.inviteUid }
      return new Promise(function(resolve, reject){
        common.invokeAPI($Domain_custom_API + 'xytgh/GetInvitedUser', postData, {
          successCallback: function(res) {
            var data = res.d
            var url = getApp().globalData.domain + 'a/custom/' + $mid+"/SBSHGC/index"
            let avatar = data.Avatar
            if (!common.isNullOrEmpty(avatar)) {
              data.Avatar = common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw')
            } else {
              data.Avatar = getApp().globalData.defaultImgUrl
            }
            _this.setData({
              inviteUserData: data,
              url: url,
            })
            common.setCookie(siteCommon.Cookie_InviterID, _this.data.inviteUid)
            resolve()
          },
          errorCallback: function(res) {
            reject(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        })
      })
    },
     //得到商场名称
     getMallLogo: function() {
      let _this = this
      return new Promise(function(resolve, reject) {
        common.invokeAPI(
          getApp().globalData.domain + 'api/home/Mall/Get',
          {
            ID: getApp().globalData.mallId,
          },
          {
            successCallback: function(res) {
              var pageData = ''
              if (res != null && res.d != null && res.d.Logo) {
                _this.setData({
                  mallTitle: res.d.Name,
                })
              }
              resolve()
            },
            errorCallback:function(res){
              reject(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            }
          }
        )
      })
    },
    previewImage: function(e) {
      var current = e.target.dataset.src
      wx.previewImage({
        current: current,
        urls: [current],
      })
    },
  })
)
