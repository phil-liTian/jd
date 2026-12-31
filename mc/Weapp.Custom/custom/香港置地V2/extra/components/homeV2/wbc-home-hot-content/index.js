import commonBehavior from '../../commonBehavior'
import homeRefreshBehavior from '../homeRefreshBehavior'
import { getHomeConfig, HOME_KEYS } from '../../../apis/homeConfig'
import { getUserIdentity, refreshUserIdentity } from '../../../apis/userIdentity'
import { getArticleList, getCategoryList, resolveArticleImage } from '../../../apis/content'
import { HOT_CONTENT_CATEGORIES, HOT_CONTENT_SCOPE, ROUTES } from '../../../config/homeConstants'

const PAGE_SIZE = 20
const COLLAPSE_COUNT = 6 // 收起时展示的卡片数（双列各 3 张）

/* 双列瀑布流：列宽（rpx）= (750 − 左右内边距 38×2 − 列间距 17) / 2，用于量高换算 */
const COLUMN_WIDTH = 328.5
const CARD_GAP = 15 // 卡片纵向间距，与 __card 的 margin-top 保持一致

/* 图片尺寸缓存：src → { width, height }（height 为按列宽换算的渲染高度 rpx）。
 * 跨 TAB / 展开复用，避免同一张图重复测量（参考 contentList 的 heightMap） */
const heightMap = new Map()

/* 二级分类名缓存：cid → Promise<Map<scid, name>>。
 * 文章接口不返回分类名，需拉一级分类的二级分类列表（Category/GetList），
 * 按文章 scid 匹配 ID 得到名称。Promise 级缓存保证同 cid 并发去重、
 * 结果跨 TAB / 身份 / onShow 复用；请求失败时清除缓存，下次进入重新拉取。 */
const scidNameMapCache = new Map()

function getScidNameMap (cid) {
  if (!scidNameMapCache.has(cid)) {
    const promise = getCategoryList({ pid: cid })
      .then(res => {
        const list = res && res.d && Array.isArray(res.d.l) ? res.d.l : null
        if (!list) {
          // 响应异常（业务错误不 reject、只 toast 被吞，故 resolve 的可能也是错误包）不缓存，下次重新拉
          scidNameMapCache.delete(cid)
          return {}
        }
        const map = {}
        list.forEach(cat => {
          map[cat.ID] = cat.t || ''
        })
        return map
      })
      .catch(() => {
        scidNameMapCache.delete(cid) // 网络失败不缓存，下次重新拉
        return {}
      })
    scidNameMapCache.set(cid, promise)
  }
  return scidNameMapCache.get(cid)
}

/* 后台 configItems key → 业态名 */
const CATEGORY_CONFIG_KEYS = {
  business: 'businessCategory',
  apartment: 'apartmentCategory',
  office: 'officeCategory',
}

/* 解析 category-article 值："338" → {cid,scid} / "338|339" → {cid,scid} / "" → null */
function parseCategoryValue (raw) {
  const str = String(raw || '').trim()
  if (!str) return null
  const [cid, scid] = str.split('|')
  if (!cid) return null
  return { cid, scid: scid || '' }
}

/* 副标题由 CSS 2 行省略号截断，无需 JS 拆行 */

Component({
  behaviors: [commonBehavior, homeRefreshBehavior],

  data: {
    show: false,
    tabs: [],
    activeTab: '',
    list: [],
    leftCol: [],
    rightCol: [],
    measureList: [],
    expanded: false,
    hasMore: false,
  },

  lifetimes: {
    attached () {
      this.load()
    },
    detached () {
      this.teardownLazyObserver()
    },
  },

  /* 从子页面返回时身份可能已变（刚登录 / 刚完成认证），重新拉一次。
   * refreshUserIdentity 保证同一 tick 内多个组件只触发一次请求。
   * 页面配置（getHomeConfig）模块级缓存，不需要每次 show 重拉。 */
  pageLifetimes: {
    show () {
      this.load(refreshUserIdentity())
    },
  },

  methods: {
    /* 并行拉页面配置 + 用户身份，两者无依赖关系 */
    load (identityPromise) {
      return Promise.all([
        getHomeConfig(),
        identityPromise || getUserIdentity(),
      ])
        .then(([config, identity]) => {
          const cfg = config[HOME_KEYS.hotContent] || {}
          const categories = this.resolveCategories(cfg)
          return this.loadScope(identity.key, categories)
        })
        .catch(() => {})
    },

    /* 从配置解析各业态的分类 ID，合并 homeConstants 的 TAB 文案 */
    resolveCategories (cfg) {
      const result = {}
      Object.keys(CATEGORY_CONFIG_KEYS).forEach(name => {
        const parsed = parseCategoryValue(cfg[CATEGORY_CONFIG_KEYS[name]])
        if (parsed) {
          result[name] = { ...parsed, text: HOT_CONTENT_CATEGORIES[name].text }
        }
      })
      return result
    },

    /**
     * 并行拉取该身份可见的所有业态，再据结果决定 TAB。
     *
     * TAB 展示条件是「有身份 且 该业态有数据」，所以必须先把数据拿回来
     * 才能知道哪些 TAB 该出 —— 不能只按身份出 TAB，否则会出现空 TAB。
     */
    loadScope (key, categories) {
      const scope = HOT_CONTENT_SCOPE[key] || HOT_CONTENT_SCOPE.guest
      const valid = scope.filter(name => categories[name])

      if (!valid.length) {
        this.setData({ show: false })
        return null
      }

      return Promise.all(valid.map(name => this.fetchCategory(name, categories))).then(results => {
        // 只保留真正有数据的业态
        const filled = results.filter(r => r.list.length)
        if (!filled.length) {
          this.setData({ show: false })
          return
        }

        this.cache = {}
        filled.forEach(r => { this.cache[r.name] = r.list })

        const merged = filled.reduce((acc, r) => acc.concat(r.list), [])
        this.cache.all = merged

        // 商业数据并入「所有」但不单独出 TAB；仅当有非商业业态时才出 TAB
        const tabCategories = filled.filter(r => r.name !== 'business')
        const tabs = tabCategories.length
          ? [{ key: 'all', text: '所有' }].concat(
            tabCategories.map(r => ({ key: r.name, text: categories[r.name].text }))
          )
          : []

        const activeTab = tabs.length ? 'all' : filled[0].name
        this.renderTab(this.cache[activeTab], tabs, activeTab)
      })
    },

    /* 切换 TAB 或首次渲染时统一走这里：刷新列表 + 重置展开态，瀑布流按懒加载策略构建 */
    renderTab (list, tabs, activeTab) {
      this.setData({
        show: true,
        tabs,
        activeTab,
        list,
        expanded: false,
        hasMore: list.length > COLLAPSE_COUNT,
      }, () => {
        // setData 回调里根节点已渲染，IntersectionObserver 才能选到 .wbc-hot
        this.buildWaterfallLazy()
      })
    },

    /* 懒加载：首次构建瀑布流推迟到楼层临近视口才执行，
     * 页面打开时不提前下载整组热门图片 */
    buildWaterfallLazy () {
      if (this._lazyActivated) {
        this.buildWaterfall(this.data.expanded)
        return
      }
      this.setupLazyObserver()
    },

    /* 观察楼层与视口的距离（下方预留 500px 预加载提前量），进入即激活并开始构建。
     * 每次 renderTab 都重建 observer，避免 show 置 false 后节点被移除导致旧 observer 持失效引用 */
    setupLazyObserver () {
      this.teardownLazyObserver()
      this._lazyObserver = this.createIntersectionObserver()
      this._lazyObserver
        .relativeToViewport({ bottom: 500 })
        .observe('.wbc-hot', res => {
          if (!res.intersectionRatio) return
          this._lazyActivated = true
          this.teardownLazyObserver()
          this.buildWaterfall(this.data.expanded)
        })
    },

    teardownLazyObserver () {
      if (this._lazyObserver) {
        this._lazyObserver.disconnect()
        this._lazyObserver = null
      }
    },

    /* 瀑布流构建：串行逐张量取图片宽高，量完一张才上屏一张，
     * 未量过的 item 不进入 leftCol/rightCol，不渲染、不占位 */
    buildWaterfall (expanded) {
      const source = (expanded ? this.data.list : this.data.list.slice(0, COLLAPSE_COUNT))
        .map((item, idx) => ({
          ...item,
          uid: idx,
          height: (heightMap.get(item.image) || {}).height || 0,
        }))
      this._queue = source
      this._settled = []
      this._cursor = 0
      this.processQueue()
    },

    /* 处理测量队列：缓存命中的同步上屏；遇到未测量的，隐藏预加载一次只挂一张，
     * 前一张加载完（onImageLoad）才挂下一张，保证串行下载 */
    processQueue () {
      while (this._cursor < this._queue.length) {
        const item = this._queue[this._cursor]
        if (!item.height) item.height = (heightMap.get(item.image) || {}).height || 0
        if (!item.height) break
        this._settled.push(item)
        this._cursor++
      }
      const next = this._queue[this._cursor]
      this.setData({
        ...this.buildColumns(this._settled),
        measureList: next ? [next] : [],
      })
    },

    /* 隐藏预加载图片加载完成/失败：记录真实宽高（失败按 1:1 方图兜底），
     * 当前方上屏后继续测下一张 */
    onImageLoad (e) {
      const { uid, src } = e.currentTarget.dataset
      let { width, height } = e.detail
      if (!width) width = 1
      if (!height) height = 1
      const rectHeight = (height / width) * COLUMN_WIDTH || 0
      if (!heightMap.has(src)) {
        heightMap.set(src, { width, height: rectHeight })
      }
      const current = this._queue && this._queue[this._cursor]
      if (!current || current.uid !== uid || current.image !== src) return
      current.height = rectHeight
      this._settled.push(current)
      this._cursor++
      this.processQueue()
    },

    /* 按最短列优先分列，按高度累计实现双列错位瀑布流。
     * 右列默认 +5 偏移：rightHeight + 5 > leftHeight 才加到右列。 */
    buildColumns (items) {
      const leftCol = []
      const rightCol = []
      let leftHeight = 0
      let rightHeight = 0
      items.forEach(item => {
        const goLeft = Math.floor(leftHeight) <= Math.floor(rightHeight) + 5
        if (goLeft) {
          leftCol.push(item)
          leftHeight += Math.floor(item.height) + CARD_GAP
        } else {
          rightCol.push(item)
          rightHeight += Math.floor(item.height) + CARD_GAP
        }
        console.log('[wbc-hot] buildColumns', {
          uid: item.uid,
          title: item.title,
          imgHeight: item.height,
          leftHeight,
          rightHeight,
          goLeft,
          leftCount: leftCol.length,
          rightCount: rightCol.length,
        })
      })
      return { leftCol, rightCol }
    },

    fetchCategory (name, categories) {
      const cat = categories[name]
      // 文章列表与二级分类映射并行拉取，normalize 时按 scid 匹配分类名
      return Promise.all([
        getArticleList({ cid: cat.cid, scid: cat.scid, ps: PAGE_SIZE }),
        getScidNameMap(cat.cid),
      ])
        .then(([res, scidNames]) => ({ name, list: this.normalize(res && res.d && res.d.l, scidNames) }))
        .catch(() => {
          return { name, list: [] }
        })
    },

    normalize (list, scidNames) {
      return (Array.isArray(list) ? list : [])
        .map(item => {
          // 未配置链接时 fallback 文章详情页（a/content/{mallId}/article/detail?id=ID&t=标题）
          const articleDetailUrl = item.ID
            ? `${ROUTES.articleDetail}?id=${item.ID}&t=${item.t || ''}`
            : ''
          // 标题/副标题原文透传，由 CSS 2 行省略号截断
          return {
            // 二级分类名：文章接口不返回名称，按 scid 匹配二级分类列表；未配置时为空 → 标签不渲染
            tag: scidNames[item.scid] || '',
            title: item.t || '',
            desc: item.s || '',
            image: resolveArticleImage(item.p),
            // iol 为真走外链 olu；否则内链 url，两者都缺时跳文章详情
            url: item.iol ? (item.olu || articleDetailUrl) : (item.url || articleDetailUrl),
          }
        })
        .filter(item => item.image)
    },

    onTabTap (e) {
      const { key } = e.currentTarget.dataset
      if (!key || key === this.data.activeTab) return
      const list = this.cache[key] || []
      this.renderTab(list, this.data.tabs, key)
    },

    /* 查看更多 / 收起：切换展开态并重建瀑布流（增量部分复用已量过的尺寸缓存） */
    onMoreTap () {
      const expanded = !this.data.expanded
      this.setData({ expanded })
      this.buildWaterfall(expanded)
    },
  },
})
