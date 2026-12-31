const common = require('../../utils/common.js')
const baseBehavior = require('../../utils/behavior/baseBehavior.js')
const api = require('../../utils/config/api.js')
Component({
  data: {
    loadUrl: `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/list`, // 芸豆商城
    giftWebDomain: `${getApp().globalData.domain}a/gift/`,
    jifen: getApp().globalData.jifen || '荟豆',
  },
  behaviors: [baseBehavior],
  methods: {
    gotoPage (e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
    getData: function () {
      let _this = this
      let postData = {
        mid: getApp().globalData.mallId,
        pi: 1,
        ps: 4,
        cid: '',
        bs: '',
        ce: 0,
      }
      common.invokeAPI(`${api.ApiRootUrl_Gift}giftmanager/GetGiftInfoList`, postData, {
        successCallback: function (res) {
          let result = res.d
          let list = []

          for (let i = 0; i < result.length; i++) {
            let imgUrl = common.formatImgUrl(result[i].p, 750, 375, 4)
            if (result[i].iht && result[i].tn) {
              imgUrl = common.formatImgUrl(result[i].tn, 750, 375, 4)
            }
            // 优惠价以 DiscountPrice 对象是否存在为准；无优惠价回退到原价 b / PayMoney（对齐 gift/index_c、home/index_c）
            var discount = result[i].DiscountPrice
            var hasDiscount = discount !== null && discount !== undefined
            var integral = hasDiscount ? discount.Bonus : result[i].b
            var payMoney = hasDiscount ? discount.Price : result[i].PayMoney
            var marketPrice = result[i].MarketPrice
            list.push({
              id: result[i].id,
              img: imgUrl,
              title: result[i].n,
              integralOrg: integral,
              integral: common.numSeparateFormat(integral),
              href: `${_this.data.giftWebDomain + getApp().globalData.mallId}/detail?gid=${result[i].id}`,
              stock: result[i].sc,
              payType: result[i].PayType,
              payMoneyOrg: payMoney,
              payMoney: common.numSeparateFormat(payMoney),
              IsVipPrice: result[i].IsVipPrice,
              marketPrice: marketPrice,
              IsAboutBegin: result[i].IsAboutBegin,
              LimitStockType: result[i].LimitStockType,
              LimitStockCount: result[i].LimitStockCount,
              Labels: result[i].Labels,
              IsNeedCard: result[i].IsNeedCard,
              MallCardTypeList: result[i].MallCardTypeList,
            })
            console.log('============')
          }
          _this.setData({
            giftList: list,
          })
          _this.triggerEvent('listChange', { hasData: list.length > 0 })
        },
        errorCallback: function (res) {
          wx.hideLoading()
          _this.setData({
            loading: false,
            loadText: '',
          })
          _this.triggerEvent('listChange', { hasData: false })
          wx.showToast({
            title: typeof (res.e) === 'undefined' ? '访问异常,请重试' : res.e,
            icon: 'none',
            duration: 2000,
          })
        },
      }, 1)
    },
  },
  lifetimes:{
    attached (){
      this.getData()
    },
  },
})