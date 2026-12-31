import master from '../../../utils/app/master.js'
import common from '../../../utils/common'
import {getBindInfo} from '../apis/index'
import {getMallCard} from '../../../extra/apis/user'
import {getConfig, getCurrentReserveOrder,cancelOrder,confirmReserve,cancelReasons} from '../apis/bookings'
Page(master.build({
  data: {
    ...(function (){
      const {domain, mallId, jifen} = getApp().globalData
      return {
        jifen,
        revokeReasonList: [],
        detail: {
          remainCount: 0,
          floor: '',
        },
        modalType: '',
        showBookingForm: true,
        isShowConfirm: false,
        isShowSelect: false,
        defaultProvince: '',
        dfPlateNo: '',
        plateNo: '',
        hasExpireOrder: false,
        bindingUrl: `${domain}a/parking/${mallId}/BindCar/AddBindCar?plate=`,
        reportUrl: `${domain}a/custom/${mallId}/bookingParking/report`,
        indexUrl: `${domain}a/custom/${mallId}/bookingParking/index`,
        resultUrl: `${domain}a/custom/${mallId}/bookingParking/result`,
        timeOptions: [],
        currentOrderList: [],
        subscribeMessageConfig: [
          {
            msgkey: 10020,
            template: null,
          },
        ],
      }
    }()),
  },
  onLoad () {
    this.cancelReasons()
  },
  cancelReasons () {
    cancelReasons({
      ReasonType: 1,
    }).then(res => {
      this.setData({
        revokeReasonList: res.d?.map(n => ({
          label: n.label,
          value: n.key,
        })),
      })
    })
  },
  async getCurrentReserveOrder () {
    try {
      await getCurrentReserveOrder().then(res => {
        this.setData({
          currentOrderList: res.d || [],
          showBookingForm: res.d.length === 0,
          loaded: true,
        })
      }).catch(() => {
        this.setData({
          loaded: true,
        })
      })
    }catch (e) {
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', e)
    }
  },
  getConfig () {
    getConfig().then(res => {
      if(!res.d) {
        return
      }
      const {entryTimeList,status, ...rest} = res.d
      const {cardTitle} = this.data
      this.setData({
        canBooking: rest?.cardTypes?.includes(cardTitle),
        timeOptions: entryTimeList?.map(({value, name: label}) => ({
          value,
          label,
        })) || [],
        hasExpireOrder: status === 5 || status === 6,
        detail: {
          status,
          ...rest,
        },
      })
      this.getCurrentReserveOrder()

    })
  },
  choosePlate (e) {
    const {plateNo} = e.detail
    this.setData({
      plateNo: plateNo,
    })
  },
  showSelect ({currentTarget:{dataset: {select, item}}}) {
    /* 校验取消时间 */
    if(select === 'cancel') {
      if(new Date() > new Date(item.canCancelTime?.replace(/-/g, '/'))) {
        common.showToast('已过取消时间')
        return
      }
    }

    this.setSelectConfig(select)
    this.setData({
      isShowSelect: true,
      select,
    })

    this.selectComponent('#selectComponent').data.promise?.then(res => {
      if(select === 'cancel') {
        this.cancelBooking(res, item)
      }
    })
  },
  setSelectConfig (select) {
    const {timeOptions, time, revokeReasonList} = this.data
    if(select === 'time') {
      this.setData({
        selectConfig: {
          options: timeOptions,
          title: '选择入场时间',
          value: time,
          btnText: '确定',
          showCheckbox: false,
        },
      })
    }
    if(select === 'cancel') {
      this.setData({
        selectConfig: {
          options: revokeReasonList,
          title: '取消预约原因',
          value: '',
          btnText: '提交',
          showCheckbox: true,
        },
      })
    }
  },
  cancelBooking (cancelReason, item) {
    cancelOrder({
      cancelReason,
      orderID: item.id,
    }).then((res => {
      if(res.m === 1) {
        common.showToast('取消成功')
        this.getConfig()
      }
    }))
  },
  closeSelect () {
    this.setData({
      isShowSelect: false,
    })
  },
  createBooking () {
    this.setData({
      showBookingForm: true,
    })
  },

  closeConfirm () {
    this.setData({
      isShowConfirm: false,
    })
    this.data.confirmPromiseReject?.()
    this.data.confirmPromiseResolve = null
    this.data.confirmPromiseReject = null
  },
  sureConfirm () {
    this.data.confirmPromiseResolve?.()
    this.closeConfirm()
  },

  /* 确认预约 */
  async validateOrder () {
    const {detail: {freeTimes,bonus}, plateNo, time,canBooking} = this.data
    if(!plateNo){
      common.showToast('请选择车牌')
      return
    }
    if(!time && time !== 0){
      common.showToast('请选择预约时间')
      return
    }
    if(!canBooking) {
      common.showToast('对不起，您的会员卡等级\n不符合预约条件')
      return
    }
    await this.showConfirm('confirm')
    if(freeTimes === 0 && bonus > 0) {
      await this.showConfirm('confirmUsePoints')
    }
    this.order()
  },
  order () {
    const {plateNo , resultUrl, time, bindingUrl} = this.data
    confirmReserve({
      plateNo,
      reserveMinutes: time,
    }).then( res => {
      if(res.m === 1) {
        common.goRoutePage(`${resultUrl}?status=success&plateNo=${plateNo}&time=${time}`)
      }else {
        common.goRoutePage(`${resultUrl}?status=error&tips=${res.e}&plateNo=${plateNo}`)
      }
    }).catch(async (res) => {
      if(res.m === 110){
        await this.showConfirm('unBind')
        common.goRoutePage(`${bindingUrl}${plateNo}`)
        return
      }
      common.goRoutePage(`${resultUrl}?status=error&tips=${res.e  ||'网络错误，请稍后重试'}&plateNo=${plateNo}`)
    })
  },
  showConfirm (type) {
    this.setData({
      modalType: type,
      isShowConfirm: true,
    })
    return new Promise((resolve, reject) => {
      this.data.confirmPromiseResolve = resolve
      this.data.confirmPromiseReject = reject
    })
  },
  confirmHandler () {
    this.data.confirmPromiseResolve?.()
  },
  changeSelect ({detail}) {
    const {select, selectConfig: {options}} = this.data
    this.setData({
      [select]: detail,
      [`${select}Label`]: options?.find(n => n.value === detail)?.label,
    })
  },
  checkOBC () {
    getMallCard().then(res => {
      this.setData({
        cardTitle: res.d?.CardTitle,
      })
    }).catch((res) => {
      common.showToast(res.e)
      const {domain, mallId} = getApp().globalData
      const redirect = this.data.indexUrl
      const obcUrl = `${domain}a/user/${mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
      setTimeout(() => {
        common.goRoutePage(obcUrl, 'redirectTo')
      }, 1500)
    })
  },
  async onShow () {
    await this.checkOBC()
    this.getConfig()
    this.getBindInfo()
    this.setData({
      isShowConfirm: false,
    })
  },
  getBindInfo () {
    getBindInfo().then(res => {
      if(res.d) {
        this.setData({
          plateList: res.d.BindCarInfo,
        })
      }
    })
  },
  setPlate ({currentTarget: {dataset: {plate: plateNo}}}) {
    this.setData({
      plateNo,
    })
  },
}))
