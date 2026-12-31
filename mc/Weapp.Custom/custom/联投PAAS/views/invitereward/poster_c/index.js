const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')
import { getUserAndMallCard2 } from '../../../extra/apis/common.js'
var $mid = getApp().globalData.mallId

var $Domain_custom_WebSite = `${getApp().globalData.domain}a/custom/`
var $Domain_invite_API = `${getApp().globalData.domain}api/invite/`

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
      utype: '', //邀新配置类型
      isPopShow: false,
      isPopShow1: false,
      frienddata:{},//落地页配置
      IsEmployee: null, // 1=员工 2=非员工 0=未知
      isEmployeeLimitShow: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      $mid = getApp().globalData.mallId

      $Domain_custom_WebSite = `${getApp().globalData.domain}a/custom/`
      $Domain_invite_API = `${getApp().globalData.domain}api/invite/`
      if (common.isNullOrEmpty(options.uid)) {
        wx.showToast({ icon: 'none', duration: 2000, title: '网络异常,请重试' })
        return
      }
      this.setData({
        inviteUid: options.uid,
        utype: options?.type,
        itself: options?.ItSelf,
      })
    },

    getUserAndMallCard2 () {
      getUserAndMallCard2({ MallId: getApp().globalData.mallId })
        .then(res => {
          if (res != null && res.d != null) {
            const IsEmployee = res.d.IsEmployee // 1=员工 2=非员工 0=未知
            this.setData({ IsEmployee })
            this.checkEmployeeLimit()
          }
        }).catch(error => {
          console.error(error)
        })
    },

    // 检查员工权限限制
    checkEmployeeLimit () {
      const { IsEmployee, frienddata } = this.data
      // 确保 IsEmployee 已加载（1=员工 2=非员工 0=未知）
      if (IsEmployee === null) return
      // 活动开启员工专享 且 用户不是员工时显示提示
      if (frienddata.IsEmployeeExclusive && IsEmployee !== 1) {
        this.setData({ isEmployeeLimitShow: true })
      }
    },

    // 关闭员工限制弹窗
    closeEmployeeLimitPop () {
      this.setData({ isEmployeeLimitShow: false })
      const pageUrl = getApp().globalData.homePageUrl
      common.goAuthPage(pageUrl)
    },

    //判断企微配置的活动查询是否已加过企微
    isAddedQw () {
      let postData = { MallID: $mid, InvitedUID: this.data.inviteUid || common.getCookie(siteCommon.Cookie_InviterID) }
      common.invokeAPI(`${$Domain_invite_API}invite/WeChatInviteSuccess`, postData, {
        successCallback: res => {
          //如果是企微配置则先去查询该用户是否已经加过企微，没加企微显示企微码，如果已经加过企微，则跳去奖励列表
          if (res.m === 1) {
            console.log('isPopShow', this.data.isPopShow)
            if (this.data.isPopShow) return
            //弹框出现过以后就不用再显示了
            this.setData({
              isPopShow: true,
            })
            common.setCookie(this.data.isPopShow, true)
          }
        },
        errorCallback: res => {
          this.selectComponent('#mcQyCode').init(this.data.qrCodeConfig)
          if (res?.m == 999) {
            this.setData({
              isPopShow1: true,
            })
          }
        },
      })
    },

    //跳去奖励列表页
    confirmOrder () {
      common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/invite/reward`)
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow () {
      let _this = this
      //邀请人打开发出的邀请链接且没打开邀请人本人关注计算名额选项则跳转邀请首页，打开这选项则本人也可以打开发出的邀请卡片
      if (_this.data.inviteUid == common.getUid() && !_this.data.itself) {
        common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/invite/index`, 'reLaunch')
        return
      }
      _this.checkIfClearCacheNeeded()
      Promise.all([_this.getInvitedUser(),_this.getInvitingActivity(), _this.getMallLogo()])
        .then(result => {
          _this.setData({
            isShow: true,
          })
          if (_this.data.utype == 2) {
            _this.selectComponent('#mcQyCode').init(_this.data.qrCodeConfig)
            if (!common.isLogin()) {
              //未登录则跳去登录之后回到当前页
              var redirect =
                `${_this.domain 
                }a/custom/${ 
                  getApp().globalData.mallId 
                }/invite/poster?type=${ 
                  _this.data.utype 
                }&uid=${ 
                  _this.data.inviteUid 
                }&from=singlemessage`
              let Url = `${_this.domain}a/user/${getApp().globalData.mallId}/login?redirectUrl=${encodeURIComponent(redirect)}`
              common.goRoutePage(Url, 'redirectTo')
              return
            } else {
              //必须登录后再调用
              _this.isAddedQw()
            }
          }
        })
        .catch(error => {
          if (typeof error === 'undefined') {
            common.showToast('网络异常,请重试')
          } else {
            _this.setData({
              isPopShow2: true,
            })
          }
        })
      
      //用户已登录，查询用户是否是会员
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.getUserAndMallCard2()
      }
    },

    confirmOrder2 () {
      let url = getApp().globalData.homePageUrl
      common.goRoutePage(url, 'reLaunch')
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},
    getInvitingActivity: function () {
      let _this = this
      var postData = { MallID: $mid }
      common.invokeAPI(`${$Domain_invite_API}Invite/GetInvitingActivityByOnLine`, postData, {
        successCallback: function (res) {
          var data = res.d
          let frienddata = _this.data.frienddata
          //落地页数据
          let result = data?.FriendShareContent || {}
          result.Title = !common.isNullOrEmpty(result.Title) ? result.Title : '给您赠送了一份好礼'
          result.Desc = !common.isNullOrEmpty(result.Desc) ? result.Desc : '立即点击免费领好礼'
          result.bgImg = !common.isNullOrEmpty(result.Poster) ? common.formatImgUrl(result.Poster, 750, 1624, 3, 80, 'jpg') : 'https://i1.mallcoo.cn/sp_mall/7fy1d185-88fe-4074-86a3-760cf37500b6.png'
          // 添加 IsEmployeeExclusive 字段到 frienddata
          result.IsEmployeeExclusive = data.IsEmployeeExclusive
          _this.setData({
            frienddata: result,
          }, () => {
            // 活动数据加载完成后检查员工权限
            _this.checkEmployeeLimit()
          })
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
          setTimeout(function () {
            wx.navigateBack({
              delta: 1,
            })
          }, 1500)
        },
      })
    },
    getUserAndMallCard: function () {
      let _this = this
      var postData = { MallID: $mid }
      common.invokeAPI(`${$Domain_invite_API}invite/GetUserAndMallCard`, postData, {
        successCallback: function (res) {
          var data = res.d
          let frienddata = _this.data.frienddata
          if(!common.isNullOrEmpty(data.CardNo)){
            frienddata.isMember = true
            frienddata.Desc = common.isNullOrEmpty(frienddata.Desc) ? '立即邀新得奖励' : frienddata.Desc
          }else{
            frienddata.isMember = false
          }

          frienddata.isMember = !common.isNullOrEmpty(data.CardNo) ? true : false
          _this.setData({
            frienddata,
          })
        },
        errorCallback: function (res) {
          console.log('GetUserAndMallCard----获取用户信息失败')
        },
      })
    },
    getInvitedUser () {
      let _this = this
      var postData = { MallID: $mid, InvitedUID: _this.data.inviteUid || common.getCookie(siteCommon.Cookie_InviterID) }
      return new Promise(function (resolve, reject) {
        common.invokeAPI(`${$Domain_invite_API}invite/GetActivityAndInvitedUser`, postData, {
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
            console.log('----', _this.data.utype)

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
          errorCallback: function (res) {
            reject(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
          },
        })
      })
    },

    //点击领取按钮
    recievegift () {
      //只有点击按钮时才记录cookie
      common.setCookie(siteCommon.Cookie_InviterID, this.data.inviteUid)
      var redirect = `${getApp().globalData.domain}a/custom/${$mid}/invite/index?type=${this.data.utype}&uid=${this.data.inviteUid}`
      let Url = `${this.domain}a/user/${getApp().globalData.mallId}/login?redirectUrl=${encodeURIComponent(redirect)}`
      common.goRoutePage(Url, 'redirectTo')
    },

    //得到商场名称
    getMallLogo: function () {
      let _this = this
      return new Promise(function (resolve, reject) {
        common.invokeAPI(
          `${api.ApiRootUrl_Home}Mall/Get`,
          {
            ID: getApp().globalData.mallId,
          },
          {
            successCallback: function (res) {
              if (res != null && res.d != null) {
                _this.setData({
                  mallTitle: res.d.Name || '',
                })
              }
              resolve()
            },
            errorCallback: function (res) {
              reject(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
            },
          }
        )
      })
    },
    previewImage: function (e) {
      var current = e.target.dataset.src
      wx.previewImage({
        current: current,
        urls: [current],
      })
    },

    // 打开小程序时检查是否超过7天
    checkIfClearCacheNeeded () {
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
    clearCache () {
      wx.clearStorage() // 清除所有本地数据
    },
  })
)
