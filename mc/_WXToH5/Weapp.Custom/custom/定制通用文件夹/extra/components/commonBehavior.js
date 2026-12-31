import common from '../../utils/common'
import { requestSubscribeMessage } from '../../utils/page/msgTemplate.js'
import { dealWidthImage } from '../extraUtils/extraUtils'

// 判断是否为跳转第三方小程序链接
const isRedirectMiniUrl = (url) => {
  return url && /\/a\/(redirect|liteapp)\/\d*\/navigateToMiniProgram/i.test(url)
}

// 解析 path 内的 query 参数为对象
const parsePathQuery = (path) => {
  const query = {}
  const qIdx = path.indexOf('?')
  if (qIdx > -1) {
    path.substring(qIdx + 1).split('&').forEach(pair => {
      const idx = pair.indexOf('=')
      const k = idx > -1 ? pair.substring(0, idx) : pair
      const v = idx > -1 ? pair.substring(idx + 1) : ''
      if (k) query[k] = v ? decodeURIComponent(v) : ''
    })
  }
  return query
}

// 解析 params（兼容 JSON 和 query string 格式）为对象
const parseParams = (paramsStr) => {
  if (!paramsStr) return {}
  try {
    return JSON.parse(paramsStr)
  } catch (e) {
    const obj = {}
    paramsStr.split('&').forEach(pair => {
      const idx = pair.indexOf('=')
      if (idx > -1) obj[pair.substring(0, idx)] = pair.substring(idx + 1)
    })
    return obj
  }
}

// 将 navigateToMiniProgram 链接中 path 的 query 参数合并到 extraData(params)
// path 保持不变；原 extraData 已有的 key 优先保留，path 中的同名参数仅作补充
// 跳转逻辑不变，仍由 goRoutePage → checkRedirectMini 处理
// （matchUrl 已在 urlUtil 覆盖层修复，checkRedirectMini 能正确解析 JSON params）
const mergePathQueryToExtraData = (url) => {
  if (!isRedirectMiniUrl(url)) return url
  const qIdx = url.indexOf('?')
  if (qIdx < 0) return url
  const base = url.substring(0, qIdx)
  const map = {}
  const order = []
  url.substring(qIdx + 1).split('&').forEach(pair => {
    const idx = pair.indexOf('=')
    const k = idx > -1 ? pair.substring(0, idx) : pair
    const v = idx > -1 ? pair.substring(idx + 1) : ''
    if (!(k in map)) order.push(k)
    map[k] = v
  })

  // 解析 path 内的 query 参数
  const path = map.path ? decodeURIComponent(map.path) : ''
  const pathQuery = parsePathQuery(path)

  // 解析原 extraData（兼容 JSON 和 query string）
  const paramsStr = map.params ? decodeURIComponent(map.params) : ''
  const extraData = parseParams(paramsStr)

  // 合并：原 extraData 优先，path 参数作为补充
  const merged = Object.assign({}, pathQuery, extraData)

  // 写回 params（统一转为 JSON 格式），path 原样保留
  if (order.indexOf('params') === -1) order.push('params')
  map.params = encodeURIComponent(JSON.stringify(merged))

  return base + '?' + order.map(k => `${k}=${map[k]}`).join('&')
}

export default Behavior({
  ...common,
  data: { jifen: getApp().globalData.jifen },
  methods: {
    dealWidthImage,
    loop () {},
    getUid () {
      return common.getCookie('_uid') || ''
    },
    // 跳转链接
    gotoPage (e) {
      const { url, type, routeType, routetype } = e.currentTarget.dataset
      if (url) {
        common.goRoutePage(mergePathQueryToExtraData(url), type || routetype || routeType || 'navigateTo', false, this.needAuth)
      }
    },
    tapProxy (e) {
      if (e.currentTarget.dataset) {
        // 动作埋点
        if (e.currentTarget.dataset.eventarg) {
          try {
            common.saAddEventArg(e.currentTarget.dataset)
          } catch  (ex) {
            console.log(ex)
          }
        }
        // 消息订阅
        if (e.currentTarget.dataset.msgkey) {
          try {
            requestSubscribeMessage(e, this)
          } catch (ex) {
            console.log(ex)
          }
        } else {
          var tap = e.currentTarget.dataset.tap || 'gotoPage'
          this[tap].call(this, e)
        }
      }
    },
  },
})
