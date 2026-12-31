const master = require('../../../utils/app/master.js')
import { getReserveOrderList} from '../../../extra/apis/park/index'
import behavior from '../behavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
Page(
  master.build({
    behaviors: [behavior, paginationBehaviors],
    data: {
    },
    onLoad () {
      this.init()
    },
    init () {
      this.data.pageIndex = 1
      this.getList()
    },
    cancelSuccess () {
      this.data.list = []
      this.init()
    },
    cancelOrder (e) {
      this.setData({
        currentOrder: e.currentTarget.dataset.item,
      },() => {
        this.selectComponent('#cancelOrder').showPopup()
      })
    },
    async getListApi (params){
      const res = await getReserveOrderList({
        ...params,
        NeedPage: true,
      })
      const now = Date.now()
      return res.d?.map(n => {
        return {
          ...n,
          reserveInTime: this.getReserveInTime(n.reserveTime, n.reserveInEndTime),
          ...this.dealWidthPlateNo(n.plateNo),
          canCancel: new Date(n.canCancelTime?.replace(/-/g, '/')).getTime() > now,
  
        }
      })
    },
  })
)
