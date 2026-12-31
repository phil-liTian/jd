const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { getOrderList } from '../../../extra/apis/user/pointTransfer'
function initData () {
  const { statusBarHeight, jifen } = getApp().globalData
  return {
    navigationBarHeight: statusBarHeight + 44,
    jifen,
  }
}
Page(
  master.build({
    behaviors: [paginationBehaviors],
    data: {
      ...initData(),
    },
    onLoad () {
      this.getList(true)
    },
    async getListApi ({ pageIndex, pageSize }) {
      const res = await getOrderList({
        PageIndex: pageIndex,
        PageSize: pageSize,
      })
      return res.d?.map(n => ({
        ...n,
        time: common.dateFormat(n.createTime || '', 'yyyy.MM.dd HH:mm:ss'),
      }))
    },
  })
)
