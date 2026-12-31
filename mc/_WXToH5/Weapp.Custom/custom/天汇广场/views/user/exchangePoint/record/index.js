import master from '../../../../utils/app/master'
import paginationBehaviors from '../../../../extra/behaviors/paginationBehaviors'
import {getExchangeRecord} from '../apis'
Page(master.build({
  behaviors: [paginationBehaviors],
  data: {
    totalPoints: 5000,
    list: [],
    pointIcon2: 'https://i1.mallcoo.cn/sp_mall/8a0fqc94-40eb-430b-8ec3-786af7167f62.png',
  },

  onLoad () {
    this.getList()
  },
  async getListApi () {
    const {list} = this.data
    const res = await getExchangeRecord({
      LastId: list?.[list.length - 1]?.Id || 0,
      PageSize: 10,
    })
    this.setData({
      totalValue: res.d.data.ThePoint,
    })
    return res.d.data.Records
  },
}))
