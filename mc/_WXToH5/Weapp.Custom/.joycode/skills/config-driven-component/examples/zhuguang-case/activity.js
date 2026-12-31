// activity 组件核心改造代码片段 (珠光集团)

import behavior from '../commonBehavior.js'
import { getZhuguangHomeConfig } from '../../apis/config'
import { getTuanCategoryList } from '../../apis/tuan'
import { getPromotionList } from '../../apis/promotion'
import { getActivityList } from '../../apis/activity'
import { getGiftInfoList } from '../../apis/gift'
import { getCommunityContentList } from '../../apis/sns/content'

// 默认 Tab 与数据(降级用)
const DEFAULT_TABS = [
  { label: '促销团购', key: 'promotion' },
  { label: '积分兑换', key: 'gift' },
  { label: '商圈活动', key: 'activity' },
  { label: '推荐笔记', key: 'sns' },
]

const DEFAULT_LIST_MAP = {
  promotion: [
    { id: 1, imageUrl: 'https://i1.mallcoo.cn/sp_mall/8fac52db-2c33-4c86-a508-83157562bc47.png', title: '超值客房套票', points: '370' },
  ],
  gift: [
    { id: 1, imageUrl: 'https://i1.mallcoo.cn/sp_mall/8fac52db-2c33-4c86-a508-83157562bc47.png', title: '积分礼品', points: '500' },
  ],
  activity: [
    { id: 1, imageUrl: 'https://i1.mallcoo.cn/sp_mall/8fac52db-2c33-4c86-a508-83157562bc47.png', title: '商圈活动', dateRange: '2026.05.04-2026.05.04' },
  ],
  sns: [
    { id: 1, imageUrl: 'https://i1.mallcoo.cn/sp_mall/8fac52db-2c33-4c86-a508-83157562bc47.png', title: '推荐笔记', avatarUrl: '', nickname: '小憩' },
  ],
  coupon: [],
}

/**
 * 字段归一化函数 - 将不同 API 返回字段映射为 wxml 统一渲染字段
 * wxml 期望字段: { id, imageUrl, title, points, dateRange, avatarUrl, nickname }
 */
function normalizeItem (sourceType, item) {
  if (!item || typeof item !== 'object') return null
  const base = {
    id: item.id || item.ID || '',
    imageUrl: item.imageUrl || item.MainPic || (Array.isArray(item.Pictures) && item.Pictures[0]) || '',
    title: item.title || item.Title || '',
  }
  switch (sourceType) {
  case 'promotion':
  case 'gift':
    return { ...base, points: String(item.points ?? item.Score ?? item.Price ?? '') }
  case 'coupon':
  case 'activity':
    return { ...base, dateRange: item.dateRange || '' }
  case 'sns':
    return { ...base, avatarUrl: item.avatarUrl || '', nickname: item.nickname || '' }
  default:
    return base
  }
}

Component({
  behaviors: [behavior],
  data: {
    currentTab: 0,
    tabs: DEFAULT_TABS,
    listMap: {},           // 数据缓存, key 为 sourceType
    currentSourceType: 'promotion',
  },

  lifetimes: {
    attached () {
      this._initFromConfig()
    },
  },

  methods: {
    /**
     * 拉取后台配置,有则覆盖 tabs;无则使用默认 4 Tab
     */
    _initFromConfig () {
      getZhuguangHomeConfig().then(cfg => {
        const cfgTabs = cfg && cfg['tabs']
        let tabs = DEFAULT_TABS
        if (Array.isArray(cfgTabs) && cfgTabs.length > 0) {
          tabs = cfgTabs.filter(t => t && t.label && t.sourceType).map(t => ({ label: t.label, key: t.sourceType }))
          if (tabs.length === 0) tabs = DEFAULT_TABS
        }
        this.setData({ tabs, currentTab: 0, currentSourceType: tabs[0].key })
        this.loadTabData(0)
      }).catch(err => {
        console.warn('[activity] tabs 配置读取失败,使用默认 Tab', err)
        this.setData({ tabs: DEFAULT_TABS, currentTab: 0, currentSourceType: DEFAULT_TABS[0].key })
        this.loadTabData(0)
      })
    },

    /**
     * 根据 sourceType 路由到对应取数 API
     */
    _fetchBySourceType (sourceType, page) {
      const ps = 6
      switch (sourceType) {
      case 'promotion':
        return getTuanCategoryList({ Count: ps, PageIndex: page - 1 }).then(res => (res && res.d && res.d.Tuans) || [])
      case 'coupon':
        return getPromotionList({ pi: page, ps }).then(res => (res && res.d && res.d.PromotionModelList) || [])
      case 'activity':
        return getActivityList({ Type: '0', pageIndex: page, pageSize: ps }).then(res => (res && res.d && res.d.PromotionModelList) || [])
      case 'gift':
        return getGiftInfoList({ pi: page, ps }).then(res => (res && res.d) || [])
      case 'sns':
        return getCommunityContentList({ PageIndex: page, PageSize: ps, IsRecommend: true }).then(res => (res && res.d) || [])
      default:
        console.warn('[activity] 未知 sourceType:', sourceType)
        return Promise.resolve([])
      }
    },
  },
})