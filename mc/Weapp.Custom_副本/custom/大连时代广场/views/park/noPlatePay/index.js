const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
import { getNodeCarInfo, getParkID } from '../../../extra/apis/park.js'

Page(
  master.build({
    data: {
      loading: true,
      errorMsg: '',
      channelId: '',
      parkId: '',
    },

    onLoad (options) {
      const { channelId, parkId } = options || {}
      if (!channelId || !parkId) {
        this.setData({ loading: false, errorMsg: '参数缺失，请扫描正确的二维码' })
        return
      }
      this.setData({ channelId, parkId })
      this.queryAndRedirect()
    },

    queryAndRedirect () {
      const { channelId, parkId } = this.data
      const { mallId } = getApp().globalData
      // 并行：第三方 parkId→猫酷 pid 转换 + keytop 车牌查询
      Promise.all([
        getParkID({ parkId }),
        getNodeCarInfo({ channelId, pid: parkId }),
      ])
        .then(([pidRes, carRes]) => {
          const pid = pidRes && pidRes.d
          const plate =
            (carRes && carRes.d && carRes.d.data && carRes.d.data.carPlateNum) ||
            (carRes && carRes.d && carRes.d.carPlateNum) ||
            (carRes && carRes.carPlateNum)
          if (!pid || !plate) {
            this.setData({ loading: false, errorMsg: '未查询到车辆信息' })
            return
          }
          const { domain } = getApp().globalData
          const feeUrl = `${domain}a/parking/${mallId}/ParkFee/FeeDetails?pid=${pid}&plate=${encodeURIComponent(plate)}`
          console.log('%c [noPlatePay] 查到车牌，准备跳转', 'color:#1890ff;font-size:14px;', { pid, plate, parkId, channelId, mallId, feeUrl })
          common.goRoutePage(feeUrl, 'redirectTo')
        })
        .catch(() => {
          this.setData({ loading: false, errorMsg: '查询失败，请重试' })
        })
    },

    handleRetry () {
      this.setData({ loading: true, errorMsg: '' })
      this.queryAndRedirect()
    },
  })
)
