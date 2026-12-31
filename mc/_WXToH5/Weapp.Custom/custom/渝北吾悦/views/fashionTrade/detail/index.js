const master = require('../../../utils/app/master.js')
import { getBestTradingDetail } from '../../../extra/apis/fashionTrade'
Page(
  master.build({
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/fashiond/detail',
        _signid: 0,
        _tit: '潮物详情',
      },
    },
    onLoad() {
      this.getDetail()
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
    getDetail() {
      getBestTradingDetail({
        id: this.options.ID,
      })
        .then(res => {
          if (res?.d) {
            this.setData({
              detail: res.d.data,
            })
          }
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
      this.getDetail()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
    closePopup() {
      this.setData({
        showPopup: false,
      })
    },
    /**
     * @describe: 打卡
     * @user: holmes
     * @date: 2022/6/9
     * @params:
     * @return:
     */
  }),
)
