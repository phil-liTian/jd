import { getHomeConfig } from '../../apis/config'
import { getGiftInfoList } from '../../apis/gift'
import { getXtdActList } from '../../apis/activity'
import {
  hasCategoryValue,
  firstCategoryPair,
  leafCategoryId,
  leafCategoryIds,
  collectCategoryIds,
  leafCategoryIdsFromMany
} from '../../utilsv3/categoryValue'
import { goRoutePage } from '../../../utils/route/route.js'
import commonBehavior from '../commonBehavior'

// 每页拉取条数
const PAGE_SIZE = 10

Component({
  behaviors: [commonBehavior],
  properties: {
    tabType: {
      type: String,
      value: 'office',
      observer (val) {
        this.updateTitle(val)
        // 仅在组件已 attached 后 tabType 变化才重新拉数；
        // 初始化阶段 observer 先于 attached 触发，由 attached 统一拉一次，避免重复请求
        if (this._initDone && val) this._loadData()
      },
    },
  },
  data: {
    // 标题 icon
    titleIcon:
      'https://i1.mallcoo.cn/sp_mall/85c3k544-20f7-4e82-a5a3-30afc1df493d.png',
    // 标题文案（根据业态动态切换）
    titleCn: '会员专区',
    titleEn: 'One Club',
    activeTab: 'points',
    // activeIndex：当前选中tab在tabs数组中的索引，供CSS class使用
    activeIndex: 0,
    // 原始 tabs 定义（包含全部可能的 tab）
    allTabs: [
      { text: '积分兑换', type: 'points', configKey: 'gift' },
      { text: '会员领券', type: 'coupon', configKey: 'promo' },
      { text: '绿心社区', type: 'activity', configKey: 'greenheart' },
    ],
    // 实际渲染的 tabs（根据配置过滤后）
    tabs: [
      { text: '积分兑换', type: 'points' },
      { text: '会员领券', type: 'coupon' },
      { text: '绿心社区', type: 'activity' },
    ],
    // 积分兑换商品列表（由接口动态填充）
    pointsList: [],
    // 会员领券优惠券列表（由接口动态填充）
    couponList: [],
    // 绿心活动列表（由接口动态填充）
    activityList: [
      {
        image:
          'https://i1.mallcoo.cn/sp_mall/82ed7ca3-f6b5-4669-8f91-272c73f4f097_688x248_null_1_100.jpg',
      },
    ],
    // tab 背景图预加载源（与 SCSS active-0/1/2 的 background-image 保持一致）
    tabBgSrcs: [
      'https://i1.mallcoo.cn/sp_mall/88dcl228-5749-4630-bcb4-74ec10f839b8.png',
      'https://i1.mallcoo.cn/sp_mall/8fd9lce6-133c-4590-83af-ba1d832053fb.png',
      'https://i1.mallcoo.cn/sp_mall/85d0l465-82a6-4115-aa1c-dc4ed6968c75.png',
    ],
    // 积分兑换分类ID（由配置中心动态填充，供 onMoreTap 跳转使用）
    giftCid: '0',
    // 会员领券分类ID（由配置中心动态填充，供 onMoreTap 跳转使用）
    promoCategoryId: '-1',
  },
  lifetimes: {
    attached () {
      this._initDone = true
      this.updateTitle(this.data.tabType)
      this._loadData()
    },
  },
  methods: {
    // 根据业态更新标题文案与 icon：社交=会员专区，办公=专属权益
    updateTitle (tabType) {
      const titleMap = {
        social: {
          titleCn: '会员专区',
          titleEn: 'One Club',
          titleIcon:
            'https://i1.mallcoo.cn/sp_mall/84c1k86a-396d-4f88-ab60-51a6444d2134.png',
        },
        office: {
          titleCn: '专属权益',
          titleEn: 'Exclusive Benefits',
          titleIcon:
            'https://i1.mallcoo.cn/sp_mall/89c1k81f-e6e4-457f-8a1c-35e3f577e7b9.png',
        },
        life: {
          titleCn: '专属权益',
          titleEn: 'Exclusive Benefits',
          titleIcon:
            'https://i1.mallcoo.cn/sp_mall/89c1k81f-e6e4-457f-8a1c-35e3f577e7b9.png',
        },
      }
      const title = titleMap[tabType] || titleMap.life
      this.setData(title)
    },

    // 从配置中心读取对应业态的分类ID，调用接口获取真实数据
    _loadData () {
      getHomeConfig()
        .then(cfg => {
          const tabType = this.data.tabType
          if (!cfg) {
            return
          }

          // 根据业态读取积分兑换分类ID（多选 multiple:true，值为数组 ["id", ...] 或历史字符串）
          const giftKeyMap = {
            life: 'giftCategoryIdForZoneLife',
            office: 'giftCategoryIdForZoneOffice',
            social: 'giftCategoryIdForZoneSocial',
          }
          const giftRaw =
            cfg[giftKeyMap[tabType]] || cfg.giftCategoryIdForZone || ''

          // 根据业态读取会员领券分类ID（多选 multiple:true，值为数组 ["父|子", ...] 或历史字符串）
          const promoKeyMap = {
            life: 'promotionCategoryIdLife',
            office: 'promotionCategoryIdOffice',
            social: 'promotionCategoryIdSocial',
          }
          const promoRaw =
            cfg[promoKeyMap[tabType]] || cfg.promotionCategoryId || ''

          // 存储首个叶子分类ID供 onMoreTap 跳转列表页携带（单参列表接口取叶子分类）
          const giftCid = leafCategoryId(firstCategoryPair(giftRaw)) || '0'
          const promoCategoryId =
            leafCategoryId(firstCategoryPair(promoRaw)) || '-1'
          this.setData({ giftCid, promoCategoryId })

          // 根据配置更新 tab 显隐
          this._updateTabsVisibilityByConfig(cfg, tabType, {
            giftRaw,
            promoRaw,
          })

          // 取数：social 业态为「全量 − office − life」（排除 office+life 分类，不依赖自身配置）；
          // office/life 业态为「按自身配置包含取数」（配置为空则不请求）。
          if (tabType === 'social') {
            this._fetchGiftsByExclusion(
              cfg[giftKeyMap.office] || '',
              cfg[giftKeyMap.life] || ''
            )
            this._fetchCouponsByExclusion(
              cfg[promoKeyMap.office] || '',
              cfg[promoKeyMap.life] || ''
            )
          } else {
            if (hasCategoryValue(giftRaw)) {
              this._fetchGifts(giftRaw)
            }
            if (hasCategoryValue(promoRaw)) {
              this._fetchCoupons(promoRaw)
            }
          }
        })
        .catch(() => {})
    },

    /**
     * 根据配置更新 tabs 显隐
     * 积分兑换、会员领券：配置为空时隐藏对应 tab
     * 绿心社区：由 showGreenHeart 配置控制（默认显示）
     */
    _updateTabsVisibilityByConfig (cfg, tabType, { giftRaw, promoRaw }) {
      const { allTabs } = this.data

      // social 业态为「全量 − 排除」，不依赖自身配置即有数据，gift/promo tab 始终展示
      const isSocial = tabType === 'social'
      // 判断配置是否有效（按归一后的数组判断，兼容字符串/数组两种值形态）
      const hasGiftConfig = isSocial || hasCategoryValue(giftRaw)
      const hasPromoConfig = isSocial || hasCategoryValue(promoRaw)
      // 绿心社区：按业态读取对应 showGreenHeart 开关，"false" 时隐藏，其余均显示
      const greenHeartKeyMap = {
        life: 'showGreenHeartLife',
        office: 'showGreenHeartOffice',
        social: 'showGreenHeartSocial',
      }
      const greenHeartVal = cfg[greenHeartKeyMap[tabType]]
      const showGreenHeart =
        greenHeartVal !== 'false' && greenHeartVal !== false

      // 过滤 tabs：仅保留有配置或无配置项的 tab
      const tabs = allTabs
        .filter(tab => {
          if (tab.configKey === 'gift') return hasGiftConfig
          if (tab.configKey === 'promo') return hasPromoConfig
          if (tab.configKey === 'greenheart') return showGreenHeart
          return true
        })
        .map(tab => ({ text: tab.text, type: tab.type }))

      // 如果过滤后当前选中tab不在列表中，重置为第一个
      const currentActiveTab = this.data.activeTab
      const newActiveTab = tabs.some(t => t.type === currentActiveTab)
        ? currentActiveTab
        : tabs[0].type
      const activeIndex = tabs.findIndex(t => t.type === newActiveTab)

      this.setData({ tabs, activeTab: newActiveTab, activeIndex })
    },

    // 拉取积分兑换商品列表（office/life 业态，包含式）
    // 多选分类一次性传入 cids（List<long>，后端按全部叶子分类取数），无需多次调用合并。
    _fetchGifts (raw) {
      const mallId = getApp().globalData.mallId
      const cids = leafCategoryIds(raw)
      // 空数组不请求（表示该 tab 不展示）
      if (!cids.length) {
        this.setData({ pointsList: [] })
        return
      }
      getGiftInfoList({
        pi: 1,
        ps: PAGE_SIZE,
        cids: cids,
        bs: '',
      })
        .then(res => (res && res.d) || [])
        .catch(() => [])
        .then(list => this._applyGifts(list, mallId))
    },

    // social 业态：积分换礼 = 全量 − office − life
    // gift 接口 ecids 传入 office+life 的叶子分类作排除；ecids 为空表示无排除（全量）。
    _fetchGiftsByExclusion (officeRaw, lifeRaw) {
      const mallId = getApp().globalData.mallId
      const ecids = leafCategoryIdsFromMany(officeRaw, lifeRaw)
      getGiftInfoList({
        pi: 1,
        ps: PAGE_SIZE,
        ...(ecids.length ? { ecids: ecids } : { cid: 0 }),
        bs: '',
      })
        .then(res => (res && res.d) || [])
        .catch(() => [])
        .then(list => this._applyGifts(list, mallId))
    },

    // 将商品列表归一化为 points-item 子组件所需字段后写入 data
    _applyGifts (list, mallId) {
      const normalized = (Array.isArray(list) ? list : []).map(item => ({
        ...item,
        id: item.id || '',
        image: item.tn || item.p || '',
        title: item.n || '',
        points: item.b || 0,
        path: `a/gift/${mallId}/detail?gid=${item.id || ''}`,
      }))
      this.setData({ pointsList: normalized })
    },

    // 拉取会员领券优惠券列表（office/life 业态，包含式，原始数据直接传 coupon-item）
    // 星天地活动列表查询接口（Activity/GetXtdActList）UsedForType=2 查优惠：
    // 多选分类一次性以 cid 集合作 CategoryIDList、scid 集合作 SubCategoryIDList（命中任一）。
    // 数据不足 PAGE_SIZE 时，再拉一次不传分类ID的全量数据补充（去重后截断）。
    _fetchCoupons (raw) {
      const { categoryIds, subCategoryIds } = collectCategoryIds(raw)
      if (!categoryIds.length && !subCategoryIds.length) {
        this.setData({ couponList: [] })
        return
      }
      getXtdActList({
        UsedForType: 2,
        Sort: 6,
        ActLabel: null,
        ActSelLabel: null,
        CategoryIDList: categoryIds.length ? categoryIds : null,
        SubCategoryIDList: subCategoryIds.length ? subCategoryIds : null,
        StartTime: null,
        EndTime: null,
        PageIndex: 1,
        PageSize: PAGE_SIZE,
      })
        .then(res => (res && res.d) || [])
        .catch(() => [])
        .then(list => {
          const arr = Array.isArray(list) ? list : []
          if (arr.length < PAGE_SIZE) {
            this._fetchCouponsSupplement(arr)
          } else {
            this.setData({ couponList: arr })
          }
        })
    },

    // 不传分类ID补充取数：与已有列表按 ID 去重后合并，截断到 PAGE_SIZE
    _fetchCouponsSupplement (existing) {
      getXtdActList({
        UsedForType: 2,
        Sort: 6,
        ActLabel: null,
        ActSelLabel: null,
        StartTime: null,
        EndTime: null,
        PageIndex: 1,
        PageSize: PAGE_SIZE,
      })
        .then(res => (res && res.d) || [])
        .catch(() => [])
        .then(list => {
          const supplement = Array.isArray(list) ? list : []
          const idSet = {}
          for (let i = 0; i < existing.length; i++) {
            const id = existing[i].ID || existing[i].Id || existing[i].id
            if (id != null) idSet[id] = true
          }
          const merged = existing.slice()
          for (let i = 0; i < supplement.length; i++) {
            if (merged.length >= PAGE_SIZE) break
            const id = supplement[i].ID || supplement[i].Id || supplement[i].id
            if (id != null && idSet[id]) continue
            if (id != null) idSet[id] = true
            merged.push(supplement[i])
          }
          this.setData({ couponList: merged })
        })
    },

    // social 业态：会员领券 = 全量 − office − life
    // GetXtdActList(UsedForType=2) 用 ExcludeCategoryIDList/ExcludeSubCategoryIDList
    // 排除 office+life 分类，不传 CategoryID*/CategoryIDList。
    _fetchCouponsByExclusion (officeRaw, lifeRaw) {
      const { categoryIds, subCategoryIds } = collectCategoryIds(
        officeRaw,
        lifeRaw
      )
      getXtdActList({
        UsedForType: 2,
        Sort: 6,
        ActLabel: null,
        ActSelLabel: null,
        ExcludeCategoryIDList: categoryIds.length ? categoryIds : null,
        ExcludeSubCategoryIDList: subCategoryIds.length ? subCategoryIds : null,
        StartTime: null,
        EndTime: null,
        PageIndex: 1,
        PageSize: PAGE_SIZE,
      })
        .then(res => (res && res.d) || [])
        .catch(() => [])
        .then(list => {
          this.setData({ couponList: Array.isArray(list) ? list : [] })
        })
    },

    // 点击"查看更多"，根据当前激活的tab跳转到对应列表页
    // 积分兑换/会员领券均携带业态标识 bt，列表页据此先取本业态数据、再排除本业态取余下（两段式分页）
    onMoreTap () {
      const { activeTab, tabType } = this.data
      const mallId = getApp().globalData.mallId

      // 积分兑换 → 积分换礼列表页
      if (activeTab === 'points') {
        goRoutePage(`a/gift/${mallId}?bt=${tabType}`)
        return
      }

      // 会员领券 → 优惠券列表页，携带业态标识选中对应 tab
      if (activeTab === 'coupon') {
        goRoutePage(`a/hui/${mallId}/promotion/list?t=2&bt=${tabType}`)
        return
      }

      // 绿心活动 → 绿心首页
      if (activeTab === 'activity') {
        const app = getApp()
        const url = `${app.globalData.domain}a/custom/${app.globalData.mallId}/greenEnergy/index`
        goRoutePage(url, 'navigateTo')
        return
      }

      this.triggerEvent('moretap')
    },
    onActivityTap () {
      const app = getApp()
      const url = `${app.globalData.domain}a/custom/${app.globalData.mallId}/greenEnergy/index`
      goRoutePage(url, 'navigateTo')
    },
    onItemTap (e) {
      // 子组件已自行处理跳转，此处仅做事件透传
      const { path } = e.currentTarget.dataset
      if (path) {
        this.triggerEvent('itemtap', { path })
      }
    },
    onTabTap (e) {
      const { index, type } = e.currentTarget.dataset
      this.setData({ activeTab: type, activeIndex: Number(index) })
      this.triggerEvent('entrytap', { type })
    },
  },
})
