const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      graphicVCodeType: 0, // 图形验证码类型 0: 自研、 1: 京东
      verifySlideTokenCRequest: {}, // 京东滑块验证码验证所需参数
      finishVeriyGraphicVCode: false, // 是否完成校验
      isGraphicVcode: false, // 是否开启图形验证码
      graphicVcode: '', // 图形验证码输入值
      // graphicVcodeImg: '', // 图形验证码图片
      // graphicVcodeKeyword: '', // 图形验证码原始值
      mobile: null,
      mobileVcode: null,
      redirectUrl: '',
      selAreaCode: '86',
      internationalMobile: null,
      isShowGetMobile: false,
      gmishidden: false,
      isCouponBindMobile: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      var type = options._type || ''
      var redirectUrl = options.redirectUrl || `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`
      this.setData({
        type: type,
        redirectUrl: redirectUrl,
        gmishidden: options.gmishidden,
        isCouponBindMobile: options.isCouponBindMobile,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.setData({
        gmishidden: this.data.gmishidden,
      })
    },

    /**
     * 小程序自动获取手机号
     */
    getPhoneNumber: function() {
      const paramD = this.selectComponent('#mc_getMobile_component').data.getPhoneNumberParamD
      if (!!paramD) {
        var strParamD = JSON.stringify(paramD)
        if (strParamD.length > 2) {
          //小程序授权绑定
          this.bindMobile({ ...paramD, type: 'outh' })
        }
      }
    },

    checkForm: function() {
      const {
        selAreaCode,
        mobile,
        graphicVcode,
        mobileVcode,
        graphicVCodeType,
        graphicVcodeKeyword,
        verifySlideTokenCRequest,
        isGraphicVcode,
      } = this.selectComponent('#mc_getMobile_component').data
      const internationalMobile = common.getInternationalMobile(selAreaCode, mobile)

      this.setData({
        internationalMobile,
        mobile,
        graphicVcode,
        mobileVcode,
        selAreaCode,
        graphicVCodeType,
        graphicVcodeKeyword,
        verifySlideTokenCRequest,
        isGraphicVcode,
      })

      this.bindMobile()
    },

    getVerifyGraphicParams: function() {
      // 如果开启了图形验证码
      let extraParams = {}
      if (this.data.isGraphicVcode) {
        if (this.data.graphicVCodeType === 0) {
          // 自研
          extraParams = {
            GraphicVCodeType: this.data.graphicVCodeType,
            GraphicType: 2,
            Keyword: this.datagraphicVcodeKeyword,
            GraphicVCode: this.data.graphicVcode,
          }
        } else if (this.data.graphicVCodeType === 1) {
          // 京东
          extraParams = {
            GraphicVCodeType: this.data.graphicVCodeType,
            VerifySlideTokenCRequest: this.data.verifySlideTokenCRequest,
          }
        }
      }
      return extraParams
    },

    bindMobile: async function(param = {}) {
      var self = this
      let url = ''
      var snsType = 3 //对于service，这个参数无用
      common.getcode(function(authcode) {
        let postData = {}

        if (param.type === 'outh') {
          url = `${getApp().globalData.domain}api/user/user/BindMobileV2`
          postData = {
            AuthCode: authcode,
            SNSType: snsType,
            MallID: getApp().globalData.mallId,
            MiniAppID: param.AppID || '',
            Code: param.Code,
            EncryptedData: param.EncryptedData || '',
            Iv: param.Iv || '',
          }
        } else {
          const extraParams = self.getVerifyGraphicParams()
          url = `${getApp().globalData.domain}api/user/user/CheckAndBindMobileV2`
          postData = {
            Mobile: self.data.internationalMobile,
            MallID: getApp().globalData.mallId,
            SNSType: snsType, //平台类型
            SMSType: 5, //短信验证码类型
            VCode: self.data.mobileVcode,
            Scene: 1,
            AuthCode: authcode,
            InternationalMobileCode: self.data.new_InternationalMobileCode,
            ...extraParams,
          }
        }
        common.invokeAPI(url, postData, {
          successCallback: function(res) {
            if (res.d.IsBindSucess) {
              if (common.isNullOrEmpty(self.data.mobile) && !common.isNullOrEmpty(res?.d?.Mobile)) {
                self.setData({
                  mobile: res.d.Mobile,
                  internationalMobile: common.getInternationalMobile(self.data.selAreaCode, res.d.Mobile),
                })
              }
              common.setCookie(siteCommon.Cookie_Mobile, self.data.internationalMobile || '')
              if (self.data.isCouponBindMobile) {
                //券绑定手机号成功后刷新券页面
                if (getCurrentPages().length > 1) {
                  let pages = getCurrentPages()[getCurrentPages().length - 2]
                  if (pages.closeBindMobile) {
                    pages.closeBindMobile()
                  } else {
                    let BindComponents = pages.selectAllComponents('#mcquan').length > 0 ? pages.selectAllComponents('#mcquan')[0] : null
                    let BindComponents1 = pages.selectAllComponents('#mcquant').length > 0 ? pages.selectAllComponents('#mcquant')[0] : null
                    if (BindComponents && BindComponents.closeBindMobile) {
                      BindComponents.closeBindMobile()
                    }
                    if (BindComponents1 && BindComponents1.closeBindMobile) {
                      BindComponents1.closeBindMobile()
                    }
                  }
                  wx.navigateBack({
                    delta: 1,
                  })
                }
              } else {
                if (self.data.type == 'identity') {
                  let obcUrl =
                    getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/login?redirectUrl=' + encodeURIComponent(self.data.redirectUrl)
                  common.goRoutePage(obcUrl, 'redirectTo')
                } else if (self.data.type == 'obc') {
                  let obcUrl =
                    getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(self.data.redirectUrl)
                  common.goRoutePage(obcUrl, 'redirectTo')
                } else {
                  common.goRoutePage(decodeURIComponent(self.data.redirectUrl), 'redirectTo')
                }
              }
            } else {
              common.showToast(res.e)
            }
          },
          errorCallback: function(res) {
            if (!self.data.mobile && !common.isNullOrEmpty(res?.d?.Mobile)) {
              self.setData({
                mobile: res.d.Mobile,
                internationalMobile: common.getInternationalMobile(self.data.selAreaCode, res.d.Mobile),
              })
            }
            if (res.d.IsBindSucess) {
              common.setCookie(siteCommon.Cookie_Mobile, self.data.internationalMobile || '')
              if (self.data.isCouponBindMobile) {
                if (getCurrentPages().length > 1) {
                  let pages = getCurrentPages()[getCurrentPages().length - 2]
                  pages.closeBindMobile()
                  wx.navigateBack({
                    delta: 1,
                  })
                }
              } else {
                if (self.data.type == 'identity') {
                  let obcUrl =
                    getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/login?redirectUrl=' + encodeURIComponent(self.data.redirectUrl)
                  common.goRoutePage(obcUrl, 'redirectTo')
                } else if (self.data.type == 'obc') {
                  let obcUrl =
                    getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(self.data.redirectUrl)
                  common.goRoutePage(obcUrl, 'redirectTo')
                } else {
                  common.goRoutePage(decodeURIComponent(self.data.redirectUrl), 'redirectTo')
                }
              }
            }
            common.showToast(res.e)
          },
        })
      })
    },
  })
)
