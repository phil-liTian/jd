// @ts-ignore
import common from '../../../../utils/common.js'
import { getMallExtentionConfig } from '../../../apis/common'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    title: {
      type: String,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    list: [
      { title: '首页', isIcon: true, iconActive: 'ywj-homes', icon: 'ywj-home', page: 'https://m.mallcoo.cn/a/home/10008' },
      { title: '活动', isIcon: true, iconActive: 'ywj-activity_s', icon: 'ywj-activity', page: 'https://m.mallcoo.cn/a/custom/12317/home-desc' },
      {
        title: '定制',
        isIcon: true,
        iconActive: 'ywj-dingzhi_s',
        icon: 'ywj-dingzhi',
        photo: 'https://i1.mallcoo.cn/sp_mall/724fha43-273b-4995-9a03-43bc6afc8aef.png',
        page: 'https://m.mallcoo.cn/a/custom/12317/shopping/custommade',
        isbig: true,
      },
      { title: '购物车', icon: 'ywj-cart', isIcon: true, iconActive: 'ywj-cart_s', page: 'https://m.mallcoo.cn/a/shopping/12317/user/shoppingcart?istab=true' },
      { title: '我的', icon: 'ywj-wode', isIcon: true, iconActive: 'ywj-mine_s', page: 'https://m.mallcoo.cn/a/user/12317/center' },
    ],
  },
  pageLifetimes: {
    show() {
      const { globalBottomMenuList } = getApp().globalData
      if (!globalBottomMenuList) {
        this.getList()
      }
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //跳转页面
    gotoPage(e) {
      const { url, title, jump } = e.currentTarget.dataset
      if (title === this.properties.title) {
        return
      }
      common.goRoutePage(url, jump || 'redirectTo')
    },
    getList() {
      getMallExtentionConfig({
        ConfigKey: 'JGUHomeBottomTab',
      }).then(res => {
        if (!res.d) {
          return
        }
        const list = JSON.parse(res.d.ConfigValue || '[]')
        this.setData({
          list,
        })
      })
    },
  },
})
