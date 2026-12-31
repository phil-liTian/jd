var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      headTitle: '车辆管理',
      bindShow: false,
      authChannel: '', // 车场开通的无感支付 0为无,1为支付宝，2为微信
      plateChannel: '', // 车开通的无感支付,0为未开通,1为支付宝，2为微信
      plateNo: '',
      loading: false,
      isSupportNoPwdPay: false,
      weixinPathPass: '',
      weixinPath: '',
      authConfig: {},

      isShow_modal: false,
      isShowTitle_modal: false,
      title_modal: '',
      content_modal: '',
      bttype_modal: 2,
      ywtype_modal: 0,
      url_modal: '',
      cancelText_modal: '取消',
      confirmText_modal: '确定',

      // 埋点信息
      _st_data: {
        _cp: 'BindCar/BindCarManageEdit',
        _tit: '车辆管理',
      },

      mCOpendID: '',
    },
    modal_confirm(e) {
      this.unBindCar()
      this.setData({
        isShow_modal: false,
      })
    },
    modal_cancel(e) {
      this.setData({
        isShow_modal: false,
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      if (!this.options.parkType) {
        this.options.parkType = 0
      }
      this.setData({
        mallID: getApp().globalData.mallId,
        plateNo: decodeURIComponent(options.plateNo) || '沪C55C88',
        plateChannel: options.authChannel,
        isSupportNoPwdPay: options.isSupportNoPwdPay == 'true',
        weixinPathPass: decodeURIComponent(options.weixinPath || this.data.weixinPathDefault),
        bindShow: options.authChannel != '0',
        mCOpendID: options.openid || '',
      })
      console.log('onLoadonLoadonLoadonLoad', this.data)
      this.getAuthConfig()
    },
    getAuthConfig() {
      const self = this
      util
        .invokeAPI_Util(util.apiPrefix('/BindCar/GetAuthConfig'), {
          MallID: self.data.mallID,
          parkType: this.options.parkType,
        })
        .then(res => {
          if (util.isHasData(res)) {
            self.setData({
              authConfig: res.d,
              authChannel: res.d.AuthChannels != null && res.d.AuthChannels.length > 0 ? res.d.AuthChannels[0] : '',
            })
          }
        })
    },
    getBindCarWeixin(isOpen) {
      const self = this
      // self.data.mCOpendID = 'oMSSxt3djSzk0zH-akl7LmDx-cVY';
      let postData = {
        MallID: self.data.mallID,
        OpenId: self.data.mCOpendID,
        PlateNo: self.data.plateNo,
        parkType: this.options.parkType,
        isWXApp: true,
        // isConvOpenId: true,
        needQueryState: true,
        // subOpenId: self.data.openid,
      }
      util.invokeAPI_Util(util.apiPrefix('/BindCar/GetBindCarWeixin'), postData).then(res => {
        if (util.isHasData(res)) {
          let pathRes = res.d.WeixinPath,
            length = pathRes.split('?').length,
            wxPath = length > 1 ? pathRes.split('?')[1] : pathRes
          self.setData({
            weixinPath: wxPath,
            bindShow: length == 1,
          })
          console.log('GetBindCarWeixin', res)
          if (isOpen) {
            self.weixinAuth()
          }
        }
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },
    unBindCarTip(e) {
      const curHandle = this
      curHandle.setData({
        isShow_modal: true,
        isShowTitle_modal: false,
        content_modal: '确定解绑此车辆？',
      })
    },
    // 解绑
    unBindCar: function () {
      let self = this

      if (self.data.loading) {
        return
      }
      self.setData({
        loading: true,
      })

      var postData = {
        MallID: self.data.mallID,
        PlateNo: self.data.plateNo,
        parkType: self.options.parkType,
      }

      util.invokeAPI_Util(util.apiPrefix('/BindCar/UnBindCar'), postData).then(res => {
        self.setData({
          loading: false,
        })
        if (res.m == 1) {
          self.gotoBack()
        }
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function (res) {
      if (this.data.authChannel == 2) {
        this.getBindCarWeixin(false)
      }
      // this.getBindCarWeixin();
      // console.log('onShow_res_bindcar',res);
      // if (res.scene === 1038) { // 场景值1038：从被打开的小程序返回
      //   const { appId, extraData } = res.referrerInfo
      //   if (appId == 'wxbcad394b3d99dac9') { // appId为wxbcad394b3d99dac9：从车主小程序跳转回来
      //     console.log('extraData', extraData);
      //     this.getBindCarWeixin();
      //     if (typeof extraData == 'undefined') {
      //       // TODO
      //       // 客户端小程序不确定授权结果，需要发起‘用户状态查询接口’确认授权结果
      //       return;
      //     }
      //     if (extraData.auth == 'true') {
      //       // TODO
      //       // 客户端小程序授权成功
      //       return;
      //     } else {
      //       // TODO
      //       // 授权失败
      //       return;
      //     }
      //   }
      // }
    },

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
    // onPullDownRefresh: function() {

    // },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },

    /**
     * 用户点击右上角分享
     */
    // onShareAppMessage: function() {

    // },
    btnAuth() {
      this.getBindCarWeixin(true)
      return
    },
    weixinAuth: function () {
      // H5跳转，非业务域名
      // let url = decodeURIComponent(this.data.weixinPathPass) + "?" + res.data.d.WeixinPath + "#wechat_redirect";
      // util.newGoToPage(url);
      // return;
      var curhandle = this
      // 微信授权要求的格式
      /* { "appid": "wx426a3015555a46be", "sub_appid": "wx426a3015555a46b1", "mch_id": "10000098", "sub_mch_id": "10000096", "nonce_str": "FF1A406564EE70106445", "sign_type": "HMAC-SHA256", "sign":"EE088059BBC9141264F8D14293AD6C4BB94CEA8C08AA98FBF93E262D445F8FF5", "trade_scene": "PARKING", "openid": "oUpF8uMEb4qRXf22hE3X68TekukE" } */
      var params = {
        appid: curhandle.getParamsFromWeixinPath('appid'),
        sub_appid: curhandle.getParamsFromWeixinPath('sub_appid'),
        mch_id: curhandle.getParamsFromWeixinPath('mch_id'),
        sub_mch_id: curhandle.getParamsFromWeixinPath('sub_mch_id'),
        nonce_str: curhandle.getParamsFromWeixinPath('nonce_str'),
        sign_type: curhandle.getParamsFromWeixinPath('sign_type'),
        sign: curhandle.getParamsFromWeixinPath('sign'),
        trade_scene: 'PARKING',
        // openid: curhandle.getParamsFromWeixinPath("openid"),// "oMSSxt2JKTJ-fhHzptPDRiZSWge4"//curhandle.data.openid
        // sub_openid: curhandle.getParamsFromWeixinPath("sub_openid"),
        plate_number: curhandle.data.plateNo,
      }
      if (curhandle.getParamsFromWeixinPath('sub_openid') != '' && curhandle.getParamsFromWeixinPath('sub_openid') != 'null') {
        params['sub_openid'] = curhandle.getParamsFromWeixinPath('sub_openid')
      } else {
        params['openid'] = curhandle.getParamsFromWeixinPath('openid')
      }
      console.log('params', params)
      // params = {
      //   mch_id:"1273887201",
      //   sub_mch_id: "1511062531",
      //   appid: "wx322404ef0719893d",
      //   sub_appid:"wxfb82d12f0ae041b5",
      //   nonce_str: "pGp0IoRwAmqlaM34yVyY3CTdIK6hG3UD",
      //   sign_type: "HMAC-SHA256",
      //   sign: "58CD9393681DC7C8516C96DAB82D0462E6E7CFC93887400163CA22D0277DCC8B",
      //   trade_scene: "PARKING",
      //   openid:"oMSSxt2JKTJ-fhHzptPDRiZSWge4",
      //   plate_number: "赣Q236YE",
      // }
      // console.log('params', params);
      wx.navigateToMiniProgram({
        appId: curhandle.data.wx_park_appid || 'wxbcad394b3d99dac9',
        extraData: params,
        path: curhandle.data.weixinPathPass,
        // path:"views/park/CallBack/WXNoSecParking",
        success: function () {
          console.log('success')
        },
        fail: function (e) {
          console.log('fail')
          console.log(e)
        },
        complete: function () {
          wx.hideToast()
        },
      })
      wx.showToast({
        title: '正在跳转微信无感授权',
      })
    },
    getParamsFromWeixinPath: function (param) {
      /* &appid=wx322404ef0719893d&mch_id=1273887201&sub_appid=wxfb82d12f0ae041b5&sub_mch_id=1511062531&openid=o-_Qg0UjCzRqTij8BdcZMu0DN1bM&plate_number=%e8%b5%a3I88376&sign=2B59B99333C7D2F9EC2BD1F3419DF34DD4A348FF428E689C87553E75055AFCAF&sign_type=HMAC-SHA256&nonce_str=UgExM01VFaqRK3uVzYxGRD3vQRVUWxwg&trade_scene=PARKING& */
      var weixinPath = `&${this.data.weixinPath}&`
      var reg = new RegExp(`&${param}=.*?&`)
      var res = String(weixinPath.match(reg))
      return res.replace(`${param}=`, '').replace(/&/g, '')
    },
  })
)
