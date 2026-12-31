const master = require('../../../utils/app/master.js')
import common from '../../../utils/common'
import { getPunchInActivityList } from '../../../extra/apis/clock'
const statusTextList = ['已下架', '已结束', '未开始', '进行中']
const statusColorClass = ['grey', 'grey', 'white', 'green']
Page(
  master.build({
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/clock/index',
        _signid: 0,
        _tit: '到店打卡',
      },
      list: [],
      pageIndex: 1,
      pageSize: 5,
    },
    onLoad() {
      this.getList()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},
    getList() {
      const { pageIndex, pageSize } = this.data
      getPunchInActivityList({
        pageSize,
        pageIndex,
      })
        .then(res => {
          if (!res.d?.data) {
            return
          }
          const { data: list, totalCount } = res.d.data || {}
          const { domain, mallId } = getApp().globalData
          const url = `${domain}a/custom/${mallId}/clock/detail?id=`
          this.setData({
            list: this.data.list.concat(
              list?.map(n => ({
                ...n,
                url: url + n.id,
                startTime: common.dateFormat(n.startTime, 'MM/dd'),
                endTime: common.dateFormat(n.endTime, 'MM/dd'),
                statusText: statusTextList[n.status + 2],
                statusClass: statusColorClass[n.status + 2],
              })),
            ),
            totalCount,
          })
          wx.stopPullDownRefresh()
        })
        .catch(() => {
          wx.stopPullDownRefresh()
        })
    },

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
    onPullDownRefresh: function() {
      this.data.list = []
      this.pageIndex = 1
      this.data.pageIndex = 1
      this.getList()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom() {
      const { totalCount, list } = this.data
      if (totalCount > list.length) {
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
