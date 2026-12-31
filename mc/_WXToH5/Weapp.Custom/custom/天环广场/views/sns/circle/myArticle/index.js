const master = require('../../../../utils/app/master.js')
import commonBehavior from '../../../../extra/components/commonBehavior'
import paginationBehaviors from '../../../../extra/behaviors/paginationBehaviors'
import { getPublishContentList } from '../../../../extra/apis/community/index'
Page(
  master.build({
    behaviors: [commonBehavior, paginationBehaviors],
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      pageSize: 20,
    },
    onLoad() {
      const { domain, mallId } = getApp().globalData
      const snsBaseUrl = `${domain}a/custom/${mallId}`
      this.setData({
        contentUrl: `${snsBaseUrl}/topic/aha?ID=`,
      })
    },
    onShow() {
      this.data.pageIndex = 1
      this.getList(true)
    },
    async getListApi(data) {
      const res = await getPublishContentList(data)
      return res.d
    },
    /**
     * 生命周期函数--监听页面加载
     */
  }),
)
