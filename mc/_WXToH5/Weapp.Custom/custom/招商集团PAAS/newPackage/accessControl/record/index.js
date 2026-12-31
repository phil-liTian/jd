import master from '../../../utils/app/master'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import {getOpenDoorRecordList} from '../../../extra/apis/accessControl'
Page(master.build({
  behaviors: [paginationBehaviors],
  async getListApi () {
    const {list} = this.data
    const res = await getOpenDoorRecordList({
      lastId: list[list.length - 1]?.Id || 0,
      pageSize: 10,
      pageIndex: 10,
    
    })
    return res.d.data
  },
  onLoad () {
    this.getList()
  },
}))
