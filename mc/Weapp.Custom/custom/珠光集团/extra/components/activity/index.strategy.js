import { pickImage, formatDateRange } from './index.util'
import {  typeAliasMap } from './index.config'
import { getTuanCategoryList } from '../../apis/tuan'
import { getPromotionList } from '../../apis/promotion'
import { getActivityList } from '../../apis/activity'
import { getGiftInfoList } from '../../apis/gift'
import { getCommunityContentList } from '../../apis/sns/content'
import { getArticleList } from '../../apis/article'
import { getPageUrl } from '../../extraUtils/extraUtils.js'

/**
 * 数据归一化策略模式
 * 将不同 API 返回字段映射为 wxml 渲染所需字段
 */
export const normalizeStrategies = {
  tuan: (base, item) => {
    const urls = getPageUrl([
      { name: 'detail', pre: 'tuan', next: 'tuan/detail' },
    ])
    return {
      ...base,
      imageUrl: item.BigImage || item.SmallImage || '',
      points: String(item.Price ?? item.points ?? ''),
      originalPrice: item.OriginalPrice || 0,
      stock: item.Stock || 0,
      totalSaled: item.TotalSaled || 0,
      canRefund: item.CanRefund || false,
      path: `${urls.detailUrl}?id=${item.Id || item.id}`,
    }
  },

  gift: (base, item) => {
    const urls = getPageUrl([
      { name: 'detail', pre: 'gift', next: 'detail' },
    ])
    return {
      ...base,
      imageUrl: pickImage(item) || item.p || '',
      points: String(item.b || item.points || item.Score || item.Price || ''),
      stock: item.sc ?? item.stock ?? 0,
      exchangedCount: item.ec ?? 0,
      isHot: item.iht ?? false,
      path: `${urls.detailUrl}?gid=${item.ID || item.id}`,
    }
  },

  promotion: (base, item) => {
    const bonus = item.PayBonus || item.payBonus
    const amount = item.PayAmount || item.payAmount
    const jifenUnit = getApp().globalData.jifen || '积分'
    let points = ''
    if (bonus && amount) {
      points = `${bonus}${jifenUnit}+${amount}元`
    } else if (bonus) {
      points = `${bonus}${jifenUnit}`
    } else if (amount) {
      points = `${amount}元`
    }
    let path = ''
    if (item.olu && item.iol) {
      path = item.olu
    } else {
      const urls = getPageUrl([
        { name: 'detail', pre: 'hui', next: 'promotion/detail' },
      ])
      path = `${urls.detailUrl}?id=${item.ID || item.id}`
    }
    return {
      ...base,
      imageUrl: item.Photo || item.PhotoSmall || item.HeadImage || item.MainPic || pickImage(item) || '',
      dateRange: formatDateRange(item),
      points,
      jifenUnit,
      status: item.Status,
      version: item.Version,
      path,
    }
  },

  activity: (base, item) => {
    let path = ''
    if (item.olu && item.iol) {
      path = item.olu
    } else {
      const urls = getPageUrl([
        { name: 'detail', pre: 'hui', next: 'activity/detailV2' },
      ])
      path = `${urls.detailUrl}?id=${item.ID || item.id}`
    }
    return {
      ...normalizeStrategies.promotion(base, item),
      path,
    }
  },

  sns: (base, item) => {
    const urls = getPageUrl([
      { name: 'detail', pre: 'custom', next: 'topic/aha' },
    ])
    return {
      ...base,
      imageUrl: item.OriginalPhoto || pickImage(item) || '',
      avatarUrl: item.UserAvatar || item.avatarUrl || item.AvatarUrl || '',
      nickname: item.NickName || item.nickname || item.UserName || '',
      likeCount: item.LikeCount || 0,
      content: item.Content || '',
      circleName: item.CircleName || '',
      isLiked: item.IsLike || false,
      shopName: item.ShopName || '',
      path: `${urls.detailUrl}?ID=${item.ID || item.id}`,
    }
  },

  article: (base, item) => {
    let path = ''
    if (item.olu && item.iol) {
      // 外部链接
      path = item.olu
    } else {
      // 内部文章详情
      const urls = getPageUrl([
        { name: 'detail', pre: 'content', next: 'article/detail' },
      ])
      path = `${urls.detailUrl}?id=${item.ID || item.id}`
    }
    return {
      ...base,
      title: item.t || base.title,
      imageUrl: item.p || item.ps || item.pm || pickImage(item) || '',
      avatarUrl: '',
      nickname: item.an || '',
      likeCount: item.rc || 0,
      content: item.sm || item.ba || '',
      path,
    }
  },

  default: (base, item) => ({
    ...base,
    imageUrl: pickImage(item),
  }),
}

/**
 * 归一化单个数据项
 */
export function normalizeItem (sourceType, item) {
  if (!item || typeof item !== 'object') return null
  const base = {
    id: item.id || item.ID || item.Id || '',
    title: item.title || item.Title || item.Name || item.Content || '',
    path: item.path || '',
    raw: item,
  }
  const strategy = normalizeStrategies[sourceType] || normalizeStrategies.default
  return strategy(base, item)
}

/**
 * 归一化数据列表
 */
export function normalizeList (sourceType, list) {
  if (!Array.isArray(list)) return []
  return list.map(it => normalizeItem(sourceType, it)).filter(Boolean)
}

/**
 * 取数策略模式
 */
export const fetchStrategies = {
  tuan: (page, ps, cid) => {
    console.log('[activity] 调用团购接口, cid:', cid)
    return getTuanCategoryList({
      Count: ps,
      PageIndex: page - 1,
      QueryCategory: false,
      QueryListType: false,
      cid: cid || 0,
    }).then(res => {
      console.log('[activity] 团购返回:', res)
      return (res && res.d && res.d.Tuans) || []
    })
  },

  promotion: (page, ps, cid) => {
    console.log('[activity] 调用优惠接口, cid:', cid)
    return getPromotionList({
      MallID: getApp().globalData.mallId,
      Type: 2,
      pageIndex: 1,
      pageSize: ps,
      dataType: 0,
      orderField: 6,
      shopID: null,
      CategoryID: cid || -1,
      timeType: 0,
      isNeedSign: null,
    }).then(res => {
      console.log('[activity] 优惠返回:', res)
      return (res && res.d && res.d.PromotionModelList) || []
    })
  },

  activity: (page, ps, cid) => {
    console.log('[activity] 调用活动接口, cid:', cid)
    return getActivityList({
      MallID: getApp().globalData.mallId,
      Type: 1,
      shopID: null,
      CategoryID: cid || -1,
      pageIndex: page,
      pageSize: ps,
      orderField: 6,
      timeType: 0,
      isNeedSign: null,
      dataType: 0,
    }).then(res => {
      console.log('[activity] 活动返回:', res)
      return (res && res.d && res.d.PromotionModelList) || []
    })
  },

  gift: (page, ps, cid) => {
    console.log('[activity] 调用积分换礼接口, cid:', cid)
    return getGiftInfoList({ pi: page, ps, cid: cid || 0, bs: '' }).then(res => {
      console.log('[activity] 积分换礼返回:', res)
      return (res && res.d) || []
    })
  },

  sns: (page, ps, cid) => {
    console.log('[activity] 调用社群接口, cid:', cid)
    return getCommunityContentList({
      PageIndex: page,
      PageSize: ps,
      cid: cid || 0,
    }).then(res => {
      console.log('[activity] 社群返回:', res)
      return (res && res.d) || []
    })
  },

  article: (page, ps, cid) => {
    console.log('[activity] 调用文章接口, cid:', cid)
    const [c, scid ] = cid?.split('|')
    return getArticleList({
      pi: page,
      ps: ps,
      scid: scid,
      cid: c,
    }).then(res => {
      console.log('[activity] 文章返回:', res)
      return (res && res.d && res.d.l) || []
    })
  },
}

/**
 * 根据 sourceType 路由到对应取数 API
 */
export function fetchBySourceType (sourceType, page, ps, cid) {
  const mappedType = typeAliasMap[sourceType] || sourceType
  const strategy = fetchStrategies[mappedType]
  if (strategy) {
    return strategy(page, ps, cid)
  }
  console.warn('[activity] 未知 sourceType:', sourceType)
  return Promise.resolve([])
}