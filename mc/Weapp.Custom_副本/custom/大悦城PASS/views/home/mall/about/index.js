const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const siteCommon = require('../../../../utils/config/site.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      pageData: '', //页面数据
      currentVersion: '0.0.0',
      paymemberurl: '', //
      isshowpament: false,
      payname: '付费会员开通协议',
      tapData: [],
      tapTrackPanelData: [],
      isdialogShow: false, //删除弹框显示隐藏
      second: 10, //倒计时秒数
      isShowSecond: true,
      isUserAccountLogout: false,
      userAgreementList: [],
    },

    getdata: function() {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_Home + 'Mall/Get',
        {
          ID: getApp().globalData.mallId,
        },
        {
          successCallback: function(res) {
            var pageData = ''
            if (res != null && res.d != null) {
              res.d.Logo = common.formatImgUrl(res.d.Logo, 230, 230)
              res.d.dataurl = self.domain + '/a/home/' + getApp().globalData.mallId + '/Feedback/List'
              pageData = res.d
            }
            self.setData({
              pageData: pageData,
            })
          },
        }
      )
    },

    getMallConfig: function() {
      var that = this
      common.invokeAPI(
        api.ApiRootUrl_User + 'MallCardSetting/GetMallCardSettingAndMallConfig',
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function(res) {
            if (res.m == 1) {
              that.setData({
                isUserAccountLogout: res.d.IsUserAccountLogout,
              })
            }
          },
        }
      )
    },

    getAgreement: function() {
      common.invokeAPI(
        `${api.ApiRootUrl_User}Agreement/GetNewUserAgreementConfig`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
              if (!res.d.IsOpenUserAgreement) return
              if (res.d.UserAgreement) {
                let userAgreementList = []
                const Type = res.d.Type
                const {
                  ID,
                  AgreementShowType,
                  AgreementName,
                  PrivacyAgreementName,
                  AgreementDiyContent,
                } = res.d.UserAgreement
                if (AgreementShowType === 0) {
                  userAgreementList = [
                    {
                      ID,
                      AgreementName,
                      Type: 'agre',
                      HasLink: true,
                      IsShow: !!AgreementName,
                      Config: {
                        Title: AgreementName,
                        ID,
                        Type,
                        AgreementShowType,
                      },
                    },
                    {
                      ID,
                      AgreementName: PrivacyAgreementName,
                      Type: 'private',
                      HasLink: true,
                      IsShow: !!PrivacyAgreementName,
                      Config: {
                        Title: PrivacyAgreementName,
                        ID,
                        Type,
                        AgreementShowType,
                      },
                    },
                  ]
                } else if (AgreementShowType === 1) {
                  userAgreementList = [
                    {
                      ID,
                      AgreementName: AgreementDiyContent,
                      Type: 'agre',
                      HasLink: false,
                      IsShow: !!AgreementDiyContent,
                      Config: '',
                    },
                  ]
                } else if (AgreementShowType === 2) {
                  if (res.d.CustomUserAgreementList?.length) {
                    userAgreementList = res.d.CustomUserAgreementList.map(item => {
                      return {
                        ID: item.ID,
                        AgreementName: item.AgreementName,
                        Type: 'agre',
                        HasLink: true,
                        IsShow: !!item.AgreementName && item.IsAgreementContent,
                        Config: {
                          Title: item.AgreementName,
                          ID: item.ID,
                          Type,
                          AgreementShowType,
                        },
                      }
                    })
                  }
                }
                this.setData({
                  userAgreementList: userAgreementList.filter(item => item.IsShow),
                })
              }
            }
          },
        }
      )
    },

    getpaymemberdata: function() {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_LiteApp + 'MemberPro/MemberProCheck',
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function(res) {
            if (res != null && res.d != null && res.d.ShowAgreement) {
              self.setData({
                isshowpament: true,
              })
              if (!common.isNullOrEmpty(res.d.Name)) {
                self.setData({
                  payname: res.d.Name + '开通协议',
                })
              }
              self.setData({})
            }
          },
        }
      )
    },
    showAgreement: function(e) {
      const { type, config, disabled } = e.currentTarget.dataset
      if (disabled) return
      wx.navigateTo({
        url: `/views/identity/agreement/agreement?type=${type}&config=${encodeURIComponent(JSON.stringify(config))}`,
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let self = this
      this.getMallConfig()
      this.getdata()
      this.getpaymemberdata()
      this.getAgreement()
      this.setData({
        jifen: getApp().globalData.jifen,
        currentVersion: getApp().globalData.currentVersion,
        paymemberurl: self.domain + `v/general/customeagreement?mid=${getApp().globalData.mallId}&agreementType=payviporder`,
      })
    },
    deletap: function() {
      let self = this
      let isShowSecond = this.data.isShowSecond
      this.setData({
        isdialogShow: true,
        isShowSecond: true,
        second: 10,
      })
      //if (isShowSecond) {
      var setTimeInterval = setInterval(function() {
        self.countDown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
      //}
    },

    countDown: function() {
      let second = this.data.second
      if (second > 0) {
        second--
        this.setData({
          second: second,
        })
      } else {
        this.setData({
          isShowSecond: false,
        })
        clearInterval(this.data.setTimeInterval)
      }
    },

    confirmcancel: function() {
      this.setData({
        isdialogShow: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    confirmdele: function() {
      let isShowSecond = this.data.isShowSecond
      if (!isShowSecond) {
        let self = this
        var requestData = {
          UserID: common.getUid(),
          OpenID: getApp().globalData.appId,
          MiniOpenID: common.getWxOpenId(),
          MallID: getApp().globalData.mallId,
        }
        common.invokeAPI(api.ApiRootUrl_LiteApp + 'User/WxMinLoginOff', requestData, {
          successCallback: function(res) {
            if (res.m == 1) {
              common.removeCookie(siteCommon.Cookie_TokenName)
              common.removeCookie(siteCommon.Cookie_UidName)
              common.removeCookie(siteCommon.Cookie_WxOpenIDName) //清除所有的wxopenid
              common.removeCookie(siteCommon.Cookie_Mobile)
              common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
              // common.removeCookie(siteCommon.Cookie_MiniProgramOpenIDName);
              common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
              common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + '/center', 'reLaunch')
            }
          },
          errorCallback: function(res) {
            console.log('errorCallback = ' + JSON.stringify(res))
            common.showToast(res.e)
          },
        })
      }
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
    onHide: function() {
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    // /**
    //  * 用户点击右上角分享
    //  */
    // onShareAppMessage: function () {

    // }
    showTips: function() {
      this.data.tapData.push(new Date())
      if (this.data.tapData.length >= 10) {
        this.data.tapData.splice(0, this.data.tapData.length - 10)
        //计算第一条数据的时间
        if (new Date() - this.data.tapData[0] < 10000) {
          const common = require('../../../../utils/common.js')
          var errors = common.getErrors()
          var content = errors.join('\n----------------------------\n')
          wx.showModal({
            title: '本次运行总异常数量：' + errors.length,
            content: content,
          })
        }
      }
    },

    // 打开埋点数据信息面板
    handleOpenTrackPanel() {
      if (this.data.tapTrackPanelData.length && new Date() - this.data.tapTrackPanelData[0] > 3000) {
        // 3S内
        this.data.tapTrackPanelData = []
      }
      this.data.tapTrackPanelData.push(new Date())
      if (this.data.tapTrackPanelData.length === 6) {
        this.setData({
          ['globalTplData.trackPanel.visible']: true,
        })
        wx.showToast({
          title: '已开启页面埋点提醒',
          icon: 'none',
        })
        this.data.tapTrackPanelData = []
      }
    },
  })
)
