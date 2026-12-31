const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const api = require('../../../../utils/config/api.js')
var $mid = getApp().globalData.mallId

var $Domain_invite_API = getApp().globalData.domain + 'api/invite/'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      inviteUid: '', //邀请人的UID
      inviteUserData: {}, //邀请人的信息
      isShow: false,
      mallTitle: '',
      isPopShow: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      $mid = getApp().globalData.mallId
      $Domain_invite_API = getApp().globalData.domain + 'api/invite/'
      if (common.isNullOrEmpty(options.uid)) {
        wx.showToast({ icon: 'none', duration: 2000, title: '网络异常,请重试' })
        return
      }
      this.setData({
        inviteUid: options.uid,
      })
    },



    //跳去奖励列表页
    confirmOrder() {
      common.goRoutePage(`${getApp().globalData.domain}a/student/${getApp().globalData.mallId}/invite/reward`)
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      let _this = this
      //邀请人打开发出的邀请链接跳转邀请首页
      if (_this.data.inviteUid == common.getUid()) {
        common.goRoutePage(`${getApp().globalData.domain}a/student/${getApp().globalData.mallId}/invite/index`, 'reLaunch')
        return
      }
      _this.checkIfClearCacheNeeded()
      Promise.all([_this.getInvitedUser(), _this.getMallLogo()])
        .then(result => {
          _this.setData({
            isShow: true,
          })
        })
        .catch(error => {
          if (typeof error == 'undefined') {
            common.showToast('网络异常,请重试')
          } else {
            _this.setData({
              isPopShow: true,
            })
          }
        })
    },

    confirmOrder2() {
      let url = getApp().globalData.homePageUrl
      common.goRoutePage(url, 'reLaunch')
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
    getInvitedUser() {
      let _this = this
      var postData = { MallID: $mid, InvitedUID: _this.data.inviteUid || common.getCookie(siteCommon.Cookie_InviterID) }
      return new Promise(function(resolve, reject) {
        common.invokeAPI($Domain_invite_API + 'invite/GetStudentActivityAndInvitedUser', postData, {
          successCallback: res => {
            var data = res.d
            let avatar = data.Avatar
            if (!common.isNullOrEmpty(avatar)) {
              data.Avatar = common.formatImgUrl(avatar, 130, 130, 1, 80)
            } else {
              data.Avatar = getApp().globalData.defaultImgUrl
            }
            _this.setData({
              inviteUserData: data,
              utype: data?.BusinessConfigId !== 0 ? 2 : 1,
            })

            if (!common.isNullOrEmpty(data.BusinessConfigId)) {
              let qrCodeConfig = {
                businessConfigId: data.BusinessConfigId,
                extend: {
                  codeType: 4,
                  width: 324,
                  height: 324,
                },
              }
              _this.setData({
                qrCodeConfig,
              })
            }
            resolve()
          },
          errorCallback: function(res) {
            reject(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        })
      })
    },

    //点击领取按钮
    recievegift() {
      //只有点击按钮时才记录cookie
      common.setCookie(siteCommon.Cookie_InviterID, this.data.inviteUid)
      var redirect = getApp().globalData.domain + 'a/student/' + $mid + '/auth?uid=' + this.data.inviteUid
      let Url = this.domain + 'a/user/' + getApp().globalData.mallId + '/login?redirectUrl=' + encodeURIComponent(redirect)
      common.goRoutePage(Url, 'redirectTo')
    },

    //得到商场名称
    getMallLogo: function() {
      let _this = this
      return new Promise(function(resolve, reject) {
        common.invokeAPI(
          api.ApiRootUrl_Home + 'Mall/Get',
          {
            ID: getApp().globalData.mallId,
          },
          {
            successCallback: function(res) {
              if (res != null && res.d != null) {
                _this.setData({
                  mallTitle: res.d.Name || '',
                })
              }
              resolve()
            },
            errorCallback: function(res) {
              reject(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            },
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

    // 打开小程序时检查是否超过7天
    checkIfClearCacheNeeded() {
      console.log('----测试缓存----')
      wx.getStorage({
        key: 'Cookie_InviterID',
        success: (res)=> {
          const firstUseDate = new Date(res.data)
          const currentDate = new Date()
          const diffTime = Math.abs(currentDate - firstUseDate)
          const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24))

          if (diffDays > 7) {
            console.log('缓存超过7天了')
            // 超过7天，清除缓存
            this.clearCache()
          }
        },
        fail:()=> {
          console.log('没有记录过缓存')
          // 首次使用，设置当前日期为首次使用日期
          const currentDate = new Date()
          wx.setStorage({
            key: 'Cookie_InviterID',
            data: currentDate.toISOString(),
          })
        },
      })
    },

    // 清除缓存
    clearCache() {
      wx.clearStorage() // 清除所有本地数据
    },
  })
)
