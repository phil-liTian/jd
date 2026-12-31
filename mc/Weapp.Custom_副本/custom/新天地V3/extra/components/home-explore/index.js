import { goRoutePage } from '../../../utils/route/route.js'
import { getHomeConfig } from '../../apis/config.js'
import { hasCategoryValue } from '../../utilsv3/categoryValue'
import { clearAllCache } from './prefetch'
import commonBehavior from '../commonBehavior'

Component({
  behaviors: [commonBehavior],
  properties: {
    tabLineIcon: { type: String, value: '' },
    contentBg: { type: String, value: '' },
    tabType: {
      type: String,
      value: 'social',
      observer () {
        this._updateTabsVisibility()
      },
    },
  },
  data: {
    activeTab: 'activity',
    // tab 吸顶偏移（px）：页面 .sticky-header 吸顶后的高度，吸在其下方；0 表示未测量到、不吸顶
    stickyTop: 0,
    // 箭头相对 content-area 左边的偏移（px），指向当前高亮 tab 中心
    arrowLeft: 0,
    // 原始 tabs 定义
    allTabs: [
      { key: 'activity', text: '活动', configRequired: true },
      { key: 'food', text: '美食', configRequired: false },
      { key: 'brand', text: '品牌', configRequired: false },
      { key: 'service', text: '服务', configRequired: false },
    ],
    // 实际渲染的 tabs
    tabs: ['activity', 'food', 'brand', 'service'],
    // 各 tab 是否渲染（配置决定活动 tab 显隐，其余恒显）
    showActivity: true,
    showFood: true,
    showBrand: true,
    showService: true,
    // 配置缓存
    _configLoaded: false,
  },
  methods: {
    onTabTap (e) {
      const { tab } = e.currentTarget.dataset
      if (tab === this.data.activeTab) return
      // 切换前量取 tab-bar 屏幕位置，切换后锚回原位，杜绝 clamp+动画叠加跳动
      if (this._anchoring) return
      this._anchoring = true
      const q = this.createSelectorQuery()
      q.select('.tab-bar').boundingClientRect()
      q.exec(r => {
        const preRect = r && r[0]
        if (!preRect) { this._anchoring = false; return }
        const preTop = preRect.top
        this.setData({ activeTab: tab }, () => {
          this.triggerEvent('tabtap', { tab })
          this.updateArrow()
          // 渲染后延时一帧等 hidden 切换布局稳定，再瞬时锚定（duration:0 无动画）
          setTimeout(() => this._anchorTabBar(preTop), 30)
        })
      })
    },
    onMoreTap () {
      // 当前活动 tab
      const { activeTab } = this.data
      const mallId =
        (getApp() && getApp().globalData && getApp().globalData.mallId) || ''
      if (activeTab === 'activity') {
        // const child = this.selectComponent('#explore-activity-ref')
        // const cateID = (child && child.data && child.data.activityCid) || '-1'
        goRoutePage(`a/hui/${mallId}/promotion/list?t=1`)
        return
      }
      // 美食 tab：跳店铺列表页并定位到「餐饮」分类
      if (activeTab === 'food') {
        goRoutePage(`a/home/${mallId}/shop/list?cname=${encodeURIComponent('餐饮')}`)
        return
      }
      // 品牌 tab：跳店铺列表页
      if (activeTab === 'brand') {
        goRoutePage(`a/home/${mallId}/shop/list`)
        return
      }
      // 服务 tab：跳服务列表页 /a/content/{mallId}/service/index
      if (activeTab === 'service') {
        goRoutePage(`a/content/${mallId}/service/index`)
        return
      }
      this.triggerEvent('moretap')
    },

    /**
     * 根据配置更新 tabs 显隐
     * 活动 tab：配置为空时隐藏
     * 美食/品牌/服务：始终显示（无配置项控制）
     */
    _updateTabsVisibility () {
      getHomeConfig()
        .then(cfg => {
          const tabType = this.data.tabType

          // 根据业态读取活动分类ID
          const activityKeyMap = {
            social: 'activityCategoryIdSocial',
            office: 'activityCategoryIdOffice',
            life: 'activityCategoryIdLife',
          }
          const activityRaw = (cfg && cfg[activityKeyMap[tabType]]) || ''
          // activityCategoryId 为多选(multiple:true)，值为数组 ["父|子", ...] 或历史字符串；统一归一后判断
          // social 业态活动为「全量 − office − life」（排除取数），不依赖自身配置，tab 始终展示
          const hasActivityConfig =
            tabType === 'social' || hasCategoryValue(activityRaw)

          // 过滤 tabs：活动 tab 需配置有效才显示
          const tabs = this.data.allTabs
            .filter(tab => {
              if (tab.key === 'activity') return hasActivityConfig
              return true // 其他 tab 始终显示
            })
            .map(tab => tab.key)

          // 如果当前激活的 tab 被隐藏，切换到第一个可用 tab
          let newActiveTab = this.data.activeTab
          if (!tabs.includes(newActiveTab)) {
            newActiveTab = tabs[0] || 'food'
          }

          // 派生各 tab 渲染开关（WXML 不可调用 includes，故在此算好）
          const showActivity = tabs.indexOf('activity') > -1
          const showFood = tabs.indexOf('food') > -1
          const showBrand = tabs.indexOf('brand') > -1
          const showService = tabs.indexOf('service') > -1
          this.setData({
            tabs,
            showActivity,
            showFood,
            showBrand,
            showService,
            activeTab: newActiveTab,
            _configLoaded: true,
          })

          console.log(`[home-explore] ${tabType} 业态 tabs 显隐更新:`, {
            活动: hasActivityConfig,
            最终tabs: tabs,
          })

          // 更新箭头位置
          this.updateArrow()
        })
        .catch(err => {
          console.warn('[home-explore] 配置读取失败，使用默认 tabs', err)
          this.setData({ _configLoaded: true })
        })
    },
    // 量取高亮 tab 中心与 content-area 左边界，算出箭头偏移
    updateArrow () {
      const query = this.createSelectorQuery()
      query.select('.tab-item.active').boundingClientRect()
      query.select('.content-area').boundingClientRect()
      query.exec(res => {
        const tab = res[0]
        const area = res[1]
        if (!tab || !area) return
        this.setData({ arrowLeft: tab.left + tab.width / 2 - area.left })
      })
    },

    // 切换 tab 后把 tab-bar 锚回切换前屏幕 Y（preTop），瞬时无动画；超新内容最大可滚动则 clamp
    // tabGap = tab 下方 content 间距：tab-bar margin-bottom 20rpx + content-area padding-top 30rpx = 50rpx。
    // 该间距属于 tab 下方 CSS 布局（含 content-arrow 空间），由 boundingClientRect/scrollHeight 自然包含；
    // tab-bar 用 position:sticky;top:stickyTop，稳定吸顶点即 stickyTop（flush），故目标也落在 stickyTop、
    // 与 CSS pin 点一致——绝不减 tabGap：旧代码减了会让 tab 停在 stickyTop+50 的自然流（未 pin），
    // 下一次下滚即被 sticky 瞬间 pin 回 stickyTop，产生 50rpx 上跳（即跳动来源）。
    _anchorTabBar (preTop) {
      const query = this.createSelectorQuery()
      query.select('.tab-bar').boundingClientRect()
      query.selectViewport().scrollOffset()
      query.exec(res => {
        this._anchoring = false
        const rect = res && res[0]
        const scroll = res && res[1]
        const win = wx.getWindowInfo()
        const rpx2px = win.windowWidth / 750
        const tabGap = Math.ceil(50 * rpx2px) // 20rpx margin + 30rpx padding，仅供日志展示间距口径，不参与目标
        const maxScroll =
          scroll && scroll.scrollHeight
            ? Math.max(0, scroll.scrollHeight - win.windowHeight)
            : 0
        // 补偿切换前后 tab-bar 屏幕位移，使其视觉原地不动（吸顶态下 preTop=stickyTop，保持 flush pin）
        const delta = rect ? rect.top - preTop : 0
        let target = (scroll ? scroll.scrollTop : 0) + delta
        if (target > maxScroll) target = maxScroll
        if (target < 0) target = 0
        console.log(
          '[_anchorTabBar]',
          'preTop=', preTop,
          'curTop=', rect && rect.top,
          'delta=', delta,
          'target=', target,
          'maxScroll=', maxScroll,
          'tabGap=', tabGap
        )
        if (!rect || !scroll) return
        // 瞬时定位，杜绝动画与 clamp 叠加造成的跳动
        wx.pageScrollTo({ scrollTop: target, duration: 0 })
      })
    },

    // 量取页面吸顶头（.sticky-header：home-header + home-tab）高度，作为 tab 吸顶偏移
    _measureStickyTop () {
      const query = wx.createSelectorQuery()
      query.select('.sticky-header').boundingClientRect()
      query.exec(res => {
        const rect = res && res[0]
        if (!rect || !rect.height) return
        const stickyTop = Math.ceil(rect.height)
        if (stickyTop !== this.data.stickyTop) {
          this.setData({ stickyTop })
        }
      })
    },

    /**
     * 下拉刷新入口：清除预取缓存后重新拉取所有已挂载子组件的数据。
     * - 先 clearAllCache() 使 prefetchActivity/Shop/Service 的 memoized promise 失效；
     * - 再逐个调用子组件 _loadData/_loadList，仅刷新当前 wx:if 已挂载的子组件
     *   （selectComponent 返回 null 时安全跳过）。
     * 由首页 _refreshHomeComponents 按业态调用。
     */
    refresh () {
      console.log('[home-explore] refresh，清除预取缓存并重新取数')
      clearAllCache()
      const pairs = [
        ['#explore-activity-ref', '_loadData'],
        ['#explore-food-ref', '_loadList'],
        ['#explore-brand-ref', '_loadList'],
        ['#explore-service-ref', '_loadData'],
      ]
      pairs.forEach(([selector, method]) => {
        const comp = this.selectComponent(selector)
        if (comp && typeof comp[method] === 'function') {
          comp[method]()
        }
      })
    },
  },
  lifetimes: {
    attached () {
      this._updateTabsVisibility()
    },
    ready () {
      this.updateArrow()
      this._measureStickyTop()
      // 兜底：home-header 内容（定位名等）可能晚渲染改变高度，延迟复测一次
      setTimeout(() => {
        this._measureStickyTop()
      }, 500)
    },
  },
})
