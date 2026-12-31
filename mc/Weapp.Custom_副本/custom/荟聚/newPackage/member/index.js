const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const api = require('../../utils/config/api.js')
import checkSubscribeOrDoubleMember from '../../extra/behaviors/checkSubscribeOrDoubleMember'
import getDataByTemplate from '../../extra/extraUtils/getDataByTemplate2'
const app = getApp()
let timeNum = 3 // 60秒倒计时
let countDownTime = timeNum
let timer // 计时器
Page(
  master.build({
    behaviors: [checkSubscribeOrDoubleMember],
    data: {
      dataList: [],
      backgroundValue: 'transparent',
      showPopup: false,
      showRightsDetail: false,
      showRuleDetail: false,
      btnTxt: '我已阅读3秒',
      hasRead: false,
      isReadPolicy: true,
      isReadRule: false,
      hjRights: [],
      yjRights: [],
      hothjRights: [],
      hotyjRights: [],
      hjRules: '',
      yjRules: '',
      rightsRules: '',
      showmcPop: false,
      iol: false,
      olu: '',
      showErrorPopup: false,
      Telphone: '',
      errMsg: '请稍后再试或联系客服',
      errCode: '',
      showYijiaDetail: false,
    },

    onLoad: function () {
      if(this.options.callbackUrl === undefined) {
        this.options.callbackUrl = ''
      }
      this.getMallExtentionConfig()
      this.getProtoCol()
      this.getMall()
      this.setData({
        origin: this.options.origin,
      })
    },
    getProtoCol () {
      getDataByTemplate('doubleMemberConfig','protocolConfig', []).then(res => {
        this.setData({
          protocolList: res.list,
        })
      })
    },
    onShow () {
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', this.options)
      if (common.isLogin()) {
        this._isMember(this.options.autoOpen === '1')

      }
    },

    onReachBottom: function () {},
    /**
     * 获取商场信息（商场名称、Logo等）
     */
    getMall: function () {
      var that = this
      common.invokeAPI(
        api.LiteAppGetMall,
        {
          ID: app.globalData.mallId,
        },
        {
          successCallback: function (res) {
            console.log('tel', res.d.Telphone)
            that.setData({
              Telphone: res.d.Telphone,
            })
          },
          errorCallback: function (err) {
            console.log(err)
          },
        }
      )
    },
    jumpMini () {
      const {routeType, callbackUrl} = this.options
      const url = `/newPackage/member/index?routeType=${routeType}&callbackUrl=${callbackUrl}`
      let source = 'livat_wuxi'
      const mallId = getApp().globalData.mallId
      if (mallId == 10229) {
        source = 'livat_wuxi'
      } else if (mallId == '10435') {
        source = 'livat_beijing'
      } else if (mallId == '11842') {
        source = 'livat_changsha'
      } else if (mallId == '10553') {
        source = 'livat_wuhan'
      }
      const path = `pages/startIndex/StartIndex?redirectTo=${encodeURIComponent(url)}&source=${source}`
      wx.navigateToMiniProgram({
        appId: 'wx3fa784987d98fde2',
        path,
        success (res) {
          // 打开成功
        },
      })
    },
    contactPhone () {
      const phoneNumber = this.data.Telphone
      wx.makePhoneCall({
        phoneNumber: phoneNumber,
        success: () => {
          this.setData({
            showErrorPopup: false,
          })
        },
      })
    },
    goPage () {
      this.setData({
        showYijiaDetail: true,
      })
    },

    // 获取配置的内容管理分类pid
    getMallExtentionConfig () {
      const postData = {
        MallID: app.globalData.mallId,
        ConfigKey: 'YJHJDoubleAgreement',
      }
      common.invokeAPI(`${app.globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
        successCallback: res => {
          if (res.d && res.d.ConfigValue) {
            console.log('ConfigValue', res)
            const ConfigValue = JSON.parse(res.d.ConfigValue)
            console.log('ConfigValue', ConfigValue)
            const YJMenberRule = ConfigValue.YJMenberRule // 宜家协议
            const HJMenberRule = ConfigValue.HJMenberRule // 荟聚协议
            this._getAgree(YJMenberRule, 'yj')
            this._getAgree(HJMenberRule, 'hj')
            const HJUnion = ConfigValue.HJUnion // 荟聚联名权益
            const YJUnion = ConfigValue.YJUnion // 宜家联名权益
            const HJHot = ConfigValue.HJHot
            const YJHot = ConfigValue.YJHot
            this._getRights(HJUnion, 'hjunion')
            this._getRights(YJUnion, 'yjunion')
            this._getRights(HJHot, 'hjhot')
            this._getRights(YJHot, 'yjhot')
          } else {
            wx.showToast({
              title: '访问异常,请重试',
              icon: 'none',
              duration: 2000,
            })
          }
        },
        errorCallback: err => {
          wx.showToast({
            title: typeof err.e === 'undefined' ? '访问异常,请重试' : err.e,
            icon: 'none',
            duration: 2000,
          })
        },
      })
    },
    _getAgree (id, type) {
      const postData = {
        mallid: getApp().globalData.mallId,
        id,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/content/article/getdetail?_type=3`, postData, {
        successCallback: res => {
          if (type == 'yj') {
            console.log('宜家政策', res)
            const c = res.d.c
            this.setData({
              yjRules: res.d.c,
            })
          } else if (type == 'hj') {
            console.log('荟聚 政策', res)
            this.setData({
              hjRules: res.d.c,
            })
          }
        },
      })
    },
    _isMember (autoOpen) {
      const postData = {
        Mallid: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/yjhj/IsDoubleMember`, postData, {
        successCallback: res => {
          const ismember = res.d
          if (ismember) {
            this.setData({
              showmcPop: true,
            })
          }else if(autoOpen){
            this.setData({
              isReadRule: true,
              isReadPolicy: true,
            })
            this.openMember()
          }
        },
      })
    },
    _getRights (obj, type) {
      const postData = {
        MallID: getApp().globalData.mallId,
        ArticleId: 0,
        CategoryID: obj.CategoryID,
        SubID: obj.SubID,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/CustomMemberRights/GetCustomMemberRightsBySubID`, postData, {
        successCallback: res => {
          const list = res.d

          for (const iterator of list) {
            (iterator.imgUrl = common.formatImgUrl(iterator.LTitleImage, 52, 52, 0, 100, 'png', 1)), (iterator.Title = iterator.Title.split(' '))
          }
          if (type == 'hjunion') {
            this.setData({
              hjRights: list,
            })
          } else if (type == 'yjunion') {
            this.setData({
              yjRights: list,
            })
          } else if (type == 'yjhot') {
            this.setData({
              hotyjRights: list,
            })
          } else if (type == 'hjhot') {
            this.setData({
              hothjRights: list,
            })
          }
        },
      })
    },
    _readPolicy () {
      const isReadPolicy = this.data.isReadPolicy
      this.setData({
        isReadPolicy: !isReadPolicy,
      })
    },
    addEvent () {
      common.saAddEventArg({
        eventarg: this.options.origin,
      })
    },
    openMember () {
      const isReadPolicy = this.data.isReadPolicy
      const isReadRule = this.data.isReadRule
      if (!isReadPolicy || !isReadRule) {
        return
      }
      if(!common.isLogin()) {
        const {domain, mallId} = getApp().globalData
        common.goAuthPage(`${domain}a/custom/${mallId}/member?appName=${this.options.appName || ''}&autoOpen=1&callbackUrl=${this.options.callbackUrl || ''}`,this.options._ops_id || 20041,'')
        return
      }
      const postData = {
        Mallid: getApp().globalData.mallId,
        AppID: getApp().globalData.mallId,
        AppName: decodeURIComponent(this.options.appName || ''),
      }
      if(this.data.isSuccess){
        return
      }
      if (isReadPolicy && isReadRule) {
        wx.showLoading({
          mask: true,
        })
        common.invokeAPI(`${getApp().globalData.domain}api/custom/yjhj/BingYJMemberCard`, postData, {
          successCallback: res => {
            if (res.d) {
              this.data.isSuccess = true
              this.setData({
                showPopup: true,
              }, () => {
                wx.hideLoading()
              })
              this.addEvent()
            }else {
              wx.hideLoading()
            }
          },
          errorCallback: err => {
            wx.hideLoading()
            wx.showToast({
              title: err.e,
              icon: 'none',
              duration: 3000,
            })
            if (err.m == 2001) {
              this.setData({
                errCode: err.m,
                errMsg: '您需要先登录宜家会员小程序后，再完成联名会员注册',
              })
            }
            this.setData({
              showErrorPopup: true,
            })
          },
        })
      } else {
        return
      }
    },
    showRights (e) {
      const rules = e.currentTarget.dataset.rule
      const link = e.currentTarget.dataset.outerlinkurl
      if (link) {
        return
      }
      if (rules) {
        this.setData({
          showRightsDetail: true,
          rightsRules: rules,
        })
      }
    },
    readRule () {
      // const isReadRule = this.data.isReadRule
      // if (isReadRule) {
      //   this.setData({
      //     showRuleDetail: true,
      //     hasRead: true,
      //   })
      //   return
      // }
      this.setData({
        isReadRule: !this.data.isReadRule,
        // showRuleDetail: true,
        // hasRead: true,
        // btnTxt: '我知道了',
      })
      // if (countDownTime == timeNum) {
      //   this.setInterval()
      //   this.setData({
      //     btnTxt: `我已阅读${countDownTime}秒`,
      //   })
      // } else {
      //   return
      // }
    },
    setInterval () {
      const that = this
      timer = setInterval(function () {
        countDownTime--
        if (countDownTime <= 0) {
          clearInterval(timer)
          that.setData({
            btnTxt: '我知道了',
            hasRead: true,
            // showRuleDetail: false,
            isReadRule: true,
          })
          countDownTime = timeNum
        } else {
          that.setData({
            hasRead: false,
            btnTxt: `我已阅读${countDownTime}秒`,
          })
        }
      }, 1000)
    },
    closePopup () {
      this.setData({
        showPopup: false,
        showRightsDetail: false,
        showRuleDetail: false,
        showmcPop: false,
        showErrorPopup: false,
        showYijiaDetail: false,
      })
    },
    _sub () {
      const hasRead = this.data.hasRead
      if (hasRead) {
        this.setData({
          isReadRule: true,
        })
        this.closePopup()
      } else {
        return
      }
    },
    goCenter () {
      this.closePopup()
      if (this.options.routeType === 'back' && !this.options.callbackUrl) {
        wx.navigateBack({
          delta: 1,
        })
        return
      }
      const url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;',this.options.callbackUrl )
      this.gotoPageLink({
        currentTarget: {
          dataset: {
            url: decodeURIComponent(this.options.callbackUrl) || url,
            jumpType: 'reLaunch',
          },
        },
      })
    },

    // 获取荟聚定制数据
    getCustomHJData (cid) {
      wx.showLoading({
        title: '数据加载中',
      })
      common.invokeAPI(
        `${app.globalData.domain}api/content/article/GetList`,
        {
          mallid: app.globalData.mallId,
          cid: cid,
          pi: 1,
          ps: 100,
          showart: 1,
        },
        {
          successCallback: res => {
            let dataList = res.d.l
            dataList.forEach(item => {
              item.photo = common.formatImgUrl(item.p, 336, 230, 1)
            })
            this.setData({
              dataList,
            })
            wx.hideLoading()
          },
          errorCallback: err => {
            wx.hideLoading()
            wx.showToast({
              title: typeof err.e === 'undefined' ? '访问异常,请重试' : err.e,
              icon: 'none',
              duration: 2000,
            })
          },
        }
      )
    },
  })
)
