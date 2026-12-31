import master from '../../../utils/app/master'
import styleBehavior from '../behavirs/style'
import listBehavior from '../behavirs/list'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { getUserCarbonList } from '../apis/index'
Page(master.build({
  behaviors: [styleBehavior, listBehavior, paginationBehaviors],
  data: {
    ...(function () {
      return {
      }
    }()),
  },
  onLoad () {
    this.getList()
  },
  async getListApi (params) {
    const res = await getUserCarbonList({
      ...params,
    })
    if(res.bizCode !== 1){
      return []
    }
    const { totalCarbonValue, carbonDetailModelList } = res.data
    this.setData({
      totalCarbonValue,
    })
    return carbonDetailModelList
  },
  
}))