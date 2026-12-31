// components/mc-bindmobile/mc-bindmobile.js
import common from '../../utils/common.js'
import siteCommon from '../../utils/config/site.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      default: false,
      observer: function(val) {
        this.setData({
          isShow: val,
          _bottom: val ? 0 : '-100%',
        })
      },
    },
    conContext: {
      type: String,
      value: null,
      observer: function(val) {
        this.setData({
          context: val,
        })
      },
    },
    showDataContent: {
      type: Object,
      value: null,
      observer: function(val) {
        this.setData({
          showData: val.showData,
          status: val.status,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    isShow: false,
    _bottom: '-100%',
    content: '当前操作需要提供您的手机号',
    mobile: '',
    disabled: '',
    code: null,
    showData: {},
    status: false,
    isShowGetMobile: true, //授权/获取手机号
  },

  /**
   * 组件的方法列表
   */
  methods: {
    onTap: function() {
      this.triggerEvent('customevent')
    },
    // //显示
    // showBindMobilePop: function () {
    //   this.setData({
    //     _isHidden: false,
    //   })
    // },
    closepal() {
      this.setData({
        _bottom: '-100%',
        isShow: false,
      })
    },
    refresh() {
      this.triggerEvent('closepal')
    },
    mc_bm_bindMobile: function() {
      let self = this
      self.closepal()
      var gotoUrl =
        getApp().globalData.domain +
        'a/user/' +
        getApp().globalData.mallId +
        '/bindmobile?gmishidden=true&isCouponBindMobile=true&redirectUrl=' +
        encodeURIComponent(this.pageUrl)
      common.goRoutePage(gotoUrl)
      return false
    },
    //绑定其他手机号
    mc_bm_bindMobile2: function() {
      let self = this
      self.close()
      self.setData({
        isShow: true,
        _bottom: 0,
      })
    },
    close() {
      this.setData({
        status: false,
      })
      this.triggerEvent('closepal')
    },
    //微信绑定手机号
    getPhoneNumber: function(e) {
      var self = this
      self.setData({
        disabled: 'disabled',
      })
      var pnEvent = e.detail
      if (pnEvent.errMsg.indexOf('ok') > 0) {
        var paramD = {
          Code: self.data.code,
          AppID: getApp().globalData.appId,
          EncryptedData: pnEvent.encryptedData,
          Iv: pnEvent.iv,
        }
        // self.setData({
        //   getPhoneNumberParamD: paramD
        // });
        if (paramD) {
          var strParamD = JSON.stringify(paramD)
          if (strParamD.length > 2) {
            self.bindMobile(paramD)
          } else {
            self.setData({
              disabled: false,
            })
          }
        }
      }
    },
    /**
     * 获取微信手机号的code
     */
    gm_getPhoneCode: function() {
      var self = this
      common.getcode(function(code) {
        self.setData({
          code: code,
        })
      })
    },

    bindMobile: function(param = {}) {
      var self = this
      var url = `${getApp().globalData.domain}api/user/user/CheckAndBindMobileV2` // a/liteapp/api/identitys/CheckAndBindMobile`
      var snsType = 8 //对于service，这个参数无用
      // var graphicVcodeKeyword = self.selectComponent('#mc_getMobile_component').data.graphicVcodeKeyword;
      var postData = {
        Mobile: '',
        MallID: getApp().globalData.mallId,
        SNSType: snsType, //平台类型
        SMSType: 5, //短信验证码类型
        VCode: '',
        OauthID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
        Keyword: '', //self.data.graphicVcodeKeyword,
        Scene: 1,
        GraphicType: 2,
        GraphicVCode: '',
        AppID: param.AppID || '',
        Code: param.Code,
        InternationalMobileCode: '',
        EncryptedData: param.EncryptedData || '',
        Iv: param.Iv || '',
      }
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          self.gm_getPhoneCode()
          if (res.d.IsBindSucess) {
            self.setData({
              disabled: false,
            })
            if (!self.data.mobile) {
              self.setData({
                mobile: res.d.Mobile,
              })
            }
            common.setCookie(siteCommon.Cookie_Mobile, self.data.mobile || '')
            self.closepal()
            self.refresh() //绑定成功刷新页面
            return false
          }
        },
        errorCallback: function(res) {
          // self.getPhoneCode();
          self.gm_getPhoneCode()
          self.setData({
            disabled: false,
          })
          if (!self.data.mobile) {
            self.setData({
              mobile: res.d.Mobile,
            })
          }
          common.setCookie(siteCommon.Cookie_Mobile, self.data.mobile || '')
          self.closepal()
          if (res.m == 326) {
            //手机号已绑定用户，合并积分
            //ui_ctrl.mcDialog('该手机号已存在绑定的会员卡，合并现有积分到该卡？', '确定', function () { user.merge(); }, '取消')

            self.setData({
              status: true,
              showData: { showType: 2, nickName: res.d.NickName, mobile: self.data.mobile },
            })
            //self.merge();
            return
          } else if (res.m == 322) {
            //手机号已绑定微信，更换手机号
            self.setData({
              status: true,
              showData: { showType: 1, nickName: res.d.NickName, mobile: self.data.mobile },
            })
            return false
          }
          self.closepal()
          if (res.d.IsBindSucess) {
            common.setCookie(siteCommon.Cookie_Mobile, mobile || '')
            return false
          }
          common.showToast(res.e)
        },
      })
    },

    //合并积分等
    mergecount: function() {
      var self = this
      var url = `${getApp().globalData.domain}a/liteapp/api/identitys/MergeWX`
      var snsType = 8 //对于service，这个参数无用
      var postData = {
        UserID: common.getCookie(siteCommon.Cookie_UidName),
        Mobile: self.data.showData.mobile,
        MallID: getApp().globalData.mallId,
        WeChatOpenID: common.getWxOpenId(),
        WeChatMiniProgramOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
        SNSType: snsType,
      }
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          //将用户登录信息保存在token中
          common.setCookie(siteCommon.Cookie_TokenName, res.d.Token + ',' + res.d.ProjectType)
          common.setCookie(siteCommon.Cookie_UidName, res.d.UID)
          common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || '')
          self.close()
        },
      })
    },
  },
  ready: function() {
    var self = this
    this.setData({ jifen: getApp().globalData.jifen })
    self.gm_getPhoneCode()
  },
})
