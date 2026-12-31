// 固底导航栏，数据由配置中心 bottomBar 驱动
import { getHomeConfig } from '../../apis/config'
import commonBehavior from '../commonBehavior'

/** 从 URL 中提取 path 部分（去掉域名、协议、查询参数、末尾斜杠，统一小写） */
function getPath (url) {
  if (!url) return ''
  try {
    const trimmed = url.trim()
    let full
    if (trimmed.startsWith('http')) {
      full = trimmed
    } else if (trimmed.startsWith('//')) {
      full = `https:${trimmed}`   // 协议相对 URL: //domain/path
    } else {
      full = `https://${trimmed}`
    }
    const parsed = new URL(full)
    return parsed.pathname.replace(/\/$/, '').toLowerCase()
  } catch (e) {
    const noQuery = url.trim().split('?')[0]
    const match = noQuery.match(/^(?:https?:\/\/)?(?:\/\/)?[^/]*(\/.*)?$/)
    const path = (match && match[1]) || noQuery
    return path.replace(/\/$/, '').toLowerCase()
  }
}

Component({
  behaviors: [commonBehavior],
  properties: {
    // 当前页面的完整 URL，由父页面传入（通常是 this.pageUrl）
    pageUrl: { type: String, value: '' },
  },
  data: {
    leftItems: [],
    centerItem: {},
    rightItems: [],
    activeIndex: -1,
  },
  observers: {
    // pageUrl 变化时重新计算高亮
    pageUrl () {
      this._refreshActive()
    },
  },
  lifetimes: {
    attached () {
      this._initBottomBar()
    },
  },
  methods: {
    /** 获取当前页面 URL，优先用父组件传入的 pageUrl，否则取 getCurrentPages */
    _getPageUrl () {
      const prop = this.properties.pageUrl
      if (prop) {
        return prop
      }
      const pages = getCurrentPages()
      const page = pages[pages.length - 1]
      const fromPageUrl = page && page.pageUrl
      const fromRoute = page && page.route
      const url = fromPageUrl || fromRoute || ''
 
      return url
    },
    /** 将扁平 items 列表拆成左、中、右三段，计算当前高亮 index */
    _splitItems (items) {
      const rawUrl = this._getPageUrl()
      const currentPath = getPath(rawUrl)
      const withMeta = items.map((it, i) => ({ ...it, _originIndex: i }))
      const midIdx = Math.floor(withMeta.length / 2)
      const activeIndex = currentPath
        ? withMeta.findIndex(it => currentPath === getPath(it.link))
        : -1
      console.log('[bottom-bar] _splitItems match detail:', withMeta.map(it => ({
        label: it.label,
        itemPath: getPath(it.link),
        match: currentPath === getPath(it.link),
      })))
      console.log('[bottom-bar] _splitItems activeIndex:', activeIndex)
      return {
        leftItems: withMeta.slice(0, midIdx),
        centerItem: withMeta[midIdx] || {},
        rightItems: withMeta.slice(midIdx + 1),
        activeIndex,
      }
    },
    /** pageUrl 变化时仅刷新高亮，不重新请求 */
    _refreshActive () {
      console.log('[bottom-bar] _refreshActive triggered, pageUrl prop:', this.properties.pageUrl)
      const allItems = [
        ...this.data.leftItems,
        this.data.centerItem,
        ...this.data.rightItems,
      ].filter(it => it && it.label !== undefined)
      if (allItems.length === 0) {
        console.log('[bottom-bar] _refreshActive skipped: items empty')
        return
      }
      const sorted = [...allItems].sort((a, b) => a._originIndex - b._originIndex)
      this.setData(this._splitItems(sorted))
    },
    _initBottomBar () {

      getHomeConfig()
        .then(cfg => {
          console.log('[bottom-bar] getHomeConfig raw cfg:', JSON.stringify(cfg && cfg.bottomBar))
          const list = (cfg && cfg.bottomBar) || []
          if (!Array.isArray(list) || list.length === 0) {
            console.log('[bottom-bar] bottomBar list empty, keep default')
            return
          }
          const items = list
            .filter(it => it && it.icon)
            .map(it => ({
              label: it.label || '',
              icon: it.icon,
              activeIcon: it.activeIcon || '',
              link: it.link?.Url || '',
            }))
          console.log('[bottom-bar] parsed items:', JSON.stringify(items))
          if (items.length > 0) {
            this.setData(this._splitItems(items))
          }
        })
        .catch(err => {
          console.warn('[home-bottom-bar] bottomBar 读取失败', err)
        })
    },
    onTabTap (e) {
      const { url, index } = e.currentTarget.dataset
      // 当前高亮的 tab 不可重复点击
      if (index == this.data.activeIndex) {
        return
      }
      // 配置了跳转链接则优先跳转（底部导航栏统一使用 reLaunch，避免页面栈堆积）
      if (url) {
        this.gotoPage({
          currentTarget: { dataset: { url, type: 'reLaunch' } },
        })
        return
      }
      this.triggerEvent('tabchange', { index })
    },
  },
})
