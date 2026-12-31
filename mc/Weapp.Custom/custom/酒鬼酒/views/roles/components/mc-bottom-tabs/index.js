
import common from '../../../../utils/common.js'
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
      // { title: '首页', isIcon: true, iconActive: 'ywj-homes', icon: 'ywj-home', page: `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}` },
      // {
      //   title: '定制',
      //   isIcon: true,
      //   iconActive: 'ywj-dingzhi_s',
      //   icon: 'ywj-dingzhi',
      //   photo: 'https://i1.mallcoo.cn/sp_mall/724fha43-273b-4995-9a03-43bc6afc8aef.png',
      //   page: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shopping/custommade`,
      // },
      // { title: '报表', icon: 'ywj-operate', isIcon: true, iconActive: 'ywj-operatecur', page: `${getApp().globalData.domain}a/privator/${getApp().globalData.mallId}/report/index` },
      // { title: '我的', icon: 'ywj-wode', isIcon: true, iconActive: 'ywj-mine_s', page: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center` },
    ],
  },
  /**
   * 组件的方法列表
   */
  methods: {
    // 跳转页面
    gotoPage(e) {
      const { url, title, jump } = e.currentTarget.dataset
      if (title === this.properties.title) {
        return
      }
      common.goRoutePage(url, jump || 'redirectTo')
    },
  },
})
