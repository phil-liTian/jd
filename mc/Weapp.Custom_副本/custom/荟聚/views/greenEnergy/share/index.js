import master from '../../../utils/app/master'
import common from '../../../utils/common'
import styleBehavior from '../behavirs/style'
import { getInviteTaskDetail, getInviteList } from '../apis/index'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import getShareData from '../utils/getShareData'
Page(master.build({
  behaviors: [styleBehavior, paginationBehaviors],
  data: {
    ...(function () {
      return {
      }
    }()),
  },
  onLoad () {
    this.getThemeConfig(1)
    getInviteTaskDetail().then(res => {
      if(res.bizCode !== 1) {
        return 
      }
      this.setData({
        detail: res.data,
      })
    })
    this.getList()
  },
  async getListApi (params) {
    const res = await getInviteList(params)
    if(res.bizCode !== 1){
      return
    }
    this.setData({
      totalCount: res.data.totalCount,
    })
    return res.data.data?.map(n => ({
      ...n,
      createTime: common.dateFormat(n.createTime, 'yyyy.MM.dd HH:mm'),
    }))
  },
  onShareAppMessage (e) {
    common.saAddEventArg({
      eventarg: e?.form === 'button' ? '8baf81':'de1eef',
    })
    const { shareTitle, shareImage } = this.data.detail
    return getShareData({ shareTitle, shareImage })
  },
  
}))
