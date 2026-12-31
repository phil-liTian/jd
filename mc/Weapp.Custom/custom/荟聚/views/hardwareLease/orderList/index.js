import master from '../../../utils/app/master'
import common from '../../../utils/common'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import {getLeaseOrder, getLeaseItemDetail} from '../apis/index'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import {statusList} from '../detail/config'

Page(master.build({
  behaviors: [paginationBehaviors],
  data: {
    title: '我的订单',
    ...getPageUrl([{
      pre: 'custom',
      next: 'hardwareLease/orderDetail?id=',
      name: 'detail',
    }]),
  },
  onShow () {
    this.data.pageIndex = 1
    this.data.list = []
    this.getList()
  },
  async getListApi (params) {
    const res = await getLeaseOrder({
      uuid: common.getLigthUID(),
      ...params,
    })
    return res.data.data?.map(n => ({
      ...n,
      statusName: statusList[n.orderStatus],

    }))
  },
  showRuleHandler ({currentTarget:{dataset: {no}}}) {
    getLeaseItemDetail({
      deviceNo: no,
    }).then(res => {
      if(res.bizCode !== 1){
        return
      }
      this.setData({
        usageInstructions: res.data.usageInstructions,
        showRule: true,
      })
    })

  },
  confirmHandler () {
    this.setData({
      showRule: false,
    })
  },

}))

