const master = require('../../../utils/app/master.js')
import commonBehavior from '../../../extra/components/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { getChannel, getAllCircle } from '../../../extra/apis/sns'
Page(
  master.build({
    behaviors: [commonBehavior, paginationBehaviors],
    data: {
      categoryList: [],
      categorySelected: 0,
    },
    onLoad() {
      this.getCategoryList()
      const { domain, mallId } = getApp().globalData
      this.setData({ circleDetailUrl: `${domain}a/custom/${mallId}/sns/circleDetail?id=` })
    },
    getCategoryList() {
      getChannel({
        pageIndex: 1,
        pageSize: 100,
      }).then(res => {
        if (res.d?.data) {
          this.setData({
            categoryList: res.d.data,
          })
          this.getList(true)
        }
      })
    },
    async getListApi(params) {
      const { categoryList, categorySelected } = this.data
      const res = await getAllCircle({
        ChannelId: categoryList[categorySelected].Id,
        ...params,
      })
      const list = res?.d?.data?.data || []
      return list?.map(n => ({
        ...n,
        count: n.JoinCount > 9999 ? '9999+' : n.JoinCount,
      }))
    },
    selectedCategory(e) {
      const { index } = e.currentTarget.dataset
      this.setData({ categorySelected: index })
      this.data.pageIndex = 1
      this.getList(true)
    },
    getMore() {
      const { isAll } = this.data
      if (!isAll) {
        this.data.pageIndex += 1
        this.getList(false)
      }
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)
