import master from '../../../utils/app/master'
import common from '../../../utils/common'


import styleBehavior from '../behavirs/style'
import listBehavior from '../behavirs/list'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { getTaskProgressList } from '../apis/index'
import { taskTypeList } from '../utils/options'

Page(master.build({
  behaviors: [styleBehavior, listBehavior, paginationBehaviors],
  data: {
    ...(function () {
      return {
      }
    }()),
  },
  onLoad () {
    const { type } = this.options
    const taskType = +type || 0
    this.setData({
      taskType,
      taskName: taskTypeList.find(n => n.value === taskType)?.label || '任务',
    }) 
    this.getList()
    this.getThemeConfig()
  },
  async getListApi (params) {
    const res = await getTaskProgressList({
      ...params,
      uuid: common.getLigthUID(),
      taskForm: this.data.taskType,
      prePageIndex: params.pageIndex,
    })
    if (res.bizCode !== 1) {
      return []
    }
    const { totalEnergyValue, totalCarbonValue, totalCount, progressList } = res.data
    this.setData({
      totalEnergyValue, totalCarbonValue, totalCount,
    })
    return progressList
  },
}))
