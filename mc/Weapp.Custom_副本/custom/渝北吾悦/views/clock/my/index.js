const master = require('../../../utils/app/master.js')
// const common = require('../../../utils/common')
import { getPunchInRecordList } from '../../../extra/apis/clock'
const statusTextList = ['未通过', '审核中', '已通过']
Page(
  master.build({
    data: {
      _st_data: {
        _cp: 'wsk_custom/clock/my',
        _signid: 0,
        _tit: '我的打卡',
      },
      list: [],
      pageIndex: 1,
      pageSize: 6,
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
      getPunchInRecordList({
        pageSize,
        pageIndex,
        myPunchIn: true,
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
                clockTime: n.createTime?.split(' ')[0],
                statusText: statusTextList[n.status + 1],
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
  }),
)
