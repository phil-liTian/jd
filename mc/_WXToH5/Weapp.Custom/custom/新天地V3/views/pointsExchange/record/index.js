const master = require('../../../utils/app/master.js')
import { getExchangeRecordList } from '../../../extra/apis/pointsExchange'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'

Page(
  master.build({
    behaviors: [paginationBehaviors],
    data: {
      list: [],
      pageSize: 10,
      pageIndex: 1,
    },

    onLoad () {
      this.getListInit()
    },

    async getListApi (params) {
      const { mallId } = getApp().globalData
      const { pageSize, pageIndex } = params
      const res = await getExchangeRecordList({
        MallID: mallId,
        pageSize,
        pageIndex,
      })
      if (res.d && res.d.bizCode === 1 && res.d.data) {
        return res.d.data.data || []
      }
      return []
    },
  })
)
