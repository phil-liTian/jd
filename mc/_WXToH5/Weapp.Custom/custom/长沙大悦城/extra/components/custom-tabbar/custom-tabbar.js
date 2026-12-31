const common = require('../../../utils/common.js')
const app = getApp()

Component({
  /**
   * 组件的属性列表
   */
  properties: {

  },

  /**
   * 组件的初始数据
   */
  data: {
    showMoreRouter: null, // null为初始状态 切换展开收起按钮标示
    availableRoutes: [
      'views/home/index/index',
      'views/user/center/center',
      'views/user/selfintegral/index',
      'views/promotion/index/index',
      'views/gift/index/index',
      'views/shop/index/index',
      // 'views/tuan/index/index'
    ]
  },

  attached () {
    this.getTabbarData()
  },

  /**
   * 组件所在页面的生命周期
   */
  pageLifetimes: {
    hide: function() {
      console.log('custom-tabbar', 'pageHide')
      this.setData({
        showMoreRouter: null
      })
    }
  },

  /**
   * 组件的方法列表
   */
  methods: {
    // 获取tabbar数据
    getTabbarData () {
      const postData = {
        MallId: app.globalData.mallId
      }
      common.invokeAPI(app.globalData.domain + 'api/custom/CSBCSJZDYC/GetTabBars', postData, {
        successCallback: (res) => {
          if (res.d) {
            this.handleData(res.d)
          }
        },
        errorCallback: (err) => {}
      })
    },

    // 处理源数据
    handleData (data) {
      const page = this.getCurrentPage()
      const route = page.route, url = page.options && JSON.stringify(page.options) != '{}' ? page.options.pageUrl : app.globalData.homePageUrl
      console.log('custom-tabbar', route, url)

      let obj = {};
      ['OutsideList', 'InsideList'].forEach(arr => {
        obj[arr] = data[arr].map(item => {
          item.ImageUrl = common.formatImgUrl(item.ImageUrl, 80, 80, 1, 100, '_raw')
          const regUrl = this.urlReg(item.JumpUrl || '')
          if (this.urlReg(decodeURIComponent(url)) === regUrl) {
            item.active = true
          } else {
            item.active = false
          }
          return item
        })
      })

      this.setData({
        showCustomTabbar: this.data.availableRoutes.includes(route), // 是否展示该固底,只允许在指定页面内使用
        tabbarList: obj.OutsideList,
        innerList: obj.InsideList
      })
    },

    urlReg (str) {
      // const result = str.replace(/(^\w+:|^)/, '').replace(/(\?.+)/, '')
      const result = str.replace(/(^\w+:|^)/, '')
      return result
    },

    getCurrentPage () {
      const pages = getCurrentPages()
      const last = pages.length - 1
      return pages[last]
    },

    stopMove () {
      return
    },
  
    moreChange () {
      this.setData({
        showMoreRouter: !this.data.showMoreRouter
      })
    },

    gotoPage (e) {
      const url = e.currentTarget.dataset.url, active = e.currentTarget.dataset.active
      if (!active) {
        common.goRoutePage(url, 'redirectTo')
      }
    }
  }
})