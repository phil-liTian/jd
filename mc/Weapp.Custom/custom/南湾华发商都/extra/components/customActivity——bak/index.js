import behavior from '../commonBehavior'
import { getTabSnsConfig } from '../../apis/config'
import { PAGE_SIZE } from './index.config'
import { fetchBySourceType, normalizeList } from './index.strategy'
const common = require('../../../utils/common.js')

Component({
  behaviors: [behavior],

  properties: {
    data: {
      type: Object,
      value: {},
    },
  },

  data: {
    currentTab: 0,
    tabs: [],
    listMap: {},
    pageMap: {},
    finishedMap: {},
    loading: false,
    hasMore: true,
    currentSourceType: '',
  },

  ready () {
    this.initFromConfig()
  },

  methods: {
    initFromConfig () {
      getTabSnsConfig().then(cfg => {
        const cfgTabs = cfg && cfg['tabList']
        let tabs = []
        if (Array.isArray(cfgTabs) && cfgTabs.length > 0) {
          tabs = cfgTabs
            .filter(t => t && t.label && t.sourceType)
            .map(t => ({ label: t.label, key: t.sourceType, cid: t.cid }))
        }
        if (tabs.length === 0) {
          console.warn('[customActivity] 后台未配置 tabs，组件无内容')
          return
        }
        this.setData({
          tabs,
          currentTab: 0,
          currentSourceType: tabs[0].key,
        })
        this.loadTabData(0)
      }).catch(err => {
        console.warn('[customActivity] tabs 配置读取失败，组件无内容', err)
      })
    },

    loadTabData (index, reset) {
      const tab = this.data.tabs[index]
      if (!tab) return
      const sourceType = tab.key
      const cached = this.data.listMap[sourceType]
      if (!reset && Array.isArray(cached) && cached.length > 0) {
        this.setData({ hasMore: !this.data.finishedMap[sourceType] })
        return
      }
      this.setData({
        loading: true,
        hasMore: true,
        [`pageMap.${sourceType}`]: 1,
        [`finishedMap.${sourceType}`]: false,
      })
      const cid = tab.cid
      this.fetchBySourceType(sourceType, 1, PAGE_SIZE, cid)
        .then(list => this.handleFetchSuccess(sourceType, list, true))
        .catch(err => this.handleFetchError(sourceType, err))
    },

    loadNextPage (sourceType) {
      if (this.data.finishedMap[sourceType]) return Promise.resolve([])
      const nextPage = (this.data.pageMap[sourceType] || 1) + 1
      this.setData({
        loading: true,
        [`pageMap.${sourceType}`]: nextPage,
      })
      const tab = this.data.tabs.find(t => t.key === sourceType)
      const cid = tab && tab.cid
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', '[customActivity] loadNextPage', sourceType, 'page:', nextPage)
      return this.fetchBySourceType(sourceType, nextPage, PAGE_SIZE, cid)
        .then(list => this.handleFetchSuccess(sourceType, list, false))
        .catch(err => this.handleFetchError(sourceType, err))
    },

    fetchBySourceType (sourceType, page, pageSize, cid) {
      return fetchBySourceType(sourceType, page, pageSize, cid)
    },

    handleFetchSuccess (sourceType, list, isReset) {
      const safeList = normalizeList(sourceType, list)
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', '[customActivity] 数据归一化结果:', safeList)
      const prev = isReset ? [] : this.data.listMap[sourceType] || []
      const merged = prev.concat(safeList)
      const finished = safeList.length < PAGE_SIZE
      this.setData({
        [`listMap.${sourceType}`]: merged,
        [`finishedMap.${sourceType}`]: finished,
        loading: false,
        hasMore: !finished,
      })
    },

    handleFetchError (sourceType, err) {
      console.warn(`[customActivity] sourceType=${sourceType} 取数失败，显示空态`, err)
      const prev = this.data.listMap[sourceType] || []
      this.setData({
        [`listMap.${sourceType}`]: prev,
        [`finishedMap.${sourceType}`]: true,
        loading: false,
        hasMore: false,
      })
    },

    onTabChange (e) {
      const { index } = e.currentTarget.dataset
      if (index === this.data.currentTab) return
      const tab = this.data.tabs[index]
      this.setData({
        currentTab: index,
        currentSourceType: tab.key,
        hasMore: !this.data.finishedMap[tab.key],
      })
      this.triggerEvent('tabchange', { index, key: tab.key })
      this.loadTabData(index)
    },

    onItemTap (e) {
      const { type, item, url } = e.currentTarget.dataset
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', item, url)
      if (!item) return
      this.triggerEvent('itemtap', { type, item })
      const targetUrl = url || item.path
      if (targetUrl) {
        common.goRoutePage(targetUrl, 'navigateTo')
      }
    },

    loadMore () {
      if (this.data.loading || !this.data.hasMore) return
      const sourceType = this.data.currentSourceType
      this.triggerEvent('loadmore', { index: this.data.currentTab, key: sourceType })
      this.loadNextPage(sourceType)
    },
  },
})
