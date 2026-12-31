var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
import {aJQueryCar} from '../apis/custom'

const app = getApp()
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    pid: -1,// 车场id
    headTitle: '车辆管理',
    bindCarList: [
      // { "PlateNo": "赣L88376", "AuthChannel": 2},
      // { "PlateNo": "赣L88377", "AuthChannel": 1 },
      // { "PlateNo": "赣L88378", "AuthChannel": 0 }
    ],// 绑定的车牌列表
    bindCarNumber: 1,// 可绑车数量
    surplusTimesOfMonth: 0,// 当月剩余绑定次数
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
    weixinPointPath: '/pages/auth-creditpay/auth-creditpay',
    mCOpendID: '',

    authList: [],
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
    isShowDis: 0,
  },


  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      mallID: getApp().globalData.mallId,
      pid: options.pid || 0,
      oMCOpendID: options.MCOpendID || '',
    })
    this.data.isShowDis = options.isShowDis || 0
    if (this.data.env) {
      this._getMCOpenid()
    }
  },
  setMcOpenid (mCOpendID) {
    const curHandle = this
    curHandle.setData({
      mCOpendID: mCOpendID,
    })
  },
  _getMCOpenid () {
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
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetParkAuthConfig'), {
      MallID: curHandle.data.mallID,
      ParkID: curHandle.data.pid,
    }).then(res => {
      curHandle._GetParkAuthConfig_Suc_Handle(res)
    })
  },
  _GetParkAuthConfig_Suc_Handle (res) {
    const curHandle = this
    if (res.m == 1) {
      let data = res.d

      if (data.IsSupportNoPwdPay && (data.AuthChannels != null && data.AuthChannels.length > 0 && (util.inArray(data.AuthChannels, 2) || util.inArray(data.AuthChannels, 7)))) {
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
  openItem (e) {
    const curHandle = this
    let dataset = e.currentTarget.dataset, i = dataset.index, open = dataset.open
    if (open == 0 || (curHandle.data.authList.length == 0)) {
      return
    }
    curHandle.setData({
      firstIn: false,
      [`bindCarList[${curHandle.data.curBCIndex}].isOpen`]: false,
    }, function () {
      curHandle.data.curBCIndex = i
      setTimeout(function () {
        curHandle.setData({
          [`bindCarList[${i}].isOpen`]: true,
        })
        curHandle.getAuth()
      }, 200)
    })

    return

    // curHandle.data.bindCarList.forEach(function(item, index){
    //   curHandle.data.bindCarList[index].isOpen = (index == i);
    // });
    // curHandle.data.curBCIndex = i;
    // curHandle.setData({
    //   bindCarList: curHandle.data.bindCarList
    // });
    // curHandle.data.bindCarList[i].isOpen = true;
    // setTimeout(function(){
    //   curHandle.setData({
    //     bindCarList: curHandle.data.bindCarList
    //   });
    // },500);
    // curHandle.getAuth();
  },
  changeCardNo (e) {
    const {item} = e.currentTarget.dataset
    const {domain, mallId} = getApp().globalData
    common.goRoutePage(`${domain}a/parking/${mallId}/BindCar/AddBindCar?strOriCarNo=${item.strCarNo}&strType=${item.strType}`)
  },
  // 查询列表
  getBindCarList: function () {
    aJQueryCar().then(res => {
      if(res.d.bizCode) {
        this.setData({
          isShow: true,
          bindInfo: res.d.data,
          bindCarList: res.d.data?.carNos,
        })
      }
    })

    // let self = this;
    // var postData = {
    //   MallID: self.data.mallID
    // };
    // util.invokeAPI_Util(util.apiPrefix("/BindCar/GetBindCarInfo_min"), postData).then(res => {
    //   console.log("/BindCar/GetBindCarInfo_min",res);
    //   let result = res.d, bindCarSetting = result.BindCarSetting, authList = [];
    //   if(result.BindCarInfo != null ){
    //     self.data.curBCIndex = 0;
    //     result.BindCarInfo.forEach(function (item, index){
    //       //result.BindCarInfo[index].isOpen = (index == 0);
    //       result.BindCarInfo[index].isOpen = false;
    //     });
    //   }
    //   let IsSupportRightsPay = result.IsSupportRightsPay || false
    //   if (result.AuthInfos.length == 1 && result.AuthInfos[0].Auth == 3 && !IsSupportRightsPay) {
    //
    //   } else {
    //     result.AuthInfos.forEach(function (item){
    //       let classNameT = '', nameT = item.Name
    //       switch (item.Auth)
    //       {
    //         case 1:
    //           classNameT = 'zfbicon'
    //           nameT = nameT || "支付宝"
    //           break
    //         case 2:
    //         case 7:
    //           classNameT = 'wxicon'
    //           nameT = nameT || "微信"
    //           break
    //         case 4:
    //           classNameT = 'zsicon'
    //           nameT = nameT || "招商"
    //           break
    //         case 5:
    //           classNameT = 'yhkicon'
    //           nameT = nameT || "银联"
    //           break
    //         case 6:
    //           classNameT = 'jdicon'
    //           nameT = nameT || "京东"
    //           break
    //       }
    //       authList.push({
    //         auth: item.Auth,
    //         className: classNameT,
    //         name: nameT,
    //         desc: item.DiscountDesc,
    //         isFinish: 0,
    //       })
    //     });
    //   }
    // 获取商场权益
    //   self.getOfflineDeductionTypes();
    //   self.setData({
    //     bindCarNumber: (bindCarSetting != null ? bindCarSetting.BindCarNumber : 0),
    //     surplusTimesOfMonth: (bindCarSetting != null ? bindCarSetting.SurplusTimesOfMonth : 0),
    //     numberLimited: (bindCarSetting != null ? bindCarSetting.NumberLimited : 0),
    //     bindCarList: (result.BindCarInfo != null && result.BindCarInfo || []),
    //     bindCarInfoLength: (result.BindCarInfo != null ? result.BindCarInfo.length : 0),
    //     isSupportNoPwdPay: (result.IsSupportNoPwdPay || false),
    //     isSupportRightsPay: (result.IsSupportRightsPay || false),
    //     isShow: true,
    //     authList: authList,
    //     curBCIndex: 0,
    //   }, function () {
    //     if (self.data.bindCarList != null && self.data.bindCarList.length > 0) {
    //       if (getApp().globalData.isIos) {
    //         self.setData({
    //           [`bindCarList[0].isOpen`]: true
    //         })
    //       } else {
    //         setTimeout(function(){
    //           self.setData({
    //             [`bindCarList[0].isOpen`]: true
    //           })
    //         },350)
    //       }
    //     }
    //   });
    //
    //   if (self.data.bindCarList.length > 0){
    //     self.getAuth();
    //   }
    // }).catch(res => {
    //   wx.showToast({
    //     icon: 'none',
    //     title: '加载失败1'
    //   })
    // });
  },
  gotoOpen (e) {
    const curHandle = this
    let auth = e.currentTarget.dataset.auth
    let plateNo = curHandle.data.bindCarList[curHandle.data.curBCIndex].PlateNo
    let url = `/${curHandle.data.mallID}/BindCar/BindPayer?authorDefault=${auth}&plateno=${encodeURIComponent(plateNo)}&_token=${common.getCookie('_token')}`
    switch (auth) {
      case 1:
        util.newGoToPage(util.createWholeUrl(url))
        break
      case 2:
        curHandle.gotoWeixin(true)
        break
      case 7:
        curHandle.gotoWeixinPoint(true)
        break
      case 3:
        curHandle.showDis()
        break
      case 4:
        util.newGoToPage(util.createWholeUrl(url))
        break
      case 6:
        util.newGoToPage(util.createWholeUrl(url))
        // curHandle.gotoJD()
        break
    }
  },
  gotoJD () {
    const curHandle = this
    let ReturnUrl = util.createWholeUrl(`/${curHandle.data.mallID}/BindCar/BindCarManageCMB`)
    let NoticeUrl = util.apiPrefix('/BindCar/JDNetPaymentCallBack')
    let postData = {
      MallID: curHandle.data.mallID,
      ReturnUrl: ReturnUrl,
      NoticeUrl: NoticeUrl,
    }
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetJDNetPayment'), postData).then(res => {
      if (util.isHasData(res)) {
        util.newGoToPage(res.d.url)
      }
    })
  },
  getAuth () {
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
      curHandle.setData({
        authList: curHandle.data.authList,
      }, function () {
        // 只有权益停车，需要进行处理
        if (item.auth == 3) {
          curHandle.getDisAuth(index)
        } else {
          curHandle.getAuthInfo(item.auth, index)
        }
      })
    })
  },
  getDisAuth (index) {
    // 权益停车，需要进行处理
    const curHandle = this
    let isFinish = 0
    if (curHandle.data.getUseRights) {
      isFinish = curHandle.data.deductionList.filter(x => x.isSelect).length > 0 ? 2 : 1
    }
    curHandle.setIsFinishData(index, isFinish)
  },
  getAuthInfo (auth, index) {
    const curHandle = this
    let wx_mnp_openid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    let isFinish = 0, palteNo = curHandle.data.bindCarList[curHandle.data.curBCIndex].PlateNo, postData = {
      MallID: curHandle.data.mallID,
      PlateNo: palteNo,
      OpenId: auth == 7 ? wx_mnp_openid : curHandle.data.mCOpendID,
      auth: auth,
      isWXApp: true,
      wxappID: auth == 7 ? getApp().globalData.appId : '',
    }
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetBindCarAuthInfo'), postData).then(res => {
      console.log('/BindCar/GetBindCarAuthInfo', auth, palteNo, res)
      if (res.m == 1) {
        if (res.d != null && res.d.BindCarInfo != null && res.d.BindCarInfo.length > 0) {
          let first = res.d.BindCarInfo[0]
          if (first.PlateNo == palteNo) {
            if (first.AuthChannel == auth) { // 查询的开通权益有返回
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
    }).catch(res => {
      isFinish = 1
      curHandle.setIsFinishData(index, isFinish)
    })
  },
  setIsFinishData (index, isFinish) {
    const curHandle = this
    curHandle.data.authList[index].isFinish = isFinish
    curHandle.setData({
      authList: curHandle.data.authList,
    })
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this._getgroupDetail()
    let token = common.getAuthToken()
    this.data.IsLogin = !(token == undefined || token == null || String.prototype.trim.call(token) === '')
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

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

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
  gotoUnWeixin () {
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
  gotoWeixin (needQueryState) {
    const curHandle = this
    let palteNo = curHandle.data.bindCarList[curHandle.data.curBCIndex].PlateNo, postData = {
      MallID: curHandle.data.mallID,
      OpenId: curHandle.data.mCOpendID,
      PlateNo: palteNo,
      isWXApp: true,
      needQueryState: needQueryState,
    }
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetBindCarWeixin'), postData).then(res => {
      if (util.isHasData(res)) {
        let pathRes = res.d.WeixinPath, length = pathRes.split('?').length,
          wxPath = length > 1 ? pathRes.split('?')[1] : pathRes
        curHandle.data.weixinPathPass = (length > 1 ? pathRes.split('?')[0] : curHandle.data.weixinPathDefault)
        curHandle.data.weixinPath = wxPath
        curHandle.weixinAuth(needQueryState)
      }
    })
  },
  gotoWeixinPoint (needQueryState) {
    const curhandle = this
    let plate_number = curhandle.data.bindCarList[curhandle.data.curBCIndex].PlateNo
    let plate_color = plate_number.length == 8 ? 'GREEN' : 'BLUE'
    let wx_mnp_openid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    let postData = {
      MallID: curhandle.data.mallID,
      OpenId: wx_mnp_openid,
      PlateNo: plate_number,
      isWXApp: true,
      needQueryState: needQueryState,
    }
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetBindCarWeixinPoint'), postData).then(res => {
      if (util.isHasData(res)) {
        let pathRes = res.d.WeixinPath, length = pathRes.split('?').length,
          wxPath = length > 1 ? pathRes.split('?')[1] : pathRes
        curhandle.data.weixinPointPath = (length > 1 ? pathRes.split('?')[0] : curhandle.data.weixinPathDefault)
        curhandle.data.weixinPath = wxPath
        curhandle.weixinPointAuth(needQueryState)
      }
    })
  },
  weixinPointAuth: function (needQueryState) {
    var curhandle = this
    let plate_number = curhandle.data.bindCarList[curhandle.data.curBCIndex].PlateNo
    let plate_color = plate_number.length == 8 ? 'GREEN' : 'BLUE'
    let wx_openid = common.getWxOpenId()
    let wx_mnp_openid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    // 微信授权要求的格式
    var params = {
      mchid: curhandle.getParamsFromWeixinPath('mch_id'),
      sub_mchid: curhandle.getParamsFromWeixinPath('sub_mch_id'),
      openid: wx_mnp_openid || wx_openid,
      plate_number: plate_number,
      plate_color: plate_color,
      trade_scene: 'PARKING',
    }
    console.log(params)
    if (needQueryState) {
      console.log(curhandle.data.weixinPointPath)
      wx.navigateToMiniProgram({
        appId: 'wxbcad394b3d99dac9',
        path: curhandle.data.weixinPointPath,
        extraData: params,
        success () {
          // dosomething
          wx.showToast({
            title: '正在跳转微信无感授权',
          })
        },
        fail () {
          // dosomething
        },
        complete () {
          // dosomething
        },
      })
    } else {
      console.log(curhandle.data.weixinPointPath)
      wx.navigateToMiniProgram({
        appId: 'wxbcad394b3d99dac9',
        extraData: params,
        path: curhandle.data.weixinPointPath,
        success: function () {
          console.log('gotoUnWeixin success')
        },
        fail: function (e) {
          console.log('gotoUnWeixin fail')
          console.log(e)
        },
        complete: function () {

        },
      })
    }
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
        complete: function () {

        },
      })
    }
  },
  getParamsFromWeixinPath: function (param) {
    var weixinPath = `&${this.data.weixinPath}&`
    var reg = new RegExp(`&${param}=.*?&`)
    var res = String(weixinPath.match(reg))
    return res.replace(`${param}=`, '').replace(/&/g, '')
  },
  showDis (e) {
    const curHandle = this
    curHandle.setData({
      isShowDis: true,
      isShowDisMove: true,
      isShowDis_M: true,
      isShowDisMove_M: true,
    })
  },
  setDis (e) {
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

    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetOfflineOrderRecordV3'), {MallID: self.data.mallID}).then(res => {
      let result = res.d
      return result
    }).then(res => {
      self.getUserDeductionTypes(res)
    }).catch(res => {
      wx.showToast({
        icon: 'none',
        title: '获取车场权益失败',
      })
    })
  },
  // 获取用户选择的权益
  getUserDeductionTypes: function (offlineDeduTypes) {
    let self = this
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetUserDeductionTypes'), {MallID: self.data.mallID}).then(res => {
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
    }).catch(res => {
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
      AllowDeductionTypes: JSON.stringify(deduTypes),
    }

    self.setData({loading: true})
    util.invokeAPI_Util(util.apiPrefix('/BindCar/BindUserDeductionTypesV3'), postData).then(res => {
      self.setData({loading: false})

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
  unBindCarTip (e) {
    const curHandle = this
    let dataset = e.currentTarget.dataset, i = dataset.index
    curHandle.data.curBCIndex = i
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

    const {CarInputType, PlateNo} = self.data.bindCarList[self.data.curBCIndex]

    var postData = {
      MallID: self.data.mallID,
      CarInputType,
      PlateNo,
    }

    util.invokeAPI_Util(util.apiPrefix('/BindCar/UnBindCar'), postData).then(res => {
      self.setData({
        loading: false,
      })
      if (res.m == 1) {
        // 检查开启无感权益

        self.data.authList.forEach(function (item) {
          // 排除3, 6，不需要进行授权取消
          if (item.isFinish == 2 && (item.auth != 6 && item.auth != 3)) {
            self.gotoUnauth(item.auth)
            return
          }
        })
        util.newGoToPage(util.createWholeUrl(`/${self.data.mallID}/BindCar/BindCarManage`), 'redirectTo')
      }
    }).catch((res) => {
      if (res.m === 1168) {
        common.showToast('此车牌号有误，请联系管理员进行解绑')
      }
      self.setData({
        loading: false,
      })
    })
  },
  gotoUnauthTap (e) {
    const curHandle = this
    let auth = e.currentTarget.dataset.auth
    curHandle.gotoUnauth(auth)
  },
  gotoUnauth (auth) {// 取消授权 1.支付宝 2.微信 4.银联
    const curHandle = this
    switch (auth) {
      case 1:

        break
      case 2:
        curHandle.gotoWeixin(false)
        // curHandle.gotoUnWeixin();
        break
      case 7:
        curHandle.gotoWeixinPoint(false)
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
    }
  },
  unbindJD () {
    // 弹框提示，将解除您在本商场下绑定的所有车辆在无感停车中，使用京东免密支付的权限
    this.setData({
      isShow_RDModal: true,
    })
  },
  cancel_JD (e) {
    this.setData({
      isShow_RDModal: false,
    })
  },
  confirm_JD (e) {
    let self = this
    if (self.data.loading) {
      return
    }
    self.data.loading = true
    let postData = {
      MallID: self.data.mallID,
    }
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetJDPayCancelPayment'), postData).then(res => {
      self.data.loading = false
      if (res.m == 1 && res.d.Msg == 'Y') {
        util.newGoToPage(util.createWholeUrl(`/${self.data.mallID}/BindCar/BindCarManage`), 'redirectTo')
      }
    }).catch(res => {
      self.data.loading = false
      wx.showToast({
        icon: 'none',
        title: '操作失败，请重新再试',
      })
    })
  },
  unbindCMB () {
    let self = this
    if (self.data.loading) {
      return
    }
    self.data.loading = true
    var postData = {
      MallID: self.data.mallID,
      PlateNo: self.data.bindCarList[self.data.curBCIndex].PlateNo,
    }
    util.invokeAPI_Util(util.apiPrefix('/BindCar/UnBindCarCMB'), postData).then(res => {
      self.data.loading = false
      if (res.m == 1) {
        util.newGoToPage(util.createWholeUrl(`/${self.data.mallID}/BindCar/BindCarManage`), 'redirectTo')
      }
    })
  },
  modal_confirm (e) {
    this.unBindCar()
    this.setData({
      isShow_modal: false,
    })
  },
  modal_cancel (e) {
    this.setData({
      isShow_modal: false,
    })
  },
  confirmHandler2 () {
    const {mallId, domain} = getApp().globalData
    common.goRoutePage(`${domain}a/user/${mallId}/cardinfo`)
  },
  _getgroupDetail () {
    const params = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/WuShang/groupamt`, params, {
      successCallback: res => {
        if (res.d.data) {
          const bound = +JSON.parse(res.d.data).bound || 0
          this.setData({
            bound,
            hasData: true,
          })
        }
      },
    })
  },
  canclHandler () {
    if (getCurrentPages().length === 1) { // 说明当前是第一页
      common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
    } else {
      wx.navigateBack()
    }
  },
}))
