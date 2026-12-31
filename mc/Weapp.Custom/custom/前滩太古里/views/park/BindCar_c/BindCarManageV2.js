var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const weixinPointAuth = require('./weixinPointAuth')
import { bindPreCheck } from '../../../extra/apis/park.js'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      isShowConfirmOpenModal: false,
      pid: -1, // 车场id
      headTitle: '车辆管理',
      bindCarList: [
        // { "PlateNo": "赣L88376", "AuthChannel": 2},
        // { "PlateNo": "赣L88377", "AuthChannel": 1 },
        // { "PlateNo": "赣L88378", "AuthChannel": 0 }
      ], // 绑定的车牌列表
      bindCarNumber: 1, // 可绑车数量
      surplusTimesOfMonth: 0, // 当月剩余绑定次数
      numberLimited: 0,
      bindCarInfoLength: 0,
      isSupportNoPwdPay: false,
      isSupportRightsPay: false,
      isShow: false,
      // 埋点信息
      _st_data: {
        _cp: 'BindCar/BindCarManage',
        _tit: '车辆管理',
      },

      weixinPath: '',
      weixinPathPass: '',
      mCOpendID: '',

      authList: [{}],
      curBCIndex: 0,
      isShowDis: false,
      // 车场权益
      deductionList: [],
      deduContent: '',

      isShow_modal: false,
      isShowTitle_modal: false,
      title_modal: '',
      content_modal: '',
      bttype_modal: 2,
      ywtype_modal: 0,
      url_modal: '',
      cancelText_modal: '取消',
      confirmText_modal: '确定',

      firstIn: true,
      _btn_sadata_addCar: {
        _btnEvent: 'add_car_nontouch',
        event_type: 'click',
      },
      isShow_RDModal: false,
      shareData: {
        ShareTitle: '车辆管理',
      },
      getUseRights: false,
      parkType: 0,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    bindPreCheck() {
      bindPreCheck({
        uuid: common.getLigthUID(),
        parkType: this.options.parkType,
      }).then(res => {
        if (res.m !== 1) {
          return
        }
        this.setData({
          bindCarConfig: res.d,
        })

      })
    },
    onLoad(options) {
      if (!this.options.parkType) {
        this.options.parkType = 0
      }

      this.setData({
        parkType: options.parkType,
      })
      this.setData({
        mallID: getApp().globalData.mallId,
        pid: options.pid || 0,
        oMCOpendID: options.MCOpendID || '',
        isIphoneX: getApp().globalData.isIphoneX,
      })
      this.data.isShowDis = options.isShowDis || 0
      if (this.data.env) {
        this._getMCOpenid()
      }

    },
    setMcOpenid(mCOpendID) {
      const curHandle = this
      curHandle.setData({
        mCOpendID: mCOpendID,
      })
    },
    _getMCOpenid() {
      const curHandle = this
      let mCOpendID = common.getCookie(curHandle.data.mFwsName) || curHandle.data.oMCOpendID || ''
      if (mCOpendID != '') {
        if (curHandle.data.oMCOpendID != '') {
          common.setCookie(curHandle.data.mFwsName, curHandle.data.oMCOpendID, curHandle.data.mFwsExp)
        }
        curHandle.setMcOpenid(mCOpendID)
        return
      }
      // 获取车场配置信息
      // util.invokeAPI_Util(util.apiPrefix('/BindCar/GetParkAuthConfig'), { MallID: curHandle.data.mallID, ParkID: curHandle.data.pid }).then(res => {
      //   curHandle._GetParkAuthConfig_Suc_Handle(res);
      // });
    },
    _GetParkAuthConfig_Suc_Handle(res) {
      const curHandle = this
      if (res.m == 1) {
        let data = res.d

        if (data.IsSupportNoPwdPay && data.AuthChannels != null && data.AuthChannels.length > 0 && (util.inArray(data.AuthChannels, 2) || util.inArray(data.AuthChannels, 7))) {
          let mCOpendID = common.getCookie(curHandle.data.mFwsName) || curHandle.data.oMCOpendID || ''
          if (mCOpendID == '') {
            let curpage = util.getCurentPageUrlWithArgs()
            curHandle.data.mFWS = `${curHandle.data.mDomain}/${getApp().globalData.mallId}${curHandle.data.mFWS}${encodeURIComponent(curpage)}`
            wx['redirectTo']({
              url: `/pages/index/index?url=${encodeURIComponent(curHandle.data.mFWS)}&__direct=true`,
            })
            return
          } else {
            if (curHandle.data.oMCOpendID != '') {
              common.setCookie(curHandle.data.mFwsName, curHandle.data.oMCOpendID, curHandle.data.mFwsExp)
              curHandle.setMcOpenid(curHandle.data.oMCOpendID)
            }
          }
        }
      }
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      // console.log("onReady:"+this.data.openid)
    },
    openItem(e) {
      const { index } = e.currentTarget.dataset

      this.setData({
        firstIn: false,
        [`bindCarList[${index}].isOpen`]: !this.data.bindCarList[index].isOpen,
      })
    },
    // 查询列表
    getBindCarList: function () {
      let self = this
      const postData = {
        mallID: self.data.mallID,
        uuid: common.getLigthUID(),
        parkType: self.options.parkType,
      }
      const api = `${getApp().globalData.domain}api/taikooli/Park/UserPlateNoList`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          console.log(res)
          const result = res.d
          self.setData({
            bindCarList: (result != null && result) || [],
            isShow: true,
          })
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
    },
    confirmOpenHandler() {
      this.setData({
        isShowConfirmOpenModal: false,
      })
      weixinPointAuth.gotoWxPointOpen(this.data.currentItem, '/pages/auth-creditpay/auth-creditpay' || this.data.weixinPathDefault, true)
    },
    gotoOpen(e) {
      const { item } = e.target.dataset
      this.data.currentItem = item
      this.setData({
        isShowConfirmOpenModal: true,
      })
    },
    gotoJD() {
      const curHandle = this
      let ReturnUrl = util.createWholeUrl(`/${curHandle.data.mallID}/BindCar/BindCarManageCMB`)
      let NoticeUrl = util.apiPrefix('/BindCar/JDNetPaymentCallBack')
      let postData = {
        MallID: curHandle.data.mallID,
        ReturnUrl: ReturnUrl,
        NoticeUrl: NoticeUrl,
        parkType: this.options.parkType,
      }
      util.invokeAPI_Util(util.apiPrefix('/BindCar/GetJDNetPayment'), postData).then(res => {
        if (util.isHasData(res)) {
          util.newGoToPage(res.d.url)
        }
      })
    },
    getAuth() {
      const curHandle = this
      // curHandle.data.authList.forEach((item, index) => {
      //   curHandle.data.authList[index].isFinish = 0;
      // });
      // curHandle.setData({
      //   authList: curHandle.data.authList
      // });
      if (curHandle.data.authList.length == 1 && curHandle.data.authList[0] == 3 && !isSupportRightsPay) {
        return
      }
      curHandle.data.authList.forEach((item, index) => {
        curHandle.data.authList[index].isFinish = 0
        curHandle.setData(
          {
            authList: curHandle.data.authList,
          },
          function () {
            // 只有权益停车，需要进行处理
            if (item.auth == 3) {
              curHandle.getDisAuth(index)
            } else {
              curHandle.getAuthInfo(item.auth, index)
            }
          }
        )
      })
    },
    getDisAuth(index) {
      // 权益停车，需要进行处理
      const curHandle = this
      let isFinish = 0
      if (curHandle.data.getUseRights) {
        isFinish = curHandle.data.deductionList.filter(x => x.isSelect).length > 0 ? 2 : 1
      }
      curHandle.setIsFinishData(index, isFinish)
    },
    getAuthInfo(auth, index) {
      const curHandle = this
      let isFinish = 0,
        palteNo = curHandle.data.bindCarList[curHandle.data.curBCIndex].PlateNo,
        postData = {
          MallID: curHandle.data.mallID,
          PlateNo: palteNo,
          OpenId: curHandle.data.mCOpendID,
          parkType: curHandle.options.parkType,
          auth: auth,
        }
      util
        .invokeAPI_Util(util.apiPrefix('/BindCar/GetBindCarAuthInfo'), postData)
        .then(res => {
          console.log('/BindCar/GetBindCarAuthInfo', auth, palteNo, res)
          if (res.m == 1) {
            if (res.d != null && res.d.BindCarInfo != null && res.d.BindCarInfo.length > 0) {
              let first = res.d.BindCarInfo[0]
              if (first.PlateNo == palteNo) {
                if (first.AuthChannel == auth) {
                  // 查询的开通权益有返回
                  isFinish = 2
                } else {
                  isFinish = 1
                }
              }
            }
          } else {
            isFinish = 1
          }
          curHandle.setIsFinishData(index, isFinish)
        })
        .catch(res => {
          isFinish = 1
          curHandle.setIsFinishData(index, isFinish)
        })
    },
    setIsFinishData(index, isFinish) {
      const curHandle = this
      curHandle.data.authList[index].isFinish = isFinish
      curHandle.setData({
        authList: curHandle.data.authList,
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function (res) {
      this.bindPreCheck()

      this.setData({
        isSupportNoPwdPayOptions: this.options.isSupportNoPwdPay === 'true' || this.options.isSupportNoPwdPayOptions === 'true',
      })
      // 场景值1038：从被打开的小程序返回
      if (res && res.scene === 1038) {
        // const { extraData } = res.referrerInfo
        // let query_id = extraData.query_id
        // if (result) {
        // 成功
        // } else {
        // 失败
        // }
      }
      let token = common.getAuthToken()
      this.data.IsLogin = !(token === undefined || token === null || String.prototype.trim.call(token) === '')
      if (!this.data.IsLogin) {
        this.gotoLogin()
        return
      }
      this.setData({
        mallID: getApp().globalData.mallId,
        pid: this.options.pid || 0,
        oMCOpendID: this.options.MCOpendID || '',
      })
      const curHandle = this
      curHandle.getBindCarList()
      // curHandle.getOfflineDeductionTypes();
    },
    gotoLogin() {
      common.goAuthPage(decodeURIComponent(decodeURIComponent(this.options.pageUrl)))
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
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl
      return {
        path: shareUrl,
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
    gotoUnWeixin() {
      // const curhandle = this;
      // console.log(curhandle.data.wxUnAuthDefault);
      // wx.navigateToMiniProgram({
      //   appId: 'wxbcad394b3d99dac9',
      //   //extraData: params,
      //   path: curhandle.data.wxUnAuthDefault,
      //   success: function () {
      //     console.log("gotoUnWeixin success");
      //   },
      //   fail: function (e) {
      //     console.log("gotoUnWeixin fail");
      //     console.log(e);
      //   },
      //   complete: function () {
      //   }
      // });
    },
    gotoWeixin(needQueryState) {
      const curHandle = this
      let palteNo = curHandle.data.bindCarList[curHandle.data.curBCIndex].PlateNo,
        postData = {
          MallID: curHandle.data.mallID,
          OpenId: curHandle.data.mCOpendID,
          parkType: curHandle.options.parkType,
          PlateNo: palteNo,
          isWXApp: true,
          needQueryState: needQueryState,
        }
      util.invokeAPI_Util(util.apiPrefix('/BindCar/GetBindCarWeixin'), postData).then(res => {
        if (util.isHasData(res)) {
          let pathRes = res.d.WeixinPath,
            length = pathRes.split('?').length,
            wxPath = length > 1 ? pathRes.split('?')[1] : pathRes
          curHandle.data.weixinPathPass = length > 1 ? pathRes.split('?')[0] : curHandle.data.weixinPathDefault
          curHandle.data.weixinPath = wxPath
          curHandle.weixinAuth(needQueryState)
        }
      })
    },
    weixinAuth: function (needQueryState) {
      var curhandle = this
      // 微信授权要求的格式
      var params = {
        appid: curhandle.getParamsFromWeixinPath('appid'),
        sub_appid: curhandle.getParamsFromWeixinPath('sub_appid'),
        mch_id: curhandle.getParamsFromWeixinPath('mch_id'),
        sub_mch_id: curhandle.getParamsFromWeixinPath('sub_mch_id'),
        nonce_str: curhandle.getParamsFromWeixinPath('nonce_str'),
        sign_type: curhandle.getParamsFromWeixinPath('sign_type'),
        sign: curhandle.getParamsFromWeixinPath('sign'),
        trade_scene: 'PARKING',
        plate_number: curhandle.data.bindCarList[curhandle.data.curBCIndex].PlateNo,
      }
      if (curhandle.getParamsFromWeixinPath('sub_openid') != '' && curhandle.getParamsFromWeixinPath('sub_openid') != 'null') {
        params['sub_openid'] = curhandle.getParamsFromWeixinPath('sub_openid')
      } else {
        params['openid'] = curhandle.getParamsFromWeixinPath('openid')
      }
      console.log(params)
      if (needQueryState) {
        console.log(curhandle.data.weixinPathPass)
        wx.navigateToMiniProgram({
          appId: 'wxbcad394b3d99dac9',
          extraData: params,
          path: curhandle.data.weixinPathPass,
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
      } else {
        console.log(curhandle.data.wxUnAuthDefault)
        wx.navigateToMiniProgram({
          appId: 'wxbcad394b3d99dac9',
          extraData: params,
          path: curhandle.data.wxUnAuthDefault,
          success: function () {
            console.log('gotoUnWeixin success')
          },
          fail: function (e) {
            console.log('gotoUnWeixin fail')
            console.log(e)
          },
          complete: function () { },
        })
      }
    },
    getParamsFromWeixinPath: function (param) {
      var weixinPath = `&${this.data.weixinPath}&`
      var reg = new RegExp(`&${param}=.*?&`)
      var res = String(weixinPath.match(reg))
      return res.replace(`${param}=`, '').replace(/&/g, '')
    },
    showDis(e) {
      const curHandle = this
      curHandle.setData({
        isShowDis: true,
        isShowDisMove: true,
        isShowDis_M: true,
        isShowDisMove_M: true,
      })
    },
    setDis(e) {
      const curHandle = this
      // 设置权益停车开启状态
      if (curHandle.data.authList.length == 1 && curHandle.data.authList[0].auth == 3) {
        let indexT = 0
        curHandle.getDisAuth(indexT)
      }
      curHandle.setData({
        isShowDisMove_M: false,
        isShowDisMove: false,
      })
      setTimeout(function () {
        curHandle.setData({
          isShowDis: false,
          isShowDis_M: false,
        })
      }, 250)
    },
    // 获取车场配置的权益
    getOfflineDeductionTypes: function () {
      const self = this

      util
        .invokeAPI_Util(util.apiPrefix('/BindCar/GetOfflineOrderRecordV3'), { MallID: self.data.mallID, parkType: self.options.parkType })
        .then(res => {
          let result = res.d
          return result
        })
        .then(res => {
          self.getUserDeductionTypes(res)
        })
        .catch(res => {
          wx.showToast({
            icon: 'none',
            title: '获取车场权益失败',
          })
        })
    },
    // 获取用户选择的权益
    getUserDeductionTypes: function (offlineDeduTypes) {
      let self = this
      util
        .invokeAPI_Util(util.apiPrefix('/BindCar/GetUserDeductionTypes'), { MallID: self.data.mallID, parkType: self.options.parkType })
        .then(res => {
          let result = res.d
          // result = { AllowOrderRecord:[3,4]};
          if (offlineDeduTypes != null) {
            let list = []
            let offlineOrderRecords = offlineDeduTypes.OfflineOrderRecord
            if (offlineOrderRecords != null) {
              for (let i = 0; i < offlineOrderRecords.length; i++) {
                let isSelect = false
                if (result != null && result.AllowOrderRecord != null && result.AllowOrderRecord.length > 0) {
                  var index = result.AllowOrderRecord.findIndex(x => x == offlineOrderRecords[i])
                  if (index > -1) {
                    isSelect = true
                  }
                } else {
                  isSelect = false
                }
                list.push({
                  deductionType: offlineOrderRecords[i],
                  deductionTypeString: offlineDeduTypes.OrderRecordName[offlineOrderRecords[i]],
                  isSelect: isSelect,
                })
              }
            }
            self.setData({
              deductionList: list,
              deduContent: offlineDeduTypes.DeduContent,
            })
            console.log('deductionList1:')
          }
          self.data.getUseRights = true
          // 只有权益停车，需要进行处理
          if (self.data.authList.length == 1 && self.data.authList[0].auth == 3) {
            let indexT = 0
            self.getDisAuth(indexT)
          }
          if (self.data.authList.length > 0 && this.data.isShowDis == 1) {
            self.showDis()
          }
        })
        .catch(res => {
          wx.showToast({
            icon: 'none',
            title: '获取用户权益失败',
          })
        })
    },
    // 保存用户权益
    bindUserDeductionTypes: function () {
      let self = this

      if (self.data.loading) {
        return
      }

      let list = self.data.deductionList
      let deduTypes = []
      for (let i = 0; i < list.length; i++) {
        if (list[i].isSelect) {
          deduTypes.push(list[i].deductionType)
        }
      }

      var postData = {
        MallID: self.data.mallID,
        parkType: self.options.parkType,
        AllowDeductionTypes: JSON.stringify(deduTypes),
      }

      self.setData({ loading: true })
      util.invokeAPI_Util(util.apiPrefix('/BindCar/BindUserDeductionTypesV3'), postData).then(res => {
        self.setData({ loading: false })

        if (res.m == 1) {
          self.setDis()
        }
      })
    },
    selectDiscount: function (e) {
      var deductionList = this.data.deductionList
      var index = e.currentTarget.dataset.index
      deductionList[index].isSelect = !deductionList[index].isSelect
      this.setData({
        deductionList: deductionList,
      })
    },
    unBindCarTip(e) {
      console.log('unBindCarTip')
      const curHandle = this
      this.data.curBCIndex = e.currentTarget.dataset.index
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

      const postData = {
        mallID: self.data.mallID,
        id: self.data.bindCarList[self.data.curBCIndex].id,
        uuid: common.getLigthUID(),
        parkType: self.options.parkType,
      }
      const api = `${getApp().globalData.domain}api/taikooli/Park/DeleteUserPlateNo`
      common.invokeAPI(api, postData, {
        successCallback: () => {
          self.setData({
            loading: false,
          })
          this.getBindCarList()
          this.bindPreCheck()
          // util.newGoToPage(util.createWholeUrl('/' + self.data.mallID + '/BindCar/BindCarManage?pid=' + self.data.pid), 'redirectTo')
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })

      // util.invokeAPI_Util(util.apiPrefix("/BindCar/UnBindCar"), postData).then(res => {
      //   self.setData({
      //     loading: false
      //   })
      //   if (res.m == 1) {
      //      //检查开启无感权益

      //     self.data.authList.forEach(function(item){
      //        // 排除3, 6，不需要进行授权取消
      //        if(item.isFinish == 2 && (item.auth != 6 && item.auth != 3)){
      //           self.gotoUnauth(item.auth);
      //           return;
      //        }
      //     });
      //     util.newGoToPage(util.createWholeUrl('/' + self.data.mallID + "/BindCar/BindCarManage"), 'redirectTo');
      //   }
      // });
    },
    gotoUnauthTap(e) {
      const curHandle = this
      let auth = e.currentTarget.dataset.auth
      curHandle.gotoUnauth(auth, e)
    },
    gotoUnauth(auth, e) {
      console.log(auth, e)
      // 取消授权 1.支付宝 2.微信 4.银联
      const curHandle = this
      const { item } = e.target.dataset
      switch (auth) {
        case 1:
          break
        case 2:
          curHandle.gotoWeixin(false)
          // curHandle.gotoUnWeixin();
          break
        case 3:
          curHandle.showDis()
          break
        case 4:
          curHandle.unbindCMB()
          break
        case 6:
          curHandle.unbindJD()
          break
        default:
          weixinPointAuth.gotoWxPointOpen(item, '/pages/auth-creditpay/auth-creditpay' || this.data.weixinPathDefault, false)
          break
      }
    },
    unbindJD() {
      // 弹框提示，将解除您在本商场下绑定的所有车辆在无感停车中，使用京东免密支付的权限
      this.setData({
        isShow_RDModal: true,
      })
    },
    cancel_JD(e) {
      this.setData({
        isShow_RDModal: false,
      })
    },
    cancel_confirmOpen() {
      this.setData({
        isShowConfirmOpenModal: false,
      })
    },
    confirm_JD(e) {
      let self = this
      if (self.data.loading) {
        return
      }
      self.data.loading = true
      let postData = {
        MallID: self.data.mallID,
        parkType: self.options.parkType,
      }
      util
        .invokeAPI_Util(util.apiPrefix('/BindCar/GetJDPayCancelPayment'), postData)
        .then(res => {
          self.data.loading = false
          if (res.m == 1 && res.d.Msg == 'Y') {
            util.newGoToPage(util.createWholeUrl(`/${self.data.mallID}/BindCar/BindCarManage?parkType=${self.options.parkType}`), 'redirectTo')
          }
        })
        .catch(res => {
          self.data.loading = false
          wx.showToast({
            icon: 'none',
            title: '操作失败，请重新再试',
          })
        })
    },
    unbindCMB() {
      let self = this
      if (self.data.loading) {
        return
      }
      self.data.loading = true
      var postData = {
        MallID: self.data.mallID,
        PlateNo: self.data.bindCarList[self.data.curBCIndex].PlateNo,
        parkType: self.options.parkType,
      }
      util.invokeAPI_Util(util.apiPrefix('/BindCar/UnBindCarCMB'), postData).then(res => {
        self.data.loading = false
        if (res.m == 1) {
          util.newGoToPage(util.createWholeUrl(`/${self.data.mallID}/BindCar/BindCarManage?parkType=${self.options.parkType}`), 'redirectTo')
        }
      })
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
  })
)
