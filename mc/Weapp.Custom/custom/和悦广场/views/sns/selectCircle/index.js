import { getCreatedCircle, getDraftArticle } from '../../../extra/apis/sns'
const master = require('../../../utils/app/master.js')
import commonBehavior from '../../../extra/components/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import common from '../../../utils/common'
import { setUrl } from '../components/config'
Page(
  master.build({
    behaviors: [commonBehavior, paginationBehaviors],
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      list: [],
      url: {
        ...setUrl(),
      },
    },
    onLoad() {
      this.getDraftArticle()
    },
    onShow() {
      if (!common.isLogin()) {
        this.gotoPage({
          currentTarget: {
            dataset: {
              check: 'oc',
            },
          },
        })
        return
      }
      this.data.pageIndex = 1
      this.getList(true)
    },
    async getDraftArticle() {
      return await getDraftArticle().then(res => {
        if (res?.d?.bizCode === 1) {
          const { CircleId } = res.d.data
          this.gotoPage({
            currentTarget: {
              dataset: {
                url: `${this.data.url.publishArticle}&circleId=${CircleId}&hasDraft=1`,
              },
            },
          })
        }
      })
    },
    /* 获取用户创建的塘 */
    async getListApi(params) {
      const res = await getCreatedCircle(params)
      return (
        res?.d?.data
          ?.filter(n => n.AuditStatus === 1)
          ?.map(n => ({
            ...n,
            Background: /^sp_mall/.test(n.Background) ? n.Background?.replace(/^(\/)/, '') : `sp_mall/${n.Background}`,
          })) || []
      )
    },
    selectCircle(e) {
      const { item } = e.currentTarget.dataset
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: `${this.data.url.publishArticle}&circleId=${item.Id}`,
          },
        },
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},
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
    onReachBottom: function() {
      if (!this.data.isAll) {
        this.data.pageIndex += 1
        this.getList()
      }
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)
