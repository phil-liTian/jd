import commonBehavior from '../../commonBehavior'
import homeRefreshBehavior from '../homeRefreshBehavior'
import { getHomeConfig, HOME_KEYS } from '../../../apis/homeConfig'
import { extractLinkUrl, toArray } from '../../../extraUtils/customComponentConfig'
import { getActiveBannerGroup } from '../../../extraUtils/activityMode'
import { TAB_BAR_DEFAULT, TAB_BAR_BG } from '../../../config/homeConstants'

/* 固定 4 项：左 2 + 中间凸起 + 右 2。改数量须同步改样式槽位 */
const TAB_COUNT = 4

/** 从 URL 中提取 path 部分（去掉域名、协议、查询参数、末尾斜杠，统一小写） */
function getPath (url) {
  if (!url) return ''
  /* pageUrl 可能是 URL 编码的（如 https%3A%2F%2F...），先 decode 再解析 */
  try { url = decodeURIComponent(url) } catch (e) { /* 已经是解码态，忽略 */ }
  try {
    const trimmed = url.trim()
    let full
    if (trimmed.startsWith('http')) {
      full = trimmed
    } else if (trimmed.startsWith('//')) {
      full = `https:${trimmed}`
    } else if (trimmed.startsWith('/')) {
      // 绝对路径（如 /views/home/index）
      full = `https://${trimmed}`
    } else {
      // 相对路径（如 getCurrentPages().route = views/home/index，不带前导斜杠）
      // 补 / 避免首段被当作域名
      full = `https:///${trimmed}`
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

/* 缓存 routeConfig，用于 H5 URL → 小程序 path 映射。
 * 配置中心 tab link 统一用 H5 链接（如 https://m.mallcoo.cn/a/home/10232），
 * 当前页 route 是小程序路径（如 views/home/index_c/index），
 * 需通过 route 规则把 H5 URL 映射成小程序 path 才能匹配高亮。 */
let _flatRoutes = null
function getFlatRoutes () {
  if (_flatRoutes !== null) return _flatRoutes
  _flatRoutes = []
  try {
    const config = require('/utils/route/routeConfig')
    for (const business in config) {
      const items = config[business]
      if (Array.isArray(items)) {
        _flatRoutes.push(...items)
      } else if (items && typeof items === 'object') {
        for (const cat in items) {
          if (Array.isArray(items[cat])) {
            _flatRoutes.push(...items[cat])
          }
        }
      }
    }
  } catch (e) {
    // routeConfig 不可用时退化为纯 path 比较
  }
  return _flatRoutes
}

/** H5 URL → 小程序 path（通过 route 规则匹配）；
 *  非 H5 URL 或无匹配时返回 null */
function resolveH5Url (url) {
  if (!url || !/mallcoo\.cn/i.test(url)) return null
  const routes = getFlatRoutes()
  for (let i = 0; i < routes.length; i++) {
    const rule = routes[i].rule
    if (!rule) continue
    try {
      if (new RegExp(rule, 'i').test(url)) {
        return routes[i].path || null
      }
    } catch (e) { /* 规则正则编译失败，跳过 */ }
  }
  return null
}

Component({
  behaviors: [commonBehavior, homeRefreshBehavior],

  properties: {
    /* 当前页面 URL，由父页面传入（可选）。未传时组件自动取 getCurrentPages */
    pageUrl: { type: String, value: '' },
  },

  data: {
    leftTabs: [],
    rightTabs: [],
    centerIcon: '',
    centerLink: '',
    barBg: TAB_BAR_BG,
    /* 当前高亮的 Tab 槽位序号（按当前页 URL 匹配得到）；-1 表示都不高亮 */
    activeIndex: -1,
    /* 中间凸起按钮是否处于激活态（当前就在它跳转的目标页，如个人中心）。
     * 激活时图标换成 activityIcon（红圆+白logo），且点击不重复跳转 */
    centerActive: false,
  },

  observers: {
    /* pageUrl 变化时重新计算高亮 */
    pageUrl () {
      this._refreshActive()
    },
  },

  lifetimes: {
    attached () {
      this.load()
    },
  },

  methods: {
    /* 配置驱动渲染；首次 attached 与下拉刷新广播（homeRefreshBehavior）共用。
     * 固底导航是常驻组件，配置读不到也必须有一套可用的 ——
     * 只打日志会让整条导航空白，用户直接失去所有入口 */
    load () {
      return getHomeConfig()
        .then(config => {
          const tabbarConfig = config[HOME_KEYS.tabBar] || {}
          const bannerConfig = config[HOME_KEYS.banner] || {}
          console.log('tabbarConfig:', tabbarConfig, 'bannerConfig:', bannerConfig)
          this._cfg = { tabbarConfig, bannerConfig }
          this.render(
            this.resolveTabs(tabbarConfig.tabList),
            extractLinkUrl(tabbarConfig.centerLink)
          )
        })
        .catch(() => {
          this._cfg = {}
          this.render(this.normalizeTabs(TAB_BAR_DEFAULT.tabs), '')
        })
    },

    render (tabs, centerLink) {
      const activeIndex = this._calcActiveIndex(tabs)
      const centerLinkFinal = centerLink || TAB_BAR_DEFAULT.centerLink
      const centerActive = this._isCurrentPage(centerLinkFinal)
      const centerIcon = this.resolveCenterIcon()
      console.log('[wbc-home-tabbar] render:', {
        centerLink: centerLinkFinal,
        centerActive,
        centerIcon,
        activeIndex,
        pageUrl: this._getPageUrl(),
      })
      this.setData({
        leftTabs: tabs.slice(0, TAB_COUNT / 2),
        rightTabs: tabs.slice(TAB_COUNT / 2),
        centerLink: centerLinkFinal,
        activeIndex,
        centerActive,
        centerIcon,
      })
    },

    /** 获取当前页面 URL，优先用父组件传入的 pageUrl，否则取 getCurrentPages */
    _getPageUrl () {
      const prop = this.properties.pageUrl
      if (prop) return prop
      const pages = getCurrentPages()
      const page = pages[pages.length - 1]
      return (page && (page.pageUrl || page.route)) || ''
    },

    /** 目标链接是否就是当前所在页。
     *  链接可能是 H5 URL，需通过 route 规则映射成小程序 path 再比较。 */
    _isCurrentPage (targetUrl) {
      const pageUrl = this._getPageUrl()
      const currentPath = getPath(pageUrl)
      if (!currentPath || !targetUrl) return false
      // 直接 path 比较
      if (currentPath === getPath(targetUrl)) return true
      // H5 URL 通过 route 规则映射后再比较
      const resolved = resolveH5Url(targetUrl)
      const result = !!resolved && currentPath === getPath(resolved)
      console.log('[wbc-home-tabbar] _isCurrentPage:', {
        pageUrl,
        currentPath,
        targetUrl,
        targetPath: getPath(targetUrl),
        resolved,
        resolvedPath: resolved ? getPath(resolved) : null,
        result,
      })
      return result
    },

    /** 根据当前页面路径匹配 tab，计算 activeIndex（Tab 与中间按钮不属于任何 Tab 槽位） */
    _calcActiveIndex (tabs) {
      const idx = tabs.findIndex(it => {
        // 配置中心允许 Tab 链接留空；高亮匹配仍按固定槽位的默认路由兜底，
        // 但不回写 it.url，保持空链接 Tab 不可点击的原有行为
        const fallback = TAB_BAR_DEFAULT.tabs[it.idx]
        const targetUrl = it.url || (fallback && fallback.link) || ''
        return this._isCurrentPage(targetUrl)
      })
      return idx
    },

    /** pageUrl 变化时仅刷新高亮与中间按钮激活态，不重新请求 */
    _refreshActive () {
      const allTabs = [...this.data.leftTabs, ...this.data.rightTabs]
      if (allTabs.length === 0) return
      const patch = {}
      const idx = this._calcActiveIndex(allTabs)
      if (idx !== this.data.activeIndex) patch.activeIndex = idx
      const centerActive = this._isCurrentPage(this.data.centerLink)
      if (centerActive !== this.data.centerActive) {
        patch.centerActive = centerActive
      }
      /* 中间按钮图标只看 banner 活动状态，不随页面切换变化 */
      const centerIcon = this.resolveCenterIcon()
      if (centerIcon !== this.data.centerIcon) {
        patch.centerIcon = centerIcon
      }
      if (Object.keys(patch).length) this.setData(patch)
    },

    /**
     * 配置数量必须正好 4 项才生效，否则整体回退默认导航。
     * 不做补齐或截断 —— 半套配置会让用户永久丢失入口且无人察觉，
     * 整体回退至少还是一套可用的导航。
     */
    resolveTabs (tabList) {
      const raw = toArray(tabList)
      if (raw.length !== TAB_COUNT) return this.normalizeTabs(TAB_BAR_DEFAULT.tabs)
      return this.normalizeTabs(raw)
    },

    /* 后台 list 控件原生支持拖拽排序，数组顺序即展示顺序，无需 sort 字段 */
    normalizeTabs (list) {
      return list.map((item, idx) => ({
        text: item.text || '',
        icon: item.icon || '',
        url: typeof item.link === 'string' ? item.link : extractLinkUrl(item.link),
        idx,
      }))
    },

    /* 中间按钮图标只看 Banner 活动状态（开关 + 时间 + 有图），
     * 不因当前页是否是个人中心而变化 */
    resolveCenterIcon () {
      const { tabbarConfig = {}, bannerConfig = {} } = this._cfg || {}
      const bannerActive = this.isBannerActivityActive(bannerConfig)
      console.log('[wbc-home-tabbar] resolveCenterIcon:', {
        bannerActive,
        activityIcon: tabbarConfig.activityIcon,
        centerIcon: tabbarConfig.centerIcon,
        bannerConfig,
      })
      if (tabbarConfig.activityIcon && bannerActive) {
        return tabbarConfig.activityIcon
      }
      return tabbarConfig.centerIcon || TAB_BAR_DEFAULT.centerIcon
    },

    /* Banner 活动是否生效：开关 + 时间（getActiveBannerGroup 内含）+ 有图片 */
    isBannerActivityActive (bannerConfig) {
      const { active, group } = getActiveBannerGroup(bannerConfig)
      if (!active) return false
      const list = toArray(group.bannerList)
      const hasImage = list.some(item => item && item.media && item.media.url)
      console.log('[wbc-home-tabbar] isBannerActivityActive:', {
        active,
        group,
        hasImage,
        bannerConfig,
      })
      return hasImage
    },

    /* Tab 点击：点中的就是当前高亮项（当前所在页）时不重复跳转；
     * 导航锁防止连续快速点击触发多次 reLaunch */
    onTabTap (e) {
      if (this._navigating) return
      if (Number(e.currentTarget.dataset.idx) === this.data.activeIndex) return
      this._navigating = true
      this.gotoPage(e)
      // reLaunch 成功时当前页销毁，锁自然失效；此定时器兜底跳转失败/被拦截场景
      setTimeout(() => { this._navigating = false }, 800)
    },

    /* 中间按钮点击：已是激活态（当前所在页即它的目标页）时不重复跳转 */
    onCenterTap (e) {
      if (this._navigating) return
      if (this.data.centerActive) return
      this._navigating = true
      this.gotoPage(e)
      setTimeout(() => { this._navigating = false }, 800)
    },
  },
})