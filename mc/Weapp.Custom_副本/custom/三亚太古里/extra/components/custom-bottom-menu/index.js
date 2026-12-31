import common from '../../../utils/common.js'
import baseBehavior from '../../../utils/behavior/baseBehavior'

// 归一化 URL：去掉 domain 前缀、query、hash，并将路径中的数字段（mallId）替换为占位符，便于比较
function normalizeUrlPath (url) {
  if (!url) return ''
  let path = url
  // 去掉 hash
  if (path.indexOf('#') > -1) {
    path = path.split('#')[0]
  }
  // 去掉 query
  if (path.indexOf('?') > -1) {
    path = path.split('?')[0]
  }
  // 去掉协议 + domain（保留 /a/... 之后的路径）
  path = path.replace(/^https?:\/\//, '')
  const idx = path.indexOf('/')
  if (idx > -1) {
    path = path.substring(idx)
  }
  // 规范化结尾斜杠
  path = path.replace(/\/+$/, '')
  // 将路径中的数字段替换为占位符，兼容 mallId 差异
  // path = path.replace(/\/\d+(?=\/|$)/g, '/{mid}')
  return path
}

Component({
  behaviors: [baseBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    ua_page: { type: String, value: '' },
    idx: { type: Number, value: 0 },
    IsGrayTheme: { type: String, value: '' },
    config: {
      type: Object,
      default: {},
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    jifen: getApp().globalData.jifen,
    isLogin: false,
    selectedIndex: -1,
  },
  observers: {
    'config.ItemList': function (items) {
      this.matchSelected(items)
    },
  },
  lifetimes: {
    ready () {
      this.matchSelected(this.data.config && this.data.config.ItemList)
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    // 获取当前页面 pageUrl 并与配置项匹配，匹配到的项标记为选中
    matchSelected (items) {
      const list = items || []
      if (!list.length) {
        this.setData({ selectedIndex: -1 })
        return
      }
      const pages = getCurrentPages()
      const currentPage = pages && pages.length ? pages[pages.length - 1] : null
      const pageUrl = (currentPage && currentPage.pageUrl) || ''
      const currentPath = normalizeUrlPath(pageUrl)
      let selectedIndex = -1
      for (let i = 0; i < list.length; i++) {
        const itemPath = normalizeUrlPath(list[i].Url)
        if (itemPath && currentPath && itemPath === currentPath) {
          selectedIndex = i
          break
        }
      }
      this.setData({ selectedIndex })
    },
    gotoLogin () {
      let currentPage = getCurrentPages().length ? getCurrentPages()[getCurrentPages().length - 1] : ''
      common.goAuthPage(currentPage.pageUrl)
    },
    gotoPage (e) {
      // 已激活的菜单不重复跳转
      if (Number(e.currentTarget.dataset.index) === this.data.selectedIndex) {
        return
      }
      common.goRoutePage(e.currentTarget.dataset.url, 'navigateTo', false, true)
    },
  },
})