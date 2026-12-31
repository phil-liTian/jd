import { getNftRouteList } from '../../../../extra/extraUtils/nftRoutes'
import common from '../../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    list: [],
  },

  ready() {
    this.setRoute()
    const routeList = getNftRouteList()
    this.setData({
      list: [
        {
          url: routeList.index,
          route: 'views/nft/index/index',
          img: 'https://i1.mallcoo.cn/sp_mall/7704tc06-569a-47f4-8a0b-fe0d884a6fa8.png',
          activeImg: 'https://i1.mallcoo.cn/sp_mall/7b07t6b3-e988-4d86-aafe-a83a48ccd612.png',
        },
        {
          url: routeList.my,
          route: 'views/nft/my/index',
          img: 'https://i1.mallcoo.cn/sp_mall/760etacd-9a89-47bb-823e-f79d9958954b.png',
          activeImg: 'https://i1.mallcoo.cn/sp_mall/7b08t9c2-d0e7-45a1-8e17-6e167903fde8.png',
        },
      ],
    })
  },
  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url, 'redirectTo')
    },
    setRoute() {
      this.setData({
        route: getCurrentPages()?.slice(-1)[0]?.route,
      })
    },
  },
})
