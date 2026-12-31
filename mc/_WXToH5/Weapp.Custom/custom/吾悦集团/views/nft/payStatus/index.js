import { getOrderDetail } from '../../../extra/apis/nft/index'

const master = require('../../../utils/app/master.js')
import { getNftRouteList } from '../../../extra/extraUtils/nftRoutes'

Page(
  master.build({
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/wyjt/nft/payStatus',
        _signid: 0,
        _tit: '',
      },
      status: true,
      urls: {},
      orderDetail: {},
    },
    onLoad() {
      this.getOrderDetail()

      this.setData({
        urls: getNftRouteList(),
      })
    },
    getOrderDetail() {
      getOrderDetail({
        ID: this.options.id,
      }).then(res => {
        if (res.d) {
          this.setData({
            orderDetail: res.d,
          })
        }
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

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
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
  }),
)
