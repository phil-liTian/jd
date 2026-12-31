import master from '../../../utils/app/master'
import common from '../../../utils/common'
import styleBehavior from '../behavirs/style'
import listBehavior from '../behavirs/list'
import { getUserEnergyList } from '../apis/index'
import { exChangeTypeList,taskIconOptions } from '../utils/options'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'

Page(master.build({
  behaviors: [styleBehavior, listBehavior],
  data: {
    ...getPageUrl([
      {pre: 'custom', next: 'greenEnergyRecordDetail?id=', name: 'recordDetail'},
    ]),
    ...(function () {
      return {
        showSelect: false,
        pageSize: 10,
        searchType: 0,
        useType: 0,
        selectOptions: [{
          label: '全部',
          value: 0,
        }, {
          label: '绿色能量收入',
          value: 1,
        }, {
          label: '绿色能量支出',
          value: 2,
        }],
        useTypeOptions: [
          {label: '全部', value: ''},
          {label: '兑换树苗', value: 1},
          {label: '兑换碳', value: 2},
          {label: '兑换积分', value: 4},
          {label: '兑换礼品', value: 4},
          {label: '兑换公益金', value: 5},
        ],
      }
    }()),
  },
  onLoad () {
    this.getThemeConfig()
    this.getTemplateConfig()
    this.getList()
    this.getUserEnergyInfo()
  },
  inputHandler (e) {
    const { detail: { value }, currentTarget: { dataset: { key,input } } } = e
    this.setData({
      [key]: value,
    })
    this.setData({
      showSelect: false,
    })
    this[input]?.()
  },
  async getListApi (params) {
    const {searchType,useType, useTypeOptions} = this.data
    const res = await getUserEnergyList({
      ...params,
      type: searchType,
      exchangeType: searchType === 2? useTypeOptions[useType]?.value : 0,
    })
    if(res.bizCode !== 1){
      return [] 
    }
    const {totalEnergyValue,totalDisburseEnergyValue,totalCount:total,userEnergyModelList } = res.data || {}
    this.setData({
      total,
      totalEnergyValue,
      totalDisburseEnergyValue: Math.abs(totalDisburseEnergyValue),
    })
  
    return userEnergyModelList?.map(n => ({
      ...n,
      iconName: taskIconOptions[n.taskNo] ? taskIconOptions[n.taskNo]: exChangeTypeList[n.exchangeType],
    }))
  },
  selectSearchType ({ detail }) { 
    this.setData({
      searchType: detail,
    })
    this.init()
   
  },
  closePopup () {
    this.setData({
      showSelect: false,
    })
  },
  init () {
    this.data.pageIndex = 1
    this.data.list = []
    this.getList()
  },
  // 清零提示「去使用」跳转礼品兑换
  onClearTipUse () {
    const { greenEnergyConfig } = this.data
    common.goRoutePage(greenEnergyConfig?.pointUrl)
  },
}))
