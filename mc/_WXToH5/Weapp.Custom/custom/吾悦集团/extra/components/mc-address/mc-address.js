import common from '../../../utils/common.js'
let { domain, statusBarHeight } = getApp().globalData
import {getGroupMalls} from '../../apis/common'
Component({
  properties: {
    IsGrayTheme: {
      type: String,
      value: '',
    },
  },
  data: {
    shops: [],
    currentshop: [],
    isShowSearch: false,
    getShopPromise: null,
  },
  lifetimes: {
    attached () {
      // this.getShops();
    },
    detached () {},
    ready () {
      this.getShops()
    },
  },
  pageLifetimes: {
    show () {
      this.getShops()
    },
  },
  methods: {
    getShops () {
      let data = { groupId: getApp().globalData.groupId },
        that = this,
        groupmalls = common.getCookie('xcwyGroupMalls') || '[]'

      groupmalls = JSON.parse(groupmalls)

      this.setData({
        statusBarHeight: getApp().globalData.statusBarHeight,
        topDistance: getApp().globalData.statusBarHeight ? getApp().globalData.statusBarHeight + 32 : 20,
      })

      if (groupmalls.length) {
        this.dataHandle(groupmalls)
        return
      }
      if(!this.data.getShopPromise) {
        this.data.getShopPromise = getGroupMalls(data)
      }
      this.data.getShopPromise.then(res => {
        if (res && res.m === 1) {
          let shops = res.d
          that.dataHandle(shops)
          common.setCookie('xcwyGroupMalls', JSON.stringify(shops))
        }
      })

    },
    setMallName (name) {
      this.setData({
        'currentshop.MallName': name,
      })
    },
    dataHandle (shops) {
      let currentshop = {},
        isShowSearch = false,
        mallId = getApp().globalData.mallId

      for (let i = 0; i < shops.length; i++) {
        let city = shops[i].list || []
        for (let j = 0; j < city.length; j++) {
          let shop = city[j].list
          for (let k = 0; k < shop.length; k++) {
            if (shop[k].MallID == mallId) {
              currentshop = shop[k]
              isShowSearch = shop[k].SearchMall
              break
            }
          }
        }
      }
      this.setData({
        currentshop,
        isShowSearch,
      })
    },
    selectShop () {
      let url = `${domain}a/custom/${getApp().globalData.mallId}/changeshop/index`
      common.goRoutePage(url)
    },
    searchProduct () {
      let url = `${domain}a/custom/${getApp().globalData.mallId}/searchproduct/index`
      common.goRoutePage(url)
    },
  },
})
