import master from '../../../utils/app/master'
import common from '../../../utils/common'
import styleBehavior from '../behavirs/style'
import listBehavior from '../behavirs/list'
import { getInviteList, getInviteTaskDetail } from '../apis/index'
import getShareData from '../utils/getShareData'

Page(master.build({
  behaviors: [styleBehavior, listBehavior],
  data: {
    ...(function () {
      return {
      }
    }()),
  },
  onLoad () {
    this.getList()
    this.getThemeConfig()
    getInviteTaskDetail().then(res => {
      if (res.bizCode !== 1) {
        return
      }
      this.setData({
        detail: res.data,
      })
    })
    
  },
  async getListApi (params) {
    const res = await getInviteList(params)
    if (res.bizCode !== 1) {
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
      eventarg: e?.form === 'button' ? '82c636' : '3df428',
    })
    const { shareTitle, shareImage } = this.data.detail
    return getShareData({ shareTitle, shareImage })
  },
}))
