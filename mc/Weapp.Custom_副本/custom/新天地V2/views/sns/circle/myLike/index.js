const master = require('../../../../utils/app/master.js')
import paginationBehaviors from '../../../../extra/behaviors/paginationBehaviors'
import {getListContentList} from './api'
import getMallInfo from '../../../../extra/extraUtils/getMallInfo'
Page(master.build({
  behaviors: [paginationBehaviors],
  data: {

    list: [],
    pageSize: 10,
    pageIndex: 1,
  },
  async onLoad () {
    this.getList()
    this.setData({
      mallInfo: await getMallInfo(),
    })
  },
  async getListApi () {
    const {pageSize, pageIndex} = this.data
    const res = await getListContentList({
      pageSize,pageIndex,
    })

    return res.d
  },
}))
