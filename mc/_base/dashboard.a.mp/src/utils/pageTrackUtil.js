import BI_config from '@/utils/config'
import request from '@/utils/request2'
const baseInfo = 'baseInfo'
const pageInfo = 'pageInfo'
const actionType = 'actionType'
const expire = 5000
const actionTypeEnumMap = {
  pat_1: '页面浏览',
  pat_2: '页面浏览查询',
  pat_3: '批量修改查询',
  pat_4: '单卡片切换时间粒度',
  pat_5: '单卡片切换同环比',
  pat_6: '单卡片刷新',
  pat_7: '单卡片修改时间查询',
  pat_8: '卡片明细查询',
  pat_9: '卡片联动查询',
  pat_10: '卡片钻取查询',
  pat_11: '卡片实时查询',
}
const pageModlueEnumMap = {
  pm_1: '数据看板',
}
const websiteToEnumMap = {
  bi: 'wst_1',
  me: 'wst_2',
  crm: 'wst_3',
  sale: 'wst_4',
}

const categoryEnumMap = {
  attribute: 'cy_1',
  behavior: 'cy_2',
  segment: 'cy_3',
  template: 'cy_4',
  advance: 'cy_5',
}

let post = data => {
  try {
    return request({
      url: '/track/page/visit',
      method: 'post',
      data: data,
    })
  } catch (error) {
    console.log(error)
  }
}
let pageTrackUtil = {
  saveBaseInfo: param => {
    sessionStorage.setItem(baseInfo, JSON.stringify(param))
  },
  getBaseInfo: () => {
    let str = sessionStorage.getItem(baseInfo)
    if (!str) return null

    return JSON.parse(str)
  },
  savePageInfo: param => {
    param.website = Object.keys(websiteToEnumMap).includes(param.website) ? websiteToEnumMap[param.website] : param.website
    sessionStorage.setItem(pageInfo, JSON.stringify(param))
  },
  getPageInfo: () => {
    let str = sessionStorage.getItem(pageInfo)
    if (!str) return null

    return JSON.parse(str)
  },
  setActionType: value => {
    const obj = {
      value: value,
      timestamp: new Date().getTime(),
      expire: value.expire || expire,
    }
    sessionStorage.setItem(actionType + '_' + value.id, JSON.stringify(obj))
  },
  getActionType: id => {
    const data = sessionStorage.getItem(actionType + '_' + id)
    if (!data) return null
    const obj = JSON.parse(data)
    const currentTimestamp = new Date().getTime()
    if (currentTimestamp - obj.timestamp <= obj.expire) {
      return obj.value
    } else {
      sessionStorage.removeItem(actionType + '_' + id)
      return null
    }
  },
  clearActionTypes: () => {
    const keys = Object.keys(window.sessionStorage)
    keys.forEach(key => {
      if (key.startsWith(actionType)) {
        sessionStorage.removeItem(key)
      }
    })
  },
  getSearchTrackLog: bookmark => {
    if (BI_config.tenantMode != 'Mallcoo') return
    let baseInfo = pageTrackUtil.getBaseInfo()
    let pageInfo = pageTrackUtil.getPageInfo()
    let action = pageTrackUtil.getActionType(bookmark.bookmarkID) || {}
    let log = Object.assign({}, baseInfo, pageInfo, bookmark)
    log.actionType = action.actionType || 'pat_0'
    log.pageUrl = window.location.href
    if (bookmark.category) {
      log.category = categoryEnumMap[bookmark.category]
    }
    return log
  },
  searchTrack: (log, isCacheHit) => {
    try {
      if (BI_config.tenantMode != 'Mallcoo') return
      log.isCacheHit = isCacheHit
      post(log)
    } catch (error) {}
  },
  //页面浏览埋点
  pageViewTrack: () => {
    if (BI_config.tenantMode != 'Mallcoo') return
    let baseInfo = pageTrackUtil.getBaseInfo()
    let pageInfo = pageTrackUtil.getPageInfo()

    let log = Object.assign({ actionType: 'pat_1' }, baseInfo, pageInfo) //页面浏览
    log.pageUrl = window.location.href
    post(log)
  },
  //明细埋点
  detailTrack: bookmark => {
    if (BI_config.tenantMode != 'Mallcoo') return
    try {
      let baseInfo = pageTrackUtil.getBaseInfo()
      let pageInfo = pageTrackUtil.getPageInfo()
      let log = Object.assign({}, baseInfo, pageInfo, bookmark)
      log.actionType = 'pat_8' //'卡片明细查询'
      log.pageUrl = window.location.href
      if (bookmark.category) {
        log.category = categoryEnumMap[bookmark.category]
      }
      post(log)
    } catch (error) {}
  },
}

export default pageTrackUtil
