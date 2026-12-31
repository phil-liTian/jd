const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
var util = require('../../utils/util/util.js')
const scrollHeight = getApp().globalData.windowHeight
import { getReserveOrderDetail } from '../../extra/apis/park/index'
Page(
  master.build({
    data: {
      scrollHeight: scrollHeight,
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/jywy/reservationStatus',
        _signid: 0,
        _tit: '预约状态',
      },
      status: true,
      orderInfo: {},
    },
    onShow() {
      
    },
    onLoad: function (option) {
      this.setData({
        orderInfo: JSON.parse(option.reservationInfo || '{}')
      })
      // this.getReserveOrderDetail(option.id)
    },
    async getReserveOrderDetail(id) {
      const data = {
        UID: common.getUid(),
        OrderID: parseInt(id),
      }
      const res = await getReserveOrderDetail(data)
      this.setData({
        orderInfo: res?.d || {}
      })
    },

    /* 下拉刷新 */
    onRefresh: async function () {

    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },

    /**
     * 用户点击右上角分享
     */
  }),
)
