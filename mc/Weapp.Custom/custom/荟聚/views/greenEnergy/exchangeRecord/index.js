import master from '../../../utils/app/master'
import common from '../../../utils/common'
import styleBehavior from '../behavirs/style'
import listBehavior from '../behavirs/list'
import { getExchangeList } from '../apis/index'
import { exChangeTypeList, exChangeNameList } from '../utils/options'

Page(master.build({
  behaviors: [styleBehavior, listBehavior],
  data: {
    title: '',
    ...(function () {
      return {
        isShowCertificates: false,
      }
    }()),
  },
  onLoad () {
    this.getThemeConfig(1)
    this.getList()
    const {type} = this.options
    this.setData({
      exchangeType: +type,
      title: exChangeNameList[+type],
    })
  },
  async getListApi (params) {
    const res = await getExchangeList({
      ...params,
      exchangeType: this.options.type,
    })
    if (res.bizCode !== 1) {
      return []
    }
    const { totalCount, totalCarbon, totalEnergyValue, exchangeOrderModelList } = res.data
    const {exchangeType} = this.data
    this.setData({
      totalCount, totalEnergyValue, totalCarbon,
    })
    return exchangeOrderModelList?.map(n => ({
      ...n,
      createTime: common.dateFormat(n.exchangeTime, 'yyyy.MM.dd HH:mm:ss'),
      createDate: common.dateFormat(n.exchangeTime, 'yyyy年MM月dd日'),
      iconName: exChangeTypeList[exchangeType],
    }))
  },
  setItem ({ currentTarget: { dataset: { item } } }) {
    this.setData({
      currentItem: item,
    })
  },

}))
