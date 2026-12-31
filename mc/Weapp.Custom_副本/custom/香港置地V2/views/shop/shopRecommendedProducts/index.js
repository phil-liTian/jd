const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Page(master.build({
  data: {
    products: [],
    visibleCount: 4,
    loaded: false,
    navHeight: 0,
  },

  onLoad (options) {
    const { statusBarHeight = 20, mallId } = getApp().globalData || {}
    const shopId = Number(options.id)
    this.setData({ navHeight: statusBarHeight + 44 })

    if (!shopId || !mallId) {
      common.showToast('商场和商户不能为空')
      this.setData({ loaded: true })
      return
    }

    this.loadProducts(Number(mallId), shopId)
  },

  loadProducts (mallId, shopId) {
    const url = getApp().globalData.domain + 'api/customv3/ZhongHuan/ShopRecommendedDishes/GetList'
    common.invokeAPI(url, { MallID: mallId, shopId }, {
      successCallback: res => {
        if (!res || res.m !== 1) {
          common.showToast((res && res.e) || '主推商品加载失败，请稍后再试')
          this.setData({ loaded: true })
          return
        }
        if (!res.d || res.d.bizCode !== 1) {
          common.showToast((res.d && res.d.msg) || '主推商品加载失败，请稍后再试')
          this.setData({ loaded: true })
          return
        }
        this.setData({
          products: Array.isArray(res.d.data) ? res.d.data : [],
          loaded: true,
        })
      },
      errorCallback: res => {
        common.showToast((res && (res.e || res.errMsg)) || '主推商品加载失败，请稍后再试')
        this.setData({ loaded: true })
      },
    })
  },

  showMore () {
    this.setData({ visibleCount: this.data.products.length })
  },
}))
