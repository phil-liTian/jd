const { formatNonZeroMoney } = require('../../../../extra/extraUtils/money')
// views/park/ParkFee/FeeDetails/FeeDetails.js
var util = require('../../utils/util.js')
import { encryptJson } from '../../../../utils/util/util.js'
import WxCountUp from '../../utils/WxCountUp.js'
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const basicData = require('../../../../utils/app/basicData.js')
const auth = require('../../../../utils/auth/auth.js')
const getLightUser = require('../../../../utils/userInfo/lightUser.js')
const tdSdk = require('../../../../utils/util/tdSdk.js')
const siteCommon = require('../../../../utils/config/site.js')

const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      headTitle: '停车信息',
      plate: '',
      barcode: '',
      intervalTask: null,
      isOprate: false,
      infoItem: {},
      isDialogShow_CC: false,
      waitOrder: {},
      needPay: 0,
      isShow_modal: false,
      content_modal: '',
      isShowTitle_modal: false,
      title_modal: '',
      bttype_modal: 1,
      cancelText_modal: '取消',
      confirmText_modal: '确认',
      waitId: 0,
      isShowPhone: false,
      isBtnDisWrapShow: false,
      feeLoading: true,
      isShow_Pay: false,
      //埋点信息
      _st_data: {
        _cp: 'ParkFee/FeeDetails',
        _tit: '停车信息',
      },
      discountClick: false, //优惠提示控制
      isTip: false,
      mCOpendID: '',
      needPayAmount: '0.00',
      //查费任务
      intervalTaskGetFee: null,
      _btn_sadata_payOrder: {
        _btnEvent: 'parking_fee_confirm',
        payment_method: '',
        payment_discount: '',
        payment_cash: '',
        event_type: 'click',
      },
      extraData: {},
      refreshData: {},
      discountHeaderActionText: '',
      discountHeaderActionUrl: '',
      shareData: {
        ShareTitle: '停车信息',
      },
      msgApplyId: '',
      //微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 300,
          template: null,
        },
      ],
      dcTopHeight: 0,
      carInputType: 0,
      showLoginBtn: false,
      wxpToken: '',
      from: '',
      fromAppLiteType: 0,
      riskVerifyData: {}, // 风控校验参数
      isFirstIn: true,
      tipsTopStyle: '',
    },
    async onLoad (options) {
      await this.userHelp()
      this.countUp = new WxCountUp('needPayAmount', 0, { decimalPlaces: 2, duration: 0.5 }, this)
      this.setData({
        mallID: getApp().globalData.mallId,
        pid: parseInt(options.pid || 0),
        plate: decodeURIComponent(options.plate || ''),
        from: decodeURIComponent(options.from || ''),
        barcode: decodeURIComponent(options.barcode || ''),
        wxpToken: decodeURIComponent(options.wxp_token || ''),
        oMCOpendID: options.MCOpendID || '',
        carInputType: options.carInputType || 0,
        tipsTopStyle: `top:${44 + getApp().globalData.statusBarHeight}px;`,
      })
      if (options.from === 'vehicle_parking_order') {
        this.data.fromAppLiteType = 1
      }
      if (this.data.env) {
        this._getMCOpenid()
      }
      if (this.data.isFirstIn) {
        this.data.isFirstIn = false
        this.getUUID()
        util.getCustomized(this)
      }
      if (!this.data.isShow_Pay) {
        this.first()
      }
      this.updateTopHeightLayout = () => {
        this.setData({
          dcTopHeight: this.calcTopHeight(486),
        })
      }

      wx.onWindowResize(this.updateTopHeightLayout)
    },
    onUnload () {
      this.updateTopHeightLayout && wx.offWindowResize(this.updateTopHeightLayout)
    },
    async onShow () {
      if (this.options.from === 'vehicle_parking_order') {
        this.setData({
          showLoginBtn: !common.isLogin(),
        })
      }
      this.setData({
        mallID: getApp().globalData.mallId,
        pid: parseInt(this.options.pid || 0),
        plate: decodeURIComponent(this.options.plate || ''),
        barcode: decodeURIComponent(this.options.barcode || ''),
        oMCOpendID: this.options.MCOpendID || '',
      })
      if (!this.data.isFirstIn) {
        await this.userHelp()
        this.getUUID()
        util.getCustomized(this)
      }
    },
    onReady () {
      this.popPay = this.selectComponent('#popPay')
      this.discountModal = this.selectComponent('#discountModal')
    },
    onPullDownRefresh () {
      this._pullRefresh()
    },
    onShareAppMessage () {
      let shareUrl = this.shareUrl
      return {
        path: shareUrl,
      }
    },
    onShareTimeline () {
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
    getHeadHeight () {
      let headHeight = 44 + getApp().globalData.statusBarHeight
      if (wx.getMenuButtonBoundingClientRect) {
        const info = wx.getMenuButtonBoundingClientRect()
        if (info) {
          headHeight = info.bottom + info.top - getApp().globalData.statusBarHeight
        }
      }
      return headHeight
    },
    closePhoneBox () {
      this.setData({
        isShowPhone: false,
      })
    },
    showPhoneBox () {
      this.setData({
        isShowPhone: true,
      })
    },
    handleDiscountHeaderAction (e) {
      const url = e.detail?.url
      if (!url) return
      util.newGoToPage(url, 'redirectTo')
    },
    first () {
      const curHandle = this

      //初始判断，如果没有车牌也没有小票号，直接进入报错页
      if (util.toNullTrim(curHandle.data.plate) == '' && util.toNullTrim(curHandle.data.barcode) == '') {
        let url = util.createWholeUrl(
          `/${curHandle.data.mallID}/Error/Error?msg=${encodeURIComponent('请输入车牌或者小票号')}&pid=${curHandle.data.pid}`
        )
        util.newGoToPage(url, 'redirectTo')
        return
      }

      //初始化下单按钮
      curHandle.setData({
        isBtnDisWrapShow: false,
        feeLoading: true,
      })

      if (curHandle.data.isOprate) return
      curHandle.data.isOprate = true

      let postData = {
        UID: curHandle.uid,
        MallID: curHandle.data.mallID,
        ParkID: curHandle.data.pid,
        PlateNo: curHandle.data.plate,
        Barcode: curHandle.data.barcode,
        IsVerifyWaitPay: true,
        UUID: common.getLigthUID(),
      }
      //车辆车费信息
      util.invokeAPI_Util(util.apiPrefix('/ParkFee/GetParkFeeInit'), postData, {
        successCallback: function (res) {
          curHandle.data.isOprate = false
          if (res != null && res.d != null) {
            if (res.m == 1 || (res.m == -1 && res.d.MallName != null)) {
              //是否支持0元
              if (res.d.IsShowParkZeroPay || res.d.NeedPayAmount > 0) {
                //获取优惠信息
                let tempE = {
                  PlateNo: curHandle.data.plate,
                  Barcode: curHandle.data.barcode,
                  FeeId: res.d.FeeId || '',
                  UUID: common.getLigthUID(),
                  HasFirstDis: res.d.FreeAmount > 0,
                  Ext: res.d.Ext || '',
                }
                let tempData = {
                  MallID: curHandle.data.mallID,
                  BusiID: curHandle.data.pid,
                  UID: curHandle.uid,
                  PlateNo: curHandle.data.plate,
                  Barcode: curHandle.data.barcode,
                  NeedPayAmount: res.d.NeedPayAmount,
                  ParkingMinutes: res.d.ParkingMinutes,
                  _OfflineDeduction: res.d.OfflineDeduction || '',
                  FeeId: res.d.FeeId || '',
                  canUse: res.d.IsUseRights,
                  mType: 0,
                  ExtendFields: JSON.stringify(tempE),
                  timetip: new Date().valueOf(),
                }
                curHandle.setData({
                  extraData: tempData,
                })
              }

              // 初始化信息
              curHandle.init(res.d)

              //历史车牌添加
              curHandle.addHistorty()
            } else {
              if (res.m == 1129) {
                //有一笔待支付缴费订单
                let barcodeT = res.d.Barcode || ''
                let obj = {
                  PlateNo: res.d.PlateNo || '',
                  Barcode: barcodeT.length > 12 ? `${barcodeT.substring(0, 4)}......${barcodeT.substring(barcodeT.length - 4)}` : barcodeT,
                  FreeAmount: util.priceToYuan(res.d.FreeAmount),
                  ParkingFee: util.priceToYuan(res.d.ParkingFee),
                }
                curHandle.setData({
                  isDialogShow_CC: true,
                  waitOrder: obj,
                  waitId: res.d.WaitPayOrderId,
                  feeLoading: false,
                  'infoItem.isShow': false,
                })
              } else {
                var msg = res.e || '查询结果：向停车场查询到该车牌的停车信息无响应'
                if (msg.indexOf('查询结果：') === -1) {
                  msg = `查询结果：${msg}`
                }
                let url = util.createWholeUrl(`/${curHandle.data.mallID}/Error/Error?msg=${encodeURIComponent(msg)}&pid=${curHandle.data.pid}`)
                util.newGoToPage(url, 'redirectTo')
              }
            }
          }
        },
        errorCallback: function (res) {
          curHandle.data.isOprate = false
          if (res?.m == 1129) {
            //有一笔待支付缴费订单
            let barcodeT = res.d.Barcode || ''
            let obj = {
              PlateNo: res.d.PlateNo || '',
              Barcode: barcodeT.length > 12 ? `${barcodeT.substring(0, 4)}......${barcodeT.substring(barcodeT.length - 4)}` : barcodeT,
              FreeAmount: util.priceToYuan(res.d.FreeAmount),
              ParkingFee: util.priceToYuan(res.d.ParkingFee),
            }
            curHandle.setData({
              isDialogShow_CC: true,
              waitOrder: obj,
              waitId: res.d.WaitPayOrderId,
              feeLoading: false,
              'infoItem.isShow': false,
            })
          } else {
            var msg = res?.e || '查询结果：向停车场查询到该车牌的停车信息无响应'
            if (msg.indexOf('查询结果：') === -1) {
              msg = `查询结果：${msg}`
            }
            let url = util.createWholeUrl(`/${curHandle.data.mallID}/Error/Error?msg=${encodeURIComponent(msg)}&pid=${curHandle.data.pid}`)
            util.newGoToPage(url, 'redirectTo')
          }
        },
      })
    },
    _taskAbortGetFee () {
      let task = this.data.intervalTaskGetFee
      if (task != null) {
        task.abort()
      }
    },
    calcTopHeight (w) {
      const res = wx.getSystemInfoSync()
      const rpxValue = w * (res.windowWidth / 750)
      const headHeight = getApp().globalData.statusBarHeight + 44 // 自定义头高度
      const totalHeight = rpxValue + headHeight // 需要加上自定义头高度
      return totalHeight
    },
    init (res, callback) {
      const curHandle = this

      if (res != null) {
        res.ParkingTotalFee = util.priceToYuan(res.ParkingTotalFee)
        res.ParkingFee = util.priceToYuan(res.ParkingFee)
        res.NeedPayAmount = util.priceToYuan(res.NeedPayAmount)
        res.PaidAmount = util.priceToYuan(res.PaidAmount)
        res.Deduction = formatNonZeroMoney(util.signFigures(res.ParkingFee - res.NeedPayAmount))
        //待付付金额
        res.NeedPayAmount_Wait = res.NeedPayAmount

        res.IsShowParkZeroPay = res.IsShowParkZeroPay || false
        const isShowDiscountHeaderAction = !res.IsUseRights
        var viewModel = {
          IsShowParkZeroPay: res.IsShowParkZeroPay,
          NeedPayAmount_Wait: res.NeedPayAmount_Wait,
          IsUseRights: res.IsUseRights,
          PlateNo: res.PlateNo,
          Barcode: res.Barcode,
          MallName: res.MallName,
          ParkName: res.ParkName,
          Deduction: res.Deduction,
          PaidAmount: res.PaidAmount,
          ParkingTotalFee: res.ParkingTotalFee,
          OfflineDeduction: res.OfflineDeduction,
          EntryTime: res.EntryTime,
          ParkingMinutes: res.ParkingMinutes,
          ParkingSeconds: res.ParkingSeconds,
          ParkTel: res.ParkTel,
          DelayTime: res.DelayTime,
        }
        curHandle.updateTopHeightLayout()
        curHandle.setData(
          {
            needPay: res.NeedPayAmount,
            infoItem: viewModel,
            discountHeaderActionText: isShowDiscountHeaderAction ? '绑定车牌享权益' : '',
            discountHeaderActionUrl:
              isShowDiscountHeaderAction
                ? util.createWholeUrl(
                  `/${curHandle.data.mallID}/BindCar/AddBindCar?plate=${encodeURIComponent(res.PlateNo || '')}&carInputType=${curHandle.data.carInputType}`
                )
                : '',
            ['_btn_sadata_payOrder.payment_method']: res.Deduction > 0 ? '优惠、现金' : '现金',
            ['_btn_sadata_payOrder.payment_discount']: res.Deduction,
            ['_btn_sadata_payOrder.payment_cash']: res.NeedPayAmount,
          },
          function () {
            if (getApp().globalData.isIos) {
              curHandle.countUp.update(res.NeedPayAmount)
              curHandle.setData({
                ['infoItem.NeedPayAmount']: res.NeedPayAmount,
                ['infoItem.isShow']: true,
              })
            } else {
              setTimeout(() => {
                curHandle.countUp.update(res.NeedPayAmount)
                curHandle.setData({
                  ['infoItem.NeedPayAmount']: res.NeedPayAmount,
                  ['infoItem.isShow']: true,
                })
              }, 200)
            }
          }
        )

        if (callback) {
          callback()
        }
      }
    },
    //任务形式查询费用
    GetParkFeeTask (data, callback) {
      const curHandle = this
      let postData = {
        UID: curHandle.uid,
        MallID: curHandle.data.mallID,
        ParkID: curHandle.data.pid,
        PlateNo: curHandle.data.plate,
        Barcode: curHandle.data.barcode,
        FreeMinutes: data.Minutes,
        FreeAmount: data.Amount,
        timetip: new Date().getTime(),
      }
      curHandle._taskAbortGetFee()
      curHandle.data.intervalTaskGetFee = util.invokeAPI_Task(util.apiPrefix('/ParkFee/GetParkFeeV3'), postData, {
        successCallback: function (res) {
          if (res != null && res.data != null) {
            if (res.data.m == 1 && res.data.d != null) {
              curHandle.RefreshPriceDom(res.data.d, callback)
            } else {
              callback && callback()
              const msg = res.data.e || '请求失败'
              if (res.data.m == 1157) {
                // 车场特殊错误弹窗处理
                curHandle.setData({
                  isShow_modal: true,
                  isShowTitle_modal: false,
                  content_modal: msg,
                  bttype_modal: 1,
                  confirmText_modal: '确认',
                })
              } else if (res.data.m == 1129) {
                // 有一笔待支付缴费订单
                util.newGoToPage(
                  util.createWholeUrl(`/${curHandle.data.mallID}/ParkFee/FeeSnapShot?orderid=${res.data.d.WaitPayOrderId}&pid=${curHandle.data.pid}`),
                  'redirectTo'
                )
                curHandle.data.waitId = res.data.d.WaitPayOrderId
              } else if (res.data.m == 300) {
                // 取消选中的优惠项
                curHandle.setData({
                  isShow_modal: true,
                  isShowTitle_modal: true,
                  title_modal: '提示',
                  content_modal: res.data.e,
                  bttype_modal: 1,
                  confirmText_modal: '确认',
                  ywtype_modal: 6,
                })
              } else {
                let url = util.createWholeUrl(`/${curHandle.data.mallID}/Error/Error?msg=${encodeURIComponent(msg)}&pid=${curHandle.data.pid}`)
                util.newGoToPage(url)
              }
            }
          } else {
            callback && callback()
            if (res?.errMsg?.indexOf('abort') > -1) return
            let url = util.createWholeUrl(`/${curHandle.data.mallID}/Error/Error?msg=${encodeURIComponent('请求失败')}&pid=${curHandle.data.pid}`)
            util.newGoToPage(url)
          }
        },
        errorCallback: function (res) {
          if (res != undefined && res.data != null) {
            const msg = res.data.e || '请求失败'
            if (res.data.m == 1157) {
              // 车场特殊错误弹窗处理
              curHandle.setData({
                isShow_modal: true,
                isShowTitle_modal: false,
                content_modal: msg,
                bttype_modal: 1,
                confirmText_modal: '确认',
              })
            } else if (res.data.m == 1129) {
              // 有一笔待支付缴费订单
              util.newGoToPage(
                util.createWholeUrl(`/${curHandle.data.mallID}/ParkFee/FeeSnapShot?orderid=${res.data.d.WaitPayOrderId}&pid=${curHandle.data.pid}`),
                'redirectTo'
              )
              curHandle.data.waitId = res.data.d.WaitPayOrderId
            } else if (res.data.m == 300) {
              // 取消选中的优惠项
              curHandle.setData({
                isShow_modal: true,
                isShowTitle_modal: true,
                title_modal: '提示',
                content_modal: res.data.e,
                bttype_modal: 1,
                confirmText_modal: '确认',
                ywtype_modal: 6,
              })
            } else {
              let url = util.createWholeUrl(`/${curHandle.data.mallID}/Error/Error?msg=${encodeURIComponent(msg)}&pid=${curHandle.data.pid}`)
              util.newGoToPage(url)
              return
            }
          } else {
            if (res && res.errMsg != '' && res.errMsg.indexOf('abort') > -1) {
              callback && callback()
              return
            }
            let url = util.createWholeUrl(`/${curHandle.data.mallID}/Error/Error?msg=${encodeURIComponent('请求失败')}&pid=${curHandle.data.pid}`)
            util.newGoToPage(url)
            return
          }
        },
      })
    },
    RefreshPriceDom (res, callback) {
      const curHandle = this
      if (res != null) {
        let infoItem = curHandle.data.infoItem

        let result = curHandle.discountModal.getRightsModelList()
        const chargeAmount = result.freeData.ChargeAmount

        infoItem.ParkingTotalFee = res.ParkingTotalFee > 0 ? util.priceToYuan(res.ParkingTotalFee) : '0.00'
        infoItem.ParkingFee = util.priceToYuan(res.ParkingFee)

        // 应付金额
        if (res.NeedPayAmount > 0) {
          infoItem.NeedPayAmount = util.priceToYuan(chargeAmount > 0 ? res.NeedPayAmount + chargeAmount : res.NeedPayAmount)
        } else {
          infoItem.NeedPayAmount = chargeAmount > 0 ? util.priceToYuan(chargeAmount) : '0.00'
        }

        // 其他费用
        if (chargeAmount > 0) {
          infoItem.ChargeAmount = util.priceToYuan(chargeAmount)
        } else {
          infoItem.ChargeAmount = 0
        }

        let refreshData = {
          needFresh: true,
          data: res.NeedPayAmount,
          timetip: new Date().valueOf(),
        }
        curHandle.setData({
          refreshData: refreshData,
        })

        infoItem.PaidAmount = util.priceToYuan(res.PaidAmount)

        // 优惠金额
        infoItem.Deduction = util.priceToYuan(res.ParkingFee - (res.NeedPayAmount > 0 ? res.NeedPayAmount : 0))

        curHandle.setData({
          needPay: infoItem.NeedPayAmount,
          infoItem: infoItem,
          ['_btn_sadata_payOrder.payment_method']: infoItem.Deduction > 0 ? '优惠、现金' : '现金',
          ['_btn_sadata_payOrder.payment_discount']: infoItem.Deduction,
          ['_btn_sadata_payOrder.payment_cash']: infoItem.NeedPayAmount,
        })

        curHandle.countUp.update(infoItem.NeedPayAmount)

        if (typeof callback === 'function') {
          callback()
        }
      }
    },
    modal_confirm (e) {
      let dataset = e.currentTarget.dataset
      let ywtype = dataset.ywtype
      let istip = ywtype == 4 || ywtype == 6 ? true : dataset.istip
      if (ywtype == 4) {
        this.data.isOprate = false
        this.setData({
          isBtnDisWrapShow: false,
          isShow_modal: false,
        })
      } else if (ywtype == 5) {
        this.data.isOprate = false
        this.setData({
          isBtnDisWrapShow: false,
          isShow_modal: false,
        })
        // 跳转绑定车牌
        util.newGoToPage(
          util.createWholeUrl(
            `/${this.data.mallID}/BindCar/AddBindCar?plate=${encodeURIComponent(this.data.infoItem.PlateNo)}&carInputType=${this.data.carInputType}`
          ),
          'redirectTo'
        )
      } else if (ywtype == 6) {
        // 取消已选优惠
        this.discountModal?.cancelLastSelection?.()
        this.setData({
          isShow_modal: false,
        })
      } else {
        this.setData({
          isShow_modal: false,
        })
      }
      if (!istip) {
        this.first()
      }
    },
    modal_cancel (e) {
      let dataset = e.currentTarget.dataset
      let ywtype = dataset.ywtype
      if (ywtype == 4 || ywtype == 5) {
        // 继续缴费，走缴费流程
        this.setData(
          {
            isShow_modal: false,
          },
          () => {
            this.confirmOrder()
          }
        )
      } else {
        this.setData({
          isShow_modal: false,
        })
      }
    },
    addHistorty () {
      const curHandle = this
      if (curHandle.data.plate == '') {
        return
      }
      let postData = {
        MallID: curHandle.data.mallID,
        ParkID: curHandle.data.pid,
        PlateNo: curHandle.data.plate,
        OpenId: curHandle.data.openid,
        UID: curHandle.uid,
        UUID: common.getLigthUID(),
        CarInputType: curHandle.data.carInputType,
      }
      util.invokeAPI_Util(util.apiPrefix('/ParkFee/AddCommonPlateNo'), postData).then(res => {})
    },
    tapCancel (e) {
      this.cancelOrder()
    },
    tapConfirm (e) {
      const curHandle = this
      curHandle.setData({
        isDialogShow_CC: false,
      })
      //跳去快照页
      util.newGoToPage(
        util.createWholeUrl(`/${curHandle.data.mallID}/ParkFee/FeeSnapShot?orderid=${curHandle.data.waitId}&pid=${curHandle.data.pid}`),
        'redirectTo'
      )
    },
    // 先判断用户是否登录
    checkUserToken () {
      return new Promise(resolve => {
        util
          .invokeAPI_Util(util.apiPrefix('/Park/GetUserId'), {
            MallID: this.data.mallID,
          })
          .then(res => {
            if (res.m === 1 && res.d.UID) {
              resolve(true)
            } else {
              resolve(false)
            }
          })
          .catch(() => {
            resolve(false)
          })
      })
    },
    userHelp () {
      return new Promise(async resolve => {
        try {
          const isLogin = await this.checkUserToken()
          if (!isLogin) {
            await auth.AcceptMNPTokenSync(this)
          }
        } catch (e) {}
        try {
          const hasOpenId = !!common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
          const hasLightId = !!common.getCookie(siteCommon.Cookie_LightUID)
          if (!hasOpenId) {
            await basicData.getMiniOpenIdSync()
          }
          if (!hasLightId) {
            await getLightUser.getLigthUIDSync()
          }
        } catch (e) {}
        resolve()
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
      //获取车场配置信息
      util.invokeAPI_Util(util.apiPrefix('/BindCar/GetParkAuthConfig'), { MallID: curHandle.data.mallID, ParkID: curHandle.data.pid }).then(res => {
        curHandle._GetParkAuthConfig_Suc_Handle(res)
      })
    },
    _GetParkAuthConfig_Suc_Handle (res) {
      const curHandle = this
      if (res.m == 1) {
        let data = res.d

        if (
          data.IsSupportNoPwdPay &&
          data.AuthChannels != null &&
          data.AuthChannels.length > 0 &&
          (util.inArray(data.AuthChannels, 2) || util.inArray(data.AuthChannels, 7))
        ) {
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
    changeData: function () {
      this.first()
    },
    addUuidInfo () {
      const postData = {
        MallID: getApp().globalData.mallId,
        UUID: common.getLigthUID(),
      }
      util.invokeAPI_Util(util.apiPrefix('/UUIDInfo/AddUuidInfo'), postData, {
        successCallback: function (res) {},
        errorCallback: function (res) {},
      })
    },
    getUUID () {
      common.getLigthUID(() => {
        this.addUuidInfo()
      })
    },
    _pullRefresh () {
      this.setData({
        isShow_Pay: false,
        discountClick: false,
      })
      wx.stopPullDownRefresh()
      this.first()
    },
    _taskAbort () {
      let task = this.data.intervalTask
      if (task != null) {
        task.abort()
      }
    },
    async confirmOrder () {
      // 调用订阅消息
      this.data.msgApplyId = await this.requestSubscribeMessageByMsgkey(300)

      const extraParams = {}
      if (this.data.wxpToken) {
        extraParams.WxpToken = this.data.wxpToken
      }
      if (this.data.fromAppLiteType) {
        extraParams.FromAppLiteType = this.data.fromAppLiteType
      }

      const curHandle = this
      let result = curHandle.discountModal.getRightsModelList()
      const riskVerifyParams = curHandle.getRiskVerifyData()
      const tdVerifyHeaderParams = await curHandle.getTdVerifyData()
      let postData = {
        MallID: curHandle.data.mallID,
        ParkID: curHandle.data.pid,
        UID: curHandle.uid || 0,
        OpenId: curHandle.data.openid,
        MCOpenId: curHandle.data.mCOpendID,
        PlateNo: curHandle.data.infoItem.PlateNo,
        Barcode: curHandle.data.infoItem.Barcode,
        FreeMinutes: result.freeData.Minutes,
        FreeAmount: result.freeData.Amount,
        ChargeAmount: result.freeData.ChargeAmount,
        OrderPrice: util.signFigures(parseFloat(curHandle.data.infoItem.NeedPayAmount) * 100.0),
        RightsModelList: result.list,
        ReturnUrl: `${curHandle.data.mDomain}/${curHandle.data.mallID}/Order/PayResult?orderid=`,
        UUID: common.getLigthUID(),
        AuthApplyId: this.data.msgApplyId !== '' ? this.data.msgApplyId : '',
        CarInputType: this.data.carInputType,
        ...extraParams,
        ...riskVerifyParams,
      }
      const encryptData = await encryptJson(postData)
      //车辆车费信息
      curHandle.data.intervalTask = util.invokeAPI_Task(
        util.apiPrefix('/ParkFee/PayFeeV31EnFK'),
        {
          Data: encryptData,
          Channel: 1,
        },
        {
          ...tdVerifyHeaderParams,
          successCallback: function (res) {
            curHandle.data.isOprate = false
            curHandle.resetRiskVerifyData()
            if (res != null && res.data != null) {
              if (res.data.m == 1 && res.data.d != null) {
                if (util.toNullTrim(res.data.d.PayOrderId) == '') {
                  var url = util.createWholeUrl(`/${curHandle.data.mallID}/Order/PayResult?orderid=${res.data.d.OrderID}&pid=${curHandle.data.pid}`)
                  util.newGoToPage(url, 'redirectTo')
                } else {
                  curHandle.popPay.accquireOrderInfo(res.data.d.PayOrderId)
                  curHandle.paytab()
                }
              } else {
                if (res.data.m == 1125) {
                  //支付价格已过期请取消订单重新下单
                  curHandle.setData({
                    isShow_modal: true,
                    isShowTitle_modal: true,
                    title_modal: '停车费已变动',
                    content_modal: '抱歉，停车费已变动，请重新确认订单后尽快付款',
                    bttype_modal: 1,
                    confirmText_modal: '确认',
                    ywtype_modal: 3,
                  })
                } else if (res.data.m == 1134) {
                  //支付预下单失败
                  let url = util.createWholeUrl(`/${curHandle.data.mallID}/Order/PayResult?orderid=${res.data.d.OrderID}&pid=${curHandle.data.pid}`)
                  util.newGoToPage(url, 'redirectTo')
                } else if (res.data.m == 1166) {
                  //0元停车费
                  curHandle.first()
                } else if (res.data.m === 352 || res.data.m === 353) {
                  // 352 行为验证码 / 353 行为图形验证码
                  curHandle._handleRiskVerify(res, res.data.d.Mobile)
                } else {
                  let errMsg = ''
                  if (res?.statusCode === 404) {
                    errMsg = '请求异常（code:404）'
                  } else {
                    errMsg = res.data.e || (res.data.m ? `错误码:${res.data.m}` : '订单创建失败，请重试')
                  }
                  let url = util.createWholeUrl(`/${curHandle.data.mallID}/Error/Error?msg=${encodeURIComponent(errMsg)}&pid=${curHandle.data.pid}`)
                  util.newGoToPage(url)
                }
              }
            }
            curHandle._resetBtnState()
          },
          errorCallback: function (res) {
            curHandle.data.isOprate = false
            curHandle.resetRiskVerifyData()
            if (res.errMsg.indexOf('abort') > -1 || res.errMsg.indexOf('fail timeout') > -1) {
              curHandle.setData({
                isShow_modal: true,
                isShowTitle_modal: true,
                title_modal: '核对停车费用失败',
                content_modal: '向停车场核对停车费用无响应，请重试',
                bttype_modal: 1,
                confirmText_modal: '确认',
                ywtype_modal: 2,
              })
            } else if (res.data?.m != undefined) {
              if (res.data.m == 1125) {
                //支付价格已过期请取消订单重新下单
                curHandle.setData({
                  isShow_modal: true,
                  isShowTitle_modal: true,
                  title_modal: '停车费已变动',
                  content_modal: '抱歉，停车费已变动，请重新确认订单后尽快付款',
                  bttype_modal: 1,
                  confirmText_modal: '确认',
                  ywtype_modal: 3,
                })
              } else if (res.data.m == 1134) {
                //支付预下单失败
                let url = util.createWholeUrl(`/${curHandle.data.mallID}/Order/PayResult?orderid=${res.data.d.OrderID}&pid=${curHandle.data.pid}`)
                util.newGoToPage(url, 'redirectTo')
              } else if (res.data.m == 1166) {
                //0元停车费
                curHandle.first()
              } else if (res.data.m === 352 || res.data.m === 353) {
                // 352 行为验证码 / 353 行为图形验证码
                curHandle._handleRiskVerify(res, res.data.d.Mobile)
              } else {
                // 添加默认错误消息
                const errMsg = res.data.e || (res.data.m ? `错误码:${res.data.m}` : '订单创建失败，请重试')
                let url = util.createWholeUrl(`/${curHandle.data.mallID}/Error/Error?msg=${encodeURIComponent(errMsg)}&pid=${curHandle.data.pid}`)
                util.newGoToPage(url)
              }
            }
            curHandle._resetBtnState()
          },
        }
      )
    },
    payOrder () {
      if (this.data.isOprate || this.data.feeLoading) return
      this.data.isOprate = true

      this.setData({
        isBtnDisWrapShow: true,
      })

      let result = this.discountModal.getRightsModelList()
      let OrderPrice = util.signFigures(parseFloat(this.data.infoItem.NeedPayAmount) * 100.0)
      if (OrderPrice >= 100 && result.freeData.Amount == 0 && result.freeData.Minutes == 0 && result.hasDiscount) {
        if (!this.data.infoItem.IsUseRights) {
          this.setData({
            isShow_modal: true,
            isShowTitle_modal: true,
            title_modal: '您有优惠尚未使用',
            content_modal: '您需要绑定该车牌后，才能使用优惠抵扣停车费',
            bttype_modal: 2,
            cancelText_modal: '继续缴费',
            confirmText_modal: '去绑定车牌',
            ywtype_modal: 5,
          })
          return
        }
        this.setData({
          isShow_modal: true,
          isShowTitle_modal: true,
          title_modal: '尚有优惠未使用',
          content_modal: '建议您选择使用优惠以抵扣停车费',
          bttype_modal: 2,
          cancelText_modal: '继续缴费',
          confirmText_modal: '去选优惠',
          ywtype_modal: 4,
        })
        return
      }

      this.confirmOrder()
    },
    cancelOrder: function () {
      const curHandle = this
      let postData = {
        MallID: curHandle.data.mallID,
        OrderID: curHandle.data.waitId,
        UID: curHandle.uid,
      }
      util
        .invokeAPI_Util(util.apiPrefix('/ParkFee/CancelOrderV3'), postData)
        .then(res => {
          if (res != null && res.m != null) {
            let url = '',
              content_modal = ''
            if (res.m == 1) {
              content_modal = '订单取消成功，请重新下单'
              url = util.createWholeUrl(
                `/${ 
                  curHandle.data.mallID 
                }/ParkFee/FeeDetails?pid=${ 
                  curHandle.data.pid 
                }&plate=${ 
                  curHandle.data.plate 
                }&barcode=${ 
                  curHandle.data.barcode 
                }&carInputType=${ 
                  curHandle.data.carInputType}`
              )
            } else {
              content_modal = `${res.e || '请求失败'}，请重新下单`
              url = util.createWholeUrl(
                `/${ 
                  curHandle.data.mallID 
                }/ParkFee/FeeDetails?pid=${ 
                  curHandle.data.pid 
                }&plate=${ 
                  curHandle.data.plate 
                }&barcode=${ 
                  curHandle.data.barcode 
                }&carInputType=${ 
                  curHandle.data.carInputType}`
              )
            }
            curHandle.setData({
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
          curHandle.setData({
            isDialogShow_CC: false,
          })
        })
        .catch(res => {
          if (res != null && res.m != null) {
            let url = '',
              content_modal = ''
            content_modal = `${res.e || '请求失败'}，请重新下单`
            url = util.createWholeUrl(
              `/${ 
                curHandle.data.mallID 
              }/ParkFee/FeeDetails?pid=${ 
                curHandle.data.pid 
              }&plate=${ 
                curHandle.data.plate 
              }&barcode=${ 
                curHandle.data.barcode 
              }&carInputType=${ 
                curHandle.data.carInputType}`
            )
            curHandle.setData({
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
          curHandle.setData({
            isDialogShow_CC: false,
          })
        })
    },
    paytab: function () {
      this.setData({
        isShow_Pay: true,
      })
    },
    closepal: function () {
      this.setData({
        isShow_Pay: false,
      })
      this.first()
    },
    discountRefresh (e) {
      const { type, data } = e.detail
      // 每次切换规则，需要设置按钮状态为计算中
      this.setData({
        feeLoading: true,
      })

      if (type === 0) {
        this.GetParkFeeTask(data, () => {
          // 配置了优惠规则，查完费后，变更按钮状态
          setTimeout(() => {
            this.setData({
              feeLoading: false,
            })
          }, 500)
        })
      } else {
        // 没配置优惠规则，变更按钮状态
        setTimeout(() => {
          this.setData({
            feeLoading: false,
          })
        }, 500)
      }
    },
    discountEnd () {
      setTimeout(() => {
        this.setData({
          feeLoading: false,
        })
      }, 500)
    },
    // 统一处理 352/353 行为验证码触发后重新下单
    _handleRiskVerify (res, riskMobile) {
      const d = res.data.d
      const options = {
        extraData: {
          BusinessId: d.BusinessId,
          BusinessOrderNo: d.OrderTradeNo,
          IsVerify: true,
        },
        success: () => {
          this.setData({
            isOprate: true,
            isBtnDisWrapShow: true,
          })
          this.confirmOrder()
        },
      }
      if (res.data.m === 352) {
        // 行为验证码（短信）
        common.showToast(res.data.e)
        this.triggerRiskVerify({ ...options, riskCheckType: 3, riskMobile })
      } else if (res.data.m === 353) {
        // 行为图形验证码
        this.triggerRiskVerify(options)
      }
    },
    // 延迟恢复下单按钮状态
    _resetBtnState () {
      setTimeout(() => {
        this.setData({ isBtnDisWrapShow: false })
      }, 200)
    },
    triggerRiskVerify (options) {
      this.selectComponent('#mcRiskPop').init({
        mobileScene: 10,
        versionScene: 'parkpay',
        bizType: 'PARK',
        riskCheckType: options.riskCheckType,
        riskMobile: options.riskMobile,
        success: e => {
          const { type, data } = e
          if (type === 'success') {
            const { version, detail } = data
            if (version === 1) {
              // 自研-普通验证码
              this.data.riskVerifyData = {
                RiskVerify: {
                  Scene: 10,
                  GraphicType: version,
                  GraphicVCode: detail.graphicVcode,
                  Keyword: detail.graphicVcodeKeyword,
                },
                ...options.extraData,
              }
            } else if (version === 2) {
              // 京东-复杂验证码
              this.data.riskVerifyData = {
                RiskVerify: {
                  GraphicType: version,
                  VerifySlideTokenCRequest: {
                    verifyToken: detail.verifySlideTokenCRequest.VerifyToken,
                    sessionId: detail.verifySlideTokenCRequest.SessionId,
                    appId: detail.verifySlideTokenCRequest.AppId,
                    sceneId: detail.verifySlideTokenCRequest.SceneId,
                    ip: detail.verifySlideTokenCRequest.IP,
                    clientType: detail.verifySlideTokenCRequest.ClientType,
                    userAgent: detail.verifySlideTokenCRequest.UserAgent,
                  },
                },
                ...options.extraData,
              }
            } else if (version === 3) {
              // 短信验证
              this.data.riskVerifyData = {
                RiskVerify: {
                  GraphicType: version,
                  SmsVcode: detail.VerifyCode,
                },
                ...options.extraData,
              }
            }
            typeof options.success === 'function' && options.success()
          } else {
            typeof options.fail === 'function' && options.fail()
          }
        },
      })
    },
    resetRiskVerifyData () {
      this.data.riskVerifyData = {}
    },
    getRiskVerifyData () {
      return this.data.riskVerifyData
    },
    getTdVerifyData () {
      return new Promise(async resolve => {
        const res = await tdSdk.getTdTerminalInfo(this)
        let data = {}
        if (res && Object.keys(res)?.length) {
          data = {
            header: {
              'TD-Requested-BlackBox': res.black_box,
            },
          }
        }
        resolve(data)
      })
    },
  })
)
