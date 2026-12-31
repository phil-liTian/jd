const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import {
  getParkingReserveConfig,
  confirmReserve,
  getBindCarInfo,
  getPlaceCount,
  bindCarV3
} from '../../../extra/apis/park/index'
import behavior from '../behavior'

Page(
  master.build({
    behaviors: [behavior],
    data: {
      parkingConfig: {},
      plateList: [],
      reservationStatus: false,
      showConfirmModal: false,
      reserveTime: '',
      bannerList: [],
      showError: false,
      errorMsg: '',
      hasCurrentOrder: false,
      subscribeMessageConfig: [
        {
          msgkey: 10020,
          template: null,
        },
      ],
    },
    onShow () {
      if (common.isLogin) {
        this.getBindCarInfo()
      }
      this.selectComponent('#currentOrder').init()
      this.getParkingReserveConfig()
      const historyCardList = JSON.parse(wx.getStorageSync('historyCardList') || '[]')
      if (historyCardList) {
        this.setData({
          plateList: historyCardList.reverse().slice(0, 3),
        })
      }
    },
    selectTime ({detail: {start, end}}) {
      this.setData({
        reserveTime: start,
        reserveTimeStr: `${common.dateFormat(new Date(), 'yyyy年MM月dd日')} ${start}`,
      })
      getPlaceCount({
        startTime: start,
        endTime: end,
      }).then(res => {
        if (res.m !== 1) {
          return
        }
        this.setData({
          remainCount: res.d,
        })
      })
    },
    getBindCarInfo () {
      getBindCarInfo().then(res => {
        if (res.m !== 1) {
          return
        }
        this.setData({
          plateList: res.d.BindCarInfo?.map(n => n.PlateNo) || [],
        })
      })
    },
    getParkingReserveConfig () {
      getParkingReserveConfig()
        .then((res) => {
          if (res?.d) {
            res.d.parkingMap = common.formatImgUrl(res.d.parkingMap)
          }
          const d = res?.d || {}
          this.setData({
            parkingConfig: {
              ...d,
              endTime: d.endTime?.replace(/-/g, '/'),
              startTime: d.startTime?.replace(/-/g, '/'),
            },
            bannerList: res?.d?.bannerList || [],
          })
        })
        .catch(err => {
          console.log(err)
          this.setData({
            showError: true,
            errorMsg: err?.e || '网络异常,请重试',
          })
        })

    },
    back () {
      this.setData({
        showError: false,
        errorMsg: '',
      })
      common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
    },
    showParkingArea () {
      this.setData({
        showConfirmModal: true,
      })
    },
    cancelParkingArea () {
      this.setData({
        showConfirmModal: false,
      })
    },

    addCar (plateNo) {
      return bindCarV3({
        PlateNo: plateNo,
        CarInputType: 0,
      })
    },
    async confirmReserve () {
      const {plateNo, reserveTime, plateList} = this.data
      const data = {
        plateNo,
        ReserveType: 1,
        reserveTime,
      }
      if (plateList.every(n => n !== plateNo)) {
        try {
          await this.addCar(plateNo)
        } catch (e) {
          common.showToast('请使用已绑定的车牌')
          return
        }
      }
      wx.showLoading({
        title: '预约中',
        mask: true,
      })
      confirmReserve(data)
        .then(() => {
          const url = this.data.reservationStatusUrl
          common.goRoutePage(url)
        }).catch((res) => {
          this.setData({
            showError: true,
            errorMsg: res.e,
          })
        }).finally(() => {
          wx.hideLoading()
        })

    },
    closeError () {
      this.setData({
        showError: false,
      })
    },
    _tapEvent (e) {
      this.setData({
        plateNo: e.detail.plateNo,
      })
    },
    historyTap ({currentTarget: {dataset: {plateno}}}) {
      this.setData({
        plateNo: plateno,
      })
      this.data.plateNo = plateno
    },
    setCurrentOrder ({detail}) {
      this.setData({
        hasCurrentOrder: !!detail || false,
        currentReserveOrder: detail,
      })
    },
    cancelOrder () {
      this.selectComponent('#cancelOrder').showPopup()
    },
    cancelSuccess () {
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', 'cancelSuccess')
      this.selectComponent('#currentOrder').init()
    },
  })
)
