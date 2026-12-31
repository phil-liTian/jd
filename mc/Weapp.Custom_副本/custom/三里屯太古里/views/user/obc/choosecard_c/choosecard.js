// views/user/obc/choosecard/choosecard.js
const master = require('../../../../utils/app/master.js')
const api = require('../../../../utils/config/api.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const user_global = require('../../../../utils/userInfo/global.js');
const app = getApp()
const regeneratorRuntime = getApp().globalData.regeneratorRuntime

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      cardNo: '',
      refID: '',
      bindCardField: {},
      thirdCardList: {},
      isShowPWD: false,
      cardSelectedIndex: 0,
      mobile: '',
      settings: '',
      btnName: '提交',
      disabled: 'disabled',
      type: '',
      pageTitle: '开卡',
      selCardNo: '',
      redirectUrl: '',
      t_countdown: null,
      isOPC: 0,
      params: {
        isGoSuccessPage: 1,
        businessSourceID: 0, //业务来源ID
        businessSourceData: null, //业务来源自定义数据
      },
      //微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 201,
          template: null,
        }
      ]
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      var self = this
      let redirectUrl = !!options.redirectUrl ? decodeURIComponent(options.redirectUrl) : ''; // 
      if (common.isNullOrEmpty(redirectUrl) || redirectUrl == 'undefined') {
        redirectUrl = !!options.callbackUrl ? decodeURIComponent(options.callbackUrl) : ''
      }
      var opsdata = common.addParametsForLoginAndOpencard(getCurrentPages(), redirectUrl, options)
      console.log('redirectUrl = ' + redirectUrl)
      self.setData({
        mobile: common.getCookie(siteCommon.Cookie_Mobile),
        type: options._type || 'memberCard',
        redirectUrl: redirectUrl,
        isOPC: options._isOPC || 0,
        params: {
          businessSourceID: opsdata.ops_id || 0,
          businessSourceData: opsdata.ops_data || '',
          isGoSuccessPage: options.isGoSuccessPage == 0 ? 0 : 1,
        },
      })
      if (options._type == 'changecard' || options._type == 'choosecarded') {
        self.setData({
          btnName: '提交',
          pageTitle: '换绑',
          selCardNo: options.cardNo,
        })
        if (options._type == 'choosecarded') {
          self.getStep()
        }
      } else if(options._type?.toLowerCase() == 'bindcard') {
        self.getStep()
      }
      self.checkUserByMobile()
      //self.getCardList();
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    //获取配置，是否有密码页
    getStep: function () {
      var self = this
      if (!!common.isLogin()) {
        common.invokeAPI(api.UserGetUser, { MallID: getApp().globalData.mallId, }, {
          successCallback: function (res) {
            if (!res.d.IsHasPwdUser) {
              common.invokeAPI(
                api.UserGetMallCardSetting,
                {
                  MallID: getApp().globalData.mallId,
                },
                {
                  successCallback: function (res) {
                    let hasPwd = res.d.HaveAppPassword
                    var openCardList
                    if (!!self.data.haveBindCardFieldsList) {
                      openCardList = res.d.BindCardFieldsList
                    } else {
                      openCardList = res.d.RequiredFieldsList
                    }
                    self.setData({
                      bindCardFieldsList: openCardList,
                      isShowPWD: hasPwd,
                      btnName: hasPwd ? '下一步' : '提交',
                    })
                  },
                }
              )
            }
          }
        })
      }
    },

    //根据手机号查该用户是否存在
    checkUserByMobile: function () {
      var self = this
      var mobile = !!common.getCookie(siteCommon.Cookie_Mobile) ? common.getCookie(siteCommon.Cookie_Mobile) : ''
      self.setData({
        mobile: mobile,
      })
      var paramD = {
        MallID: getApp().globalData.mallId,
        Mobile: mobile,
      }
      common.invokeAPI(api.LiteAppCheckUserByMobileForOBC, paramD, {
        successCallback: function (res) {
          console.log(res)
          self.setData({
            haveBindCardFieldsList: res.d.HaveBindCardFieldsList,
          })

          if (self.data.type == 'choosecarded') {
            self.getCardList()
            return
          }

          if (self.data.haveBindCardFieldsList) {
            let { domain, mallId } = getApp().globalData
            var obcUrl = `${domain}a/user/${mallId}/obc?_type=choosecard&_afterThirdCard=1&redirectUrl=${encodeURIComponent(self.data.redirectUrl)}&${self._formatParams()}`
            common.goRoutePage(obcUrl, 'redirectTo')
            return
          }
          self.getCardList()
        },
        errorCallback: function (res) {
          common.showToast(res.e)
        },
      })
    },

    //获取第三方会员卡列表
    getCardList:function () {
      let self = this
      let paramD = {
        MallID: getApp().globalData.mallId,
        Mobile: self.data.mobile,
        BindSearchType: 1,
        UserInfo: common.getCookie(siteCommon.Cookie_User_OBC_BindCard_Settings),
      }
      common.invokeAPI(api.UserGetThirdCardList, paramD, {
        successCallback: async function (res) {
          console.log(res)
          var cardList = res.d.ThirdCardList
          if (res.d.OVList && cardList) {
            self.setData({
              disabled: false,
            })
            var bindCardField = JSON.parse(res.d.OVList)
            var thirdList = []
            for (var card of cardList) {
              card.CardPhoto = common.formatImgUrl(card.CardPhoto, 750, 0, 3)
              thirdList.push(card)
            }
            self.setData({
              bindCardField: bindCardField,
              cardNo: bindCardField[0].CardNo,
              refID: bindCardField[0].RefID,
              thirdCardList: thirdList,
            })
            common.setCookie(siteCommon.Cookie_User_OBC_RefID, bindCardField[0].RefID)
          } else {
            if (self.data.type.toLowerCase() == 'bindcard') {
              let { domain, mallId } = getApp().globalData
              var obcUrl = `${domain}a/user/${mallId}/obc?_afterThirdCard=1&redirectUrl=${encodeURIComponent(self.data.redirectUrl)}&${self._formatParams()}`
              common.goRoutePage(obcUrl, 'redirectTo')
              return
            } else if (self.data.type.toLowerCase() == 'changecard') {
              let { domain, mallId } = getApp().globalData
              var obcUrl = `${domain}a/user/${mallId}/obc?_type=bindcard&_afterThirdCard=1&redirectUrl=${encodeURIComponent(self.data.redirectUrl)}&${self._formatParams()}`
              common.goRoutePage(obcUrl, 'redirectTo')
              return
            } else if (self.data.isOPC == 1) {
              
              let mallcard = await self._gotoOBCsync();
              console.log('------------_gotoOBCsync1-----------------')
              let cardNo = mallcard.CardNo;
              
              console.log(cardNo)
              if (!cardNo) {
                let { domain, mallId } = getApp().globalData
                var obcUrl = `${domain}a/user/${mallId}/obc?_type=bindcard&_isOPC=${self.data.isOPC}&_afterThirdCard=1&redirectUrl=${encodeURIComponent(self.data.redirectUrl)}&${self._formatParams()}`
                common.goRoutePage(obcUrl, 'redirectTo')
                return
              }
            }
            common.showToast('没有找到会员卡，请联系商场客服人员处理~')
            self.setData({
              disabled: 'disabled',
            })
            setTimeout(function () {
              wx.navigateBack({
                delta: 1,
              })
            }, 2000)
          }
        },
        errorCallback: function (res) { },
      })
    },

    _gotoOBCsync: function () {
      return new Promise(function (resolve,reject) {
        common.invokeAPI(api.UserGetMallCardForMember,//MallCardSetting/GetMallCardForMember
          { MallID: getApp().globalData.mallId, }, {
          successCallback: function (res) {
            console.log('------------_gotoOBCsync2-----------------')
            if (!!res.d) {
              resolve(res.d);
            }else{
              reject();
            }
          },
        })
      })
    },

    //选择卡
    bindChooseCard: function (e) {
      let self = this
      self.setData({
        cardSelectedIndex: e.currentTarget.dataset.index,
        selCardNo: e.currentTarget.dataset.cardno,
      })
      common.setCookie(siteCommon.Cookie_User_OBC_RefID, e.currentTarget.dataset.refid)
    },

    //提交
    submit: function () {
      let self = this
      self.setData({
        disabled: 'disabled',
      })
      var settings = '{}'
      if (self.data.cardNo != '') {
        var cardIndex = self.data.cardSelectedIndex
        var cardList = self.data.bindCardField[cardIndex]
        settings = JSON.stringify(cardList)
        self.setData({
          settings: settings,
          refID: cardList.RefID,
        })
        common.setCookie(siteCommon.Cookie_User_OBC_Settings, settings)
        //settings = JSON.stringify(self.data.bindCardField[self.data.cardSelectedIndex]);
      }
      if (!!self.data.isShowPWD) {
        self.setData({
          disabled: false,
        })
        wx.navigateTo({
          url: `/views/user/obc/password/password?${self._formatParams()}`,
        })
        return false
      } else {
        var type = self.data.type.toLocaleLowerCase()
        if (type == 'changecard' || type == 'choosecarded') {
          self.chooseCard()
        } else if (type == 'membercard' || type == 'bindcard') {
          self.openCard()
        }
      }
    },

    //选卡
    chooseCard: function () {
      let self = this

      var url = api.UserChangeCard //user/ChangeCard
      //var jsonUserInfo = self.data.settings;
      var strUserInfo = self.data.settings //JSON.stringify(jsonUserInfo);
      var postData = {
        MallID: getApp().globalData.mallId,
        SNSType: 3,
        mcSetting: strUserInfo,
        RefID: self.data.refID,
        DataSource: 11,
        InvitedUID: common.getCookie(siteCommon.Cookie_InviterID),
      }
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          common.setCookie(siteCommon.Cookie_TokenName, res.d.Token + ',' + res.d.ProjectType)
          common.setCookie(siteCommon.Cookie_UidName, res.d.UID)
          user_global.setStepList(siteCommon.Cookie_User_OBC_Steps, 'chooseCard')
          self.setData({
            disabled: false,
          })
          var redirectUrl = self.data.redirectUrl || getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/center'
          common.goRoutePage(redirectUrl, 'reLaunch')
        },
        errorCallback: function (res) {
          self.setData({
            disabled: false,
          })
          common.showToast(res.e)
        },
      })
    },

    //开卡or绑卡
    openCard: function () {
      let self = this

      var paramD = {
        MallID: getApp().globalData.mallId,
        Mobile: self.data.mobile,
        mcSetting: self.data.settings,
        SNSType: 3,
        RefID: self.data.refID,
        DataSource: 11,
        InvitedUID: common.getCookie(siteCommon.Cookie_InviterID),
        UnionID: common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName),
        BusinessSourceID: self.data.params.businessSourceID,
        BusinessSourceData: self.data.params.businessSourceData,
        OauthID: common.getWxOpenId(),
        MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      }

      common.invokeAPI(api.UserOpenOrBindCard, paramD, {
        successCallback: function (res) {
          common.setCookie(siteCommon.Cookie_TokenName, res.d.Token + ',' + res.d.ProjectType)
          common.setCookie(siteCommon.Cookie_UidName, res.d.UID)
          user_global.setStepList(siteCommon.Cookie_User_OBC_Steps, 'chooseCard')
          self.setData({
            disabled: false,
          })
          // 跳过成功页，直接返回
          if (self.data.params.isGoSuccessPage == 0) {
            common.goRoutePage(self.data.redirectUrl, 'reLaunch')
            return
          }
          common.goRoutePage(getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/success")
          // wx.navigateTo({
          //   url: '/views/user/obc/success/success',
          // })
        },
        errorCallback: function (res) {
          self.setData({
            disabled: false,
          })
          if (res.m == 307) {
            common.showToast('已是本商场会员')
            wx.navigateBack({
              delta: user_global.getStepCount(),
            })
            return false
          }
          common.showToast(res.e)
        },
      })
    },
    _formatParams() {
      const { businessSourceID, businessSourceData, isGoSuccessPage } = this.data.params
      let params = {
        redirectUrl: this.data.redirectUrl,
        isGoSuccessPage,
      }
      if (businessSourceID != 0) {
        params._ops_id = businessSourceID
      }
      if (!common.isNullOrEmpty(businessSourceData)) {
        params._ops_data = decodeURIComponent(businessSourceData)
      }
      return common.objToQueryString(params)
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

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
  })
)
