import master  from '../../../utils/app/master'
import {getCommunityContent, getCommunityContentList} from '../apis/index'
import commonBehavior from '../config/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
Page( master.build({
  behaviors: [commonBehavior, paginationBehaviors],
  async getListApi ({pageIndex:PageIndex,pageSize: PageSize}){
    const {selectedTopic} = this.data
    const res = await getCommunityContentList({
      PageIndex,
      PageSize,
      TopicID: selectedTopic,
    })
    return res.d
  },
  onLoad () {
    this.getDetail()
    this.setBg()
  },
  getDetail () {
    return getCommunityContent({
      ID: this.options.id,
    }).then(res => {
      if(res.m !== 1){
        return
      }
      const {TopicID} = res.d
      this.setData({
        selectedTopic: TopicID,
      })
      this.getList()
    })
  },
}))
