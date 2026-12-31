const master = require('../../../utils/app/master.js')
import common from '../../../utils/common.js'
const { getUserAndMallCard } = require('../../../extra/apis/common')
import { getNftRouteList } from '../../../extra/extraUtils/nftRoutes'
Page(
  master.build({
    data: {
      loading: false,
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/wyjt/nft/my',
        _signid: 0,
        _tit: '',
      },
      userInfo: {},
      menuList: [],
    },
    onLoad() {
      this.setData({
        loading: true,
      })
      /* 菜单列表 */
      this.setMenuList()
    },
    autologinCallback() {
      if (common.isLogin()) {
        /* 用户信息 */
        this.getUserAndMallCard()
      } else {
        this.setData({
          loading: false,
        })
      }
    },
    setMenuList() {
      const routeList = getNftRouteList()
      this.setData({
        menuList: [
          /* 我的订单 */
          routeList.myOrder,
          /* 藏品记录 */
          routeList.collectionList,
          /* 藏品兑换 */
          routeList.exchange,
          /* 藏品记录 */
          routeList.userAgreement,
        ],
        routeList,
      })
    },
    getUserAndMallCard() {
      getUserAndMallCard().then(res => {
        if (res.d) {
          this.setData({
            loading: false,
            userInfo: {
              ...res.d,
              Avatar: res.d.Avatar || 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg',
            },
          })
        }
      })
    },
    gotoUserInfo: function() {
      let isLogin = common.isLogin()
      if (!isLogin) {
        common.goAuthPage(decodeURIComponent(decodeURIComponent(this.options.pageUrl)))
      }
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
