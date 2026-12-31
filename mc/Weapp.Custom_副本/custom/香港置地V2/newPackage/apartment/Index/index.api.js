import common from '../../../utils/common'
import { getHomeConfig, HOME_KEYS } from '../../../extra/apis/homeConfig'
import { extractLinkUrl, toArray } from '../../../extra/extraUtils/customComponentConfig'
import { DEFAULTS } from '../../../extra/config/homeConstants'

// 复用基座请求的签名、环境域名和拦截器，按文档只提交业务对象
export function requestContent (resource, action, id) {
  const { domain, mallId } = getApp().globalData
  const data = { mallId }
  if (id) data.id = id
  return new Promise((resolve, reject) => {
    let settled = false
    const finish = (callback, value) => {
      if (settled) return
      settled = true
      clearTimeout(timer)
      callback(value)
    }
    const timer = setTimeout(() => finish(reject, new Error('请求超时，请稍后重试')), 30000)
    const fail = error => finish(reject, error)
    common.invokeAPI(`${domain}api/customv3/zhongHuan/${resource}/${action}`, data, {
      noHeader: true,
      successCallback: res => {
        const { m, d, e } = res || {}
        if (m !== 1 || !d || d.bizCode !== 1) {
          fail(new Error((d && d.msg) || e || '内容加载失败'))
          return
        }
        finish(resolve, d.data)
      },
      errorCallback: res => {
        fail(new Error((res && (res.e || (res.d && res.d.msg))) || '网络异常，请重试'))
      },
    }).catch(fail)
  })
}

export function formatTags (source) {
  const value = source && !Array.isArray(source) && typeof source === 'object'
    ? source.tags || source.tagList || source.tagNames || source.tagName
    : source
  const tags = Array.isArray(value) ? value : typeof value === 'string' ? value.split(/[,，、|]/) : []
  return tags
    .map(item => typeof item === 'string' ? item.trim() : item && typeof item.tagName === 'string' ? item.tagName.trim() : '')
    .filter(Boolean)
    .join(' · ')
}

export function normalizeRichContent (value) {
  if (typeof value !== 'string' || !value.trim()) return ''
  const text = value.replace(/<[^>]*>/g, '').replace(/&(?:nbsp|#160|#xa0);|\s/gi, '')
  const hasMedia = /<(?:img|video|audio|iframe)\b[^>]*\bsrc\s*=\s*(?:"[^"]+"|'[^']+'|[^\s"'>]+)/i.test(value)
  return text || hasMedia ? value : ''
}

// 公寓、办公的周边介绍与首页“精彩西岸”共用同一份配置
export function getNearbyList () {
  return getHomeConfig().then(config => {
    const componentConfig = config[HOME_KEYS.westBund] || {}
    return toArray(componentConfig.cardList)
      .map((item, index) => {
        const card = item.cardConfig || {}
        const image = card.image || ''
        return {
          key: `nearby-${index}`,
          imageKey: `nearby-${index}`,
          image,
          listImage: image,
          name: card.title || '',
          subtitle: card.subTitle || '',
          url: extractLinkUrl(card.contentUrl),
        }
      })
      .filter(item => item.image)
      .slice(0, DEFAULTS.maxCardCount)
  })
}
