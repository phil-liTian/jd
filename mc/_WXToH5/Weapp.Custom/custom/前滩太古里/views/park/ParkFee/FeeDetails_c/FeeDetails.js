// views/park/ParkFee/FeeDetails/FeeDetails.js
var util = require('../../utils/util.js')
import WxCountUp from '../../utils/WxCountUp.js'
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const basicData = require('../../../../utils/app/basicData.js')
const auth = require('../../../../utils/auth/auth.js')
const getLightUser = require('../../../../utils/userInfo/lightUser.js')
import { checkNoMemberParking, bindPreCheck,addUserPlateNo } from '../../../../extra/apis/park'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      showBindModal: false,
      navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
      homeTips: '绑定车辆后享受商场权益抵扣',
      memberDiscountHourOrigin: 0,
      headTitle: '停车信息',
      plate: '',
      barcode: '',
      intervalTask: null,
      isOprate: false,
      infoItem: { Deduction: 0 },
      isDialogShow_CC: false,
      waitOrder: {},
      needPay: 0,
      isNotU: true,

      isShow_modal: false,
      content_modal: '',
      isShowTitle_modal: false,
      title_modal: '',
      bttype_modal: 1,
      cancelText_modal: '取消',
      confirmText_modal: '确认',

      isShowPhone: false,
      isBtnDisWrapShow: false,

      isShow_Pay: false,

      // 埋点信息
      _st_data: {
        _cp: 'ParkFee/FeeDetails',
        _tit: '停车信息',
      },
      discountClick: false, // 优惠提示控制
      isTip: false,

      mCOpendID: '',
      needPayAmount: 0,
      // 查费任务
      intervalTaskGetFee: null,
      _btn_sadata_payOrder: {
        _btnEvent: 'parking_fee_confirm',
        payment_method: '',
        payment_discount: '',
        payment_cash: '',
        event_type: 'click',
      },
      dType: -1,
      refreshData: {},
      refreshData1: {},
      shareData: {
        ShareTitle: '停车信息',
      },
      isShowPage: false, // 数据加载完显示页面
      memberDiscountHour: 0, // 会员抵扣小时
      isShowMove: false, // 控制优惠券选择弹窗展示
      isShowModel: false, // 控制优惠券选择弹窗展示
      isShowMoveSub: false, // 控制优惠券选择弹窗展示
      isShowModelSub: false, // 控制优惠券选择弹窗展示
      isLogin: common.isLogin(),
      // 微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 300,
          template: null,
        },
      ],
      mrk: '',
    },
    showDiscount: function () {
      const that = this
      that.setData({
        isShow_modal: true,
        isShowTitle_modal: true,
        title_modal: '提示',
        content_modal: '当前选择的优惠内容已足够抵扣停车费，无需再选择额外优惠',
        bttype_modal: 1,
        confirmText_modal: '确认',
        discountClick: true,
      })
    },
    closePhoneBox (e) {
      this.setData({
        isShowPhone: false,
      })
    },
    showPhoneBox (e) {
      this.setData({
        isShowPhone: true,
      })
    },
    _taskAbortGetFee () {
      let task = this.data.intervalTaskGetFee
      if (task != null) {
        task.abort()
      }
    },
    RefreshPrice () {
      let data = {
        Minutes: 0,
        Amount: 0,
      }
      // console.log(this.data.RightsRuleModelList);
      this.data.RightsRuleModelList.forEach(function (i, v) {
        if (i.ShowType == 0) {
          if (i.Checked) {
            if (i.RightsList[0].RightsType == 0) {
              data.Amount += parseFloat(i.RightsList[0].Amount)
            } else {
              data.Minutes += parseFloat(i.RightsList[0].Minutes)
            }
          }
        } else {
          i.RightsList.forEach(function (item) {
            if (item.Checked) {
              if (item.RightsType == 0) {
                data.Amount += parseFloat(item.Amount)
              } else {
                data.Minutes += parseFloat(item.Minutes)
              }
            }
          })
        }
      })
      // console.log(data);
      // this.GetParkFee(data);
      // this.GetParkFeeTask(data);
    },
    RefreshPriceDom (res) {
      const curHandle = this
      if (res != null) {
        let infoItem = curHandle.data.infoItem

        infoItem.ParkingTotalFee = util.priceToYuan(res.ParkingTotalFee) > 0 ? util.priceToYuan(res.ParkingTotalFee) : 0
        infoItem.ParkingFee = util.priceToYuan(res.ParkingFee)
        infoItem.NeedPayAmount = util.priceToYuan(res.NeedPayAmount) > 0 ? util.priceToYuan(res.NeedPayAmount) : 0

        let refreshData = {
          needFresh: true,
          data: res.NeedPayAmount,
          timetip: new Date().valueOf(),
        }
        curHandle.setData({
          refreshData: refreshData,
        })

        infoItem.PaidAmount = util.priceToYuan(res.PaidAmount)
        infoItem.Deduction = util.signFigures(infoItem.ParkingFee - infoItem.NeedPayAmount)
        // infoItem.Deduction = 0;
        console.log('infoItem', infoItem)

        // if (curHandle.data.isFirst){
        //   curHandle.setData({
        //     dfFirst: infoItem.Deduction > 0 ? "pay-info-Ditem-test" :"pay-info-Ditem"
        //   });
        // }
        // curHandle.data.isFirst = false;

        let option = {
          // isFirst: false,
          needPay: infoItem.NeedPayAmount,
          infoItem: infoItem,
          deductionCN: infoItem.Deduction > 0 ? curHandle.data.deductionCN_S : curHandle.data.deductionCN_h,
          ['_btn_sadata_payOrder.payment_method']: infoItem.Deduction > 0 ? '优惠、现金' : '现金',
          ['_btn_sadata_payOrder.payment_discount']: infoItem.Deduction,
          ['_btn_sadata_payOrder.payment_cash']: infoItem.NeedPayAmount,
        }
        curHandle.setData(option)

        curHandle.countUp.update(infoItem.NeedPayAmount)

        // 0元进入
        // if (parkingFee == 0) {
        //   location.reload();
        //   return;
        // }

        if (typeof callback === 'function') {
          callback()
        }
      } else {
        // if (parkingFee == 0) {
        //   location.reload();
        //   return;
        // }
      }
    },
    tapCancel (e) {
      const curHandle = this
      // curHandle.setData({
      //   isDialogShow_CC: false
      // });
      curHandle.cancelOrder()
    },
    cancelOrder () {
      const postData = {
        mallID: getApp().globalData.mallId,
        uuid: common.getLigthUID(),
        orderID: this.data.waitOrder.orderID,
        parkType: this.options.parkType,
      }
      const api = `${getApp().globalData.domain}api/taikooli/ParkOrder/CancelOrder`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          common.showToast('订单取消成功，请重新下单')
          setTimeout(() => {
            wx.navigateBack({
              delta: -1,
            })
          }, 1000)
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
    },
    tapConfirm (e) {
      const curHandle = this
      curHandle.setData({
        isDialogShow_CC: false,
      })
      // 跳去快照页
      util.newGoToPage(
        util.createWholeUrl(
          `/${curHandle.data.mallID
          }/ParkFee/FeeSnapShot?orderid=${curHandle.data.waitOrder.orderID
          }&orderNo=${curHandle.data.waitOrder.orderNo
          }&pid=${curHandle.data.pid
          }&parkType=${curHandle.options.parkType}`
        ),
        'redirectTo'
      )
    },
    async userHelp () {
      try {
        await basicData.getMiniOpenIdSync()
        await auth.AcceptMNPTokenSync(this)
        await getLightUser.getLigthUIDSync()
      } catch (ex) {
        console.log('--------------------getLigthUIDSync')
        console.log(ex)
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    checkNoMemberParking () {
      checkNoMemberParking({
        PlateNo: decodeURIComponent(this.options.plate),
        uuid: common.getLigthUID(),
      }).then(res => {
        if (res.d) {
          this.setData({
            showParkingAuth: true,
            mrk: 'dbbf42',
          })
        } else {
          this.setData({
            mrk: 'wsk_park/ParkFee/FeeDetails',
          })
        }
      }).catch(() => {
        this.setData({
          mrk: 'wsk_park/ParkFee/FeeDetails',
        })
      })
    },
    autologinCallback () {
      if (!common.isLogin()) {
        this.checkNoMemberParking()
      } else {
        this.bindPreCheck()
        this.setData({
          mrk: 'wsk_park/ParkFee/FeeDetails',
        })
      }
    },
    bindPreCheck () {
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
    onLoad: async function (options) {
      if (!this.options.parkType) {
        this.options.parkType = 0
      }
      this.setData({
        parkType: +this.options.parkType,
      })
      // 用户中心提供获取uuid
      // await this.userHelp()
      try {
        await basicData.getMiniOpenIdSync()
        await auth.AcceptMNPTokenSync(this)
        await getLightUser.getLigthUIDSync()
      } catch (ex) {
        console.log('--------------------getLigthUIDSync')
        console.log(ex)
      }

      this.countUp = new WxCountUp('needPayAmount', 0, { decimalPlaces: 2, duration: 0.5 }, this)

      const plate = decodeURIComponent(options.plate || '')
      this.setData({
        mallID: getApp().globalData.mallId,
        pid: parseInt(options.pid || 0),
        plate,
        plate1: plate.substring(0,2),
        plate2: plate.substring(2),
        barcode: decodeURIComponent(options.barcode || ''),
        oMCOpendID: options.MCOpendID || '',
        jifen: getApp().globalData.jifen,
      })
      console.log('util.getCurentPageUrlWithArgs()', util.getCurentPageUrlWithArgs())
      if (this.data.env) {
        this._getMCOpenid()
      }
      this.getOrderFee()
    },
    getOrderFee () {
      wx.showLoading({
        title: '数据加载中',
      })

      const curHandle = this
      // 初始判断，如果没有车牌也没有小票号，直接进入报错页
      if (util.toNullTrim(curHandle.data.plate) == '' && util.toNullTrim(curHandle.data.barcode) == '') {
        var url =
          `${util.createWholeUrl(`/${curHandle.data.mallID}/Error/Error?parkType=${curHandle.options.parkType}&pid=${curHandle.data.pid}&msg=`)
          }请输入车牌或者小票号`
        util.newGoToPage(url, 'redirectTo')
        return
      }

      // 初始化下单按钮
      curHandle.setData({
        isBtnDisWrapShow: false,
      })

      // 车辆车费信息
      const postData = {
        mallID: curHandle.data.mallID,
        parkID: curHandle.data.pid,
        plateNo: curHandle.data.plate,
        parkType: curHandle.options.parkType,
        uuid: common.getLigthUID(),
      }
      const api = `${getApp().globalData.domain}api/taikooli/Park/ParkOrderFee`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          const data = res.d
          data.gradeRights ? (data.gradeRights.jmHours = parseFloat(data.gradeRights.jmHours)) : void 0
          this.setData({
            discountAmountHours: parseFloat(data?.gradeRights?.jmHours || 0),
            ...data,
            allowMemberDiscountHour: Math.floor(data.bonus / data.bonusForOneHour) || 0,
            isShowPage: true,
          })

          // 计算优惠抵扣限制
          if (common.isLogin() && this.data.rulesLimit) {
            this.handleIsFullDiscount()
            this.handleIsFullMemberDiscount()
          }
          wx.hideLoading()
        },
        errorCallback: err => {
          wx.hideLoading()
          var url = util.createWholeUrl(
            `/${this.data.mallID}/Error/Error?parkType=${this.options.parkType}&pid=${this.data.pid}&msg=${err.e ? err.e : '网络错误,请稍后重试'}`
          )
          util.newGoToPage(url, 'redirectTo')
        },
      })
    },
    // 计算会员抵扣
    calculateMemberDiscount (e) {
      const type = e.currentTarget.dataset.type
      if (type === '1') {
        if (this.data.memberDiscountHour >= this.data.allowMemberDiscountHour || this.data.isFullMemberDiscount) {
          return
        }
        // 当前金额为0时无需选择优惠
        if (this.data.needPayAmount * 1 === 0) {
          this.showDiscount()
          return
        }

        this.setData({
          memberDiscountHour: ++this.data.memberDiscountHour,
        })
      } else {
        if (this.data.memberDiscountHour <= 0) {
          return
        }
        this.setData({
          memberDiscountHour: --this.data.memberDiscountHour,
        })
      }
      // 判断是否超过优惠规则限制
      if (this.data.rulesLimit.pointRule) {
        this.handleIsFullMemberDiscount()
      }
      // this.calculateDiscountByApi()
    },
    // 会员抵扣是否超过优惠限制
    handleIsFullMemberDiscount () {
      if (!this.data.rulesLimit) {
        return
      }
      const maxHour = parseFloat(this.data.rulesLimit.carRule.eachMaxHours * 1)
      const eachMaxHour = this.data.rulesLimit.pointRule.eachMaxHours
      const gradeHour = (this.data.gradeRights && this.data.gradeRights.jmHours) || 0
      const hourCouponsDiscount = this.data.hourCouponsDiscount || 0

      const isFullMemberDiscount = this.data.memberDiscountHour >= maxHour - gradeHour - hourCouponsDiscount || this.data.memberDiscountHour >= eachMaxHour

      this.setData({
        isFullMemberDiscount,
      })
    },
    // 显示停车券现金券选择
    showDiscountSelect (e) {
      // 当前金额为0时无需选择优惠
      // if (this.data.needPayAmount * 1 == 0) {
      //   this.showDiscount()
      //   return
      // }

      const type = e.currentTarget.dataset.type
      this.setData({
        isShowModel: true,
        isShowMove: true,
        isShowMoveSub: true,
        isShowModelSub: true,
        discountSelectType: type,
      })
      if (type === 'jifen') {
        this.data.memberDiscountHourOrigin = this.data.memberDiscountHour
        this.handleIsFullMemberDiscount()
      } else {
        this.handleIsFullDiscount()
      }
    },
    handleIsFullDiscount () {
      const type = this.data.discountSelectType
      const list = this.data[type]
      if (!list || !this.data.rulesLimit) {
        this.setData({
          isFullDiscount: false,
        })
        return
      }

      let count = 0,
        amount = 0,
        isFullDiscount = false,
        maxHour = parseFloat(this.data.rulesLimit.carRule.eachMaxHours * 1),
        gradeHour = (this.data.gradeRights && this.data.gradeRights.jmHours) || 0,
        memberDiscountHour = this.data.memberDiscountHour

      list.forEach(item => {
        if (item._checked) {
          count += 1
          amount += item.amount
        }
      })
      const rule = type === 'hourCoupons' ? this.data.rulesLimit.couponRule : this.data.rulesLimit.cashCouponRule
      amount = type === 'hourCoupons' ? parseFloat((amount / 60).toFixed(1)) : amount

      // isFullDiscount = type === 'hourCoupons'
      //   ? count >= (rule.eachMaxNums * 1) || amount >= parseFloat(rule.eachMaxHours * 1) || amount >= maxHour - gradeHour - memberDiscountHour
      //   : count >= (rule.eachMaxNums * 1) || amount >= rule.eachMaxMoney * 1

      // 判断是否优惠有溢出
      if (type === 'hourCoupons') {
        isFullDiscount = count >= rule.eachMaxNums * 1 || amount >= parseFloat(rule.eachMaxHours * 1) || amount >= maxHour - gradeHour - memberDiscountHour
        if (amount > parseFloat(rule.eachMaxHours * 1) || amount > maxHour - gradeHour - memberDiscountHour) {
          console.log('hourCoupons over!')
          this.showDiscountOver()
        }
      } else {
        isFullDiscount = count >= rule.eachMaxNums * 1 || amount >= rule.eachMaxMoney * 1
        if (amount > rule.eachMaxMoney * 1) {
          console.log('cashCoupons over!')
          this.showDiscountOver()
        }
      }

      this.setData({
        isFullDiscount,
      })
    },
    // 优惠溢出提示
    showDiscountOver: function (str) {
      const that = this
      that.setData({
        isShow_modal: true,
        isShowTitle_modal: true,
        title_modal: '提示',
        content_modal: str || '当前选择的优惠抵扣已超过优惠限制，将为您按最大优惠限制抵扣',
        bttype_modal: 1,
        confirmText_modal: '确认',
        discountClick: true,
      })
    },
    // 券选择多选check
    multiTap (e) {
      const type = this.data.discountSelectType
      const index = e.currentTarget.dataset.itemindex
      const list = this.data[type]

      // 判断是否超过优惠规则限制
      if (this.data.isFullDiscount && !list[index]._checked) {
        return false
      }

      list[index]._checked = !list[index]._checked // _checked中间态存储状态
      this.setData({
        [`${type}`]: list,
      })

      this.handleIsFullDiscount()
    },
    // 关闭券选择浮层
    tapHandle (e) {
      if (this.data.discountSelectType === 'jifen') {
        if (e?.currentTarget?.dataset?.target === 'mask') {
          this.setData({
            memberDiscountHour: this.data.memberDiscountHourOrigin,
          })
        }
        setTimeout(() => {
          this.setData({
            isShowModel: false,
            isShowModelSub: false,
            isShowMove: false,
            isShowMoveSub: false,
          })
        }, 400)
        return
      }
      // 关闭浮层非确认时去除未确认勾选项
      const list = this.data[this.data.discountSelectType]
      list.forEach(item => {
        item._checked = item.checked
      })

      this.setData({
        isShowMove: false,
        isShowMoveSub: false,
        [`${this.data.discountSelectType}`]: list,
      })
      setTimeout(() => {
        this.setData({
          isShowModel: false,
          isShowModelSub: false,
        })
      }, 400)
    },
    // 券选择确认
    multiConfirm () {
      const type = this.data.discountSelectType

      if (type === 'jifen') {
        this.calculateDiscountByApi()
        this.tapHandle()
        return
      }

      const list = this.data[type]
      let filterList = []
      // eslint-disable-next-line no-unused-vars
      let amount = 0
      list.forEach(item => {
        item.checked = item._checked
        if (item.checked) {
          filterList.push(item)
          amount += item.amount
        }
      })
      if (type === 'hourCoupons') {
        amount = parseFloat((amount / 60).toFixed(1)) // 停车券
      } else {
        amount = parseFloat((amount / 100).toFixed(2)) // 现金券
      }
      this.setData({
        // [`${type}Discount`]: amount,
        [`${type}Select`]: filterList,
      })

      // 处理优惠信息联动会员折扣限制
      if (type === 'hourCoupons') {
        this.handleIsFullMemberDiscount()
      }

      this.calculateDiscountByApi()
      this.tapHandle()
    },
    // 接口计算优惠
    calculateDiscountByApi () {
      const postData = {
        mallID: this.data.mallID,
        uuid: common.getLigthUID(),
        middleOrderID: this.data.middleOrderID,
        bonus: this.data.memberDiscountHour * this.data.bonusForOneHour,
        cashCoupons: this.data.cashCouponsSelect || [],
        hourCoupons: this.data.hourCouponsSelect || [],
        parkType: this.options.parkType,
        plateNo: this.data.plateNo,
      }
      const api = `${getApp().globalData.domain}api/taikooli/Park/ParkOrderDiscount`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          const data = res.d
          if (data.isOptimization) {
            this.showDiscountOver(data.optimizationTips)
          }
          // 通过接口返显对应优惠抵扣
          let obj = {
            totalAmount: data.totalAmount,
            discountAmount: data.discountAmount,
            paidHours: data.paidHours,
            discountAmountHours: parseFloat(data.jmHours),
            needPayAmount: data.needPayAmount,
            hourCouponsDiscount: parseFloat(data.couponJmHours),
            cashCouponsDiscount: parseFloat((data.cashJmMoney / 100).toFixed(2)),
            memberDiscountHour: parseFloat(data.pointJmHours),
          }
          // 现金优惠券超出处理
          if (this.data.cashCouponsSelect && (this.data.cashCouponsSelect.length !== data.cashCoupons.length || 0)) {
            obj.cashCouponsSelect = data.cashCoupons
            let cashCoupons = this.data.cashCoupons,
              cashCodeList = data.cashCoupons.map(item => item.code)
            cashCoupons.forEach(item => {
              if (item.checked && !cashCodeList.includes(item.code)) {
                item.checked = false
                item._checked = false
              }
            })
            obj.cashCoupons = cashCoupons
          }
          // 时间优惠券超出处理
          if (this.data.hourCouponsSelect && (this.data.hourCouponsSelect.length !== data.parkCoupons.length || 0)) {
            obj.hourCouponsSelect = data.parkCoupons
            let hourCoupons = this.data.hourCoupons,
              hourCodeList = data.parkCoupons.map(item => item.code)
            hourCoupons.forEach(item => {
              if (item.checked && !hourCodeList.includes(item.code)) {
                item.checked = false
                item._checked = false
              }
            })
            obj.hourCoupons = hourCoupons
          }

          this.setData({
            ...obj,
            ['gradeRights.jmHours']: parseFloat(data.gradeJmHours),
          })
        },
        errorCallback: err => {
          common.showToast(err.e ? err.e : '网络异常,重新获取订单')
          this.resetData()
          // 优惠计算报错重新获取订单
          setTimeout(() => {
            this.getOrderFee()
          }, 1000)
        },
      })
    },
    // 清除页面数据和状态,暂用于获取折扣计算借口失败
    resetData () {
      this.setData({
        cashCouponsSelect: [],
        hourCouponsSelect: [],
        memberDiscountHour: 0,
        hourCouponsDiscount: 0,
        cashCouponsDiscount: 0,
      })
    },
    // 判断是否有优惠未使用
    // notUseDiscount () {
    //   if (this.data.isLogin) {
    //     if (this.data.cashCoupons.length > 0 || this.data.hourCoupons.length > 0 || this.data.allowMemberDiscountHour > 0) {
    //       const isUseCashCoupons = this.data.cashCoupons.length > 0 && this.data.cashCouponsDiscount && this.data.rulesLimit.cashCouponRule.eachMaxNums > 0
    //       const isUseHourCoupons = this.data.hourCoupons.length > 0 && this.data.hourCouponsDiscount && this.data.rulesLimit.couponRule.eachMaxNums > 0
    //       const isUseBonus = this.data.bonus > 0 && this.data.memberDiscountHour && this.data.pointRule.eachMaxHours > 0
    //       return isUseCashCoupons || isUseHourCoupons || isUseBonus
    //     } else {
    //       return true
    //     }
    //   } else {
    //     return true
    //   }
    // },
    // 立即付款按钮
    payOrder (e) {
      const curHandle = this

      if (curHandle.data.isOprate) {
        return
      }
      curHandle.data.isOprate = true

      curHandle.setData({
        isBtnDisWrapShow: true,
      })

      // if (curHandle.data.needPayAmount * 1 > 0 && curHandle.notUseDiscount()) {
      //   curHandle.setData({
      //     isShow_modal: true,
      //     isShowTitle_modal: true,
      //     title_modal: '尚有优惠未使用',
      //     content_modal: "建议您选择使用优惠以抵扣停车费",
      //     bttype_modal: 2,
      //     cancelText_modal: '继续缴费',
      //     confirmText_modal: '去选优惠',
      //     ywtype_modal: 4
      //   })
      //   return
      // }
      curHandle.confirmOrder()
    },
    // 确认创建订单
    confirmOrder () {
      const postData = {
        parkType: this.options.parkType,
        mallID: this.data.mallID,
        uuid: common.getLigthUID(),
        parkID: this.data.pid,
        middleOrderID: this.data.middleOrderID,
        bonus: this.data.memberDiscountHour * this.data.bonusForOneHour,
        cashCoupons: this.data.cashCouponsSelect || [],
        hourCoupons: this.data.hourCouponsSelect || [],
        plateNo: this.data.plateNo,
        callbackUrl: `${this.data.mDomain}/${this.data.mallID}/Order/PayResult?parkType=${this.options.parkType}&plateNo=${this.data.plateNo}&orderNo=`,
      }
      const api = `${getApp().globalData.domain}api/taikooli/ParkPay/ParkOrderPay`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          const data = res.d

          if (data && data.payOrderID && data.needPayAmount * 1 != 0) {
            this.popPay.accquireOrderInfo(data.payOrderID)
            this.paytab(data)
          } else {
            // 0元
            var url = util.createWholeUrl(
              `/${this.data.mallID}/Order/PayResult?parkType=${this.options.parkType}&orderid=${data.orderID}&orderNo=${data.orderNo}`
            )
            util.newGoToPage(url, 'redirectTo')
          }
        },
        errorCallback: err => {
          var url = util.createWholeUrl(
            `/${this.data.mallID}/Error/Error?parkType=${this.options.parkType}&msg=${err.e || '网络异常,请稍后重试'}&pid=${this.data.pid}`
          )
          util.newGoToPage(url, 'redirectTo')
        },
        completeCallback: () => {
          this.setData({
            isBtnDisWrapShow: false,
          })
        },
      })
    },
    modal_confirm (e) {
      console.log(e)
      let dataset = e.currentTarget.dataset
      let ywtype = dataset.ywtype
      let istip = ywtype == 4 ? true : dataset.istip
      if (ywtype == 4) {
        this.data.isOprate = false
        this.setData({
          isBtnDisWrapShow: false,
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
      const curHandle = this
      let dataset = e.currentTarget.dataset
      let ywtype = dataset.ywtype
      if (ywtype == 4) {
        // 继续缴费，走缴费流程
        curHandle.setData({
          isShow_modal: false,
        })
        curHandle.confirmOrder()
      } else {
        curHandle.setData({
          isShow_modal: false,
        })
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
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      // console.log(this.data.minHeghit)
      this.popPay = this.selectComponent('#popPay')
      this.discountModal = this.selectComponent('#discountModal')
    },
    addUuidInfo () {
      const postData = {
        MallID: getApp().globalData.mallId,
        UUID: common.getLigthUID(),
        parkType: this.options.parkType,
      }
      util.invokeAPI_Util(util.apiPrefix('/UUIDInfo/AddUuidInfo'), postData, {
        successCallback: function (res) { },
        errorCallback: function (res) { },
      })
    },
    getUUID () {
      return new Promise((resolve, reject) => {
        common.getLigthUID(() => {
          this.addUuidInfo()
          resolve()
        })
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: async function () {
      // 用户中心提供获取uuid
      // await this.userHelp()
      try {
        await basicData.getMiniOpenIdSync()
        await auth.AcceptMNPTokenSync(this)
        await getLightUser.getLigthUIDSync()
      } catch (ex) {
        console.log('--------------------getLigthUIDSync')
        console.log(ex)
      }

      this.getUUID()
      let that = this
      that.setData({
        mallID: getApp().globalData.mallId,
        pid: parseInt(that.options.pid || 0),
        plate: decodeURIComponent(that.options.plate || ''),
        barcode: decodeURIComponent(that.options.barcode || ''),
        oMCOpendID: that.options.MCOpendID || '',
        isLogin: common.isLogin(),
      })
      // if(!this.data.isShow_Pay){
      //   this.first();
      // }
      util.getCustomized(that)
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
    // onPullDownRefresh: function () {

    // },
    /**
     * 页面上拉触底事件的处理函数
     */
    // onReachBottom: function () {

    // },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage () {
      let shareUrl = this.shareUrl
      return {
        path: `${shareUrl.includes('?') ? `${shareUrl}&` : `${shareUrl}?`}parkType=${this.options.parkType}`,
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
    moveStop (e) { },
    // 弹框
    paytab: function (data) {
      let self = this
      const waitOrder = {
        discount: data.discount,
        amount: data.amount,
        orderID: data.orderID,
        orderNo: data.orderNo,
      }
      this.setData({
        isBtnDisWrapShow: false,
        isShow_Pay: true,
        waitOrder,
      })
    },
    closepal: function (e) {
      const curHandle = this
      curHandle.setData({
        isShow_Pay: false,
        isDialogShow_CC: this.data.waitOrder ? true : false,
      })
    },
    gotoLoginHandler () {
      common.goAuthPage(decodeURIComponent(this.options.pageUrl), 20100)

    },
    bindPlate () {
      this.setData({
        showBindModal: true,
      })
    },
    bindModalCancel () {
      this.setData({
        showBindModal: false,
      })
    },
    bindModalConfirm () {
      addUserPlateNo({
        uuid: common.getLigthUID(),
        plateNo: this.data.plate,
        parkType: this.options.parkType,
      }).then(res => {
        if(res.d || res.m) {
          this.setData({
            showBindModal: false,
            showTips: false,
          })
          this.bindPreCheck()
          this.getOrderFee()
        }
      }).catch(() => {
        this.setData({
          showBindModal: false,
        })
      })
    },
  })
)
