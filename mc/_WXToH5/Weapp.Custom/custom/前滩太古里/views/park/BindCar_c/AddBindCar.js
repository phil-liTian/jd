// views/park/BindCar/AddBindCar.js
var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const weixinPointAuth = require('./weixinPointAuth')
const { getUserPlateNo } = require('../../../extra/apis/bindCar')
Page(
  master.build({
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
      configAuthList: [], // 商场开启无感权益信息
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
      subscribeMessageConfig: [
        {
          msgkey: 301,
          template: null,
        },
      ],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      if (!this.options.parkType) {
        this.options.parkType = 0
      }
      console.log('AddBindCar options', options)
      this.setData({
        mallID: getApp().globalData.mallId,
        dfPlateNoT: decodeURIComponent(options.plate || ''),
        formanage: options.formanage || false,
        isSupportNoPwdPay: (options.isSupportNoPwdPay || 'false') == 'true',
        weixinPath: options.weixinPath || '',
        oMCOpendID: options.MCOpendID || '',
        pid: options.pid || 0,
      })
      const curHandle = this
      if (curHandle.data.env) {
        this._getMCOpenid()
      }
      curHandle.getHistoryPlate()
    },
    getHistoryPlate () {
      const list = JSON.parse(wx.getStorageSync('history_plates') || '[]')
      this.setData({
        plateList: list.slice(1),
        dfPlateNo: list.length > 0 ? list[0] : '沪',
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
      // util.invokeAPI_Util(util.apiPrefix('/BindCar/GetParkAuthConfig'), { MallID: getApp().globalData.mallId, ParkID: curHandle.data.pid }).then(res => {
      //   curHandle._GetParkAuthConfig_Suc_Handle(res);
      // });
    },
    _GetParkAuthConfig_Suc_Handle (res) {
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
      // this.getCommonPlates();
      // this.getAuthConfig();
    },
    // 获取容器高度，使页面滚动到容器底部
    pageScrollToBottom: function () {
      setTimeout(() => {
        wx.createSelectorQuery()
          .select('#j_page')
          .boundingClientRect(function (rect) {
            if (rect != null) {
              // 使页面滚动到底部
              wx.pageScrollTo({
                scrollTop: rect.bottom,
              })
            }
          })
          .exec()
      }, 800)
    },
    getUserPlateNo () {
      getUserPlateNo({
        parkType: this.options.parkType,
      }).then(res => {
        if (res.d && res.m && res.noPwdPayUseStatus === 1) {
        }
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function (res) {
      // 从微信支付分授权小程序返回
      if (res?.scene === 1038) {
        // 场景值1038：从被打开的小程序返回
        const { appId } = res.referrerInfo
        if (appId === 'wxbcad394b3d99dac9') {
          // appId为wxbcad394b3d99dac9：从车主小程序跳转回来
          this.setData({
            'stepData.isShowDWrap': true,
          })
          return
        }
      }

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
      if (curHandle.data.isWx || curHandle.data.isBack) {
        // 跳去其他授权页，返回时候为true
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

      // this.getCommonPlates();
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
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    // onPullDownRefresh: function() {

    // },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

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
        parkType: this.options.parkType,
      }
      util.invokeAPI_Util(util.apiPrefix('/ParkFee/GetCommonPlateListV2'), postData).then(res => {
        if (res.d != null) {
          let data = res.d
          console.log(
            ' (curHandle.data.dfPlateNoT || data.DefaultPlateNo || data.DefaultProvince || curHandle.data.dProvice)',
            curHandle.data.dfPlateNoT || data.DefaultPlateNo || data.DefaultProvince || curHandle.data.dProvice
          )
          if (curHandle.data.dfPlateNoT.length >= 7) {
            curHandle.setData({
              plateList: data.PlateNoList != null ? data.PlateNoList.slice(0, 3) : [],
              defaultProvince: data.DefaultProvince || curHandle.data.dProvice,
            })
          } else {
            curHandle.setData({
              plateList: data.PlateNoList != null ? data.PlateNoList.slice(0, 3) : [],
              dfPlateNo: curHandle.data.dfPlateNoT || data.DefaultPlateNo || data.DefaultProvince || curHandle.data.dProvice,
              defaultProvince: data.DefaultProvince || curHandle.data.dProvice,
            })
          }
        }
        curHandle.getUserDeductionTypes()
      })
    },
    getAuthConfig () {
      const curHandle = this
      let postData = {
        MallID: getApp().globalData.mallId,
        parkType: this.options.parkType,
      }
      util.invokeAPI_Util(util.apiPrefix('/BindCar/GetAuthConfig_min'), postData).then(res => {
        console.log('/BindCar/GetAuthConfig_min', res)
        if (res.d) {
          let data = res.d
          let tempAuth = [] // 设置无感停车支付方式
          if (data && data.AuthChannels && data.AuthChannels.length > 0) {
            /* todo 只支持微信分支付 */
            data.AuthInfos.filter(n => n.Auth === 7).forEach(item => {
              let classNameT = '',
                nameT = item.Name
              switch (item.Auth) {
                case 1:
                  classNameT = 'zfbicon'
                  nameT = nameT || '支付宝'
                  break
                case 2:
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
          curHandle.setData({
            config: data,
            configAuthList: tempAuth,
            // dfPlateNo: (curHandle.data.dfPlateNoT || ""),
            isWG: curHandle.checkUserDeductionTypes_No(data),
            btnText: curHandle.checkUserDeductionTypes_No(data) ? '确 认' : '确 认',
          })
        }
      })
    },
    getOfflineOrderRecord () {
      const curHandle = this
      let postData = {
        MallID: getApp().globalData.mallId,
        parkType: this.options.parkType,
      }
      util.invokeAPI_Util(util.apiPrefix('/BindCar/GetOfflineOrderRecordV3'), postData).then(res => {
        if (res.d != null) {
          let data = res.d
          let deductionList = []
          data.OfflineOrderRecord != null &&
            data.OrderRecordName != null &&
            data.OfflineOrderRecord.forEach(i => {
              if (data.OrderRecordName[i]) {
                deductionList.push({
                  deductionType: i,
                  deductionTypeString: data.OrderRecordName[i],
                  isSelect: curHandle.data.userDeductionTypes == null || util.inArray(curHandle.data.userDeductionTypes, i),
                })
              }
            })
          if (curHandle.data.dfPlateNoT.length >= 7) {
            curHandle.setData({
              dfPlateNo: curHandle.data.dfPlateNoT,
              deductionList: deductionList,
              deduContent: data.DeduContent || curHandle.data.DeduContent,
            })
          } else {
            curHandle.setData({
              deductionList: deductionList,
              deduContent: data.DeduContent || curHandle.data.DeduContent,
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
        parkType: this.options.parkType,
      }
      util.invokeAPI_Util(util.apiPrefix('/BindCar/GetUserDeductionTypes'), postData).then(res => {
        if (res.d != null) {
          let data = res.d
          curHandle.setData({
            userDeductionTypes: (data.AllowOrderRecord != null && data.AllowOrderRecord) || [],
          })
        }
        curHandle.getOfflineOrderRecord()
      })
    },
    _tapEvent (e) {
      const curHandle = this
      let plateNo = e.detail.plateNo,
        isDisabled = e.detail.isDisabled,
        isCheck = false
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
      return (
        arr != null && arr.length > 0 && !(arr.length == 1 && util.inArray(arr, 0)) && !(arr.length == 1 && util.inArray(arr, 3) && data.IsSupportRightsPay)
      )
    },
    checkUserDeductionTypes_No (dfConfig) {
      const curHandle = this
      let data = dfConfig || curHandle.data.config || null
      return data && data.IsSupportNoPwdPay && curHandle.checkWGAuth(data.AuthChannels, data)
      // return (data != null && data.IsSupportNoPwdPay && (util.inArray(data.AuthChannels, 1) || util.inArray(data.AuthChannels, 2)))
    },
    checkUserDeductionTypes () {
      const curHandle = this
      let data = curHandle.data.config || null
      // return (data != null && data.IsSupportNoPwdPay && (util.inArray(data.AuthChannels, 1) || util.inArray(data.AuthChannels, 2) || util.inArray(data.AuthChannels, 3) || util.inArray(data.AuthChannels, 4)) && data.IsSupportRightsPay)
      return data != null && data.IsSupportNoPwdPay && !(data.AuthChannels.length == 1 && util.inArray(data.AuthChannels, 0)) && data.IsSupportRightsPay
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
          util.newGoToPage(
            util.createWholeUrl(
              `/${ 
                getApp().globalData.mallId 
                }/BindCar/BindPayer?parkType=${curHandle.options.parkType}&plateno=${ 
                encodeURIComponent(curHandle.data.plateNo)}`
            )
          )
        }

        return
      } else {
        util.newGoToPage(util.createWholeUrl(`/${getApp().globalData.mallId}/BindCar/BindPayer?parkType=${curHandle.options.parkType}`), 'redirectTo')
        return
      }
    },
    bindCar_Suc () {
      const curHandle = this
      if (curHandle.checkUserDeductionTypes() && curHandle.data.deductionList.length > 0) {
        curHandle.bindUserDeductionTypes()
      } else if (curHandle.checkUserDeductionTypes_No()) {
        common.saAddEventArg(this.data._btn_sadata_bindCar)
        let deductionTypeStrings = []
        // 绑车绑权益成功后卡片切换
        curHandle.data.stepData.isShowCard = true
        curHandle.data.stepData.isStep = 2
        curHandle.setData({
          stepData: curHandle.data.stepData,
          hasBtn: false,
        })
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
        }, 1000)
      } else {
        wx.navigateBack()
        // const { mallId } = getApp().globalData
        // const { parkType, isSupportNoPwdPayOptions } = curHandle.options
        // const { pid } = curHandle.data
        // common.saAddEventArg(curHandle.data._btn_sadata_bindCar)
        // util.newGoToPage(
        //   util.createWholeUrl(`/${mallId}/BindCar/BindCarManage?parkType=${parkType}&pid=${pid}&isSupportNoPwdPayOptions=${isSupportNoPwdPayOptions}`),
        //   'redirectTo',
        // )
      }
    },
    getAuthInfo (auth, index) {
      const curHandle = this
      let postData = {
        MallID: getApp().globalData.mallId,
        PlateNo: curHandle.data.plateNo,
        OpenId: curHandle.data.mCOpendID,
        parkType: this.options.parkType,
        auth: auth,
      }
      util
        .invokeAPI_Util(util.apiPrefix('/BindCar/GetBindCarAuthInfo'), postData)
        .then(res => {
          console.log('/BindCar/GetBindCarAuthInfo', res)
          if (res.m == 1) {
            if (res.d != null && res.d.BindCarInfo != null && res.d.BindCarInfo.length > 0) {
              let first = res.d.BindCarInfo[0]
              if (first.PlateNo == curHandle.data.plateNo) {
                if (first.AuthChannel == auth) {
                  // 查询的开通权益有返回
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
        })
        .catch(res => {
          curHandle.setData({
            [`configAuthList[${index}].isFinish`]: 1,
          })
        })
    },
    gotoOpen (e) {
      const curHandle = this
      let auth = e.currentTarget.dataset.auth
      let url = `/${getApp().globalData.mallId}/BindCar/BindPayer?parkType=${curHandle.options.parkType}&authorDefault=${auth}&plateno=${encodeURIComponent(
        curHandle.data.plateNo
      )}&_token=${common.getCookie('_token')}`
      const { parkType, isSupportNoPwdPayOptions } = curHandle.options
      const { mallId } = getApp().globalData
      switch (auth) {
        case 1:
          curHandle.data.isWx = true
          util.newGoToPage(util.createWholeUrl(url))
          break
        case 2:
          curHandle.gotoWeixin()
          break
        case 3:
          util.newGoToPage(
            util.createWholeUrl(`/${mallId}/BindCar/BindCarManage?parkType=${parkType}&isShowDis=1&isSupportNoPwdPayOptions=${isSupportNoPwdPayOptions}`),
            'redirectTo'
          )
          break
        case 4:
          util.newGoToPage(util.createWholeUrl(url))
          break
        case 6:
          util.newGoToPage(util.createWholeUrl(url))
          break
        case 7:
          weixinPointAuth.gotoWxPointOpen(
            {
              plateNo: this.data.plateNo,
            },
            this.data.weixinPathDefault
          )
          break
      }
    },
    gotoJD () {
      // const curHandle = this
      let ReturnUrl = util.createWholeUrl(`/${getApp().globalData.mallId}/BindCar/BindCarManageCMB`)
      let NoticeUrl = util.apiPrefix('/BindCar/JDNetPaymentCallBack')
      let postData = {
        MallID: getApp().globalData.mallId,
        ReturnUrl: ReturnUrl,
        parkType: this.options.parkType,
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
        isAllFinish =
          curHandle.data.configAuthList.filter(function (i) {
            return i.isFinish == 0
          }).length == 0
        if (isAllFinish) {
          clearInterval(curHandle.data.checkInterval)
          curHandle.data.checkInterval = null
          isAllFinish = false
          console.log('curHandle.data.configAuthList', curHandle.data.configAuthList)
          let finished = curHandle.data.configAuthList.filter(function (i) {
            return i.isFinish == 2
          })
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
    bindCar () {
      const curHandle = this
      if (curHandle.data.isDisable || !curHandle.data.plateNo || curHandle.data.plateNo.length < 7 || curHandle.data.isOpre) {
        return
      }
      this.data._btn_sadata_bindCar.plate_no = curHandle.data.plateNo
      curHandle.data.isOpre = true

      const postData = {
        mallID: curHandle.data.mallID,
        uuid: common.getLigthUID(),
        plateNo: curHandle.data.plateNo,
        parkType: this.options.parkType,
      }
      const api = `${getApp().globalData.domain}api/taikooli/Park/AddUserPlateNo`
      common.invokeAPI(api, postData, {
        isShowLoading: true,
        successCallback: res => {
          curHandle.data.isOpre = false
          if (res.d || res.m) {
            wx.navigateBack()
            // curHandle.bindCar_Suc()
            // curHandle.data.plateInfo = {
            //   plateNo: curHandle.data.plateNo,
            //   id: res.d,
            // }
          }
        },
        errorCallback: err => {
          curHandle.data.isOpre = false
          wx.hideLoading({
            complete () {
              common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e, false)
            },
          })
        },
      })

      // util.invokeAPI_Util(util.apiPrefix('/BindCar/BindCarV3'), {
      //   MallID: getApp().globalData.mallId,
      //   PlateNo: curHandle.data.plateNo,
      //   OpenId: curHandle.data.mCOpendID
      // }).then(res => {
      //   console.log(res);
      //   curHandle.data.isOpre = false;
      //   if(res.m == 1){
      //     //curHandle.bindCar_Suc_528();
      //     curHandle.bindCar_Suc();
      //   }else{
      //     if (res.m == 1155 || res.m == 1162) {
      //       let url = util.createWholeUrl("/" + getApp().globalData.mallId + "/BindCar/BindCarManage"), content_modal = (res.m == 1155 ? "该车牌已被绑定，如有疑问请前往商场服务台咨询" : "您本月绑定车辆次数已达上限，请下月再绑定");
      //       curHandle.setData({
      //         isShow_modal: true,
      //         isShowTitle_modal: false,
      //         title_modal: '',
      //         content_modal: content_modal,
      //         bttype_modal: 1,
      //         confirmText_modal: '确认',
      //         ywtype_modal: 0,
      //         url_modal: url
      //       });
      //     }
      //     else {
      //       util.newGoToPage(util.createWholeUrl("/" + getApp().globalData.mallId +"/Error/Error?msg=" + "抱歉，您绑定的车牌已达到上限。返回后请在车辆管理中管理您的车牌"));
      //       return;
      //     }
      //   }
      // }).catch(res => {
      //   if (res.m == 1155 || res.m == 1162 || res.m == 1156) {
      //     let url = util.createWholeUrl("/" + getApp().globalData.mallId + "/BindCar/BindCarManage"), content_modal = '该车牌已被绑定，如有疑问请前往商场服务台咨询';
      //     if(res.m == 1162) {
      //       content_modal = '您本月绑定车辆次数已达上限，请下月再绑定'
      //     } else if (res.m == 1156) {
      //       content_modal = '抱歉，您绑定的车牌已达到上限。返回后请在车辆管理中管理您的车牌'
      //     }
      //     curHandle.setData({
      //       isShow_modal: true,
      //       isShowTitle_modal: false,
      //       title_modal: '',
      //       content_modal: content_modal,
      //       bttype_modal: 1,
      //       confirmText_modal: '确认',
      //       ywtype_modal: 0,
      //       url_modal: url
      //     });
      //   }
      //   else {
      //     util.newGoToPage(util.createWholeUrl("/" + getApp().globalData.mallId +"/Error/Error?msg=" + (res.e || "抱歉，您绑定的车牌已达到上限。返回后请在车辆管理中管理您的车牌")));
      //     return;
      //   }
      // })
    },
    gotoWeixin (isOpen) {
      const curHandle = this
      var postData = {
        MallID: getApp().globalData.mallId,
        OpenId: curHandle.data.mCOpendID,
        PlateNo: curHandle.data.plateNo,
        parkType: this.options.parkType,
        isWXApp: true,
        // isConvOpenId: true,
        needQueryState: true,
      }
      util.invokeAPI_Util(util.apiPrefix('/BindCar/GetBindCarWeixin'), postData).then(res => {
        if (util.isHasData(res)) {
          let pathRes = res.d.WeixinPath,
            length = pathRes.split('?').length,
            wxPath = length > 1 ? pathRes.split('?')[1] : pathRes
          curHandle.data.weixinPathPass = length > 1 ? pathRes.split('?')[0] : curHandle.data.weixinPathDefault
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
      let deductionTypes = [],
        deductionTypeStrings = []
      curHandle.data.deductionList.forEach(i => {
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
      util
        .invokeAPI_Util(util.apiPrefix('/BindCar/BindUserDeductionTypesV3'), {
          MallID: getApp().globalData.mallId,
          AllowDeductionTypes: JSON.stringify(deductionTypes),
          parkType: curHandle.options.parkType,
        })
        .then(res => {
          // 绑车绑权益成功后卡片切换
          curHandle.data.stepData.isShowCard = true
          curHandle.data.stepData.isStep = 2
          curHandle.setData(
            {
              stepData: curHandle.data.stepData,
              hasBtn: false,
            },
            function () {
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
            }
          )
          // setTimeout(function(){
          //   curHandle.data.stepData.isShowCardHide = true;
          //   curHandle.data.stepData.isPlate = 2;
          //   curHandle.data.stepData.isDedu = 2;
          //   curHandle.data.stepData.plateNo = curHandle.data.plateNo;
          //   curHandle.data.stepData.deduList = deductionTypeStrings;
          //   curHandle.setData({
          //     stepData: curHandle.data.stepData,
          //   });
          //   curHandle.getWG();
          // },1000);
        })
    },
    history_tap (e) {
      this.setData({
        dfPlateNo: e.currentTarget.dataset.plateno,
      })
    },
    modal_confirm (e) {
      let url = `${e.currentTarget.dataset.url.includes('?') ? `${e.currentTarget.dataset.url}&` : `${e.currentTarget.dataset.url}?`}parkType=${
          this.options.parkType
        }`,
        ywtype = e.currentTarget.dataset.ywtype
      const curHandle = this
      curHandle.setData({
        isShow_modal: false,
      })
      if (ywtype == 0 && url != '') {
        util.newGoToPage(url)
      }
    },
    delPlate (e) {
      const curhandle = this

      curhandle.setData({
        plateList: [],
      })

      wx.removeStorage({
        key: 'history_plates',
      })

      // var postData = {
      //   MallID: getApp().globalData.mallId,
      //   ParkID: curhandle.data.pid,
      //   UID: curhandle.uid,
      //   OpenID: curhandle.data.openid,
      // };
      // util.invokeAPI_Task(util.apiPrefix("/ParkFee/DelCommonPlates"), postData, {
      //   successCallback: function (res) {
      //   },
      //   errorCallback: function (res) {
      //   }
      // });
    },
    bindFinish () {
      let pages = getCurrentPages()
      if (pages.length >= 2) {
        let prevpage = pages[pages.length - 2]
        util.newGoToPage(prevpage.pageUrl, 'redirectTo')
      } else {
        const { mallId } = getApp().globalData
        const { parkType, isSupportNoPwdPayOptions } = this.options
        const { pid } = this.data
        util.newGoToPage(
          util.createWholeUrl(`/${mallId}/BindCar/BindCarManage?parkType=${parkType}&pid=${pid}&isSupportNoPwdPayOptions=${isSupportNoPwdPayOptions}`),
          'redirectTo'
        )
      }
    },
  })
)
