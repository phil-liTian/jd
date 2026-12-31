import { getHomeConfig } from '../../apis/config'
import { getGiftInfoList } from '../../apis/gift'
import { getPageUrl } from '../../extraUtils/extraUtils'
import {
  hasCategoryValue,
  leafCategoryIds,
  firstCategoryPair,
  leafCategoryId,
} from '../../utilsv3/categoryValue'
import { goRoutePage } from '../../../utils/route/route.js'
import commonBehavior from '../commonBehavior'

// 标题图标
const TITLE_ICON = 'https://i1.mallcoo.cn/sp_mall/85cak692-ca6c-48e4-910f-d9dc007d103a.png'

// 每页拉取条数
const GIFT_PAGE_SIZE = 10

// 好物详情页路径（web 地址：{domain}a/gift/{mallId}/detail?gid=xxx，经路由映射到 /views/gift/detail/detail）
const buildDetailUrl = () => {
  const urls = getPageUrl([{ name: 'detail', pre: 'gift', next: 'detail' }])
  return urls.detailUrl
}

// 积分换礼列表页路径（web 地址：{domain}a/gift/{mallId}，经路由映射到 /views/gift/index/index，接收 cid 分类参数）
const buildListUrl = () => {
  const urls = getPageUrl([{ name: 'list', pre: 'gift', next: '' }])
  return urls.listUrl
}

// 千分位格式化积分（纯字符串实现，兼容所有机型；与 common.wxs toThousands 算法一致）
const formatPoints = num => {
  const n = Number(num) || 0
  if (n === 0) return '0'
  let sym = ''
  let m = n
  if (m < 0) { sym = '-'; m = 0 - m }
  let info = m.toFixed(0).toString().split('.')
  m = info[0]
  let result = ''
  while (m.length > 3) {
    result = ',' + m.slice(-3) + result
    m = m.slice(0, m.length - 3)
  }
  if (m) { result = m + result }
  info[0] = result
  return sym + info.join('.')
}

// 好物项归一化为卡片渲染数据
// img 取商品图 p；points 取积分 b；path 跳转好物详情
const normalizeGift = (item, detailUrl) => ({
  id: item.id || item.ID || '',
  name: item.n || item.Name || '',
  img: item.p || item.tn || '',
  points: formatPoints(item.b),
  path: `${detailUrl}?gid=${item.id || item.ID || ''}`,
  // 保留原始数据，供 gift-price 组件解析价格（支持纯积分/积分+现金/VIP价等）
  raw: item,
})

Component({
  behaviors: [commonBehavior],
  properties: {
    titleIcon: { type: String, value: '' },
  },
  data: {
    // 标题图标（组件内部维护，支持外部 titleIcon 覆盖）
    innerTitleIcon: TITLE_ICON,
    // 好物列表：{ id, name, img, points, path }
    goodsList: [],
    // 当前好物分类ID（配置中心 giftCategoryId），用于「更多」跳转列表页传参
    giftCategoryId: '0',
    // 组件显隐：配置中心未配置分类ID时不渲染
    showComponent: true,
  },
  lifetimes: {
    attached () {
      this._initVisibility()
    },
  },
  methods: {
    /**
     * 初始化组件显隐状态
     * 配置中心分类ID为空时，组件不渲染
     */
    _initVisibility () {
      getHomeConfig()
        .then(cfg => {
          // giftCategoryId 为多选(multiple:true)，值为数组 ["id", ...] 或历史字符串
          const hasValue = hasCategoryValue(cfg && cfg.giftCategoryId)
          this.setData({ showComponent: hasValue })
          if (!hasValue) {
            return
          }
          // 配置有效，继续加载数据
          this._loadGifts()
        })
        .catch(() => {
          this.setData({ showComponent: false })
        })
    },
    _loadGifts () {
      getHomeConfig()
        .then(cfg => {
          // giftCategoryId 多选(multiple:true)，值为数组 ["id", ...] 或历史字符串
          const raw = (cfg && cfg.giftCategoryId) || ''
          // 存储首个叶子分类ID供 onMoreTap 跳转列表页携带
          this.setData({ giftCategoryId: leafCategoryId(firstCategoryPair(raw)) || '0' })
          this._fetchGifts(raw)
        })
        .catch(() => {
          this.setData({ goodsList: [], showComponent: false })
        })
    },

    // 多选分类一次性传入 cids（List<long>，后端按全部叶子分类取数），无需多次调用合并。
    _fetchGifts (raw) {
      const detailUrl = buildDetailUrl()
      const cids = leafCategoryIds(raw)
      // 空数组不请求（表示该 tab 不展示）
      if (!cids.length) {
        this.setData({ goodsList: [] })
        return
      }
      getGiftInfoList({
        pi: 1,
        ps: GIFT_PAGE_SIZE,
        cids: cids,
        bs: '',
      })
        .then(res => (res && res.d) || [])
        .catch(() => [])
        .then(list => {
          const goodsList = list
            .map(it => normalizeGift(it, detailUrl))
            .filter(it => it.img)
          this.setData({ goodsList })
        })
    },

    onMoreTap () {
      // 跳转积分换礼列表页（/views/gift/index/index），携带当前好物分类 cid
      const listUrl = buildListUrl()
      const cid = this.data.giftCategoryId || '0'
      const url = cid && cid !== '0' ? `${listUrl}?cid=${cid}` : listUrl
      goRoutePage(url)
    },
  },
})