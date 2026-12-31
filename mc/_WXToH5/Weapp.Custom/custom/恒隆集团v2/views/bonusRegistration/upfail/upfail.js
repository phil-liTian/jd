const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')
var $mid = getApp().globalData.mallId
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      inviteUid: '', // 邀请人的UID
      inviteFrom: '', // 邀请来源
      inViteAid: '', // 邀请的活动ID
      inviteUserData: {}, // 邀请人的信息
      isShow: false,
      isNetwork: false,
      url: '', // 二维码链接
      fnCode: '',
      pageUrl: '',
      title: '',
      successInfo: '',
      isSuccess: false,
      PointRecordUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/PointWaitReview`,
      CenterUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`,
      HomeUrl: `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`,// 改为返回首页
      ParkUrl: `${getApp().globalData.domain}a/parking/${getApp().globalData.mallId}`,// 停车缴费 车场首页
      isShowPop: false,
      switchMallName: '',
      switchMallId: ''
    },

    // 获取恒隆线下会员信息
    getMemberProfile: function () {
      let self = this
      var cookieMobile = common.getCookie(siteCommon.Cookie_Mobile)

      if (common.isNullOrEmpty(cookieMobile) || !common.isLogin()) {
        self.gotoLogin()
        return false
      }

      if (self.data.isNetwork) {
        return false
      }

      self.setData({
        isNetwork: true,
      })
      wx.showLoading({
        title: '加载中',
      })
      let postData = {
        MallID: getApp().globalData.mallId,
        CheckMemberKey: cookieMobile,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/HL/GetMemberProfileV2`, postData, {
        successCallback: function (res) {
          if (res.d != null && res.d.MemberProfile != null) {

            let mallid = getApp().globalData.mallId
            if (
              mallid == 10126 || 
              mallid == 10127 || 
              mallid == 10232 || 
              mallid == 10008 ||
              mallid == 10208 ||
              mallid == 10209 ||
              mallid == 10086 ||
              mallid == 10132 ||
              mallid == 10243 ||
              mallid == 10205 ||
              mallid == 10207 ||
              mallid == 10211 ||
              mallid == 11053 ||
              mallid == 10131 ||
              mallid == 10087 ||
              mallid == 11092 ||
              mallid == 10206 ||
              mallid == 10210 ||
              mallid == 10202 ||
              mallid == 10204 ||
              mallid == 11407 ||
              mallid == 11408) {
              if (res.d.MemberProfile && res.d.MemberProfile.TierCode == '000000000') {
                common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(getApp().globalData.homePageUrl)}`, 'reLaunch')
                return
              }
              if (res.d && res.d.MemberProfile && (!res.d.mallcard||res.d.mallcard.ID==0)) {// 第三方有会员信息，MallCoo没有会员信息
                common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/changecard?redirectUrl=${encodeURIComponent(getApp().globalData.homePageUrl)}`, 'reLaunch')
                return
              }
            }
            switch (res.d.MemberType) {
              case 1:// 会员
                self.selfCreateTransaction('100000000')
                break
              case 2:// 准会员
                self.selfCreateTransaction('100000001')
                break
              case 3:// 潜客

                self.setData({
                  isNetwork: false,
                })
                var url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/Membership?c_fn=${encodeURIComponent(self.data.pageUrl)}`
                common.goRoutePage(url)
                break
              default:

                self.setData({
                  isNetwork: false,
                })

                var url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/Membership?c_fn=${encodeURIComponent(self.data.pageUrl)}`
                common.goRoutePage(url)
                // ui_ctrl.mcConfirm("选择是否登记恒隆会", "提示", function () {
                //    common.goRoutePage($SiteDomain + $mid + '/HL/Membership?c_fn=' + encodeURIComponent(location.href));
                // }, "确定", function () { self.selfCreateTransaction(100000002); }, "取消");
                break
            }

          } else {
            self.setData({
              isNetwork: false,
            })
          }
        },
        errorCallback: function (err) {
          self.setData({
            isNetwork: false,
          })
          if (err.m == 320 || err.m == 403) {
            self.gotoLogin()
            return false
          }
          if (err.m == 10050001) {
            let mallid = getApp().globalData.mallId
            if (
              mallid == 10126 ||
              mallid == 10127 ||
              mallid == 10232 ||
              mallid == 10008 ||
              mallid == 10208 ||
              mallid == 10209 ||
              mallid == 10086 ||
              mallid == 10132 ||
              mallid == 10243 ||
              mallid == 10205 ||
              mallid == 10207 ||
              mallid == 10211 ||
              mallid == 11053 ||
              mallid == 10131 ||
              mallid == 10087 ||
              mallid == 11092 ||
              mallid == 10206 ||
              mallid == 10210 ||
              mallid == 10202 ||
              mallid == 10204 ||
              mallid == 11407 ||
              mallid == 11408) {

                if (err.d.mallcard.SyncState == 0 || err.d.mallcard.SyncState == 3) {
                  common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(getApp().globalData.homePageUrl)}`, 'reLaunch')
                }else{
                  common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
                }

                return false
            } else {
              // 未查到相关数据
              var url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/Membership?c_fn=${encodeURIComponent(self.data.pageUrl)}`
              common.goRoutePage(url)
              // ui_ctrl.mcConfirm("选择是否登记恒隆会", "提示", function () {
              //    common.goRoutePage($SiteDomain + $mid + '/HL/Membership?c_fn=' + encodeURIComponent(location.href));
              // }, "确定", function () { self.selfCreateTransaction(100000002); }, "取消");
              return false
            }
          }

          self.setData({
            isShow: true,
          })
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: err.e ? err.e : err.errMsg,
          })

        },
        // tokenInvalid:function(){
        //   console.log('getMemberProfile----tokenInvalid获取用户信息失败')
        // }
      })
    },

    selfCreateTransaction: function (tUsage) {
      var self = this
      var fn = self.data.fnCode
      var cookieMobile = common.getCookie(siteCommon.Cookie_Mobile)

      var postData = {
        mid: getApp().globalData.mallId,
        MobileNumber: cookieMobile,
        QRCodeContent: fn,
        TransactionUsage: tUsage,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/HL/GetBonus`, postData, {
        successCallback: function (res) {
          if (res.d != null) {
            self.setData({
              isSuccess: true,
              successInfo: res.d.ReturnMessage,
              title: '扫码上传成功',
            })
          }

          self.setData({
            isShow: true,
            isNetwork: false,
          })
          wx.hideLoading()
        },
        errorCallback: function (res) {
          self.setData({
            isNetwork: false,
          })

          if (res.m == 320) {
            self.gotoLogin()
            return false
          }
          self.setData({
            isSuccess: false,
            successInfo: res.e,
            title: '扫码上传不成功',
            isShow: true,
          })
          wx.hideLoading()
        },

      })

    },

    // 去登陆
    gotoLogin: function () {
      let url = this.pageUrl
      common.goAuthPage(url, '', '', "redirectTo")
    },
    switchMall: function () {
      let self = this
      getApp().setMallId(self.data.switchMallId)
      common.switchMall()
      common.setCookie('selectMallId', self.data.switchMallId)
      this.gotoLogin()
    },
    closepop: function () {
      this.setData({
        isShowPop: false,
      })
    },
    
    getMallInfo (mallId) {
      let self = this
      common.invokeAPI(
        api.LiteAppGetMall,
        {
          ID: mallId,
        },
        {
          successCallback: function (res) {
            if (res.m == 1) {
              self.setData({
                switchMallName: res.d.Name,
                switchMallId: mallId,
                isShowPop: true
              })
            }
          },
        }
      )
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      if (options) {
        const mallId = options.mallId
        if(getApp().globalData.mallId != mallId) {
          this.getMallInfo(mallId)
          return
        }
        

        var fn = options.fn
        if (common.isNullOrEmpty(fn)) {
          common.showToast('无效二维码')
        } else {
          var pageUrl = decodeURIComponent(options.pageUrl)
          this.setData({
            fnCode: decodeURIComponent(fn),
            pageUrl: pageUrl,
          })
        }
      } else {
        common.showToast('无效二维码')
      }

      if (getApp().globalData.mallId == 10209 || getApp().globalData.mallId == 10208) {
        this.setData({
          CenterUrl: `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`,
        })
      }
      this.getMemberProfile()

    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () { },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

  })
)
