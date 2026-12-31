import { build } from '../../../utils/app/master.js'
import common from '../../../utils/common.js'
import { getMemberCardConfigs, getMemberRights, getCardLevelBgConfig } from '../../../extra/apis/memberRights'
import { getMallCard } from '../../../extra/apis/user/index'

Page(
  build({
    data: {
      cardLevels: [],
      selectedCardLevelBg: '',
      selectedCardLevelId: '',
      memberCardConfigId: '', // 用户真实卡级ID（不随滑动切换变化）
      selectedCardLevelTheme: 'silver', // 对应 category-nav cardLevel prop
      categories: [],
      activeCategoryIndex: 0,
      loading: true,
      navbarHeight: 0,
      headBackgroundValue: '',
      isTopLevel: false,
      isLogin: false,
      pageUrl: '', // 当前页 H5 URL，用于底部导航高亮
    },

    onLoad (options) {
      console.log('[memberRights/index] onLoad', options)
      const isLogin = common.isLogin()
      const statusBarHeight = getApp().globalData.statusBarHeight || 0
      const navbarHeight = statusBarHeight + 44
      // 拼出本页对应的 H5 URL，供底部导航高亮对比
      const domain = getApp().globalData.domain || ''
      const mallId = getApp().globalData.mallId || ''
      const pageUrl = `${domain}a/custom/${mallId}/memberRights/center`
      // 支持通过 URL 参数跳转到指定卡级（不传则展示用户当前卡级）
      // cardLevelId=卡级配置ID；cardLevel=卡等级值；优先 cardLevelId，其次 cardLevel
      this._targetCardLevelId = (options && options.cardLevelId) || ''
      this._targetCardLevel = (options && options.cardLevel) || ''
      this.setData({ isLogin, navbarHeight, pageUrl })
      this._rightsCache = new Map()
      this._programmaticScrolling = false
      this.initHeadBackground()
      if (isLogin) this.initCardLevels()
    },

    // 动态计算 mc-head 背景 logo 的垂直位置：让 72rpx 高的 logo 在状态栏之下的导航区(44px)内垂直居中
    // Y(px) = statusBarHeight + (navbarHeight - statusBarHeight - 72rpx)/2
    // 最高等级(blackGold)使用专属 logo 且不加白色背景色
    initHeadBackground (theme) {
      const statusBarHeight = getApp().globalData.statusBarHeight || 0
      const navbarHeight = statusBarHeight + 44
      const logoHeightPx = 72 * this.getWindowRatio() // 72rpx 转 px
      const posY = statusBarHeight + (navbarHeight - statusBarHeight - logoHeightPx) / 2
      const isTopLevel = theme === 'blackGold'
      const logoUrl = isTopLevel
        ? 'https://i1.mallcoo.cn/sp_mall/86bdo645-618f-4d45-b80e-01a696b84784.png'
        : 'https://i1.mallcoo.cn/sp_mall/80b2o177-c740-4b6b-b69b-3029aa5c7d52.png'
      
      const headBackgroundValue = !isTopLevel ? `#ffff url(${logoUrl}) no-repeat center ${posY}px/248rpx 72rpx` : `url(${logoUrl}) no-repeat 0 0/100% 100%`

      // isTopLevel 供 page-scroll 背景铺满方式(最高卡级 100% 100%)判断使用
      this.setData({ headBackgroundValue, isTopLevel })
    },

    // 第一步：用标准接口拉卡级列表，确定当前卡级，再拉权益
    initCardLevels () {
      console.log('[memberRights/index] initCardLevels 开始')
      // 并行：卡级列表 + 卡级背景配置
      Promise.all([
        getMemberCardConfigs({}).catch(err => {
          console.error('[memberRights/index] getMemberCardConfigs 请求失败:', err)
          return null
        }),
        getCardLevelBgConfig({}).catch(err => {
          console.error('[memberRights/index] getCardLevelBgConfig 请求失败:', err)
          return null
        }),
        getMallCard().catch(err => {
          console.error('[memberRights/index] getMallCard 请求失败:', err)
          return null
        }),
      ]).then(([configRes, bgRes, mallCardRes]) => {
        console.log('[memberRights/index] getMemberCardConfigs res:', configRes)
        console.log('[memberRights/index] getCardLevelBgConfig res:', bgRes)
        console.log('[memberRights/index] getMallCard res:', mallCardRes)

        // 解析背景图 map：{ cardLevelID → backgroundImage }
        const bgItems = (bgRes && bgRes.d && bgRes.d.data && bgRes.d.data.items) || []
        const bgMap = {}
        bgItems.forEach(item => { bgMap[item.cardLevelID] = item.backgroundImage })
        this.cardLevelBgMap = bgMap
        console.log('[memberRights/index] 卡级背景图 map:', bgMap)

        // 新接口 res.d 直接是卡级列表数组 [{ ID, Title, CardLevel, Code, Photo, IsDefault }]
        const cardList = configRes && configRes.d
        if (!Array.isArray(cardList) || !cardList.length) {
          console.warn('[memberRights/index] getMemberCardConfigs 返回数据异常:', configRes)
          this.loadRights()
          return
        }
        // 卡级主题按接口返回顺序依次对应: silver / gold / platinum / blackGold
        const LEVEL_THEMES = ['silver', 'gold', 'platinum', 'blackGold']
        const cardLevels = cardList.map((c, i) => ({
          id: String(c.ID),
          cardLevel: c.CardLevel,
          name: c.Title || c.CardLevel || '',
          photo: c.Photo ? common.formatImgUrl(c.Photo, 437, 265, 1, 100, 'jpg') : '',
          theme: LEVEL_THEMES[i] || 'silver',
          sort: i, // 卡级排序值，0=最低，用于"已超过/未达到"判断
        }))
        // 构建 { cardLevelID → theme } 映射，供 loadRights 使用
        this.cardLevelThemeMap = {}
        cardLevels.forEach(lv => { this.cardLevelThemeMap[lv.id] = lv.theme })
        // 当前卡级：优先用 getMallCard.CardLevel 匹配卡级列表中的 CardLevel，回退 IsDefault
        const mallCard = (mallCardRes && mallCardRes.d) || {}
        const userCardLevel = mallCard.CardLevel
        let currentCard = null
        if (userCardLevel) {
          currentCard = cardList.find(c => c.CardLevel === userCardLevel)
        }
        if (!currentCard) {
          currentCard = cardList.find(c => c.IsDefault) || cardList[0]
        }
        const currentId = String(currentCard.ID)
        // URL 参数命中卡级列表时，初始展示该卡级（memberCardConfigId 仍为用户真实卡级）
        // 优先 cardLevelId（卡级配置ID），其次 cardLevel（卡等级值）
        let initialCardLevelId = currentId
        const targetId = this._targetCardLevelId
        const targetLevel = this._targetCardLevel
        if (targetId) {
          const matched = cardLevels.find(lv => lv.id === String(targetId))
          if (matched) {
            initialCardLevelId = matched.id
          } else {
            console.warn('[memberRights/index] URL 参数 cardLevelId 未匹配到卡级:', targetId)
          }
        } else if (targetLevel) {
          const matched = cardLevels.find(lv => String(lv.cardLevel) === String(targetLevel))
          if (matched) {
            initialCardLevelId = matched.id
          } else {
            console.warn('[memberRights/index] URL 参数 cardLevel 未匹配到卡级:', targetLevel)
          }
        }
        console.log('[memberRights/index] 卡级列表:', cardLevels, '当前卡级ID:', currentId, '初始展示卡级ID:', initialCardLevelId)
        this.setData({ cardLevels, selectedCardLevelId: initialCardLevelId, memberCardConfigId: currentId })
        this.loadRights(initialCardLevelId || undefined)
      }).catch(err => {
        console.error('[memberRights/index] initCardLevels 异常:', err)
        this.loadRights()
      })
    },

    // 对分类列表排序并标记空分类：有权益的分类排前面，无权益的排后面并标记 empty 供导航置灰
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
      // 有权益的在前（保留原 sort 顺序），无权益的在后（保留原 sort 顺序）
      sorted.sort((a, b) => {
        if (a.empty !== b.empty) return a.empty ? 1 : -1
        // 同组内按原 sort 降序（由大到小）
        const sa = typeof a.sort === 'number' ? a.sort : 0
        const sb = typeof b.sort === 'number' ? b.sort : 0
        return sb - sa
      })
      return sorted
    },

    loadRights (cardLevelId) {
      const cacheKey = cardLevelId || '__default__'
      const cached = this._rightsCache && this._rightsCache.get(cacheKey)
      if (cached) {
        console.log('[memberRights/index] loadRights 缓存命中:', cacheKey)
        const activeId = cardLevelId || this.data.selectedCardLevelId || ''
        const activeTheme = (this.cardLevelThemeMap || {})[activeId] || 'silver'
        this.initHeadBackground(activeTheme)
        this.setData({
          selectedCardLevelBg: cached.bgImage,
          selectedCardLevelId: activeId,
          selectedCardLevelTheme: activeTheme,
          categories: this.sortCategories(cached.categories),
          activeCategoryIndex: 0,
          loading: false,
        })
        wx.nextTick(() => this.buildCategoryTops())
        return
      }
      const params = {}
      if (cardLevelId) params.CardLevelID = cardLevelId
      console.log('[memberRights/index] loadRights params:', params)
      this.setData({ loading: true })
      getMemberRights(params)
        .then(res => {
          console.log('[memberRights/index] getMemberRights res:', res)
          if (!res || !res.d) {
            console.warn('[memberRights/index] getMemberRights 返回数据异常:', res)
            this.setData({ loading: false })
            return
          }
          const { selectedCardLevelBg, categories: rawCategories } = (res.d && res.d.data) || {}
          const activeId = cardLevelId || this.data.selectedCardLevelId || ''
          const bgMap = this.cardLevelBgMap || {}
          const rawBg = bgMap[activeId] || selectedCardLevelBg || ''
          const bgImage = rawBg ? common.formatImgUrl(rawBg, null,null,null,null, 'jpg') : ''
          const sortedCategories = this.sortCategories(rawCategories || [])
          console.log('[memberRights/index] 激活卡级ID:', activeId, '背景图:', bgImage)
          console.log('[memberRights/index] 分类数量:', sortedCategories.length)
          // 写入缓存（缓存原始数据，排序在读取时执行）
          if (this._rightsCache) {
            this._rightsCache.set(cacheKey, { bgImage, categories: rawCategories || [] })
          }
          const activeTheme = (this.cardLevelThemeMap || {})[activeId] || 'silver'
          this.initHeadBackground(activeTheme)
          this.setData({
            selectedCardLevelBg: bgImage,
            selectedCardLevelId: activeId,
            selectedCardLevelTheme: activeTheme,
            categories: sortedCategories,
            activeCategoryIndex: 0,
            loading: false,
          })
          wx.nextTick(() => this.buildCategoryTops())
        })
        .catch(err => {
          console.error('[memberRights/index] getMemberRights 请求失败:', err)
          this.setData({ loading: false })
        })
    },

    onCardLevelChange (e) {
      const { cardLevelId } = e.detail
      console.log('[memberRights/index] 切换卡级:', cardLevelId, '当前:', this.data.selectedCardLevelId)
      if (cardLevelId === this.data.selectedCardLevelId) return
      this.loadRights(cardLevelId)
    },

    // 获取 px/rpx 换算比例（设计稿 750rpx=屏幕宽度），缓存避免重复调用
    getWindowRatio () {
      if (this.windowRatio) return this.windowRatio
      const windowWidth = wx.getWindowInfo().windowWidth
      this.windowRatio = windowWidth / 750
      return this.windowRatio
    },

    // 页面滚动回调（仅更新分类高亮，吸顶由 CSS sticky 自动完成）
    onPageScroll (e) {
      this.updateActiveCategory(e.scrollTop)
    },

    onCategoryTap (e) {
      const idx = e.detail.index
      // 空分类（无权益）完全不可点击：不高亮、不滚动
      const cat = this.data.categories[idx]
      if (cat && cat.empty) {
        return
      }
      this.scrollToCategory(idx)
    },

    scrollToCategory (index) {
      this.setData({ activeCategoryIndex: index })
      const tops = this.categoryTops
      if (!tops || tops[index] === undefined || tops[index] === null) {
        console.warn('[memberRights/index] scrollToCategory: 锚点未采集，index:', index)
        return
      }
      // 减去 navbar 高度 + 吸顶容器高度，让目标内容刚好出现在吸顶元素下方
      const navbarHeight = this.data.navbarHeight || 0
      const stickyHeight = this.stickyHeight || 0
      const target = Math.max(0, tops[index] - navbarHeight - stickyHeight - 8)
      console.log('[memberRights/index] 滚动到分类:', index, 'target scrollTop:', target)
      this._programmaticScrolling = true
      wx.pageScrollTo({
        scrollTop: target,
        duration: 300,
        complete: () => {
          // 滚动动画结束后加一小段延时再放开，确保 onPageScroll 最后几次回调也已过
          setTimeout(() => {
            this._programmaticScrolling = false
          }, 50)
        },
      })
    },

    updateActiveCategory (scrollTop) {
      // 程序化滚动期间跳过更新，避免点击 tab 后滚动过程中 tab 反向跳动
      if (this._programmaticScrolling) return
      const tops = this.categoryTops
      if (!tops || !tops.length) return
      const categories = this.data.categories || []
      const navbarHeight = this.data.navbarHeight || 0
      const stickyHeight = this.stickyHeight || 0
      // 初始 idx 设为第一个非空分类，避免空分类被错误高亮
      let idx = -1
      for (let i = 0; i < categories.length; i++) {
        if (!categories[i] || categories[i].empty) continue
        idx = i
        break
      }
      if (idx === -1) return // 没有非空分类
      for (let i = 0; i < tops.length; i++) {
        // 空分类无锚点（tops[i] 为 undefined），跳过
        if (tops[i] === undefined || tops[i] === null) continue
        if (scrollTop + navbarHeight + stickyHeight + 20 >= tops[i]) idx = i
      }
      if (idx !== this.data.activeCategoryIndex) {
        console.log('[memberRights/index] 激活分类变更:', idx)
        this.setData({ activeCategoryIndex: idx })
      }
    },

    // 采集各分类锚点相对页面顶部的偏移量
    buildCategoryTops () {
      const { categories } = this.data
      if (!categories.length) return
      console.log('[memberRights/index] buildCategoryTops 开始采集，分类数:', categories.length)
      const query = wx.createSelectorQuery().in(this)
      const tops = []
      categories.forEach((_, i) => {
        query.select(`#category-anchor-${i}`).boundingClientRect(rect => {
          if (rect) tops[i] = rect.top
        })
      })
      // 采集吸顶容器（category-nav-sticky）高度，用于滚动跳转偏移
      query.select('.category-nav-sticky').boundingClientRect(rect => {
        if (rect) this.stickyHeight = rect.height
      })
      query.exec(() => {
        // 页面滚动场景下，boundingClientRect 返回的 top 是视口偏移，
        // 需加上当前页面 scrollTop 才是文档绝对位置
        wx.createSelectorQuery().selectViewport().scrollOffset(scroll => {
          categories.forEach((_, i) => {
            if (tops[i] !== undefined && tops[i] !== null) tops[i] += scroll.scrollTop
          })
          this.categoryTops = tops
          console.log('[memberRights/index] buildCategoryTops 结果:', tops)
        }).exec()
      })
    },

    onRightTap (e) {
      const { redirectUrl } = e.detail
      console.log('[memberRights/index] 权益点击 redirectUrl:', redirectUrl)
      if (!redirectUrl) return
      common.goRoutePage && common.goRoutePage(redirectUrl)
    },
  })
)
