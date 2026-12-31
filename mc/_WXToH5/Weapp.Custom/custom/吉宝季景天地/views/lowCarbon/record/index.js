const master = require('../../../utils/app/master.js')
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { awardRecord, totalAwardRecord } from '../../../extra/apis/lowCarbon'
Page(
  master.build({
    behaviors: [paginationBehaviors],
    data: {
      jifen: getApp().globalData.jifen,
    },
    onLoad() {
      this.getList()
      this.totalAwardRecord()
    },
    async getListApi(params) {
      const res = await awardRecord({ pageModel: { ...params } })
      return res?.d?.data?.data || []
    },
    /* 查询积分 */
    totalAwardRecord() {
      totalAwardRecord().then(res => {
        if (!res?.d) {
          return
        }
        this.setData({
          totalValue: res.d.data,
        })
      })
    },
  }),
)
