import common from '../../utils/common'
export default Behavior({
  data: {
    ...(function (){
      const {windowHeight: scrollHeight, domain,mallId, statusBarHeight,isIphoneX} = getApp().globalData
      return {
        scrollHeight,
        isIphoneX,
        navigationBarHeight: statusBarHeight + 44,
        reservationRecordUrl: `${domain}a/custom/${mallId}/parkingRecord`,
        reservationStatusUrl: `${domain}a/custom/${mallId}/reservationStatus`,
      }
    }()),
  },
  methods: {
    dealWidthTime (str) {
      return (`${str}`).replace(/(年|月|-)/g, '/').replace('日', '')
    },
    dealWidthPlateNo (str) {
      return {
        plateNo1: str.substring(0,2),
        plateNo2: str.substring(2),
      }
    },
    callPhone () {
      const phone = this.data.parkingConfig.contractTel
      wx.makePhoneCall({
        phoneNumber: phone,
      })
    },
    getReserveInTime (rT,eT) {
      return `${common.dateFormat(this.dealWidthTime(rT), 'yyyy年MM月dd日 HH:mm')}-${common.dateFormat(this.dealWidthTime(eT), 'HH:mm')}`
    },
  },
})
