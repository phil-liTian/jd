import master from '../../../utils/app/master'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import {greenActiveReward} from '../index/apis'
import common from '../../../utils/common'
const taskType = ['', '绿色消费', '绿动有礼', '低碳出行']
Page(master.build({
  behaviors: [paginationBehaviors],
  data: {
    ...(function (){
      const {domain, mallId, statusBarHeight} = getApp().globalData
      return {
        navigationBarHeight: statusBarHeight+ 44,
        couponUrl: `${domain}a/coupon/${mallId}?MyCoupon/Details?couponID=`,
      }
    }()),
  },
  onLoad () {
    this.getList()
  },
  async getListApi (params) {
    const res = await greenActiveReward({
      activeId: this.options.activeId,
      pageModel: {
        ...params,
      },
    })
    if(res.d.bizCode !== 1){
      return []
    }
    return  res.d.data.data?.map(n => (
      {
        ...n,
        createTime: common.dateFormat(n.createTime, 'yyyy.MM.dd HH:mm:ss'),
        taskType: taskType[n.taskType],
      }
    )) || []
  },
}))
