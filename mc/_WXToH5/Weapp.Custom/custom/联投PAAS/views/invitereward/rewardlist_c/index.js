const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import { getUserAndMallCard2 } from '../../../extra/apis/common.js'
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      index: '',
      typeIndex: '',
      pageIndex: 1,
      pageSize: 10,
      over: false,
      hasLoadingText: false,
      hasNoDataText: false,
      loadText: '',
      inviteData: null,
      list: [],
      miniQrcode: '',
      isShow: false,
      subscribeMessageConfig: [
        {
          msgkey: 900, // key值根据msg.js中的来
          template: null,
        },
      ],
      isShowHover: false,
      typeName: '按奖励类型',
      btnType: 0,
      posterdata: {}, //海报分享数据
      beginShare: false,
      IsEmployee: null, // 1=员工 2=非员工 0=未知
      isEmployeeLimitShow: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      let _this = this
      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function (res) {
          _this.setData({
            windowHeight: res.windowHeight,
          })
        },
      })
      this.setData({
        jifen: getApp().globalData.jifen,
        btnType: options.btntype,
      })
      this.getRewardRecord(true)
      this.getInvitingActivity()
      this.getUserAndMallCard2()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},
    _click: function (e) {
      let index = e.currentTarget.dataset.index
      let type = e.currentTarget.dataset.type
      if (index == this.data.index) {
        return
      }
      if (index == '') {
        this.setData({
          isShowHover: false,
        })
      }
      this.setData({
        index: index,
        typeName: type,
        isShowHover: false,
      })
      if (this.data.typeIndex == '1') {
        this.getBeInviteRewardRecord(true)
      } else {
        this.getRewardRecord(true)
      }
    },
    _clickShowHover: function (e) {
      let index = e.currentTarget.dataset.index
      this.setData({
        isShowHover: !this.data.isShowHover,
      })
    },
    _selectclick: function (e) {
      let index = e.currentTarget.dataset.index
      if (index == this.data.typeIndex) {
        return
      }
      //console.log(index, 'index')
      this.setData({
        typeIndex: index,
        index: '',
        isShowHover: false,
        typeName: '按奖励类型',
      })
      if (index == '1') {
        this.getBeInviteRewardRecord(true)
      } else {
        this.getRewardRecord(true)
      }
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},
    gotoDetail: function (e) {
      let type = e.currentTarget.dataset.type
      let itemID = e.currentTarget.dataset.itemid
      if (type == 1) {
        //积分
        var url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/point/list`
        common.goRoutePage(url)
      } else if (type == 2) {
        //抽奖机会
        let url = e.currentTarget.dataset.url
        let surl = `${getApp().globalData.domain}a/lottery/${getApp().globalData.mallId}/?biid=${itemID}&_needLogin=1`
        //url接口返回为空时跳转拼接的地址
        let gotourl = !common.isNullOrEmpty(url) ? url : surl
        common.goRoutePage(gotourl)
      } else if (type == 3) {
        //券
        var url = `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`
        common.goRoutePage(url)
      } else if (type == 4) {
        //团购
        var url = `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/index`
        common.goRoutePage(url)
      } else if (type == 5) {
        //满赠
        var url = `${getApp().globalData.domain}a/incentive/${getApp().globalData.mallId}/IncentiveInfo/detail?ibrID=${itemID}`
        common.goRoutePage(url)
      }
    },
    //被邀请奖励
    getBeInviteRewardRecord: function (first) {
      var _this = this
      if (first) {
        _this.setData({
          pageIndex: 1,
          list: [],
          isOver: false,
        })
      }
      if (_this.data.isOver) {
        return
      }
      let postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
        pageIndex: _this.data.pageIndex,
        pageSize: _this.data.pageSize,
        Type: _this.data.index,
      }
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      var over = false,
        tips = ''
      common.invokeAPI(`${getApp().globalData.domain}api/invite/Invite/GetBeInviteRewardRecord`, postData, {
        successCallback: function (res) {
          console.log(res)
          var result = res.d //
          if (result != null && result.length > 0) {
            if (result.length < _this.data.pageSize) {
              over = true
              tips = '以上为全部'
            } else {
              tips = '正在加载中...'
            }
            for (var i = 0; i < result.length; i++) {
              result[i].RewardTime = common.isNullOrEmpty(result[i].RewardTime) ? '' : common.dateFormat(result[i].RewardTime, 'yyyy.MM.dd HH:mm')
              result[i].usefulLife =
                common.isNullOrEmpty(result[i].EnableTime) || common.isNullOrEmpty(result[i].ExpiredTime)
                  ? ''
                  : `${common.dateFormat(result[i].EnableTime, 'yyyy.MM.dd')}-${common.dateFormat(result[i].ExpiredTime, 'yyyy.MM.dd')}`
              if (result[i].Type == 1) {
                result[i].Name = `获得${result[i].RewardBonus}${getApp().globalData.jifen}`
                result[i].imgURl = 'https://i1.mallcoo.cn/sp_mall//62h80acb-9619-40c4-88f8-27c9ee2bcf20.png'
              } else if (result[i].Type == 2) {
                result[i].imgURl = 'https://i1.mallcoo.cn/sp_mall//61he0e75-bf69-4788-89bd-bcb22e7bad16.png'
              } else if (result[i].Type == 3) {
                result[i].imgURl = 'https://i1.mallcoo.cn/sp_mall//67h1028d-0307-442b-8a3d-c0e42f2e5935.png'
              } else if (result[i].Type == 4) {
                result[i].imgURl = 'https://i1.mallcoo.cn/sp_mall/7bo7ob40-0958-4ac1-9931-5a3f6f1c17ba.png'
              } else if (result[i].Type == 5) {
                result[i].imgURl = 'https://i1.mallcoo.cn/sp_mall/7bo6o4bc-787f-4f26-a9d4-45f1b20ea747.png'
              }
            }

            var list = _this.data.list.concat(result)
            var pageIndex = ++_this.data.pageIndex

            _this.setData({
              list: list,
              pageIndex: pageIndex,
              isOver: over,
              hasLoadingText: true,
              loadText: tips,
              hasNoDataText: false,
            })
          } else {
            _this.setData({
              isOver: true,
              hasLoadingText: _this.data.pageIndex == 1 ? false : true,
              loadText: '以上为全部',
              hasNoDataText: _this.data.pageIndex == 1 ? true : false,
            })
          }
          wx.hideLoading()
        },
        errorCallback: function (res) {
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/7cwa15ef-bed1-400e-aef5-6ce8f7fce7a9.png',
            title: '加载超时',
          })
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },
    //邀请奖励
    getRewardRecord: function (first) {
      var _this = this
      if (first) {
        _this.setData({
          pageIndex: 1,
          list: [],
          isOver: false,
        })
      }
      console.log(_this.data.isOver, '_this.data.isOver')
      if (_this.data.isOver) {
        return
      }
      let postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
        pageIndex: _this.data.pageIndex,
        pageSize: _this.data.pageSize,
        Type: _this.data.index,
      }
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      var over = false,
        tips = ''
      common.invokeAPI(`${getApp().globalData.domain}api/invite/Invite/GetRewardRecord`, postData, {
        successCallback: function (res) {
          console.log(res)
          var result = res.d //
          if (result != null && result.length > 0) {
            if (result.length < _this.data.pageSize) {
              over = true
              tips = '以上为全部'
            } else {
              tips = '正在加载中...'
            }
            for (var i = 0; i < result.length; i++) {
              result[i].RewardTime = common.isNullOrEmpty(result[i].RewardTime) ? '' : common.dateFormat(result[i].RewardTime, 'yyyy.MM.dd HH:mm')
              result[i].usefulLife =
                common.isNullOrEmpty(result[i].EnableTime) || common.isNullOrEmpty(result[i].ExpiredTime)
                  ? ''
                  : `${common.dateFormat(result[i].EnableTime, 'yyyy.MM.dd')}-${common.dateFormat(result[i].ExpiredTime, 'yyyy.MM.dd')}`
              if (result[i].Type == 1) {
                result[i].Name = `获得${result[i].RewardBonus}${getApp().globalData.jifen}`
                result[i].imgURl = 'https://i1.mallcoo.cn/sp_mall//62h80acb-9619-40c4-88f8-27c9ee2bcf20.png'
              } else if (result[i].Type == 2) {
                result[i].imgURl = 'https://i1.mallcoo.cn/sp_mall//61he0e75-bf69-4788-89bd-bcb22e7bad16.png'
              } else if (result[i].Type == 3) {
                result[i].imgURl = 'https://i1.mallcoo.cn/sp_mall//67h1028d-0307-442b-8a3d-c0e42f2e5935.png'
              } else if (result[i].Type == 4) {
                result[i].imgURl = 'https://i1.mallcoo.cn/sp_mall/7bo7ob40-0958-4ac1-9931-5a3f6f1c17ba.png'
              } else if (result[i].Type == 5) {
                result[i].imgURl = 'https://i1.mallcoo.cn/sp_mall/7bo6o4bc-787f-4f26-a9d4-45f1b20ea747.png'
              }
            }

            var list = _this.data.list.concat(result)
            var pageIndex = ++_this.data.pageIndex

            _this.setData({
              list: list,
              pageIndex: pageIndex,
              isOver: over,
              hasLoadingText: true,
              loadText: tips,
              hasNoDataText: false,
            })
          } else {
            _this.setData({
              isOver: true,
              hasLoadingText: _this.data.pageIndex == 1 ? false : true,
              loadText: '以上为全部',
              hasNoDataText: _this.data.pageIndex == 1 ? true : false,
            })
          }
          wx.hideLoading()
        },
        errorCallback: function (res) {
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/7cwa15ef-bed1-400e-aef5-6ce8f7fce7a9.png',
            title: '加载超时',
          })
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },
    loadMore () {
      console.log(33)
      console.log(this.data.isOver, '_this.data.isOver')
      if (this.data.typeIndex == '1') {
        this.getBeInviteRewardRecord(false)
      } else {
        this.getRewardRecord(false)
      }
    },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      this.loadMore()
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
            let path1 =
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
            let path2 = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/invite/poster?id=${data.ID}&uid=${common.getUid()}`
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
                path: common.getShareUrl(data.ActivityType == 2 ? path2 : path1),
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
    //分享
    sharepop () {
      var _this = this
      // 检查员工权限限制（需要在数据加载完成后再检查）
      if (_this.data.IsEmployee === null || !_this.data.inviteData) {
        // 如果员工状态或活动数据未加载，先等待加载完成
        Promise.all([_this.getInvitingActivity(), _this.getUserAndMallCard2()])
          .then(() => {
            _this.AuthApply()
            if (_this.checkEmployeeLimit()) {
              return
            }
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
      } else {
        _this.AuthApply()
        if (_this.checkEmployeeLimit()) {
          return // 不是员工且活动开启员工专享，阻止分享
        }
        this.setData({
          beginShare: true,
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
          `${getApp().globalData.domain 
          }a/custom/${ 
            getApp().globalData.mallId 
          }/invite/poster?id=${ 
            inviteData.ID 
          }&uid=${ 
            common.getUid() 
          }&ItSelf=${ 
            inviteData.ItSelf 
          }&type=${ 
            inviteData.ActivityType}`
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
      let path1 = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/invite/poster?id=${inviteData.ID}&uid=${common.getUid()}`
      let path2 =
        `${getApp().globalData.domain 
        }a/custom/${ 
          getApp().globalData.mallId 
        }/invite/poster?id=${ 
          inviteData.ID 
        }&uid=${ 
          common.getUid() 
        }&ItSelf=${ 
          inviteData.ItSelf 
        }&type=${ 
          inviteData.ActivityType}`
      return {
        title: inviteData.UserShareContent.Title,
        path: common.getShareUrl(inviteData.ActivityType == 2 ? path2 : path1),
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
