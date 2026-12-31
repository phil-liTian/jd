const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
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
      pageIndex: 1,
      pageSize: 10,
      over: false,
      hasLoadingText: false,
      hasNoDataText: false,
      loading: false,
      loadText: '',
      list: [],
      miniQrcode: '',
      isShow: false,
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      subscribeMessageConfig: [
        {
          msgkey: 900, // key值根据msg.js中的来
          template: null,
        },
      ],
      btnType: 0,
      posterdata: {}, //海报分享数据
      beginShare: false,
      IsEmployee: null, // 1=员工 2=非员工 0=未知
      isEmployeeLimitShow: false,
    },
    async AuthApply () {
      const AuthApplyId = await this.requestSubscribeMessageByMsgkey(900)
      const ActivityID = this.data.inviteData.ID
      let postData = {
        ActivityID,
        AuthApplyId,
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/invite/invite/AuthApply`, postData, {
        successCallback: function (res) {
          console.log('订阅兑换通知成功')
        },
        errorCallback: function (res) {
          console.log('订阅兑换通知失败')
        },
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      $mid = getApp().globalData.mallId

      $Domain_invite_API = `${getApp().globalData.domain}api/invite/`
      this.getInvitedHistory()
      this.getInvitingActivity()
      this.getUserAndMallCard2()
      this.setData({
        btnType: options.btntype,
      })
    },

    /**
     * 获取数据
     */
    getInvitedHistory () {
      let loading = this.data.loading
      let pageIndex = this.data.pageIndex
      let pageSize = this.data.pageSize
      let over = this.data.over
      let hasNoDataText = this.data.hasNoDataText
      let hasLoadingText = this.data.hasLoadingText
      let loadText = this.data.loadText
      if (over || loading) {
        return
      }
      this.data.loading = true

      var requestData = {
        MallID: $mid,
        UID: common.getUid(),
        pageIndex: pageIndex,
        pageSize: pageSize,
      }
      common.invokeAPI(`${$Domain_invite_API}Invite/GetInvitedHistory`, requestData, {
        successCallback: res => {
          let data = res.d

          var str = ''
          // 最后一页
          if (data.List != null) {
            var _count = data.InviteCount
            var _normalIndex = 0
            var _rewardCount = 0
            //是否有奖励
            if (data.List.length > data.InviteCount) {
              //处理头部数据
              for (var _i = 0; _i < data.List.length; _i++) {
                if (data.List[_i].RewardStatus != 1) {
                  _normalIndex = _i
                  var isfull = false
                  if (data.RewardCount >= data.LimitCount) {
                    isfull = true
                  }
                  for (var _j = _i; _j >= 0; _j--) {
                    if (isfull) {
                      data.List[_j].InviteIndex = 0
                    } else {
                      data.List[_j].InviteIndex = data.InviteCount - 1 - _j
                    }
                  }
                  break
                }
              }
              for (var _i = _normalIndex; _i < data.List.length; _i++) {
                data.List[_i].InviteIndex = _count
                _count--
                if (_count === 0) {
                  _count = data.InviteCount
                }
              }
            } else {
              for (var _i = 0; _i < data.List.length; _i++) {
                data.List[_i].InviteIndex = data.List.length - _i
              }
            }
            console.log(data)
            if (data.List.length < pageSize) {
              over = true
              if (pageIndex == 1 && data.List.length == 0) {
                hasNoDataText = true
              } else {
                hasLoadingText = true
                loadText = '以上为全部'
              }
            } else {
              hasLoadingText = true
              loadText = '正在加载中...'
            }
          } else {
            hasNoDataText = true
            over = true
          }

          var list = this.data.list.concat(data.List)
          pageIndex += 1
          loading = false

          this.setData(
            {
              list,
              hasLoadingText,
              hasNoDataText,
              loadText,
              over,
              pageIndex,
            },
            () => {
              setTimeout(() => {
                this.data.loading = loading
              }, 50)
            }
          )
        },
        errorCallback: function () {
          wx.showToast({ icon: 'none', duration: 2000, title: res.e ? res.e : res.errMsg })
        },
      })
    },
    /**
     * 下拉加载更多
     */
    loadMore: function () {
      // if (this.data.loading) return
      this.getInvitedHistory()
    },
    getInvitingActivity: function () {
      let _this = this
      return new Promise(function (resolve, reject) {
        var postData = { MallID: getApp().globalData.mallId }
        common.invokeAPI(`${getApp().globalData.domain}api/invite/Invite/GetInvitingActivity`, postData, {
          successCallback: function (res) {
            var data = res.d
            let miniurl1 = `/${getApp().globalData.mallId}/ivt/pst?uid=${common.getUid()}&id=${data.ID}`
            let miniurl2 =
              `/${getApp().globalData.mallId}/ivt/pst?uid=${common.getUid()}&ItSelf=${data.ItSelf}&type=${data.ActivityType}&id=${data.ID}`
            _this.setData({
              inviteData: data,
              isShow: true,
              posterdata: {
                titType: data.ActivityType == 2 ? 10 : 8,
                Name: data.ShareContent.Title,
                goodsImg: common.formatImgUrl(data.ShareContent.Poster, 710, 340, 1, 80, 'jpg'),
                miniQrcode:
                  `${api.ApiRootUrl_LiteApp 
                  }WxMiniAppCode/GetWxaShortCodeV2?appId=${ 
                    getApp().globalData.appId 
                  }&path=${ 
                    encodeURIComponent(data.ActivityType == 2 ? miniurl2 : miniurl1) 
                  }&mallId=${ 
                    getApp().globalData.mallId}`, //分享链接地址
                title: data.ShareContent.Title,
                path: common.getShareUrl(
                  `${getApp().globalData.domain 
                  }a/custom/${ 
                    getApp().globalData.mallId 
                  }/invite/poster?id=${ 
                    data.ID 
                  }&uid=${ 
                    common.getUid() 
                  }&ItSelf=${ 
                    data.ItSelf 
                  }&type=${ 
                    data.ActivityType}`
                ),
                imageUrl: common.formatImgUrl(data.ShareContent.Poster, 300, 300, 3, 80, 'jpg'),
                bImg: 'https://i1.mallcoo.cn/sp_mall/7c10zceb-8f0c-483c-a669-251a251f7294.png', //爆款图标
              },
            })
            resolve()
          },
          errorCallback: function (res) {
            reject()
          },
        })
      })
    },
    getUserAndMallCard2 () {
      getUserAndMallCard2({ MallId: getApp().globalData.mallId })
        .then(res => {
          if (res != null && res.d != null) {
            const IsEmployee = res.d.IsEmployee // 1=员工 2=非员工 0=未知
            this.setData({ IsEmployee })
          }
        }).catch(error => {
          console.error(error)
        })
    },
    // 检查员工权限限制
    checkEmployeeLimit () {
      const { IsEmployee, inviteData } = this.data
      // 确保 IsEmployee 已加载（1=员工 2=非员工 0=未知）
      if (IsEmployee === null) return false
      // 活动开启员工专享 且 用户不是员工时显示提示
      if (inviteData.IsEmployeeExclusive && IsEmployee !== 1) {
        this.setData({ isEmployeeLimitShow: true })
        return true // 需要阻止操作
      }
      return false // 不需要阻止操作
    },
    // 关闭员工限制弹窗
    closeEmployeeLimitPop () {
      this.setData({ isEmployeeLimitShow: false })
      const pageUrl = getApp().globalData.homePageUrl
      common.goRoutePage(pageUrl, 'reLaunch')
    },
    //分享
    sharepop () {
      var _this = this
      _this.AuthApply()
      // 检查员工权限限制
      if (_this.checkEmployeeLimit()) {
        return // 不是员工且活动开启员工专享，阻止分享
      }
      if (this.data.inviteData) {
        this.setData({
          beginShare: true,
        })
      } else {
        Promise.all([_this.getInvitingActivity()])
          .then(result => {
            _this.setData({
              beginShare: true,
            })
          })
          .catch(error => {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: '邀请失败',
            })
          })
      }
    },
    //关闭分享弹框
    closepal () {
      this.setData({
        beginShare: false,
      })
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function (res) {
      let _this = this
      var inviteData = _this.data.inviteData
      console.log(
        common.getShareUrl(
          `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/invite/poster?id=${inviteData.ID}&uid=${common.getUid()}`
        )
      )
      //console.log(common.formatImgUrl(inviteData.UserShareContent.Poster, 300, 300, 3, 100, '_raw'))
      if (!_this.data.isShow) {
        return
      }
      if (this.data.beginShare) {
        this.setData({
          beginShare: false,
        })
      }
      return {
        title: inviteData.UserShareContent.Title,
        path: common.getShareUrl(
          `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/invite/poster?id=${inviteData.ID}&uid=${common.getUid()}`
        ),
        imageUrl: common.formatImgUrl(inviteData.UserShareContent.Poster, 500, 400, 3, 100, 'jpg'),
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.inviteData.UserShareContent.Title,
      }
    },
  })
)
