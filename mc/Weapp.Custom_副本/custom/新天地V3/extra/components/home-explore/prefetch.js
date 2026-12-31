// home-explore 各 tab 的数据预取（memoized），独立于组件文件存放。
// 微信小程序中「被 usingComponents 引用的组件 .js」不能 export（会导致
// "Component is not found"），故将预取函数与缓存抽到此普通模块文件，
// 供子组件 import。
import { getHomeConfig } from '../../apis/config'
import { getXtdActList } from '../../apis/activity'
import { getShopExtraFieldList } from '../../apis/shop'
import { getCategoryList } from '../../apis/service'
import {
  hasCategoryValue,
  firstCategoryPair,
  leafCategoryId,
  collectCategoryIds
} from '../../utilsv3/categoryValue'

// 活动展示上限（同时为请求 PageSize）：首页探索仅展示 6 个活动，点击「查看更多」跳活动列表页
const ACTIVITY_PAGE_SIZE = 6
// 美食/品牌展示上限
const SHOP_PAGE_SIZE = 12

// 业态 -> 配置中心字段名
const ACTIVITY_KEY_MAP = {
  life: 'activityCategoryIdLife',
  office: 'activityCategoryIdOffice',
  social: 'activityCategoryIdSocial',
}

// 归一化 GetXtdActList 响应：res.d 为数组则返回，否则空数组；请求失败兜底空数组
const toActList = req =>
  req.then(
    res => (Array.isArray(res && res.d) ? res.d : []),
    () => []
  )

/**
 * 从配置中解析首个叶子分类ID（单参列表接口用）。
 * @param {*} cfg getHomeConfig 返回的配置对象
 * @param {string} tabType social / office / life
 * @returns {string} 叶子分类ID，无有效配置返回 '-1'
 */
export function resolveActivityCid (cfg, tabType) {
  if (!cfg) return '-1'
  const raw = cfg[ACTIVITY_KEY_MAP[tabType]] || cfg.activityCategoryId || ''
  return hasCategoryValue(raw)
    ? leafCategoryId(firstCategoryPair(raw)) || '-1'
    : '-1'
}

// 按业态缓存的活动数据预取 promise（memoized）
const _activityCache = {}

/**
 * 预取活动数据（按业态缓存）。
 * @param {string} tabType social / office / life
 * @returns {Promise<{ list: Array, activityCid: string }>}
 */
export function prefetchActivity (tabType) {
  if (_activityCache[tabType]) return _activityCache[tabType]
  _activityCache[tabType] = getHomeConfig()
    .then(cfg => {
      if (!cfg) {
        console.warn('[explore-activity] 配置为空，使用空数据')
        return { list: [], activityCid: '-1' }
      }

      const activityCid = resolveActivityCid(cfg, tabType)

      // social 业态：活动 = 全量 − office − life
      // 用 office+life 的活动分类作 ExcludeCategoryIDList/ExcludeSubCategoryIDList 排除，
      // 不传 CategoryID*/CategoryIDList。
      if (tabType === 'social') {
        const officeRaw = cfg[ACTIVITY_KEY_MAP.office] || ''
        const lifeRaw = cfg[ACTIVITY_KEY_MAP.life] || ''
        const { categoryIds, subCategoryIds } = collectCategoryIds(
          officeRaw,
          lifeRaw
        )
        return getXtdActList({
          Sort: 6,
          ActLabel: null,
          ActSelLabel: null,
          ExcludeCategoryIDList: categoryIds.length ? categoryIds : null,
          ExcludeSubCategoryIDList: subCategoryIds.length
            ? subCategoryIds
            : null,
          StartTime: null,
          EndTime: null,
          PageIndex: 1,
          PageSize: ACTIVITY_PAGE_SIZE,
        }).then(res => ({
          // social 业态单请求已由 PageSize 控制条数，slice 仅作上限兜底
          list: (Array.isArray(res && res.d) ? res.d : []).slice(0, ACTIVITY_PAGE_SIZE),
          activityCid,
        }))
      }

      // office/life 业态（住宅/办公 BU）：优先展示本 BU 内容 + 全量剩余默认排序
      // - buList：按当前 BU 分类「包含式」取数（CategoryIDList/SubCategoryIDList 命中任一），
      //   多选分类一次性以 cid 集合传入，不拆开调用
      // - restList：用「排除式」取「全量剩余」——反选 office+life 两个已加载 BU 的分类合集
      //   （与 social 业态「全量 − office − life」口径一致），即既非办公也非住宅的社交活动，
      //   与 buList 天然互斥、无需前端去重；同时避免与另一 BU 专属内容重复
      // - 最终 = buList 在前 + restList 在后（全量剩余按 Sort=6 排序）
      // 注：getXtdActList 未开 isSavePromise，两路并发互不缓存冲突；任一失败按空数组兜底。
      const raw = cfg[ACTIVITY_KEY_MAP[tabType]] || cfg.activityCategoryId || ''
      const hasBu = hasCategoryValue(raw)
      const { categoryIds, subCategoryIds } = collectCategoryIds(raw)

      // 排除列表 = office + life 两个 BU 的分类合集（已加载的 BU 分类）
      const officeRaw = cfg[ACTIVITY_KEY_MAP.office] || ''
      const lifeRaw = cfg[ACTIVITY_KEY_MAP.life] || ''
      const excl = collectCategoryIds(officeRaw, lifeRaw)
      const exclCidList = excl.categoryIds.length ? excl.categoryIds : null
      const exclScidList = excl.subCategoryIds.length ? excl.subCategoryIds : null

      const baseParams = {
        Sort: 6,
        ActLabel: null,
        ActSelLabel: null,
        StartTime: null,
        EndTime: null,
        PageIndex: 1,
        PageSize: ACTIVITY_PAGE_SIZE,
      }

      // 1) 本 BU 内容（包含式，多选 cid 集合一次性传 CategoryIDList；无配置时为空）
      const buParams = {
        ...baseParams,
        CategoryIDList: categoryIds.length ? categoryIds : null,
        SubCategoryIDList: subCategoryIds.length ? subCategoryIds : null,
      }
      const buPromise = hasBu
        ? toActList(getXtdActList(buParams))
        : Promise.resolve([])

      // 2) 全量剩余（排除式，反选 office+life 两个已加载 BU 的分类合集）
      const restParams = {
        ...baseParams,
        ExcludeCategoryIDList: exclCidList,
        ExcludeSubCategoryIDList: exclScidList,
      }
      const restPromise = toActList(getXtdActList(restParams))

      return Promise.all([buPromise, restPromise]).then(([buList, restList]) => ({
        // bu 优先占位 + rest 填充剩余，截断到展示上限
        list: buList.concat(restList).slice(0, ACTIVITY_PAGE_SIZE),
        activityCid,
      }))
    })
    .catch(err => {
      console.warn('[explore-activity] 预取失败', err)
      return { list: [], activityCid: '-1' }
    })
  return _activityCache[tabType]
}

// 按 type(food/brand) 缓存的店铺数据预取 promise（memoized）
const _shopCache = {}

/**
 * 预取美食/品牌店铺数据（按 type 缓存）。
 * 两者共用同一接口（同 shopType=2），通过 shopTypeNot 区分：
 *   - food  -> shopTypeNot=false  返回项属于「美食」集合
 *   - brand -> shopTypeNot=true 返回项属于「品牌」集合
 * @param {string} type food / brand
 * @returns {Promise<Array>}
 */
export function prefetchShop (type) {
  if (_shopCache[type]) return _shopCache[type]
  const isFood = type === 'food'
  _shopCache[type] = getShopExtraFieldList({
    shopType: 2,
    shopTypeNot: !isFood,
    pageIndex: 1,
    pageSize: SHOP_PAGE_SIZE,
  })
    .then(list => list || [])
    .catch(err => {
      console.warn('[explore-food] 预取失败', err)
      return []
    })
  return _shopCache[type]
}

// 单例缓存的服务列表预取 promise（memoized）
let _serviceCache = null

/**
 * 预取服务分类列表并拆分为 hero 首卡 + 小卡扁平数组（单例缓存）。
 * 新接口 Xtd3Service/GetCategoryList 返回分类列表，每个分类带 items 服务项。
 * 首页探索卡片展示分类层级：分类的 image/topImage/categoryName 映射为卡片数据。
 *
 * 不再在 JS 里按固定列数切二维 grid——小卡固定 308rpx 宽、一行 2 个，由 WXML flex 自动换行，
 * 卡片数量任意时都能自适应填满行宽。
 * 首卡依赖 topImage 大图：首个分类未配置 topImage 时不显示首卡，全部按小卡展示。
 * @returns {Promise<{ hero: object|null, list: Array }>}
 */
export function prefetchService () {
  if (_serviceCache) return _serviceCache
  _serviceCache = getCategoryList()
    .then(res => {
      const list = (res && res.d && res.d.data) || []
      if (!list.length) return { hero: null, list: [] }

      const flatList = list.map(item => ({
        id: item.id,
        // 映射到 explore-service 组件使用的字段名
        serviceName: item.categoryName || '',
        image: item.image || '',
        // 首卡（hero）专用大图
        topImage: item.topImage || '',
      }))

      // 首卡独占一行（大卡），其余为小卡扁平数组，由 WXML flex 自动排列
      // 首卡必须配置 topImage 大图，否则不显示首卡，所有分类统一按小卡展示
      const first = flatList[0] || null
      const hero = first && first.topImage ? first : null
      return {
        hero,
        list: hero ? flatList.slice(1) : flatList,
      }
    })
    .catch(err => {
      console.warn('[explore-service] 预取失败', err)
      return { hero: null, list: [] }
    })
  return _serviceCache
}

/**
 * 清除全部预取缓存（活动/店铺/服务）。
 * 下拉刷新时由 home-explore.refresh() 调用，使后续 _loadData 重新发请求取最新数据。
 */
export function clearAllCache () {
  for (var k in _activityCache) delete _activityCache[k]
  for (var k in _shopCache) delete _shopCache[k]
  _serviceCache = null
}
