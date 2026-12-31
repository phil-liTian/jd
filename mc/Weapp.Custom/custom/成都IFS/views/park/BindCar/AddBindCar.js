// views/park/BindCar/AddBindCar.js
var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const app = getApp()
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    headTitle: '添加车辆',
    dfPlateNoT: '',
    dfPlateNo: '',
    plateList: [],
    isShowDiscount: false,
    userDeductionTypes: null,
    deduContent: '出场时将自动使用以上权益抵扣停车费，如已抵扣停车费至0元不会继续使用下一项权益',
    deductionList: [],
    isDisable: true,

    isShow_modal: false,
    content_modal: '',
    isShowTitle_modal: false,
    title_modal: '',
    bttype_modal: 1,
    cancelText_modal: '取消',
    confirmText_modal: '确认',

    formanage: false,
    btnText: '确 认',
    hasBtn: true,
    stepData: {
      isStep: 0,
      isPlate: 1,
      isDedu: 0,
      plateNo: '',
      deduList: [],
    },
    isWG: false,
    configAuthList: [],// 商场开启无感权益信息
    checkInterval: null,

    weixinPath: '',
    weixinPathPass: '',
    mCOpendID: '',

    // 埋点信息
    _st_data: {
      _cp: 'BindCar/AddBindCar',
      _tit: '添加车辆',
    },

    isBack: false,
    _btn_sadata_bindCar: {
      _btnEvent: 'confirm_nontouch',
      plate_no: '',
      discount_list: [],
      event_type: 'click',
    },
    shareData: {
      ShareTitle: '添加车辆',
    },
    // 微信模板消息数据配置
    subscribeMessageConfig: [
      {
        msgkey: 301,
        template: null,
      },
    ],
    showWxBtn: true,
    isUseHM: false,
    isActivePlate: false,
    plateListHM: [],
    isSupportSpecailRegion: false,
    isDisableHM: true,
    plateNoHM: '',
    carInputType: 0,
    pid: 0,
    defaultPlate: '',
    isFirst: true,
    showBindErrorModal: false,
    hasBindMobile: '',
    serviceTel: '',
    isOpre: false,
    confirmTextOrigin:'',
  },
  getCustomConfig () {
    getDataByTemplate('parkConfig', 'bindConfig', ['confirmText']).then(res => {
      if (res.show) {
        const item = res.list?.[0]
        this.setData({
          confirmTextOrigin: item?.confirmText || '',
        })
      }
    }).catch(() => { })
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getCustomConfig()
    this.setData({
      mallID: getApp().globalData.mallId,
      defaultPlate: decodeURIComponent(options.plate || ''),
      formanage: options.formanage || false,
      isSupportNoPwdPay: ((options.isSupportNoPwdPay || 'false') == 'true'),
      weixinPath: options.weixinPath || '',
      oMCOpendID: options.MCOpendID || '',
      carInputType: options.carInputType || 0,
      pid: options.pid || 0,
    })


    if (this.data.carInputType == 0) {
      this.setData({
        dfPlateNoT: decodeURIComponent(options.plate || ''),
      })
    }

    const curHandle = this
    if (curHandle.data.env) {
      this._getMCOpenid()
    }
  },
  handleChooseWxPlate (e) {
    this.setData({
      dfPlateNo: e.detail.plateNumber,
    })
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
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetParkAuthConfig'), { MallID: getApp().globalData.mallId, ParkID: curHandle.data.pid }).then(res => {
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
          let mFWS = `${curHandle.data.mDomain}/${getApp().globalData.mallId}${curHandle.data.mFWS}${encodeURIComponent(curpage)}`
          wx['redirectTo']({
            url: `/pages/index/index?url=${encodeURIComponent(mFWS)}&__direct=true`,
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
    // this.getCommonPlates();
    // this.getAuthConfig();
  },
  // 获取容器高度，使页面滚动到容器底部
  pageScrollToBottom: function () {
    setTimeout(() => {
      wx.createSelectorQuery().select('#j_page').boundingClientRect(function (rect) {
        if (rect != null) {
          // 使页面滚动到底部
          wx.pageScrollTo({
            scrollTop: rect.bottom,
          })
        }
      }).exec()
    }, 800)
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    let token = common.getAuthToken()
    this.data.IsLogin = !(token == undefined || token == null || String.prototype.trim.call(token) === '')
    if (!this.data.IsLogin) {
      this.gotoLogin()
      return
    }
    const curHandle = this
    console.log('onshow', curHandle.data)
    if (curHandle.data.checkInterval != null) {
      return
    }
    if (curHandle.data.isWx || curHandle.data.isBack) {// 跳去其他授权页，返回时候为true
      curHandle.data.isWx = false
      curHandle.data.isBack = false

      curHandle.data.configAuthList.forEach((item, index) => {
        curHandle.data.configAuthList[index].isFinish = 0
        curHandle.getAuthInfo(item.auth, index)
      })
      curHandle.taskCheck()
      return
    }
    // if (curHandle.data.isWx){//跳去其他授权页，返回时候为true
    //   //curHandle.gotoBack();
    //   curHandle.data.isWx = false;
    //   curHandle.data.configAuthList.forEach((item, index) => {
    //     curHandle.getAuthInfo(item.auth, index);
    //   });
    //   curHandle.taskCheck();
    //   return;
    // }
    // if (curHandle.data.isBack){
    //   curHandle.data.isBack = false;
    //   if (curHandle.data.stepData.isShowDWrap){
    //     curHandle.data.configAuthList.forEach((item, index) => {
    //       curHandle.getAuthInfo(item.auth, index);
    //     });
    //     curHandle.taskCheck();
    //     return;
    //   }
    // }

    this.getAuthConfig()

    // this.getOfflineOrderRecord();
    // this.getUserDeductionTypes();
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    this.data.isBack = true
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () { },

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
  getCommonPlates () {
    const curHandle = this
    let postData = {
      MallID: getApp().globalData.mallId,
      OpenId: curHandle.data.mCOpendID,
      UUID: common.getLigthUID(),
      CarInputType: this.data.isUseHM ? 1 : 0,
    }
    util.invokeAPI_Util(util.apiPrefix('/ParkFee/GetCommonPlateListV2'), postData).then(res => {
      if (res.d != null) {
        let data = res.d
        if (this.data.isUseHM) {
          this.setData({
            plateListHM: data.PlateNoList?.length ? data.PlateNoList.slice(0, 2) : [],
          })
        } else {
          console.log(' (curHandle.data.dfPlateNoT || data.DefaultPlateNo || data.DefaultProvince || curHandle.data.dProvice)', (curHandle.data.dfPlateNoT || data.DefaultPlateNo || data.DefaultProvince || curHandle.data.dProvice))
          if (curHandle.data.dfPlateNoT.length >= 7) {
            curHandle.setData({
              plateList: (data.PlateNoList != null ? data.PlateNoList.slice(0, 2) : []),
              defaultProvince: data.DefaultProvince || curHandle.data.dProvice,
            })
          } else {
            curHandle.setData({
              plateList: (data.PlateNoList != null ? data.PlateNoList.slice(0, 2) : []),
              dfPlateNo: (curHandle.data.dfPlateNoT || data.DefaultPlateNo || data.DefaultProvince || curHandle.data.dProvice),
              defaultProvince: data.DefaultProvince || curHandle.data.dProvice,
            })
          }
        }
      }
      curHandle.getUserDeductionTypes()
    })
  },
  getAuthConfig () {
    const curHandle = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetAuthConfig_min'), postData).then(res => {
      console.log('/BindCar/GetAuthConfig_min', res)
      if (res.d != null) {
        let data = res.d
        let tempAuth = []// 设置无感停车支付方式
        if (data != null && data.AuthChannels != null && data.AuthChannels.length > 0) {
          data.AuthInfos.forEach((item) => {
            let classNameT = '', nameT = item.Name
            switch (item.Auth) {
            case 1:
              classNameT = 'zfbicon'
              nameT = nameT || '支付宝'
              break
            case 2:
            case 7:
              classNameT = 'wxicon'
              nameT = nameT || '微信'
              break
            case 4:
              classNameT = 'zsicon'
              nameT = nameT || '招商'
              break
            case 5:
              classNameT = 'yhkicon'
              nameT = nameT || '银联'
              break
            case 6:
              classNameT = 'jdicon'
              nameT = nameT || '京东'
              break
            }
            tempAuth.push({
              auth: item.Auth,
              className: classNameT,
              name: nameT,
              isFinish: 0,
              desc: item.DiscountDesc,
              isShow: true,
            })
          })
        }

        if (data.IsSupportSpecailRegion) {
          if (curHandle.data.carInputType == 1 && curHandle.data.isFirst) {
            curHandle.setData({
              isUseHM: true,
              plateNoHM: curHandle.data.defaultPlate,
              isDisableHM: curHandle.data.defaultPlate === '',
            })
          }
        } else {
          curHandle.setData({
            isUseHM: false,
            plateNoHM: '',
            isDisableHM: true,
            plateListHM: [],
          })
        }

        curHandle.setData({
          config: data,
          configAuthList: tempAuth,
          isSupportSpecailRegion: data.IsSupportSpecailRegion,
          // dfPlateNo: (curHandle.data.dfPlateNoT || ""),
          isWG: curHandle.checkUserDeductionTypes_No(data),
          // btnText: (curHandle.checkUserDeductionTypes_No(data) ? "确 认" : "确 认"),
          isFirst: false,
        })
      }
      curHandle.getCommonPlates()
    })
  },
  getOfflineOrderRecord () {
    const curHandle = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetOfflineOrderRecordV3'), postData).then(res => {
      if (res.d != null) {
        let data = res.d
        let deductionList = []
        data.OfflineOrderRecord != null && data.OrderRecordName != null && data.OfflineOrderRecord.forEach((i) => {
          if (data.OrderRecordName[i]) {
            deductionList.push({
              deductionType: i,
              deductionTypeString: data.OrderRecordName[i],
              isSelect: (curHandle.data.userDeductionTypes == null || util.inArray(curHandle.data.userDeductionTypes, i)),
            })
          }
        })
        if (curHandle.data.dfPlateNoT.length >= 7) {
          curHandle.setData({
            dfPlateNo: curHandle.data.dfPlateNoT,
            deductionList: deductionList,
            deduContent: (data.DeduContent || curHandle.data.DeduContent),
          })
        } else {
          curHandle.setData({
            deductionList: deductionList,
            deduContent: (data.DeduContent || curHandle.data.DeduContent),
          })
        }
      }
      // curHandle.getAuthConfig();
    })
  },
  getUserDeductionTypes () {
    const curHandle = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetUserDeductionTypes'), postData).then(res => {
      if (res.d != null) {
        let data = res.d
        curHandle.setData({
          userDeductionTypes: ((data.AllowOrderRecord != null && data.AllowOrderRecord) || []),
        })
      }
      curHandle.getOfflineOrderRecord()

    })
  },
  _tapEvent (e) {
    const curHandle = this
    let plateNo = e.detail.plateNo,
      isDisabled = e.detail.isDisabled, isCheck = false
    let initData = {
      plateNo: plateNo,
      // isDisable: isDisabled
    }
    if (!isDisabled && curHandle.checkUserDeductionTypes() && curHandle.data.deductionList.length > 0) {
      curHandle.data.stepData.isDedu = 1
      curHandle.data.stepData.isStep = 1
      initData.stepData = curHandle.data.stepData
      isCheck = true
    } else {
      initData.isDisable = isDisabled
    }
    curHandle.setData(initData, function () {
      if (isCheck) {
        setTimeout(function () {
          initData.isDisable = isDisabled
          curHandle.setData(initData)
        }, 1000)
      }
    })
  },
  selectDiscount: function (e) {
    const curHandle = this
    let deductionList = curHandle.data.deductionList,
      index = e.currentTarget.dataset.index
    deductionList[index].isSelect = !deductionList[index].isSelect
    curHandle.setData({
      deductionList: deductionList,
    })
  },
  checkWGAuth (arr, data) {
    // return arr != null && arr.length > 0 && (util.inArray(arr, 1) || util.inArray(arr, 2) || util.inArray(arr, 3) || util.inArray(arr, 4));
    return arr != null && arr.length > 0 && !(arr.length == 1 && util.inArray(arr, 0)) && (arr.length == 1 && util.inArray(arr, 3) && data.IsSupportRightsPay)
  },
  checkUserDeductionTypes_No (dfConfig) {
    const curHandle = this
    let data = dfConfig || curHandle.data.config || null
    return (data != null && data.IsSupportNoPwdPay && curHandle.checkWGAuth(data.AuthChannels, data))
    // return (data != null && data.IsSupportNoPwdPay && (util.inArray(data.AuthChannels, 1) || util.inArray(data.AuthChannels, 2)))
  },
  checkUserDeductionTypes () {
    const curHandle = this
    let data = curHandle.data.config || null
    // return (data != null && data.IsSupportNoPwdPay && (util.inArray(data.AuthChannels, 1) || util.inArray(data.AuthChannels, 2) || util.inArray(data.AuthChannels, 3) || util.inArray(data.AuthChannels, 4)) && data.IsSupportRightsPay)
    return (data != null && data.IsSupportNoPwdPay && !(data.AuthChannels.length == 1 && util.inArray(data.AuthChannels, 0)) && data.IsSupportRightsPay)
  },
  bindCar_Suc_528 () {
    const curHandle = this
    let data = curHandle.data.config
    if (curHandle.checkUserDeductionTypes()) {
      curHandle.bindUserDeductionTypes()
    } else if (data != null && data.IsSupportNoPwdPay && (util.inArray(data.AuthChannels, 1) || util.inArray(data.AuthChannels, 2))) {
      if (util.inArray(data.AuthChannels, 2)) {
        curHandle.gotoWeixin(true)
      } else {
        util.newGoToPage(util.createWholeUrl(`/${getApp().globalData.mallId}/BindCar/BindPayer?plateno=${encodeURIComponent(curHandle.data.plateNo)}`))
      }

      return
    } else {
      util.newGoToPage(util.createWholeUrl(`/${getApp().globalData.mallId}/BindCar/BindCarManage?pid=${this.data.pid}`), 'redirectTo')
      return
    }
  },
  bindCar_Suc () {
    if (this.checkUserDeductionTypes() && this.data.deductionList.length > 0) {
      this.bindUserDeductionTypes()
    } else if (this.checkUserDeductionTypes_No()) {
      common.saAddEventArg(this.data._btn_sadata_bindCar)
      let deductionTypeStrings = []
      // 绑车绑权益成功后卡片切换
      this.data.stepData.isShowCard = true
      this.data.stepData.isStep = 2
      this.setData({
        stepData: this.data.stepData,
        hasBtn: false,
        isOpre: false,
      })
      setTimeout(() => {
        this.data.stepData.isShowCardHide = true
        this.data.stepData.isPlate = 2
        this.data.stepData.isDedu = 2
        this.data.stepData.plateNo = this.data.plateNo
        this.data.stepData.deduList = deductionTypeStrings
        this.setData({
          stepData: this.data.stepData,
        })
        this.getWG()
      }, 1000)
    } else {
      common.saAddEventArg(this.data._btn_sadata_bindCar)
      util.newGoToPage(util.createWholeUrl(`/${getApp().globalData.mallId}/BindCar/BindCarManage?pid=${this.data.pid}`), 'redirectTo')
      setTimeout(() => {
        this.setData({
          isOpre: false,
        })
      }, 200)
    }
  },
  getAuthInfo (auth, index) {
    const curHandle = this
    let wx_mnp_openid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    let postData = {
      MallID: getApp().globalData.mallId,
      PlateNo: curHandle.data.plateNo,
      OpenId: auth == 7 ? wx_mnp_openid : curHandle.data.mCOpendID,
      auth: auth,
      isWXApp: true,
      wxappID: auth == 7 ? getApp().globalData.appId : '',
    }
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetBindCarAuthInfo'), postData).then(res => {
      console.log('/BindCar/GetBindCarAuthInfo', res)
      if (res.m == 1) {
        if (res.d != null && res.d.BindCarInfo != null && res.d.BindCarInfo.length > 0) {
          let first = res.d.BindCarInfo[0]
          if (first.PlateNo == curHandle.data.plateNo) {
            if (first.AuthChannel == auth) { // 查询的开通权益有返回
              curHandle.data.configAuthList[index].isFinish = 2
            } else {
              curHandle.data.configAuthList[index].isFinish = 1
            }
          }
        }
      } else {
        curHandle.data.configAuthList[index].isFinish = 1
      }
      curHandle.setData({
        [`configAuthList[${index}].isFinish`]: curHandle.data.configAuthList[index].isFinish,
      })
    }).catch(res => {
      curHandle.setData({
        [`configAuthList[${index}].isFinish`]: 1,
      })
    })
  },
  gotoOpen (e) {
    const curHandle = this
    let auth = e.currentTarget.dataset.auth
    let url = `/${getApp().globalData.mallId}/BindCar/BindPayer?authorDefault=${auth}&plateno=${encodeURIComponent(curHandle.data.plateNo)}&_token=${common.getCookie('_token')}`
    switch (auth) {
    case 1:
      curHandle.data.isWx = true
      util.newGoToPage(util.createWholeUrl(url))
      break
    case 2:
      curHandle.gotoWeixin()
      break
    case 7:
      curHandle.gotoWeixinPoint()
      break
    case 3:
      util.newGoToPage(util.createWholeUrl(`/${getApp().globalData.mallId}/BindCar/BindCarManage?pid=${curHandle.data.pid}&isShowDis=1`), 'redirectTo')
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
    let ReturnUrl = util.createWholeUrl(`/${getApp().globalData.mallId}/BindCar/BindCarManageCMB`)
    let NoticeUrl = util.apiPrefix('/BindCar/JDNetPaymentCallBack')
    let postData = {
      MallID: getApp().globalData.mallId,
      ReturnUrl: ReturnUrl,
      NoticeUrl: NoticeUrl,
    }
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetJDNetPayment'), postData).then(res => {
      if (util.isHasData(res)) {
        util.newGoToPage(res.d.url)
      }
    })
  },
  taskCheck () {
    const curHandle = this
    if (curHandle.data.checkInterval != null) {
      return
    }
    let isAllFinish = false
    curHandle.data.checkInterval = setInterval(function () {
      // curHandle.data.configAuthList.forEach((item, index) => {
      //    if(item.isFinish == 0){
      //      return false;
      //    }
      //    isAllFinish = true;
      // });
      isAllFinish = curHandle.data.configAuthList.filter(function (i) { return i.isFinish == 0 }).length == 0
      if (isAllFinish) {
        clearInterval(curHandle.data.checkInterval)
        curHandle.data.checkInterval = null
        isAllFinish = false
        console.log('curHandle.data.configAuthList', curHandle.data.configAuthList)
        let finished = curHandle.data.configAuthList.filter(function (i) { return i.isFinish == 2 })
        let isShowSuc = finished.length > 0
        curHandle.data.configAuthList.forEach((item, index) => {
          if (isShowSuc && item.isFinish != 2) {
            item.isShow = false
          }
        })
        curHandle.data.stepData.isShowSuc = isShowSuc
        curHandle.setData({
          stepData: curHandle.data.stepData,
          configAuthList: curHandle.data.configAuthList,
        })
        if (isShowSuc) {
          curHandle.pageScrollToBottom()
        }
      }
    }, 300)
  },
  getDisAuth (index) {
    // 权益停车，需要进行处理
    const curHandle = this
    let isFinish = curHandle.data.stepData.deduList.filter(x => x.isCheck).length > 0 ? 2 : 1
    curHandle.setIsFinishData(index, isFinish)
  },
  setIsFinishData (index, isFinish) {
    const curHandle = this
    curHandle.data.configAuthList[index].isFinish = isFinish
    curHandle.setData({
      configAuthList: curHandle.data.configAuthList,
    })
  },
  // 无感支付方式卡片
  getWG () {
    const curHandle = this
    curHandle.data.stepData.isShowDWrap = true
    curHandle.data.configAuthList.forEach((item, index) => {
      // 只有权益停车，需要进行处理
      if (item.auth == 3) {
        curHandle.getDisAuth(index)
      } else {
        curHandle.getAuthInfo(item.auth, index)
      }
    })
    setTimeout(function () {
      curHandle.setData({
        stepData: curHandle.data.stepData,
      })
    }, 1500)
    curHandle.taskCheck()
  },
  bindCarConfirm () {
    const plate = this.data.isUseHM ? this.data.plateNoHM.replace(/[^a-zA-Z0-9]/g, '').toUpperCase().slice(0, 10) : this.data.plateNo
    if (!this.data.confirmTextOrigin) {
      // 后台未配置确认文案时不弹空框，直接绑车
      this.bindCar()
      return
    }
    this.setData({
      showConfirm: true,
      confirmText: this.data.confirmTextOrigin.replace('{plateNo}', plate),
    })
  },
  bindCar () {
    if (this.data.isOpre) return
    if (this.data.isUseHM) {
      if (this.data.isDisableHM) return

      const plate = this.data.plateNoHM.replace(/[^a-zA-Z0-9]/g, '').toUpperCase().slice(0, 10) // 港澳车牌数字+大写字母，最多10位
      if (plate) {
        this.data._btn_sadata_bindCar.plate_no = plate
        this.handleBindCar({
          plateNo: plate,
          success: () => {
            util.newGoToPage(util.createWholeUrl(`/${getApp().globalData.mallId}/BindCar/BindCarManage?pid=${this.data.pid}`), 'redirectTo')
            setTimeout(() => {
              this.setData({
                isOpre: false,
              })
            }, 200)
          },
        })
      } else {
        common.showToast('车牌号输入有误')
      }
    } else {
      if (this.data.isDisable || this.data.plateNo == '' || this.data.plateNo.length < 7) return
      this.data._btn_sadata_bindCar.plate_no = this.data.plateNo
      this.handleBindCar({
        plateNo: this.data.plateNo,
        success: () => {
          this.bindCar_Suc()
        },
      })
    }
  },
  async handleBindCar (options) {
    this.setData({
      isOpre: true,
    })
    this.setData({
      showConfirm: false,
    })
    // 请求订阅消息
    const applyId = await this.requestSubscribeMessageByMsgkey(301)

    util.invokeAPI_Util(util.apiPrefix('/BindCar/BindCarV3'), {
      MallID: getApp().globalData.mallId,
      OpenId: this.data.mCOpendID,
      CarInputType: this.data.isUseHM ? 1 : 0,
      PlateNo: options.plateNo,
      AuthApplyId: applyId || '',
    }).then(res => {
      if (res.m == 1) {
        options.success && options.success()
      } else {
        setTimeout(() => {
          this.setData({
            isOpre: false,
          })
        }, 200)
        if (res.m == 1155 || res.m == 1162) {
          if (res.m == 1155) {
            this.setData({
              showBindErrorModal: true,
              hasBindMobile: res.d.Mobile || '',
              serviceTel: res.d.Tel || '',
            })
            return
          }
          if (res.m == 1162) {
            let url = util.createWholeUrl(`/${getApp().globalData.mallId}/BindCar/BindCarManage?pid=${this.data.pid}`)
            let content_modal = '您本月绑定车辆次数已达上限，请下月再绑定'
            this.setData({
              isShow_modal: true,
              isShowTitle_modal: false,
              title_modal: '',
              content_modal: content_modal,
              bttype_modal: 1,
              confirmText_modal: '确认',
              ywtype_modal: 0,
              url_modal: url,
            })
          }
        } else {
          util.newGoToPage(util.createWholeUrl(`/${getApp().globalData.mallId}/Error/Error?msg=` + '抱歉，您绑定的车牌已达到上限。返回后请在车辆管理中管理您的车牌'))
        }
      }
    }).catch(res => {
      setTimeout(() => {
        this.setData({
          isOpre: false,
        })
      }, 200)
      if (res.m == 1155 || res.m == 1162 || res.m == 1156) {
        if(res.m == 1155) {
          this.setData({
            showBindErrorModal: true,
            hasBindMobile: res.d.Mobile || '',
            serviceTel: res.d.Tel || '',
          })
          return
        }
        let content_modal = ''
        if (res.m == 1162) {
          content_modal = '您本月绑定车辆次数已达上限，请下月再绑定'
        } else if (res.m == 1156) {
          content_modal = '抱歉，您绑定的车牌已达到上限。返回后请在车辆管理中管理您的车牌'
        }
        let url = util.createWholeUrl(`/${getApp().globalData.mallId}/BindCar/BindCarManage?pid=${this.data.pid}`)
        this.setData({
          isShow_modal: true,
          isShowTitle_modal: false,
          title_modal: '',
          content_modal: content_modal,
          bttype_modal: 1,
          confirmText_modal: '确认',
          ywtype_modal: 0,
          url_modal: url,
        })
      } else {
        util.newGoToPage(util.createWholeUrl(`/${getApp().globalData.mallId}/Error/Error?msg=${res.e || '抱歉，您绑定的车牌已达到上限。返回后请在车辆管理中管理您的车牌'}`))
        return
      }
    })
  },
  gotoWeixinPoint (isOpen) {
    const curhandle = this
    let plate_number = curhandle.data.plateNo
    let plate_color = plate_number.length == 8 ? 'GREEN' : 'BLUE'
    let wx_mnp_openid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    let postData = {
      MallID: curhandle.data.mallID,
      OpenId: wx_mnp_openid,
      PlateNo: plate_number,
      isWXApp: true,
      wxappID: getApp().globalData.appId,
      needQueryState: false,
    }
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetBindCarWeixinPoint'), postData).then(res => {
      if (util.isHasData(res)) {
        let pathRes = res.d.WeixinPath, length = pathRes.split('?').length, wxPath = length > 1 ? pathRes.split('?')[1] : pathRes
        curhandle.data.weixinPointPath = (length > 1 ? pathRes.split('?')[0] : curhandle.data.weixinPathDefault)
        curhandle.data.weixinPath = wxPath
        curhandle.weixinPointAuth()
      }
    })
  },
  weixinPointAuth: function () {
    var curhandle = this
    let plate_number = curhandle.data.plateNo
    let plate_color = plate_number.length == 8 ? 'GREEN' : 'BLUE'
    let wx_openid = common.getWxOpenId()
    let wx_mnp_openid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    // 微信授权要求的格式
    var params = {
      mchid: curhandle.getParamsFromWeixinPath('mch_id'),
      sub_mchid: curhandle.getParamsFromWeixinPath('sub_mch_id'),
      openid: wx_mnp_openid,
      plate_number: plate_number,
      plate_color: plate_color,
      trade_scene: 'PARKING',
    }
    console.log(params)
    console.log(curhandle.data.weixinPointPath)
    wx.navigateToMiniProgram({
      appId: 'wxbcad394b3d99dac9',
      path: curhandle.data.weixinPointPath,
      extraData: params,
      success () {
        // dosomething
        curhandle.data.isWx = true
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
  },
  gotoWeixin (isOpen) {
    const curHandle = this
    var postData = {
      MallID: getApp().globalData.mallId,
      OpenId: curHandle.data.mCOpendID,
      PlateNo: curHandle.data.plateNo,
      isWXApp: true,
      // isConvOpenId: true,
      needQueryState: true,
    }
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetBindCarWeixin'), postData).then(res => {
      if (util.isHasData(res)) {
        let pathRes = res.d.WeixinPath, length = pathRes.split('?').length, wxPath = length > 1 ? pathRes.split('?')[1] : pathRes
        curHandle.data.weixinPathPass = (length > 1 ? pathRes.split('?')[0] : curHandle.data.weixinPathDefault)
        curHandle.data.weixinPath = wxPath
        curHandle.weixinAuth()
      }
    })
  },
  weixinAuth: function () {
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
      // openid: curhandle.getParamsFromWeixinPath("openid"),// "oMSSxt2KTJ-fhHzptPDRiZSWge4"//curhandle.data.openid
      // sub_openid: curhandle.getParamsFromWeixinPath("sub_openid"),
      plate_number: curhandle.data.plateNo,
    }
    if (curhandle.getParamsFromWeixinPath('sub_openid') != '' && curhandle.getParamsFromWeixinPath('sub_openid') != 'null') {
      params['sub_openid'] = curhandle.getParamsFromWeixinPath('sub_openid')
    } else {
      params['openid'] = curhandle.getParamsFromWeixinPath('openid')
    }
    console.log(params)
    console.log(curhandle.data.weixinPathPass)
    wx.navigateToMiniProgram({
      appId: 'wxbcad394b3d99dac9',
      extraData: params,
      path: curhandle.data.weixinPathPass,
      // path:"views/park/CallBack/WXNoSecParking",
      success: function () {
        console.log('success')
        curhandle.data.isWx = true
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
    var weixinPath = `&${this.data.weixinPath}&`
    var reg = new RegExp(`&${param}=.*?&`)
    var res = String(weixinPath.match(reg))
    return res.replace(`${param}=`, '').replace(/&/g, '')
  },
  bindUserDeductionTypes () {
    const curHandle = this
    let deductionTypes = [], deductionTypeStrings = []
    curHandle.data.deductionList.forEach((i) => {
      if (i.isSelect) {
        deductionTypes.push(i.deductionType)
        deductionTypeStrings.push({
          name: i.deductionTypeString,
          isCheck: true,
        })
      } else {
        deductionTypeStrings.push({
          name: i.deductionTypeString,
          isCheck: false,
        })
      }
    })
    this.data._btn_sadata_bindCar.discount_list = deductionTypeStrings
    common.saAddEventArg(curHandle.data._btn_sadata_bindCar)
    util.invokeAPI_Util(util.apiPrefix('/BindCar/BindUserDeductionTypesV3'), {
      MallID: getApp().globalData.mallId,
      AllowDeductionTypes: JSON.stringify(deductionTypes),
    }).then(res => {
      // 绑车绑权益成功后卡片切换
      curHandle.data.stepData.isShowCard = true
      curHandle.data.stepData.isStep = 2
      curHandle.setData({
        stepData: curHandle.data.stepData,
        hasBtn: false,
        isOpre: false,
      }, function () {
        setTimeout(function () {
          curHandle.data.stepData.isShowCardHide = true
          curHandle.data.stepData.isPlate = 2
          curHandle.data.stepData.isDedu = 2
          curHandle.data.stepData.plateNo = curHandle.data.plateNo
          curHandle.data.stepData.deduList = deductionTypeStrings
          curHandle.setData({
            stepData: curHandle.data.stepData,
          })
          curHandle.getWG()
        }, 200)
      })
    }).catch(() => {
      curHandle.setData({
        isOpre: false,
      })
    })
  },
  history_tap (e) {
    if (this.data.isUseHM) {
      this.setData({
        plateNoHM: e.currentTarget.dataset.plateno,
        isDisableHM: false,
      })
    } else {
      this.setData({
        dfPlateNo: e.currentTarget.dataset.plateno,
      })
    }
  },
  modal_confirm (e) {
    let url = e.currentTarget.dataset.url, ywtype = e.currentTarget.dataset.ywtype
    const curHandle = this
    curHandle.setData({
      isShow_modal: false,
    })
    if (ywtype == 0 && url != '') {
      util.newGoToPage(url)
    }
  },
  delPlate (e) {
    var postData = {
      MallID: getApp().globalData.mallId,
      ParkID: this.data.pid,
      UID: this.uid,
      OpenID: this.data.openid,
      UUID: common.getLigthUID(),
      CarInputType: this.data.isUseHM ? 1 : 0,
    }
    util.invokeAPI_Task(util.apiPrefix('/ParkFee/DelCommonPlates'), postData, {
      successCallback: (res) => {
        if (this.data.isUseHM) {
          this.setData({
            plateListHM: [],
          })
        } else {
          this.setData({
            plateList: [],
          })
        }
      },
      errorCallback: function (res) { },
    })
  },
  bindFinish (e) {
    let pages = getCurrentPages()
    if (pages.length >= 2) {
      let prevpage = pages[pages.length - 2]
      util.newGoToPage(prevpage.pageUrl, 'redirectTo')
    } else {
      util.newGoToPage(util.createWholeUrl(`/${getApp().globalData.mallId}/BindCar/BindCarManage?pid=${this.data.pid}`), 'redirectTo')
    }
  },
  handleFocusPlate () {
    this.setData({
      isActivePlate: true,
    })
  },
  handleBlurPlate () {
    this.setData({
      isActivePlate: false,
    })
  },
  handlePlateInput (e) {
    this.setData({
      plateNoHM: e.detail.value.toUpperCase(),
      isDisableHM: e.detail.value === '',
    })
  },
  handleSwitchRegion () {
    this.setData({
      isUseHM: !this.data.isUseHM,
    }, () => {
      if (this.data.isUseHM) {
        this.setData({
          plateNoHM: '',
          isDisableHM: true,
        })
      }
      this.getCommonPlates()
    })
  },
  handleCloseModal () {
    this.setData({
      showBindErrorModal: false,
      isShow_modal: false,
      showConfirm: false,
    })
  },
  handleCallPhone () {
    wx.makePhoneCall({
      phoneNumber: this.data.serviceTel,
    })
  },
  modal_cancel () { 
    this.setData({
      isShow_modal: false,
      showConfirm: false,
    })
  },
}))