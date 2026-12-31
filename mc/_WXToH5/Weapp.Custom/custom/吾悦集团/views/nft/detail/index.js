import master from '../../../utils/app/master.js'
import { getDigitalCollectionDetail, buyCollection, payOrderNotify, getDigitalConfig } from '../../../extra/apis/nft/index'
import { getNftRouteList } from '../../../extra/extraUtils/nftRoutes'
Page(
  master.build({
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/wyjt/nft/detail',
        _signid: 0,
        _tit: '藏品详情',
      },
      list: [],
      detailImageHeight: 642,
      showUserIdModal: false,
      now: Date.now(),
      nftRoutes: getNftRouteList(),
      showPayModal: false,
      payData: {},
    },
    onLoad() {
      this.getDetail()
    },
    getDetail() {
      getDigitalCollectionDetail({ id: this.options.id }).then(res => {
        if (res.d) {
          this.setData({
            detailInfo: res.d,
          })
        }
      })
    },
    imageLoad(e) {
      const { width, height } = e.detail
      this.setData({
        detailImageHeight: (642 / width) * height,
      })
    },
    closeUserIdModal() {
      this.setData({
        showUserIdModal: false,
      })
    },
    /* 支付 */
    payOrderNotify(data) {
      payOrderNotify(data).then(res => {
        console.log('支付', res)
      })
    },
    /* 立即购买 */
    buyNft() {
      const { id } = this.options
      const { nftRoutes } = this.data
      /* 生成订单 */
      buyCollection({
        CollectionID: id,
        callbackurl: `${nftRoutes.payStatus}?id=`,
      })
        .then(res => {
          if (res.d) {
            /* 免费领取 */
            if (res.d.amount === 0) {
              this.gotoPage({
                currentTarget: {
                  dataset: {
                    url: `${nftRoutes.payStatus}?id=${res.data.id}`,
                  },
                },
              })
              return
            }
            this.data.payData = res.d
            this.popPay.accquireOrderInfo(res.d.orderNo)
            this.setData({ showPayModal: true })
          }
        })
        .catch(error => {
          if (error.e === '未实名认证' || error.m === 1001) {
            this.setData({
              showUserIdModal: true,
            })
          }
        })
    },
    /**
     * @describe: 绑定身份成功
     * @user: holmes
     * @date: 2021/12/13
     * @params:
     * @return:
     */
    userIdSuccess() {},
    closepal() {
      this.setData({
        showPayModal: false,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.popPay = this.selectComponent('#popPay')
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
