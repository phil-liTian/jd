const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
import { getDonationProjectList } from '../../../extra/apis/greenEnergy/greenEnergy'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { setUrl } from '../index/config'
import pageBehaviors from '../../../extra/behaviors/pageBehaviors'
Page(
  master.build({
    behaviors: [paginationBehaviors, pageBehaviors],
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      list: [],
      pageSize: 10,
      pageIndex: 1,
      ...setUrl(),
    },
    onLoad() {
      this.init()
    },
    async init() {
      this.data.pageIndex = 1
      return await this.getList(true)
    },
    async getListApi(params) {
      const res = await getDonationProjectList({
        ...params,
      })
      const now = common.dateFormat(new Date(), 'yyyy-MM-dd HH:mm:ss')
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', now)
      return (
        res.d?.data?.data?.map(n => ({
          ...n,
          isEnd: now >= n.EndTime,
        })) || []
      )
    },
  }),
)
