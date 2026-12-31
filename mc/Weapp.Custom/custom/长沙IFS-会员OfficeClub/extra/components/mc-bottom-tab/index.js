const tabBarList = require('./tabConfig')
import route from '../../../utils/route/route.js'
// views/12/index.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    tabbarList: tabBarList,
    ua_page: 'home',
    routeUrl: '',
  },
  ready() {
    this.setData({
      // eslint-disable-next-line no-undef
      routeUrl: getCurrentPages().slice(-1)[0]?.__route__,
    })
  },
  /**
   * 组件的方法列表
   */
  methods: {
    tapProxy(e) {
      const { eventargs, item } = e.currentTarget.dataset
      if (item.route === this.data.routeUrl) {
        return
      }
      if (eventargs) {
        try {
          common.saAddEventArg(eventargs)
        } catch (ex) {}
      }
      wx.redirectTo({
        url: '/' + item.route,
      })
    },
  },
})
