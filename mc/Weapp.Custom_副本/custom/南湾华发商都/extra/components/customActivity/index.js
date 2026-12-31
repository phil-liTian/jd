import commonBehavior from '../commonBehavior'
import { getTabSnsConfig } from '../../apis/config'
import { fetchBySourceType, normalizeList } from './index.strategy'
import { estimateArticleCardHeight } from './index.util'
import { getPageUrl } from '../../extraUtils/extraUtils.js'

const common = require('../../../utils/common.js')

// 固定展示顺序（不读后台配置，写死）
const FIXED_TABS = [
  {
    label: '会员活动',
    key: 'activity',
    activeIcon: 'https://i1.mallcoo.cn/sp_mall/82c402bc-4816-4b68-8884-5839797fe3d6.png',
    inactiveIcon: 'https://i1.mallcoo.cn/sp_mall/80c40f39-0276-435d-94bb-9fe735ee413a.png',
  },
  {
    label: '积分兑换',
    key: 'gift',
    activeIcon: 'https://i1.mallcoo.cn/sp_mall/86c503e0-9448-4498-ac31-a7b1805bbecb.png',
    inactiveIcon: 'https://i1.mallcoo.cn/sp_mall/82c00c07-77ad-46c0-bd6f-9727d6f779ff.png',
  },
  {
    label: '领取优惠',
    key: 'coupon',
    activeIcon: 'https://i1.mallcoo.cn/sp_mall/82cd04bc-b182-4d3f-9ec8-6adb1dcd83e1.png',
    inactiveIcon: 'https://i1.mallcoo.cn/sp_mall/8cc30978-0742-4d5c-b8a1-5d666489251b.png',
  },
  {
    label: '商场资讯',
    key: 'article',
    activeIcon: 'https://i1.mallcoo.cn/sp_mall/8bc809b3-6cba-4d03-8335-71d5ea1a62a3.png',
    inactiveIcon: 'https://i1.mallcoo.cn/sp_mall/85c60205-56f3-41c3-8354-303a7903f8e5.png',
  },
]

const GIFT_PAGE_SIZE = 200
const ARTICLE_PAGE_SIZE = 4
const ACTIVITY_PAGE_SIZE = 100
const COUPON_PAGE_SIZE = 100

function getPageSize (key) {
  switch (key) {
  case 'activity':
    return ACTIVITY_PAGE_SIZE
  case 'gift':
    return GIFT_PAGE_SIZE
  case 'coupon':
    return COUPON_PAGE_SIZE
  case 'article':
    return ARTICLE_PAGE_SIZE
  default:
    return 10
  }
}

Component({
  behaviors: [commonBehavior],

  options: {
    virtualHost: true,
  },

  data: {
    // 实际展示的 tabs（固定4个，写死）
    tabs: [],
    // 当前选中的 tab 索引
    currentTab: 0,
    // 当前 sourceType
    currentSourceType: FIXED_TABS[0].key,
    // 各 tab 数据列表
    listMap: {},
    // 各 tab 分页
    pageMap: {},
    // 各 tab 是否已加载完毕
    finishedMap: {},
    // 各 tab 是否已加载过（缓存标记）
    loadedMap: {},
    // 各 tab 是否有数据需要渲染（从上至下排列时控制是否显示该区块）
    visibleMap: {},
    // 文章分类 cid（从配置中心 articleCategory 读取）
    articleCid: '',
    // 加载状态
    loading: false,
    // 积分换礼是否还有更多
    giftHasMore: false,
    // 导航栏高度（statusBarHeight + 44），用于 sticky 吸顶
    navbarHeight: 0,
    // 会员活动模板数据（适配 activityCCode template 格式）
    activityTemplateData: {},
  },

  lifetimes: {
    attached () {
      // observer 与联动状态初始化
      this._observers = []
      this._intersectingMap = {}
      // 瀑布流图片高度缓存
      this._articleHeights = {}
      this._articleSplitTimer = null
      // 计算导航栏高度，供 sticky top 使用
      const app = getApp()
      if (app && app.globalData) {
        const h = (app.globalData.statusBarHeight || 0) + 44
        this.setData({ navbarHeight: h })
        this._navbarHeight = h
      }
      console.log('[customActivity] attached navbarHeight=', this.data.navbarHeight)
      // 预加载所有 tab 图标，避免切换 tab 时图标闪烁
      this._preloadTabIcons()
      this.initFromConfig()
    },

    detached () {
      // 销毁所有 IntersectionObserver，避免内存泄漏
      this._teardownSectionObservers()
      if (this._articleSplitTimer) {
        clearTimeout(this._articleSplitTimer)
        this._articleSplitTimer = null
      }
    },
  },

  pageLifetimes: {
    show () {
      // 重新缓存 navbarHeight，防止页面切换后丢失
      if (!this._navbarHeight) {
        this._navbarHeight = this.data.navbarHeight
      }
    },
  },

  methods: {
    /**
     * 页面触底时调用：根据当前 TAB 类型加载下一页数据
     * 由宿主页面的 onReachBottom 转发调用
     */
    onReachBottom () {
      const { currentSourceType, loading, finishedMap } = this.data
      if (loading || finishedMap[currentSourceType]) return

      switch (currentSourceType) {
      case 'article':
        this._loadNextArticle()
        break
      case 'activity':
        this._loadNextPage('activity')
        break
      case 'gift':
        this._loadNextPage('gift')
        break
      case 'coupon':
        this._loadNextPage('coupon')
        break
      default:
        break
      }
    },

    /**
     * 通用分页加载（activity / gift / coupon）
     */
    _loadNextPage (sourceType) {
      const { loading, finishedMap, pageMap, listMap } = this.data
      if (loading || finishedMap[sourceType]) return

      const pageSize = getPageSize(sourceType)
      const nextPage = (pageMap[sourceType] || 1) + 1
      this.setData({ loading: true, [`pageMap.${sourceType}`]: nextPage })

      const cid = sourceType === 'article' ? this.data.articleCid : ''
      fetchBySourceType(sourceType, nextPage, pageSize, cid)
        .then(rawList => {
          const items = normalizeList(sourceType, rawList || [])
          const prev = listMap[sourceType] || []
          const merged = prev.concat(items)
          const finished = items.length < pageSize

          const updates = {
            [`listMap.${sourceType}`]: merged,
            [`finishedMap.${sourceType}`]: finished,
            loading: false,
          }

          // 会员活动：重新构建 activityTemplateData
          if (sourceType === 'activity') {
            updates.activityTemplateData = {
              data: {
                activityList: merged.map(item => {
                  const photo = common.formatImgUrl(item.raw && item.raw.HeadImage || item.imageUrl, 670, 280, 1, 100, '_raw')
                  const captiontime = (item.raw && item.raw.StartTime)
                    ? `${common.dateFormat(item.raw.StartTime, 'yyyy.MM.dd')}-${common.dateFormat(item.raw.EndTime, 'yyyy.MM.dd')}`
                    : item.dateRange
                  const avatars = (item.raw && item.raw.Avatars) || []
                  if (avatars && avatars.length > 0) {
                    for (var n in avatars) {
                      if (common.isNullOrEmpty(avatars[n])) {
                        avatars[n] = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                      }
                    }
                  }
                  return {
                    id: item.id,
                    Photo: photo,
                    Name: item.title,
                    captiontime: captiontime,
                    href: item.path,
                    CategoryName: item.CategoryName || '',
                    Avatars: avatars,
                  }
                }),
                TitlePhoto: '',
                BtnPhoto: '',
                activityUrl: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/index?t=1`,
                attr: { 'margin-top': '0rpx' },
              },
            }
          }

          // 积分兑换：更新 giftHasMore
          if (sourceType === 'gift') {
            updates.giftHasMore = !finished
          }

          this.setData(updates, () => {
            // 内容过短时哨兵可能仍在触底区，自动续载下一页直到填满或完成
            this._checkContinueReachBottom(sourceType)
          })
        })
        .catch(err => {
          console.warn('[customTabSns] 分页加载失败, sourceType=', sourceType, err)
          this.setData({ loading: false, [`finishedMap.${sourceType}`]: true })
        })
    },

    /**
     * 从配置中心读取 articleCategory，预加载所有 TAB 第一页数据
     */
    initFromConfig () {
      getTabSnsConfig()
        .then(cfg => {
          const articleCid = (cfg && cfg.articleCategory) || ''

          this.setData({ articleCid })
          this.preloadAllTabs()
        })
        .catch(err => {
          console.warn('[customTabSns] 配置读取失败', err)
          this.preloadAllTabs()
        })
    },

    /**
     * 加载当前选中 TAB 的数据（若已缓存则跳过）
     */
    loadCurrentTab () {
      const { currentSourceType, loadedMap, loading } = this.data

      if (loading) return
      // 已缓存过，不再重复加载
      if (loadedMap[currentSourceType]) {
        return
      }

      this.setData({ loading: true })
      this._loadTabData(currentSourceType)
    },

    /**
     * 预加载所有 tab 图标（active + inactive），
     * 通过 wx.getImageInfo 提前下载并写入图片缓存，
     * 后续 <image src> 渲染命中缓存，切换 tab 时图标即时显示不闪烁。
     */
    _preloadTabIcons () {
      const urls = []
      const seen = Object.create(null)
      FIXED_TABS.forEach(t => {
        ;[t.activeIcon, t.inactiveIcon].forEach(u => {
          if (u && !seen[u]) {
            seen[u] = 1
            urls.push(u)
          }
        })
      })
      urls.forEach(src => {
        wx.getImageInfo({
          src,
          success: () => {},
          fail: () => {
            console.warn('[customActivity] 图标预加载失败', src)
          },
        })
      })
    },

    /**
     * 预加载所有 TAB 第一页数据
     */
    preloadAllTabs () {
      const { loadedMap } = this.data
      const keys = FIXED_TABS.map(t => t.key).filter(k => !loadedMap[k])
      if (keys.length === 0) return

      // 逐个串行加载，避免并发 setData 冲突
      const loadNext = (i) => {
        if (i >= keys.length) return
        const key = keys[i]
        if (this.data.loading) {
          const check = () => {
            if (!this.data.loading) loadNext(i)
            else setTimeout(check, 50)
          }
          setTimeout(check, 50)
          return
        }
        this.setData({ loading: true })
        this._loadTabData(key, () => loadNext(i + 1))
      }
      loadNext(0)
    },

    /**
     * 加载单个 TAB 的数据（内部方法）
     * @param {string} sourceType - tab key
     * @param {Function} [onDone] - 加载完成回调（无论成功失败）
     */
    _loadTabData (sourceType, onDone) {
      const cid = sourceType === 'article' ? this.data.articleCid : ''
      const pageSize = getPageSize(sourceType)

      fetchBySourceType(sourceType, 1, pageSize, cid)
        .then(rawList => {
          const items = normalizeList(sourceType, rawList || [])
          if (sourceType === 'article') {
            console.log('[customActivity] article 首屏 len=', items.length, 'ids=', items.map(it => it.id).join(','))
          }

          const finished = items.length < pageSize
          const giftHasMore =
            sourceType === 'gift' ? !finished : this.data.giftHasMore
          // 会员活动：构建 activityCCode 模板所需数据格式（与 initPageData.js 处理逻辑一致）
          const activityTemplateData =
            sourceType === 'activity'
              ? {
                data: {
                  activityList: items.map(item => {
                    // Photo: 与 initPageData.js 一致，使用 common.formatImgUrl 格式化图片
                    const photo = common.formatImgUrl(item.raw && item.raw.HeadImage || item.imageUrl, 670, 280, 1, 100, '_raw')
                    // captiontime: 与 initPageData.js 一致，使用 common.dateFormat 格式化时间
                    const captiontime = (item.raw && item.raw.StartTime)
                      ? `${common.dateFormat(item.raw.StartTime, 'yyyy.MM.dd')}-${common.dateFormat(item.raw.EndTime, 'yyyy.MM.dd')}`
                      : item.dateRange
                    // Avatars: 与 initPageData.js 一致，处理头像空值
                    const avatars = (item.raw && item.raw.Avatars) || []
                    if (avatars && avatars.length > 0) {
                      for (var n in avatars) {
                        if (common.isNullOrEmpty(avatars[n])) {
                          avatars[n] = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                        }
                      }
                    }
                    return {
                      id: item.id,
                      Photo: photo,
                      Name: item.title,
                      captiontime: captiontime,
                      href: item.path,
                      CategoryName: item.CategoryName || '',
                      Avatars: avatars,
                    }
                  }),
                  TitlePhoto: '',
                  BtnPhoto: '',
                  activityUrl: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/index?t=1`,
                  attr: { 'margin-top': '0rpx' },
                },
              }
              : this.data.activityTemplateData
          this.setData({
            [`listMap.${sourceType}`]: items,
            [`pageMap.${sourceType}`]: 1,
            [`finishedMap.${sourceType}`]: finished,
            [`loadedMap.${sourceType}`]: true,
            giftHasMore,
            activityTemplateData,
            loading: false,
          })
          if (sourceType === 'article') {
            this._splitArticleColumns()
          }
          this._updateVisibleTabs()
          onDone && onDone()
        })
        .catch(err => {
          console.warn(
            '[customTabSns] 数据加载失败, sourceType=',
            sourceType,
            err
          )
          this.setData({
            [`listMap.${sourceType}`]: [],
            [`finishedMap.${sourceType}`]: true,
            [`loadedMap.${sourceType}`]: true,
            loading: false,
          })
          this._updateVisibleTabs()
          onDone && onDone()
        })
    },

    /**
     * 根据已加载的列表数据，更新可见的 tabs（隐藏无数据的 tab）
     * @param {string} [sourceType] - 刚加载完的 sourceType，用于判断是否需要切换当前 tab
     */
    _updateVisibleTabs () {
      const { listMap, loadedMap } = this.data
      const visibleTabs = FIXED_TABS.filter(t => {
        // 未加载过的 tab 不显示，等加载完有数据再加
        if (!loadedMap[t.key]) return false
        // 已加载过的 tab：有数据才显示
        const list = listMap[t.key]
        return list && list.length > 0
      })

      // 同步构建 visibleMap：控制从上至下排列时各区块是否渲染
      const visibleMap = {}
      visibleTabs.forEach(t => { visibleMap[t.key] = true })

      const prevTabs = this.data.tabs
      console.log('[customActivity] _updateVisibleTabs visible=', visibleTabs.map(t => t.key).join(','), 'prev=', prevTabs.map(t => t.key).join(','))
      // 如果 tabs 没有变化，不需要更新
      if (visibleTabs.length === prevTabs.length &&
          visibleTabs.every((t, i) => t.key === prevTabs[i].key)) {
        console.log('[customActivity] _updateVisibleTabs tabs 未变化，跳过重建 observer')
        return
      }

      // 如果当前选中的 tab 被隐藏了，需要切换到第一个可见 tab
      const currentKey = this.data.currentSourceType
      const currentStillVisible = visibleTabs.some(t => t.key === currentKey)

      const updates = { tabs: visibleTabs, visibleMap }
      if (!currentStillVisible && visibleTabs.length > 0) {
        const newTab = visibleTabs[0]
        updates.currentTab = 0
        updates.currentSourceType = newTab.key
      } else if (visibleTabs.length > 0) {
        // 重新计算 currentTab 索引
        const newIdx = visibleTabs.findIndex(t => t.key === currentKey)
        if (newIdx >= 0) {
          updates.currentTab = newIdx
        }
      }

      // tabs 变化后 DOM 重新渲染，重建 IntersectionObserver（联动高亮 + 触底加载）
      this.setData(updates, () => {
        this._setupSectionObservers()
      })
    },

    /**
     * 点击 TAB 切换：滚动到对应区块顶部（对齐吸顶线）
     */
    onTabChange (e) {
      const index = e.currentTarget.dataset.index
      if (index === this.data.currentTab) return
      const tab = this.data.tabs[index]
      if (!tab) return
      this.setData({
        currentTab: index,
        currentSourceType: tab.key,
      })
      // 若该 TAB 未缓存过，立即加载
      this.loadCurrentTab()
      // 滚动到对应区块顶部，对齐吸顶线
      wx.nextTick(() => {
        this.scrollToSection(tab.key)
      })
    },

    /**
     * 滚动到指定 TAB 区块顶部（对齐到导航栏吸顶位置）
     */
    scrollToSection (key) {
      const { navbarHeight } = this.data
      const query = wx.createSelectorQuery().in(this)
      query.select(`#sec-${key}`).boundingClientRect()
      query.selectViewport().scrollOffset()
      query.exec(res => {
        const rect = res[0]
        const scroll = res[1]
        if (!rect || !scroll) return
        wx.pageScrollTo({
          scrollTop: scroll.scrollTop + rect.top - navbarHeight - 60,
          duration: 300,
        })
      })
    },

    /**
     * 建立 / 重建各 TAB 区块的 IntersectionObserver
     * - 联动 observer：区块与「吸顶线下方视口」相交时记录，取最后一个相交者高亮
     * - 触底 observer：区块末尾哨兵进入「距视口底部 200px」时加载该 TAB 下一页
     */
    _setupSectionObservers () {
      this._teardownSectionObservers()
      const { tabs, navbarHeight } = this.data
      if (!tabs || !tabs.length) {
        console.log('[customActivity] _setupSectionObservers 跳过: tabs 为空')
        return
      }
      console.log('[customActivity] _setupSectionObservers tabs=', tabs.map(t => t.key).join(','), 'navbarHeight=', navbarHeight)

      tabs.forEach(tab => {
        const key = tab.key
        const sectionSelector = `.tab-section--${key}`
        const sentinelSelector = `.tab-section__sentinel--${key}`

        // 1) 联动高亮 observer
        const linkObserver = this.createIntersectionObserver({ thresholds: [0] })
        linkObserver
          .relativeToViewport({ top: navbarHeight, bottom: 0 })
          .observe(sectionSelector, (res) => {
            const ratio = res.intersectionRatio
            const top = res.boundingClientRect && res.boundingClientRect.top
            console.log('[customActivity] 联动 observer', key, 'ratio=', ratio, 'rect.top=', top)
            this._intersectingMap[key] = ratio > 0
            this._updateActiveTabByIntersection()
          })
        this._observers.push(linkObserver)

        // 2) 触底自动加载 observer：bottom 负值=扩展视口底部向下 200px，
        //    哨兵进入「距视口底部 200px 范围」时相交触发下一页加载
        const reachObserver = this.createIntersectionObserver({ thresholds: [0] })
        reachObserver
          .relativeToViewport({ bottom: -200 })
          .observe(sentinelSelector, (res) => {
            const ratio = res.intersectionRatio
            console.log('[customActivity] 触底 observer', key, 'ratio=', ratio)
            if (ratio > 0) {
              this.onSectionReachBottom(key)
            }
          })
        this._observers.push(reachObserver)
      })
    },

    /**
     * 销毁所有 IntersectionObserver
     */
    _teardownSectionObservers () {
      if (this._observers && this._observers.length) {
        this._observers.forEach(o => {
          try { o.disconnect() } catch (e) { /* noop */ }
        })
      }
      this._observers = []
    },

    /**
     * 根据各区块相交状态联动高亮：取最后一个相交的 TAB 为当前
     */
    _updateActiveTabByIntersection () {
      const { tabs, currentTab } = this.data
      let activeIdx = -1
      for (let i = 0; i < tabs.length; i++) {
        if (this._intersectingMap[tabs[i].key]) activeIdx = i
      }
      console.log('[customActivity] _updateActiveTabByIntersection intersectingMap=', JSON.stringify(this._intersectingMap), 'activeIdx=', activeIdx, 'currentTab=', currentTab)
      // 没有区块相交（组件未进入或全部滚出视口），保持现状
      if (activeIdx === -1) return
      if (activeIdx !== currentTab) {
        const fromKey = tabs[currentTab] && tabs[currentTab].key
        console.log('[customActivity] 联动切换 tab:', fromKey, '->', tabs[activeIdx].key)
        this.setData({
          currentTab: activeIdx,
          currentSourceType: tabs[activeIdx].key,
        })
      }
    },

    /**
     * 某个 TAB 区块触底：加载该 TAB 下一页
     */
    onSectionReachBottom (sourceType) {
      const { loading, finishedMap } = this.data
      console.log('[customActivity] onSectionReachBottom', sourceType, 'loading=', loading, 'finished=', finishedMap[sourceType])
      if (loading || finishedMap[sourceType]) return
      if (sourceType === 'article') {
        this._loadNextArticle()
      } else {
        this._loadNextPage(sourceType)
      }
    },

    /**
     * 续载兑底：某区块加载完成后，若哨兵仍在触底区且未完成，自动续载下一页
     * （处理内容过短、哨兵持续相交 observer 不重复触发的场景）
     */
    _checkContinueReachBottom (sourceType) {
      const { loading, finishedMap } = this.data
      if (loading || finishedMap[sourceType]) return
      wx.nextTick(() => {
        wx.createSelectorQuery().in(this)
          .select(`#sentinel-${sourceType}`)
          .boundingClientRect((rect) => {
            if (!rect) return
            const wh = wx.getSystemInfoSync().windowHeight
            // 哨兵 top <= 视口底+200 = 仍在「距底部 200px 范围」（含视口下方 200px）
            if (rect.top - wh <= 200) {
              this.onSectionReachBottom(sourceType)
            }
          })
          .exec()
      })
    },

    /**
     * 加载下一页商场资讯（由该区块触底 observer 自动触发，不再依赖当前高亮 TAB）
     */
    _loadNextArticle () {
      const {
        loading,
        finishedMap,
        pageMap,
        listMap,
        articleCid,
      } = this.data
      if (loading || finishedMap.article) return

      const nextPage = (pageMap.article || 1) + 1
      this.setData({ loading: true, ['pageMap.article']: nextPage })

      fetchBySourceType('article', nextPage, ARTICLE_PAGE_SIZE, articleCid)
        .then(rawList => {
          const items = normalizeList('article', rawList || [])
          const prev = listMap.article || []
          const merged = prev.concat(items)
          console.log('[customActivity] article 分页 page=', nextPage, '新增=', items.length, '合并后=', merged.length, 'ids=', merged.map(it => it.id).join(','))
          const finished = items.length < ARTICLE_PAGE_SIZE
          this.setData({
            ['listMap.article']: merged,
            ['finishedMap.article']: finished,
            loading: false,
          }, () => {
            this._splitArticleColumns()
            this._checkContinueReachBottom('article')
          })
        })
        .catch(err => {
          console.warn('[customTabSns] 文章加载失败', err)
          this.setData({ loading: false, ['finishedMap.article']: true })
        })
    },

    /**
     * 积分换礼 - 查看更多（跳转积分换礼列表页）
     */
    onGiftViewMore () {
      const urls = getPageUrl([{ name: 'list', pre: 'gift', next: 'list' }])
      if (urls.listUrl) {
        common.goRoutePage(urls.listUrl, 'navigateTo')
      }
    },

    /**
     * 点击卡片跳转
     */
    onItemTap (e) {
      const { item, url } = e.currentTarget.dataset
      if (!item) return
      const targetUrl = url || item.path
      if (targetUrl) {
        common.goRoutePage(targetUrl, 'navigateTo')
      }
    },

    /**
     * 瀑布流左右列分配：按已知图片高度做「最短列优先」分配，未知高度的奇偶兼底
     * 与标准版 initPageData.js setLongImgArr 算法一致
     */
    _splitArticleColumns () {
      const items = this.data.listMap.article || []
      if (!items.length) {
        this.setData({ articleLeft: [], articleRight: [] })
        return
      }
      const ratios = this._articleHeights || {}
      const left = []
      const right = []
      let leftH = 0
      let rightH = 0
      items.forEach(item => {
        const ratio = ratios[item.id] || 0
        // 卡片总高度 = 图片渲染高度 + 文字占位高度
        const cardH = estimateArticleCardHeight(item, ratio)
        if (leftH <= rightH) {
          left.push(item)
          leftH += cardH
        } else {
          right.push(item)
          rightH += cardH
        }
      })
      console.log('[customActivity] _splitArticleColumns left=', left.length, 'right=', right.length, 'leftH=', leftH, 'rightH=', rightH, 'diff=', Math.abs(leftH - rightH))
      this.setData({ articleLeft: left, articleRight: right })
    },

    /**
     * 隐藏测量图片加载回调：记录实际高度后重新分配左右列
     * 与标准版 initPageData.js imgLoad 思路一致，加 debounce 避免频繁重排
     */
    onArticleImgLoad (e) {
      const id = e.currentTarget.dataset.id
      const w = e.detail && e.detail.width
      const h = e.detail && e.detail.height
      if (!id || !w || !h) return
      // 存储高宽比，用于计算渲染高度（widthFix 模式下渲染高度 = 比例 * 渲染宽度）
      const ratio = h / w
      if (this._articleHeights[id] === ratio) return
      this._articleHeights[id] = ratio
      if (this._articleSplitTimer) clearTimeout(this._articleSplitTimer)
      this._articleSplitTimer = setTimeout(() => {
        this._articleSplitTimer = null
        this._splitArticleColumns()
      }, 150)
    },
  },
})
