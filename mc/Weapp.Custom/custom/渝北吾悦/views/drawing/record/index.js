const master = require('../../../utils/app/master.js')
import { getDrawLotsRecord } from '../../../extra/apis/drawing'
Page(
  master.build({
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/drawing/record',
        _signid: 0,
        _tit: '参与记录',
      },
      list: [],
      jifen: getApp().globalData.jifen,
      isAll: false,
      isLoaded: true,
      pageIndex: 1,
      pageSize: 6,
      totalCount: 0,
      now: '',
      isShowQrCode: false,
    },
    onLoad() {
      this.getList()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},
    getList() {
      const { pageIndex, pageSize } = this.data
      getDrawLotsRecord({
        pageIndex,
        pageSize,
      })
        .then(res => {
          if (!res.d?.data) {
            return
          }
          const { data: list, totalCount } = res.d.data || {}
          const { domain, mallId } = getApp().globalData
          const now = new Date()
          const url = `${domain}a/custom/${mallId}/drawing/record-detail?id=`
          this.setData({
            list: this.data.list.concat(
              list?.map(n => ({
                ...n,
                url: url + n.id,
                isDrawingEnd: new Date(n.drawTime?.replace(/-/g, '/')) < now,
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
    onReachBottom: function() {
      const { totalCount, list } = this.data
      if (totalCount > list.length) {
        this.data.pageIndex += 1
        this.getList()
      }
    },
    closePanel() {
      this.setData({
        isShowQrCode: false,
      })
    },
    showQrcode(e) {
      const { domain, mallId } = getApp().globalData
      const { index } = e.currentTarget.dataset
      const item = this.data.list[index]
      this.setData({
        isShowQrCode: true,
        qrCodeUrl: `${domain}a/home/${mallId}/service/CreateQrCode?code=${item?.couponInfoModel?.couponVCode}&w=600&h=600`,
      })
    },
  }),
)
