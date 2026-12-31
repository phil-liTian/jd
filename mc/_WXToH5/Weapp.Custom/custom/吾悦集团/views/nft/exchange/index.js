import master from '../../../utils/app/master.js'
import common from '../../../utils/common.js'
import { exchangeCollection } from '../../../extra/apis/nft/index'
import { getNftRouteList } from '../../../extra/extraUtils/nftRoutes'

Page(
  master.build({
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/wyjt/nft/exchange',
        _signid: 0,
        _tit: '藏品兑换',
      },
      showModal: false,
      value: '',
      routeList: getNftRouteList(),
    },
    onLoad: function() {},
    input(e) {
      this.data.value = e.detail.value
    },
    /* 兑换 */
    exchange() {
      const { value } = this.data
      if (!value) {
        wx.showToast({ title: '请输入兑换码', icon: 'none' })
        return
      }

      let isLogin = common.isLogin()
      if (!isLogin) {
        common.goAuthPage(decodeURIComponent(decodeURIComponent(this.options.pageUrl)))
        return
      }

      exchangeCollection({
        ExCode: value,
      })
        .then(res => {
          this.setData({
            showModal: true,
            errorMsg: (!res.d && res.e) || '',
          })
        })
        .catch(error => {
          this.setData({
            showModal: true,
            errorMsg: (!error.d && error.e) || '',
          })
        })
    },
    closeModal() {
      this.setData({
        showModal: false,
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
