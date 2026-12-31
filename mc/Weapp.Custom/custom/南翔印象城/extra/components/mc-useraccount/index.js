// components/mc-swiper/mc-swiper.js
import common from '../../../utils/common.js'
const add_mini_cookie = '_add_mini'

Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    top: getApp().globalData.statusBarHeight,
    tabArr: [],
    userInfo: {},
    isLogin:'',
    isShowElement:false,
    loginUrl: getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/center',
    homeUrl : getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/center",
    orderUrl: getApp().globalData.domain + "a/gift/"+ getApp().globalData.mallId + "/record",
    mycoupon: getApp().globalData.domain + "a/coupon/"+ getApp().globalData.mallId +"/mycoupon/index",
    myorder: getApp().globalData.domain + "a/custom/"+ getApp().globalData.mallId +"/myordertype",
    jifen:getApp().globalData.jifen
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    getUserLoginInfo: function () {
      if (!common.isLogin()) {
        return
      }
      let that = this
      let postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(
        getApp().globalData.domain + 'api/user/user/GetUserAndMallCard',
        postData, {
        successCallback: function (res) {
          if (res.d) {
            let userInfo = {}
            userInfo = res.d
            userInfo.Avatar = common.getAvatar(userInfo.Avatar, 64, 64, 0, 100, '_raw');
            that.setData({
              userInfo: userInfo,
              isLogin:common.isLogin(),
              // isShowElement:true
            })
          }
        },
        errorCallback: function (res) { },
      }
      )
    },
    gotoLogin(e) {
      // let url = e.currentTarget.dataset.url;
      let url = '';
      common.goAuthPage(url)
    },
    _click(e) {
      let { index } = e.currentTarget.dataset
      this.setData({
        dataSource: index,
      })
    },


  },

  ready() {
    this.setData({
      isLogin:common.isLogin(),
      isShowElement:true
    })
    this.getUserLoginInfo()
  },
})
