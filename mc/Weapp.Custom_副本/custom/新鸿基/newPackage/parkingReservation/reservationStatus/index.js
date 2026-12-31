import {goBack} from '../../../extra/extraUtils/extraUtils'
const master = require('../../../utils/app/master.js')
import common from '../../../utils/common'
import behavior from '../behavior'
import {getCurrentReserveOrder, getParkingReserveConfig, getReserveOrderDetail} from '../../../extra/apis/park/index'
Page(
  master.build({
    behaviors: [behavior],
    data: {
      status: true,
      orderInfo: {},
    },
    onLoad () {
      this.getReserveOrderDetail()
      this.getParkingReserveConfig()
    },
    back () {
      goBack()
    },
    getParkingReserveConfig () {
      getParkingReserveConfig().then((res) => {
        const d = res?.d || {}
        this.setData({
          parkingConfig: {
            ...d,
          },
        })
      })
    },
    callPhone () {
      const phone = this.data.parkingConfig.contractTel
      wx.makePhoneCall({
        phoneNumber: phone,
      })
    },
    async getReserveOrderDetail () {
      const api = this.options.id ? getReserveOrderDetail: getCurrentReserveOrder
      const data = {
        OrderID: this.options.id,
      }
      const res = await api(data)
      const d = res?.d || {}
      const {reserveInTime: rT,expiredTime:eT} = d
      d.reserveInTime =  this.getReserveInTime(rT,eT)
      this.setData({
        orderInfo: {
          ...d,
          ...this.dealWidthPlateNo(d.plateNo || ''),
        },
      })
    },

  })
)
