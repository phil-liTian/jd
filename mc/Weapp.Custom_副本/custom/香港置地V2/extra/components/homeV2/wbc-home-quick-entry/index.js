import commonBehavior from '../../commonBehavior'
import homeRefreshBehavior from '../homeRefreshBehavior'
import { getUserIdentity, refreshUserIdentity } from '../../../apis/userIdentity'
import { QUICK_ENTRY_DEFS, QUICK_ENTRY_ORDER } from '../../../config/homeConstants'

const common = require('../../../../utils/common.js')

Component({
  behaviors: [commonBehavior, homeRefreshBehavior],

  data: {
    show: false,
    list: [],
    paginationShow: false, // 内容可横滑时才显示底部分页指示器
    paginationThumbX: 0, // 滑块位移 px，由 scrollLeft 按比例换算
  },

  lifetimes: {
    attached () {
      this.load()
    },
  },

  /* 从子页面返回时身份可能已变（刚登录 / 刚完成认证），重新拉一次。
   * refreshUserIdentity 保证同一 tick 内多个组件只触发一次请求。 */
  pageLifetimes: {
    show () {
      this.load(refreshUserIdentity())
    },
  },

  methods: {
    load () {
      return (getUserIdentity())
        .then(identity => {
          const list = this.buildList(identity.key)
          this.setData({ show: !!list.length, list }, () => {
            this.initPagination()
          })
        })
        .catch(() => {})
    },

    /**
     * 初始化底部分页指示器（设计稿「分页」图层 4146:55695）。
     * 量滚动视口与内容宽度：内容不超视口（不可横滑）时隐藏；
     * 可滑动时记录最大滚动距离与滑块行程（(87-23)rpx 按 windowWidth/750 折算 px），
     * 并读回当前 scrollOffset 同步滑块初始位置（子页返回时滚动位置会保留）。
     */
    initPagination () {
      if (!this.data.show) return
      const query = this.createSelectorQuery()
      query.select('.wbc-quick__scroll').boundingClientRect()
      query.select('.wbc-quick__scroll').scrollOffset()
      query.select('.wbc-quick__list').boundingClientRect()
      query.exec(res => {
        const [scrollView, offset, list] = res || []
        if (!scrollView || !list) {
          this.setData({ paginationShow: false })
          return
        }
        const maxScroll = list.width - scrollView.width
        if (!(maxScroll > 2)) {
          this.setData({ paginationShow: false, paginationThumbX: 0 })
          return
        }
        const winInfo = wx.getWindowInfo ? wx.getWindowInfo() : wx.getSystemInfoSync()
        const thumbRange = (87 - 23) * (winInfo.windowWidth / 750)
        this.paginationMaxScroll = maxScroll
        this.paginationThumbRange = thumbRange
        const ratio = Math.min(Math.max(((offset && offset.scrollLeft) || 0) / maxScroll, 0), 1)
        const thumbX = Math.round(ratio * thumbRange)
        this.lastPaginationThumbX = thumbX
        this.setData({ paginationShow: true, paginationThumbX: thumbX })
      })
    },

    /**
     * scroll-view 横滑回调：滑块按 scrollLeft / 最大滚动距离 比例平移。
     * 位移变化不足 1px 时跳过 setData，避免滚动期间高频通信
     */
    onQuickScroll (e) {
      if (!this.paginationMaxScroll) return
      const scrollLeft = e.detail && e.detail.scrollLeft
      if (typeof scrollLeft !== 'number') return
      const ratio = Math.min(Math.max(scrollLeft / this.paginationMaxScroll, 0), 1)
      const thumbX = Math.round(ratio * this.paginationThumbRange)
      if (Math.abs(thumbX - (this.lastPaginationThumbX || 0)) < 1) return
      this.lastPaginationThumbX = thumbX
      this.setData({ paginationThumbX: thumbX })
    },

    /**
     * 覆写 commonBehavior.gotoPage：
     * - 带 action 的入口（非路由动作，如通行权限→打开会员码）抛 entryaction 给页面处理
     * - route 为空且无 action 时提示「功能即将上线」，避免占位入口点击无反馈被当作 bug
     * 非空时复用 common.goRoutePage（与 commonBehavior.gotoPage 内部一致，含 mergePathQueryToExtraData 逻辑）
     */
    gotoPage (e) {
      const { url, type, routeType, routetype, action } = e.currentTarget.dataset
      if (action) {
        this.triggerEvent('entryaction', { action })
        return
      }
      if (!url) {
        wx.showToast({ title: '功能即将上线', icon: 'none' })
        return
      }
      common.goRoutePage(url, type || routetype || routeType || 'navigateTo', false, this.needAuth)
    },

    /**
     * 按身份取 QUICK_ENTRY_ORDER[key] 的预设顺序渲染。
     * - 顺序与可见性均由 QUICK_ENTRY_ORDER 按身份写死，不再用 identities 过滤
     * - route 为空也照常渲染（目标页未落地先占位，点击走 gotoPage 兜底）
     * - 未知身份键兜底走 guest 顺序，避免空列表
     */
    buildList (key) {
      const order = QUICK_ENTRY_ORDER[key] || QUICK_ENTRY_ORDER.guest
      return order
        .map(k => {
          const def = QUICK_ENTRY_DEFS[k]
          if (!def) return null
          return { key: k, text: def.text, desc: def.desc, icon: def.icon, decoIcon: def.decoIcon || def.icon, url: def.route, action: def.action || '' }
        })
        .filter(Boolean)
    },
  },
})
