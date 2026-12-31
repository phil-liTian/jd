/*
 * @Author: your name
 * @Date: 2022-01-20 15:19:28
 * @LastEditTime: 2022-03-01 17:10:06
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\components\mc-address\mc-address.js
 */
import common from '../../../utils/common.js'
import { getMalls } from '../../extraUtils/extraUtils'
let { domain } = getApp().globalData

Component({
  data: {
    shops: [],
    currentshop: [],
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
  },
  properties: {
    backgroundValue: {
      type: String,
      value: 'rgba(255,255,255,1)',
      observer: function(value) {
        let navBarOpacity = value.match(/(\d\.\d+)/)
        this.setData({
          backgroundValue: value,
          navBarOpacity: navBarOpacity && navBarOpacity[0],
        })
      },
    },
  },
  lifetimes: {
    attached() {
      // this.getShops();
    },
    detached() {},
    ready() {
      this.getShops()
    },
  },
  pageLifetimes: {
    show() {
      this.getShops()
    },
  },
  methods: {
    async getShops() {
      let groupmalls = common.getCookie('wyyzcGroupMalls') || '[]'

      groupmalls = JSON.parse(groupmalls)

      this.setData({
        statusBarHeight: getApp().globalData.statusBarHeight,
        topDistance: getApp().globalData.statusBarHeight ? getApp().globalData.statusBarHeight + 32 : 20,
      })

      if (groupmalls.length) {
        this.dataHandle(groupmalls)
        return
      }
      let shops = await getMalls()
      this.dataHandle(shops)
      common.setCookie('wyyzcGroupMalls', JSON.stringify(shops))
    },
    setMallName(name) {
      this.setData({
        'currentshop.MallName': name,
      })
    },
    dataHandle(shops) {
      let currentshop = {},
        mallId = getApp().globalData.mallId

      for (let i = 0; i < shops.length; i++) {
        let city = shops[i].list || []
        for (let j = 0; j < city.length; j++) {
          let shop = city[j].list
          for (let k = 0; k < shop.length; k++) {
            if (shop[k].MallID == mallId) {
              currentshop = shop[k]
              break
            }
          }
        }
      }
      this.setData({
        currentshop,
      })
    },
    selectShop() {
      let url = `${domain}a/custom/${getApp().globalData.mallId}/wyyzc/changeshop`
      common.goRoutePage(url)
    },
    stopPageScroll() {
      return
    },
  },
})
