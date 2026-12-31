import { build } from '../../../utils/app/master.js'
import common from '../../../utils/common.js'
import { getMemberCardConfigs, getMemberRights, getCardLevelBgConfig } from '../../../extra/apis/memberRights'
import { getMallCard } from '../../../extra/apis/user/index'

Page(
  build({
    data: {
      activeTab: 'rights', // 'rights' | 'points'
      selectedCardLevelBg: '',
      selectedCardLevelId: '',
      selectedCardLevelTheme: 'silver',
      categories: [],
      activeCategoryIndex: 0, // 当前激活分类（category-nav 高亮）
      previewRights: [],   // 当前卡级前 PREVIEW_MAX 个权益（含 icon + name）
      totalRightsCount: 0, // 当前卡级权益总数
      pointsCid: '0', // 积分换礼分类ID（传给 gift-waterfall 组件）
      userBonus: 0, // 当前用户积分（用于 gift-waterfall 判断可兑换）
      loading: true,
      navbarHeight: 0,
      headBackgroundValue: '',
      pageUrl: '',
    },

    onLoad () {
      const statusBarHeight = getApp().globalData.statusBarHeight || 0
      const navbarHeight = statusBarHeight + 44
      const domain = getApp().globalData.domain || ''
      const mallId = getApp().globalData.mallId || ''
      const pageUrl = `${domain}a/custom/${mallId}/memberRights/center`
      this.setData({ navbarHeight, pageUrl })
      this._rightsCache = new Map()
      this._totalCountCache = new Map()
      this.initHeadBackground()
      // 积分兑换改用 gift-waterfall 组件自取数（切到积分 tab 时 reload）
      if (common.isLogin()) this.initCardLevels()
    },

    initHeadBackground (theme) {
      const statusBarHeight = getApp().globalData.statusBarHeight || 0
      const navbarHeight = statusBarHeight + 44
      const logoHeightPx = 72 * this.getWindowRatio()
      const posY = statusBarHeight + (navbarHeight - statusBarHeight - logoHeightPx) / 2
      const isTopLevel = theme === 'blackGold'
      const logoUrl = isTopLevel
        ? 'https://i1.mallcoo.cn/sp_mall/86bdo645-618f-4d45-b80e-01a696b84784.png'
        : 'https://i1.mallcoo.cn/sp_mall/80b2o177-c740-4b6b-b69b-3029aa5c7d52.png'
      const headBackgroundValue = !isTopLevel
        ? `#ffff url(${logoUrl}) no-repeat center ${posY}px/248rpx 72rpx`
        : `url(${logoUrl}) no-repeat 0 0/100% 100%`
      this.setData({ headBackgroundValue })
    },

    initCardLevels () {
      Promise.all([
        getMemberCardConfigs({}).catch(err => { console.error('[center] getMemberCardConfigs 失败:', err); return null }),
        getCardLevelBgConfig({}).catch(err => { console.error('[center] getCardLevelBgConfig 失败:', err); return null }),
        getMallCard().catch(err => { console.error('[center] getMallCard 失败:', err); return null }),
      ]).then(([configRes, bgRes, mallCardRes]) => {
        // 解析背景图 map：{ cardLevelID → backgroundImage }（与 index 页一致）
        const bgItems = (bgRes && bgRes.d && bgRes.d.data && bgRes.d.data.items) || []
        const bgMap = {}
        bgItems.forEach(item => { bgMap[item.cardLevelID] = item.backgroundImage })
        this.cardLevelBgMap = bgMap

        // 新接口 res.d 直接是卡级列表数组 [{ ID, Title, CardLevel, Code, Photo, IsDefault }]（与 index 页一致）
        const cardList = configRes && configRes.d
        if (!Array.isArray(cardList) || !cardList.length) {
          console.warn('[center] getMemberCardConfigs 返回数据异常:', configRes)
          this.loadRights()
          return
        }
        // 卡级主题按接口返回顺序依次对应: silver/ gold / platinum / blackGold
        const LEVEL_THEMES = ['silver', 'gold', 'platinum', 'blackGold']
        // 构建 { cardLevelID → theme } 映射
        this.cardLevelThemeMap = {}
        cardList.forEach((c, i) => { this.cardLevelThemeMap[String(c.ID)] = LEVEL_THEMES[i] || 'silver' })
        // 当前卡级：优先用 getMallCard.CardLevel 匹配卡级列表中的 CardLevel，回退 IsDefault
        const mallCard = (mallCardRes && mallCardRes.d) || {}
        const userCardLevel = mallCard.CardLevel
        // 写入用户积分，供 gift-waterfall 判断「立即兑换 / 积分不足」
        this.setData({ userBonus: Number(mallCard.Bonus) || 0 })
        let currentCard = null
        if (userCardLevel) {
          currentCard = cardList.find(c => c.CardLevel === userCardLevel)
        }
        if (!currentCard) {
          currentCard = cardList.find(c => c.IsDefault) || cardList[0]
        }
        const currentId = String(currentCard.ID)
        const activeTheme = (this.cardLevelThemeMap || {})[currentId] || 'silver'
        this.setData({ selectedCardLevelId: currentId })
        this.initHeadBackground(activeTheme)
        this.loadRights(currentId || undefined, activeTheme)
      }).catch(err => {
        console.error('[center] initCardLevels 异常:', err)
        this.loadRights()
      })
    },

    // 对分类列表排序并标记空分类：有权益的分类排前面，无权益的排后面并标记 empty（与 index 页保持一致）
    sortCategories (categories) {
      if (!Array.isArray(categories)) return []
      const sorted = categories.map(cat => {
        // 过滤掉当前卡级不匹配的权益（matchCardLevel === false）
        const rights = (cat.rights || []).filter(r => r && r.matchCardLevel !== false)
        return {
          ...cat,
          rights,
          empty: !(rights.length > 0),
        }
      })
      sorted.sort((a, b) => {
        if (a.empty !== b.empty) return a.empty ? 1 : -1
        // 同组内按原 sort 降序（由大到小）
        const sa = typeof a.sort === 'number' ? a.sort : 0
        const sb = typeof b.sort === 'number' ? b.sort : 0
        return sb - sa
      })
      return sorted
    },

    loadRights (cardLevelId, overrideTheme) {
      const cacheKey = cardLevelId || '__default__'
      const cached = this._rightsCache && this._rightsCache.get(cacheKey)
      if (cached) {
        const activeId = cardLevelId || this.data.selectedCardLevelId || ''
        const activeTheme = overrideTheme || (this.cardLevelThemeMap || {})[activeId] || 'silver'
        this.initHeadBackground(activeTheme)
        const sortedCategories = this.sortCategories(cached.categories)
        const { previewRights, totalRightsCount } = this._buildPreview(sortedCategories, activeId)
        this.setData({
          selectedCardLevelBg: cached.bgImage,
          selectedCardLevelId: activeId,
          selectedCardLevelTheme: activeTheme,
          categories: sortedCategories,
          previewRights,
          totalRightsCount,
          activeCategoryIndex: 0,
          loading: false,
        })
        this._loadTotalRightsCount(activeId)
        wx.nextTick(() => this.buildCategoryTops())
        return
      }
      const params = {}
      if (cardLevelId) params.CardLevelID = cardLevelId
      params.IsFeatured = true
      this.setData({ loading: true })
      getMemberRights(params)
        .then(res => {
          if (!res || !res.d) {
            this.setData({ loading: false })
            return
          }
          const { selectedCardLevelBg, categories } = (res.d && res.d.data) || {}
          const activeId = cardLevelId || this.data.selectedCardLevelId || ''
          const bgMap = this.cardLevelBgMap || {}
          const rawBg = bgMap[activeId] || selectedCardLevelBg || ''
          const bgImage = rawBg ? common.formatImgUrl(rawBg, null, null, null, null, '_raw') : ''
          if (this._rightsCache) {
            this._rightsCache.set(cacheKey, { bgImage, categories: categories || [] })
          }
          const activeTheme = overrideTheme || (this.cardLevelThemeMap || {})[activeId] || 'silver'
          this.initHeadBackground(activeTheme)
          const sortedCategories = this.sortCategories(categories || [])
          const { previewRights, totalRightsCount } = this._buildPreview(sortedCategories, activeId)
          this.setData({
            selectedCardLevelBg: bgImage,
            selectedCardLevelId: activeId,
            selectedCardLevelTheme: activeTheme,
            categories: sortedCategories,
            previewRights,
            totalRightsCount,
            activeCategoryIndex: 0,
            loading: false,
          })
          this._loadTotalRightsCount(activeId)
          wx.nextTick(() => this.buildCategoryTops())
        })
        .catch(err => {
          console.error('[center] getMemberRights 失败:', err)
          this.setData({ loading: false })
        })
    },

    // 前三个卡级（silver/gold/platinum）权益总数 -1，最高级 blackGold 保持不变
    _adjustRightsCount (count, cardLevelId) {
      const theme = (this.cardLevelThemeMap || {})[String(cardLevelId || '')] || 'silver'
      if (theme === 'blackGold') return count
      return Math.max(count - 1, 0)
    },

    // 从分类列表中提取分类图标（用于图标格横向滚动展示）
    _buildPreview (categories, cardLevelId) {
      const cats = (categories || [])
      const rawCount = cats.reduce((sum, cat) => sum + ((cat.rights || []).length), 0)
      const totalRightsCount = this._adjustRightsCount(rawCount, cardLevelId)
      const previewRights = cats.map(cat => ({
        id: cat.id || cat.name,
        name: cat.name || '',
        icon: cat.icon || '',
        redirectUrl: '',
      }))
      return { previewRights, totalRightsCount }
    },

    // 拉取全部权益（不传 IsFeatured）仅用于统计 totalRightsCount（与 index 页口径一致）
    _loadTotalRightsCount (cardLevelId) {
      const cacheKey = cardLevelId || '__default__'
      const cached = this._totalCountCache && this._totalCountCache.get(cacheKey)
      if (cached !== undefined && cached !== null) {
        this.setData({ totalRightsCount: cached })
        return
      }
      const params = {}
      if (cardLevelId) params.CardLevelID = cardLevelId
      getMemberRights(params)
        .then(res => {
          if (!res || !res.d) return
          const { categories } = (res.d && res.d.data) || {}
          // 与 sortCategories 保持一致：只统计 matchCardLevel !== false 的权益
          const total = (categories || []).reduce((sum, cat) => {
            const rights = (cat.rights || []).filter(r => r && r.matchCardLevel !== false)
            return sum + rights.length
          }, 0)
          const adjusted = this._adjustRightsCount(total, cardLevelId || this.data.selectedCardLevelId)
          if (this._totalCountCache) {
            this._totalCountCache.set(cacheKey, adjusted)
          }
          // 仅当当前展示卡级与请求卡级一致时更新，避免切换卡级后旧请求覆盖
          if (this.data.selectedCardLevelId === (cardLevelId || '')) {
            this.setData({ totalRightsCount: adjusted })
          }
        })
        .catch(err => {
          console.error('[center] _loadTotalRightsCount 失败:', err)
        })
    },

    onTabTap (e) {
      const tab = e.currentTarget.dataset.tab
      if (tab !== this.data.activeTab) {
        this.setData({ activeTab: tab })
        // 切回权益 tab 后内容重新布局，重新采集锚点
        if (tab === 'rights') {
          wx.nextTick(() => this.buildCategoryTops())
        }
        // 切到积分 tab：触发 gift-waterfall 组件加载数据
        if (tab === 'points') {
          wx.nextTick(() => {
            const gw = this.selectComponent('.gift-waterfall-comp')
            if (gw && !this._pointsLoaded) {
              gw.reload()
              this._pointsLoaded = true
            }
          })
        }
      }
    },

    // 点击查看全部权益 → 跳转 index 页（携带当前卡级，无缝衔接）
    onViewAllRights () {
      const { domain, mallId } = getApp().globalData
      const cardLevelId = this.data.selectedCardLevelId || ''
      const url = `${domain || ''}a/custom/${mallId || ''}/memberRights/index${cardLevelId ? `?cardLevelId=${cardLevelId}` : ''}`
      common.goRoutePage && common.goRoutePage(url)
    },

    onPreviewRightTap (e) {
      const { right } = e.currentTarget.dataset
      if (!right || !right.redirectUrl) return
      common.goRoutePage && common.goRoutePage(right.redirectUrl)
    },

    // 积分兑换礼遇 —— 了解更多（跳转积分规则/说明页，待接入真实链接）
    onPointsLearnMore () {
      // 预留：跳转积分规则/说明页
    },

    // 积分兑换礼遇 —— 点击 gift-waterfall 礼品项 → 跳转积分换礼详情页
    onPointsItemTap (e) {
      const { item } = e.detail || {}
      if (!item || !item.id) return
      const mallId = getApp().globalData.mallId
      const url = `a/gift/${mallId}/detail?gid=${item.id}`
      common.goRoutePage && common.goRoutePage(url)
    },

    // 积分兑换礼遇 —— 点击「更多」→ 跳转积分换礼列表页
    onPointsMore () {
      const mallId = getApp().globalData.mallId
      const cid = this.data.pointsCid && this.data.pointsCid !== '0' ? `?cid=${this.data.pointsCid}` : ''
      common.goRoutePage && common.goRoutePage(`a/gift/${mallId}${cid}`)
    },

    onRightTap (e) {
      const { redirectUrl } = e.detail
      if (!redirectUrl) return
      common.goRoutePage && common.goRoutePage(redirectUrl)
    },

    // 用户信息事件透传
    onUserTap () {
      // 用户信息点击占位，暂无跳转
    },
    onUpgradeTap () {
      // 子组件 userInfo 已自行跳转升降级攻略页，此处不再拦截
    },
    onPointsTap () {
      this.setData({ activeTab: 'points' })
      wx.nextTick(() => {
        const gw = this.selectComponent('.gift-waterfall-comp')
        if (gw && !this._pointsLoaded) {
          gw.reload()
          this._pointsLoaded = true
        }
      })
    },
    onGreenTap () {
      // 绿色出行点击占位，暂无跳转
    },
    onCouponTap () {
      // 优惠券点击占位，暂无跳转
    },

    // 页面滚动回调（仅更新分类高亮，吸顶由 CSS sticky 自动完成）
    onPageScroll (e) {
      // 仅在权益 tab 下处理高亮逻辑
      if (this.data.activeTab !== 'rights') return
      this.updateActiveCategory(e.scrollTop)
    },

    onCategoryTap (e) {
      const idx = e.detail.index
      const cat = this.data.categories[idx]
      // 空分类（无权益）不可点击：不高亮、不滚动
      if (cat && cat.empty) return
      this.scrollToCategory(idx)
    },

    scrollToCategory (index) {
      this.setData({ activeCategoryIndex: index })
      const tops = this.categoryTops
      if (!tops || tops[index] === undefined || tops[index] === null) {
        console.warn('[center] scrollToCategory: 锚点未采集，index:', index)
        return
      }
      const navbarHeight = this.data.navbarHeight || 0
      const stickyHeight = this.stickyHeight || 0
      const target = Math.max(0, tops[index] - navbarHeight - stickyHeight - 8)
      this._programmaticScrolling = true
      wx.pageScrollTo({
        scrollTop: target,
        duration: 300,
        complete: () => {
          setTimeout(() => { this._programmaticScrolling = false }, 50)
        },
      })
    },

    updateActiveCategory (scrollTop) {
      if (this._programmaticScrolling) return
      const tops = this.categoryTops
      if (!tops || !tops.length) return
      const categories = this.data.categories || []
      const navbarHeight = this.data.navbarHeight || 0
      const stickyHeight = this.stickyHeight || 0
      let idx = -1
      for (let i = 0; i < categories.length; i++) {
        if (!categories[i] || categories[i].empty) continue
        idx = i
        break
      }
      if (idx === -1) return
      for (let i = 0; i < tops.length; i++) {
        if (tops[i] === undefined || tops[i] === null) continue
        if (scrollTop + navbarHeight + stickyHeight + 20 >= tops[i]) idx = i
      }
      if (idx !== this.data.activeCategoryIndex) {
        this.setData({ activeCategoryIndex: idx })
      }
    },

    // 采集各分类锚点（相对文档顶部的绝对偏移）及吸顶容器高度
    buildCategoryTops () {
      const { categories } = this.data
      if (!categories.length) return
      const query = wx.createSelectorQuery().in(this)
      const tops = []
      categories.forEach((_, i) => {
        query.select(`#category-anchor-${i}`).boundingClientRect(rect => {
          if (rect) tops[i] = rect.top
        })
      })
      // 采集吸顶容器（user-info-sticky）高度，用于滚动跳转偏移
      query.select('.user-info-sticky').boundingClientRect(rect => {
        if (rect) this.stickyHeight = rect.height
      })
      query.exec(() => {
        wx.createSelectorQuery().selectViewport().scrollOffset(scroll => {
          const st = scroll.scrollTop
          categories.forEach((_, i) => {
            if (tops[i] !== undefined && tops[i] !== null) tops[i] += st
          })
          this.categoryTops = tops
        }).exec()
      })
    },

    getWindowRatio () {
      if (this.windowRatio) return this.windowRatio
      const windowWidth = wx.getWindowInfo().windowWidth
      this.windowRatio = windowWidth / 750
      return this.windowRatio
    },
  })
)
