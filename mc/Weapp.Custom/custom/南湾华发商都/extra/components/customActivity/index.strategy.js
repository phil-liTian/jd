import { pickImage } from './index.util'
import { typeAliasMap } from './index.config'
import {
  getActivityList,
  getPromotionList,
  getTuanCategoryList,
  getGiftInfoList,
  getProductList
} from '../../apis/tab'
import { getArticleList } from '../../apis/article'
import { getPageUrl } from '../../extraUtils/extraUtils.js'

const common = require('../../../utils/common.js')

export const normalizeStrategies = {
  tuan: (base, item) => {
    const urls = getPageUrl([{ name: 'detail', pre: 'tuan', next: 'tuan/detail' }])
    return {
      ...base,
      imageUrl: item.BigImage || item.SmallImage || '',
      points: String(item.Price ?? item.points ?? ''),
      originalPrice: item.OriginalPrice || 0,
      path: `${urls.detailUrl}?id=${item.Id || item.id}`,
    }
  },

  gift: (base, item) => {
    const urls = getPageUrl([{ name: 'detail', pre: 'gift', next: 'detail' }])
    // imageUrl：与新天地V2 home 一致，使用 formatImgUrl 格式化图片
    let imageUrl = ''
    if (item.iht) {
      imageUrl = common.formatImgUrl(item.tn, 750, 375, 4)
    } else {
      imageUrl = common.formatImgUrl(item.p, 750, 375, 4)
    }
    // price/points：与新天地V2 home 一致，拼接积分+金额
    const jifenUnit = getApp().globalData.jifen || '积分'
    let price = `${item.b}${jifenUnit}`
    if (item.PayType === 1) {
      price += `+${item.PayMoney}元`
    }
    // IsBegin：与新天地V2 home 一致，根据时间判断是否"即将开始"
    let IsBegin = false
    const NowDate = new Date()
    const OnlineDate = item.OnlineTime ? Date.parse(item.OnlineTime.replace(/\-/g, '/')) : 0
    const ExchangeStartDate = item.ExchangeStartTime
      ? (typeof item.ExchangeStartTime === 'string' ? Date.parse(item.ExchangeStartTime.replace(/\-/g, '/')) : item.ExchangeStartTime)
      : 0
    if (OnlineDate > NowDate || ExchangeStartDate > NowDate) {
      IsBegin = true
    }
    return {
      ...base,
      title: item.n,
      imageUrl,
      points: price,
      stock: item.sc || item.Stock || 0,
      IsBegin,
      path: `${urls.detailUrl}?gid=${item.ID || item.id}`,
    }
  },

  promotion: (base, item) => {
    // imageUrl：与新天地V2 home 一致，PhotoSmall 空值时用默认图兜底，否则 formatImgUrl 格式化
    let imageUrl = ''
    if (common.isNullOrEmpty(item.PhotoSmall)) {
      imageUrl = 'https://i1.mallcoo.cn/sp_mall/8bcc0df8-a2aa-466f-821e-f96702fcc0fd.png'
    } else {
      imageUrl = common.formatImgUrl(item.PhotoSmall, 180, 180, 1, 100, '_raw')
    }
    // captiontime：与新天地V2 home 一致，使用 dateFormat 格式化
    const captiontime = `${common.dateFormat(item.StartTime, 'yyyy.MM.dd')}-${common.dateFormat(item.EndTime, 'yyyy.MM.dd')}`
    const jifenUnit = getApp().globalData.jifen || '积分'
    const bonus = item.PayBonus || item.payBonus
    const amount = item.PayAmount || item.payAmount
    let points = ''
    if (bonus && amount) points = `${bonus}${jifenUnit}+${amount}元`
    else if (bonus) points = `${bonus}${jifenUnit}`
    else if (amount) points = `${amount}元`
    let path = ''
    if (item.olu && item.iol) {
      path = item.olu
    } else {
      const urls = getPageUrl([{ name: 'detail', pre: 'hui', next: 'promotion/detail' }])
      path = `${urls.detailUrl}?id=${item.ID || item.id}`
    }
    return {
      ...base,
      imageUrl,
      dateRange: captiontime,
      points,
      SubTitle: item.SubTitle || '',
      path,
    }
  },

  activity: (base, item) => {
    let path = ''
    if (item.olu && item.iol) {
      path = item.olu
    } else {
      // 与 initPageData.js 保持一致：根据 Version 区分 V2/V1 路由
      const version = item.Version
      const app = getApp()
      if (version === 2) {
        path = `${app.globalData.domain}a/hui/${app.globalData.mallId}/activity/detailV2?id=${item.ID || item.id}`
      } else {
        path = `${app.globalData.domain}a/hui/${app.globalData.mallId}/activity/detail?id=${item.ID || item.id}`
      }
    }
    return {
      ...normalizeStrategies.promotion(base, item),
      CategoryName: item.CategoryName || '',
      path,
    }
  },

  product: (base, item) => {
    const rawPhoto = item.PhotoDefault || ''
    const imageUrl = rawPhoto.replace(/\/\/i1(-t)?\.mallcoo\.cn\/(mc|sp_mall)/, '$2')
    const urls = getPageUrl([{ name: 'detail', pre: 'shopping', next: 'product/detail' }])
    return {
      ...base,
      imageUrl,
      price: item.Price || 0,
      marketPrice: item.MarketPrice || 0,
      path: `${urls.detailUrl}?id=${item.ID || item.id}`,
    }
  },

  article: (base, item) => {
    // imageUrl：与 initPageData.js 一致，拼接 CDN 动态图片域名 + 路径格式化
    const app = getApp()
    let imageUrl = ''
    if (item.p) {
      imageUrl = app.globalData.domain_dynamicImagePath + item.p.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
    }
    // url/path：与 initPageData.js 一致，iol 外链用 olu，否则拼接 article detail 路径
    let path = ''
    if (item.iol && item.olu) {
      path = item.olu
    } else {
      path = `${app.globalData.domain}a/content/${app.globalData.mallId}/article/detail?id=${item.ID || item.id}&t=${item.t || ''}`
    }
    return {
      ...base,
      title: item.t || base.title,
      imageUrl,
      subtitle: item.s || '',
      author: item.a || '',
      readCount: item.rc || 0,
      likeCount: item.lc || 0,
      isOutLink: item.iol || false,
      isSndb: item.isndb || false,
      videoType: item.vt || 0,
      path,
    }
  },

  default: (base, item) => ({
    ...base,
    imageUrl: pickImage(item),
  }),
}

export function normalizeItem (sourceType, item) {
  if (!item || typeof item !== 'object') return null
  const base = {
    id: item.id || item.ID || item.Id || '',
    title: item.title || item.Title || item.Name || item.Content || '',
    path: item.path || '',
    raw: item,
  }
  const mappedType = typeAliasMap[sourceType] || sourceType
  const strategy = normalizeStrategies[mappedType] || normalizeStrategies.default
  return strategy(base, item)
}

export function normalizeList (sourceType, list) {
  if (!Array.isArray(list)) return []
  return list.map(it => normalizeItem(sourceType, it)).filter(Boolean)
}

export const fetchStrategies = {
  tuan: (page, ps, cid) => {
    console.log('%c ===>', 'font-size:20px;color:#5c5c;', '[customActivity] 调用团购接口, cid:', cid)
    return getTuanCategoryList({
      Count: ps,
      PageIndex: page - 1,
      QueryCategory: false,
      QueryListType: false,
      cid: cid || 0,
    }).then(res => (res && res.d && res.d.Tuans) || [])
  },

  promotion: (page, ps, cid) => {
    console.log('%c ===>', 'font-size:20px;color:#5c5c;', '[customActivity] 调用优惠接口, cid:', cid)
    return getPromotionList({
      Type: 2,
      pageIndex: page,
      pageSize: ps,
      dataType: 0,
      orderField: 6,
      shopID: null,
      CategoryID: cid || -1,
      timeType: 0,
    }).then(res => (res && res.d && res.d.PromotionModelList) || [])
  },

  activity: (page, ps, cid) => {
    console.log('%c ===>', 'font-size:20px;color:#5c5c;', '[customActivity] 调用活动接口, cid:', cid)
    return getActivityList({
      Type: 1,
      shopID: null,
      CategoryID: cid || -1,
      pageIndex: page,
      pageSize: ps,
      orderField: 6,
      timeType: 0,
      dataType: 0,
    }).then(res => (res && res.d && res.d.PromotionModelList) || [])
  },

  gift: (page, ps, cid) => {
    console.log('%c ===>', 'font-size:20px;color:#5c5c;', '[customActivity] 调用积分换礼接口, cid:', cid)
    return getGiftInfoList({ pi: page, ps, cid: cid || 0, bs: '' }).then(res => (res && res.d) || [])
  },

  product: (page, ps, cid) => {
    console.log('%c ===>', 'font-size:20px;color:#5c5c;', '[customActivity] 调用电商商品接口, cid:', cid)
    return getProductList({
      categoryId: cid || -1,
      typeId: 1,
      pi: page,
      ps,
      pNameLike: '',
    }).then(res => (res && res.d && res.d.ProducList) || [])
  },

  article: (page, ps, cid) => {
    console.log('%c ===>', 'font-size:20px;color:#5c5c;', '[customActivity] 调用文章接口, cid:', cid)
    const parts = cid ? cid.split('|') : []
    const c = parts[0]
    const scid = parts[1]
    return getArticleList({ pi: page, ps, scid, cid: c }).then(res => (res && res.d && res.d.l) || [])
  },
}

export function fetchBySourceType (sourceType, page, ps, cid) {
  const mappedType = typeAliasMap[sourceType] || sourceType
  const strategy = fetchStrategies[mappedType]
  if (strategy) {
    return strategy(page, ps, cid)
  }
  console.warn('[customActivity] 未知 sourceType:', sourceType)
  return Promise.resolve([])
}
