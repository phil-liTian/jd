import { getPersonalDataByArticle, getPersonalDataByCircle, getPersonalDataByComment } from '../../../extra/apis/sns'

const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
import commonBehavior from '../../../extra/components/commonBehavior'
import { setUrl, setVideo } from '../components/config'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
Page(
  master.build({
    behaviors: [commonBehavior, paginationBehaviors],
    data: {
      tabList: [{ label: '帖子' }, { label: '评论' }],
      tabIndex: 0,
      ...setUrl(),
    },
    onLoad() {
      this.setData({
        type: this.options.type,
      })
    },
    autologinCallback() {
      this.getList(true)
    },
    changeTab(e) {
      this.setData({
        tabIndex: e.detail,
      })
      this.data.pageIndex = 1
      this.getList(true)
    },
    async getListApi(params) {
      const { tabIndex } = this.data
      const { type } = this.options
      const apis = {
        subscribed: getPersonalDataByCircle,
        collected: getPersonalDataByArticle,
        liked: [getPersonalDataByArticle, getPersonalDataByComment],
      }

      const api = type === 'liked' ? apis[type][tabIndex] : apis[type]
      const res = await api({
        ...params,
        Type: type === 'liked' ? 1 : type === 'collected' ? 2 : 1,
      })
      return (
        res?.d.data?.data?.map(n => ({
          ...n,
          time: common.dateFormat(n.CreateTime, 'MM/dd'),
          ...setVideo({ Pictures: [n.ArticlePicture] }),
        })) || []
      )
    },
    jumpHandler(e) {
      const { tabIndex, circleDetailUrl, articleDetail } = this.data
      const { item } = e.currentTarget.dataset
      const { type } = this.options
      const urls = {
        subscribed: circleDetailUrl,
        collected: articleDetail,
        liked: articleDetail,
      }
      common.goRoutePage(`${urls[type]}${item.CircleId || item.ArticleId}&toComment=${+tabIndex && type === 'liked' ? 1 : 0}`)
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
