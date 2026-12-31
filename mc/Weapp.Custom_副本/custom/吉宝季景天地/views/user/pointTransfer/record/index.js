const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common')
import paginationBehaviors from '../../../../extra/behaviors/paginationBehaviors'
import { getOrderList } from '../../../../extra/apis/user/pointTransfer'
Page(
  master.build({
    behaviors: [paginationBehaviors],
    data: {
      jifen: getApp().globalData.jifen,
    },
    onLoad() {
      this.getList(true)
    },
    async getListApi(params) {
      const res = await getOrderList(params)
      return (
        res.d?.map(n => ({
          ...n,
          bonusClearTime: common.dateFormat(n.bonusClearTime, 'yyyy-MM-dd'),
          createTime: common.dateFormat(n.createTime, 'yyyy-MM-dd HH:mm:ss'),
        })) || []
      )
    },
  }),
)
