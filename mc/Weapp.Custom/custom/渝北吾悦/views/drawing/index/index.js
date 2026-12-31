const master = require('../../../utils/app/master.js')
import commonBehavior from '../../../extra/components/commonBehavior'
import { getDrawLotsList, getDrawLotsTopImage } from '../../../extra/apis/drawing'

Page(
  master.build({
    behaviors: [commonBehavior],
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/drawing/index',
        _signid: 0,
        _tit: '预约抽签',
      },
      detailUrl: '',
      pageSize: 10,
      pageIndex: 1,
      /* 往期的页数 */
      pageIndexLast: 0,
      list: [],
      lastList: [],
      banner: {},
    },
    onLoad() {
      const { mallId, domain } = getApp().globalData
      this.setData({
        detailUrl: `${domain}a/custom/${mallId}/drawing/detail?id=`,
      })
      this.getList()
      /* 头图 */
      this.getBanner()
    },
    getBanner() {
      getDrawLotsTopImage().then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          banner: res.d,
        })
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},
    /*  初始化 */
    getList() {
      const { pageSize, pageIndex, pageIndexLast, list, lastList, isLoadAllList } = this.data
      getDrawLotsList({
        dataType: !isLoadAllList ? 0 : 1, // 0 是活动中， 1是往期
        pageSize,
        pageIndex: !isLoadAllList ? pageIndex : pageIndexLast,
      })
        .then(res => {
          if (res.d.data) {
            const { data, totalCount } = res.d.data
            if (isLoadAllList) {
              this.setData({
                lastList: lastList.concat(data),
                isLoadAllLastList: totalCount === lastList?.length + data?.length,
              })
            } else {
              this.setData({
                list: list.concat(data),
                isLoadAllList: totalCount === list?.length + data?.length,
              })
            }
            if (data.length <= 1 && !isLoadAllList) {
              this.data.pageIndexLast += 1
              this.getList()
            }
            wx.stopPullDownRefresh()
          }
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
    onPullDownRefresh() {
      this.data.list = []
      this.data.pageIndexLast = []
      this.data.pageIndexLast = 1
      this.data.pageIndex = 1
      this.data.isLoadAllList = false
      this.data.isLoadAllLastList = false
      this.getList()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      const { isLoadAllList, isLoadAllLastList } = this.data
      if (!isLoadAllList || !isLoadAllLastList) {
        if (!isLoadAllList) {
          this.data.pageIndex += 1
        } else {
          this.data.pageIndexLast += 1
        }
        this.getList()
      }
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)
