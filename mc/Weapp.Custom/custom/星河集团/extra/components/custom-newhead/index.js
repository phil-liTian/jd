import common from '../../../utils/common.js'
import baseBehavior from '../../../utils/behavior/baseBehavior'

Component({
  behaviors: [baseBehavior],
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    configData: {},
    userInfo: {
      Bonus: '-',
      CouponCount: '-',
      CardTitle: '-',
    },
    pointUrl: '',
    couponUrl: '',
    vipUrl: '',
    swiperList: [],
    current: 1,
    initCurrent: 0,
    jifen: getApp().globalData.jifen,
  },
  ready () {
    this.init()
  },
  /**
   * 组件的方法列表
   */
  methods: {
    init () {
      this.setData({
        pointUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`,
        couponUrl: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`,
        mycardbag: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/mycardbag`,
        vipUrl: this.getVipUrl(),
      })
      this.getUerAndMallCard()
      this.getMyCouponCount()
      this.getSwiperData()
      this.GetTopCarouselAndReceiveList()
    },
    setFixed (status) {
      this.setData({
        isFixedtabTitle: status,
      })
    },
    getVipUrl () {
      if (getApp().globalData.mallId == 12717) {
        return `${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/article/detail?id=25015`
      }
      return `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`
    },
    menuTap: function () {
      this.setData({
        popStatus: !this.data.popStatus,
        leftMenuState: this.data.popStatus ? 'left_menu' : 'left_menu on',
      })
    },
    // 展示选择商场
    showSelect (data) {
      this.triggerEvent('showSelect', data)
    },
    changeMall (e) {
      this.triggerEvent('changeMall', e)
    },
    showPop (data) {
      if (getApp().globalData.setMallStatus != 1) {
        getApp().globalData.setMallStatus = 1
        this.triggerEvent('showPop', data)
      }
    },
    toLink (e) {
      const { url } = e.currentTarget.dataset
      if (common.isLogin()) {
        common.goRoutePage(url)
      } else {
        common.goAuthPage()
      }
    },
    getUerAndMallCard () {
      common.invokeAPI(
        `${getApp().globalData.domain}api/user/user/GetUserAndMallCard`,
        {
          MallId: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            if (res.m === 1 && res.d) {
              this.setData({
                'userInfo.Bonus': res.d.Bonus || 0,
                'userInfo.CardTitle': res.d.CardTitle || 0,
              })
            }
          },
          errorCallback: res => { },
          tokenInvalid: () => { },
        }
      )
    },
    getMyCouponCount () {
      common.invokeAPI(
        `${getApp().globalData.domain}api/user/Coupon/GetMyCouponCount`,
        {
          MallId: getApp().globalData.mallId,
          SearchType: 1,
        },
        {
          successCallback: res => {
            if (res.m === 1) {
              this.setData({
                'userInfo.CouponCount': res.d || 0,
              })
            }
          },
          errorCallback: res => { },
          tokenInvalid: () => { },
        }
      )
    },
    getSwiperData () {
      common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/XingHeAPI/GetComponent`,
        {
          MallID: getApp().globalData.mallId,
          Code: 'XingHe_Home_Banner',
        },
        {
          successCallback: res => {
            if (res.m === 1 && res.d) {
              const result = res.d.map(item => {
                return {
                  imgUrl: common.formatImgUrl(item.Photo, 750, 1020, 1, 100, '_raw'),
                  link: item.Url,
                }
              })
              if (result.length === 1) {
                this.setData({
                  current: 0,
                  initCurrent: 0,
                })
              } else {
                this.setData({
                  current: 1,
                  initCurrent: 1,
                })
              }
              this.setData({
                swiperList: result,
              })
            }
          },
          errorCallback: res => {
            this.setData({
              current: 0,
              initCurrent: 0,
            })
          },
        }
      )
    },
    // 轮播滚动切换
    swiperChangeHandle (e) {
      let { current } = e.detail
      this.setData({
        current,
      })
    },
    gotoPage (e) {
      common.goRoutePage(e.currentTarget.dataset.url, 'navigateTo', false, true)
    },
    // 查询待领取卡
    GetTopCarouselAndReceiveList () {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetTopCarouselAndReceiveList`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            this.setData({
              hasgiftcard: !common.isNullOrEmpty(result.infoList) ? true : false,
            })
          }
        },
      })
    },
  },
})
