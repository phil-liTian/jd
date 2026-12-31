import behavior from '../commonBehavior.js'
import { getZhuguangHomeConfig } from '../../apis/config'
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
    currentCacheKey: '',
  },

  ready () {
    this.initFromConfig()
  },

  methods: {
    initFromConfig () {
      getZhuguangHomeConfig().then(cfg => {
        const cfgTabs = cfg && cfg['tabs']
        let tabs = []
        if (Array.isArray(cfgTabs) && cfgTabs.length > 0) {
          tabs = cfgTabs
            .filter(t => t && t.label && t.sourceType)
            .map(t => ({ label: t.label, key: t.sourceType, cid: t.cid }))
        }
        if (tabs.length === 0) {
          console.warn('[activity] 后台未配置 tabs,组件无内容')
          return
        }
        this.setData({
          tabs,
          currentTab: 0,
          currentSourceType: tabs[0].key,
          currentCacheKey: this.getCacheKey(tabs[0]),
        })
        this.loadTabData(0)
      }).catch(err => {
        console.warn('[activity] tabs 配置读取失败,组件无内容', err)
      })
    },

    loadTabData (index, reset) {
      const tab = this.data.tabs[index]
      if (!tab) return
      const cacheKey = this.getCacheKey(tab)
      const cached = this.data.listMap[cacheKey]
      if (!reset && Array.isArray(cached) && cached.length > 0) {
        this.setData({
          hasMore: !this.data.finishedMap[cacheKey],
        })
        return
      }
      this.setData({
        loading: true,
        hasMore: true,
        [`pageMap.${cacheKey}`]: 1,
        [`finishedMap.${cacheKey}`]: false,
      })
      this.fetchBySourceType(tab.key, 1, PAGE_SIZE, tab.cid)
        .then(list => this.handleFetchSuccess(cacheKey, tab.key, list, true))
        .catch(err => this.handleFetchError(cacheKey, err))
    },

    loadNextPage (index) {
      const tab = this.data.tabs[index]
      if (!tab) return Promise.resolve([])
      const cacheKey = this.getCacheKey(tab)
      if (this.data.finishedMap[cacheKey]) return Promise.resolve([])
      const nextPage = (this.data.pageMap[cacheKey] || 1) + 1
      this.setData({
        loading: true,
        [`pageMap.${cacheKey}`]: nextPage,
      })
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', tab)
      return this.fetchBySourceType(tab.key, nextPage, PAGE_SIZE, tab.cid)
        .then(list => this.handleFetchSuccess(cacheKey, tab.key, list, false))
        .catch(err => this.handleFetchError(cacheKey, err))
    },

    fetchBySourceType (sourceType, page, pageSize, cid) {
      console.log('[activity] fetchBySourceType:', sourceType, 'page:', page, 'pageSize:', pageSize, 'cid:', cid)
      return fetchBySourceType(sourceType, page, pageSize, cid)
    },

    getCacheKey (tab) {
      if (!tab) return ''
      const cid = tab.cid
      return (cid !== undefined && cid !== null && cid !== '') ? String(cid) : tab.key
    },

    handleFetchSuccess (cacheKey, sourceType, list, isReset) {
      const safeList = normalizeList(sourceType, list)
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', safeList)
      const prev = isReset ? [] : this.data.listMap[cacheKey] || []
      const merged = prev.concat(safeList)
      const finished = safeList.length < PAGE_SIZE
      this.setData({
        [`listMap.${cacheKey}`]: merged,
        [`finishedMap.${cacheKey}`]: finished,
        loading: false,
        hasMore: !finished,
      })
    },

    handleFetchError (cacheKey, err) {
      console.warn(`[activity] cacheKey=${cacheKey} 取数失败,显示空态`, err)
      const prev = this.data.listMap[cacheKey] || []
      this.setData({
        [`listMap.${cacheKey}`]: prev,
        [`finishedMap.${cacheKey}`]: true,
        loading: false,
        hasMore: false,
      })
    },

    onTabChange (e) {
      const { index } = e.currentTarget.dataset
      if (index === this.data.currentTab) return
      const tab = this.data.tabs[index]
      const cacheKey = this.getCacheKey(tab)
      this.setData({
        currentTab: index,
        currentSourceType: tab.key,
        currentCacheKey: cacheKey,
        hasMore: !this.data.finishedMap[cacheKey],
      })
      this.triggerEvent('tabchange', { index, key: tab.key })
      this.loadTabData(index)
    },

    onItemTap (e) {
      const { type, item } = e.currentTarget.dataset
      if (!item) return
      this.triggerEvent('itemtap', { type, item })
      
      if (item.path) {
        common.goRoutePage(item.path, 'navigateTo')
      }
    },

    loadMore () {
      if (this.data.loading || !this.data.hasMore) return
      const sourceType = this.data.currentSourceType
      this.triggerEvent('loadmore', { index: this.data.currentTab, key: sourceType })
      this.loadNextPage(this.data.currentTab)
    },

    appendData (listKey, newItems) {
      if (this.data.listMap[listKey] !== undefined) {
        const prev = this.data.listMap[listKey] || []
        this.setData({
          [`listMap.${listKey}`]: prev.concat(newItems || []),
          loading: false,
          hasMore: !!(newItems && newItems.length),
        })
        return
      }
      const currentList = this.data[listKey] || []
      this.setData({
        [listKey]: currentList.concat(newItems || []),
        loading: false,
        hasMore: !!(newItems && newItems.length),
      })
    },

    setNoMore () {
      const cacheKey = this.data.currentCacheKey
      this.setData({
        loading: false,
        hasMore: false,
        [`finishedMap.${cacheKey}`]: true,
      })
    },
  },
})