import master  from '../../../utils/app/master'
import {getCommentsByContentId} from '../apis/index'
import commonBehavior from '../config/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
Page( master.build({
  behaviors: [commonBehavior, paginationBehaviors],
  async getListApi ({pageIndex,pageSize, ...rest}){
    const res = await getCommentsByContentId({
      PageIndex: pageIndex,
      PageSize: pageSize,
      ...rest,
      ContentID: this.options.id,
    })
    return res.d?.map(n => this.formatComment(n))
  },
  onLoad () {
    this.setData({
      id: this.options.id,
    })
    this.getList()
  },
  async getCommentChildren ({detail: index}) {
    const {list} = this.data
    const comments = await this.getListApi({pageIndex: 1, pageSize: 999, MainCommentID: list[index].ID})
    this.setData({
      [`list[${index}].Comments`]: comments,
    })
  },
  addCommentChild ({detail: {index,child}}) {
    this.setData({
      [`list[${index}].Comments`]: [child,...this.data.list[index].Comments],
    })
  },
}))
