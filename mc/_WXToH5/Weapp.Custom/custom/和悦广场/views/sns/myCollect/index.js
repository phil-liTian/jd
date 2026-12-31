const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import commonBehavior from '../../../extra/components/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { getPersonalDataByArticle, collectionArticle } from '../../../extra/apis/sns'
import { setVideo, setUrl } from '../components/config'

Page(
  master.build({
    behaviors: [commonBehavior, paginationBehaviors],
    data: {
      ...setUrl(),
    },
    onLoad() {
      this.getList(true)
    },
    async getListApi(params) {
      const res = await getPersonalDataByArticle({
        ...params,
        Title: this.data.searchValue,
        Type: 3,
      })
      return (
        res?.d.data?.data?.map(n => ({
          ...n,
          time: common.dateFormat(n.CreateTime, 'yyyy/MM/dd'),
          ...setVideo({ Pictures: [n.ArticlePicture] }),
        })) || []
      )
    },
    searchChange(e) {
      this.setData({
        searchValue: e.detail.value,
      })
      this.data.pageIndex = 1
      this.getList(true)
    },
    showToolPanelHandler(e) {
      this.data.currentItemIndex = e.currentTarget.dataset.index
      this.setData({
        showPanel: true,
      })
    },
    closePanel() {
      this.setData({
        showPanel: false,
      })
    },
    cancelCollect() {
      this.closePanel()
      const { currentItemIndex: index, list } = this.data
      const item = list[index]
      collectionArticle({
        Type: 2,
        ArticleId: item.ArticleId,
      }).then(res => {
        if (res.d.bizCode) {
          list.splice(index, 1)
          this.setData({
            list,
          })
        }
      })
    },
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
