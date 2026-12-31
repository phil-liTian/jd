import mapConfig from '../config/mapConfig'

// 仅将插件协议参数传给插件；shopId 等宿主业务字段只用于查找点位映射。
const PARAMS = ['m', 't', 'shareType', 'startIds', 'endIds', 'endName']

export function decodeMapOptions (options = {}) {
  const result = {}
  PARAMS.concat(['shopId', 'blockId', 'floorId', 'facility']).forEach(key => {
    if (options[key] === undefined) return
    try {
      result[key] = decodeURIComponent(String(options[key]))
    } catch (error) {
      throw new Error('地图链接参数编码错误')
    }
  })
  return result
}

function checkPoint (value, poiOnly) {
  // 点位格式：建筑 ID,楼层 ID,POI ID；路线端点还允许建筑 ID,楼层 ID,x,y。
  if (typeof value !== 'string') return false
  const parts = value.split(',')
  if (parts.length !== 3 && (poiOnly || parts.length !== 4)) return false
  if (!parts.slice(0, 2).every(item => /^\d+$/.test(item))) return false
  if (parts.length === 3) return /^\d+$/.test(parts[2])
  return parts.slice(2).every(item => /^-?\d+(\.\d+)?$/.test(item))
}

// 业务 ID 与地图 ID 是两套数据，只接受明确配置的映射，不猜测转换。
function resolvePoint (options) {
  let key = ''
  if (options.shopId && String(options.shopId) !== '0') {
    key = `shop:${options.shopId}`
  } else if (options.facility !== undefined) {
    key = `facility:${options.blockId || ''}:${options.floorId || ''}:${options.facility}`
  }
  if (!key) return options
  const point = mapConfig.points[key]
  if (!point) {
    const error = new Error('该位置暂未配置地图点位')
    error.code = 'MAP_POINT_NOT_CONFIGURED'
    throw error
  }
  // 未提供起点时只能选中 POI，不能伪造“从当前位置导航”的未定义协议。
  return { ...options, ...point, shareType: options.shareType || point.shareType || 2 }
}

export function buildMapUrl (options = {}) {
  const params = { ...mapConfig, ...resolvePoint(options) }
  // 文档规定 m、t 均必填；不能将长整型 ID 转为 Number，以免丢失精度。
  if (typeof params.m !== 'string' || !params.m.trim() ||
      typeof params.t !== 'string' || !params.t.trim()) {
    throw new Error('地图参数未配置或格式错误')
  }
  const type = params.shareType === undefined ? '' : String(params.shareType)
  if (type && type !== '1' && type !== '2') throw new Error('地图打开方式不正确')
  if (type === '1' && !checkPoint(params.startIds, false)) throw new Error('路线起点未配置或格式错误')
  if (type && !checkPoint(params.endIds, type === '2')) throw new Error('地图终点未配置或格式错误')
  if (type === '1' && params.endIds.split(',').length === 4 && !String(params.endName || '').trim()) {
    throw new Error('坐标终点需要填写位置名称')
  }
  if (!type && (params.startIds || params.endIds || params.endName)) throw new Error('请指定地图打开方式')
  const query = PARAMS.filter(key => params[key] !== undefined && params[key] !== '')
    // 只输出当前模式已校验的点位，POI 模式不接受路线起点。
    .filter(key => key === 'startIds' ? type === '1' : key === 'endIds' ? type === '1' || type === '2' : true)
    .map(key => {
      // 插件接入指南 2.1：点位参数按逗号分隔原样传递。
      // startIds/endIds 已经通过数值结构校验；名称等文本仍需编码。
      const value = key === 'startIds' || key === 'endIds'
        ? params[key]
        : encodeURIComponent(params[key])
      return `${key}=${value}`
    }).join('&')
  return `plugin://yunjingMap/map?${query}`
}

export function getMapEntryUrl (params = {}) {
  // 页面统一走宿主路由进入中转页，由中转页负责参数校验和打开失败反馈。
  const { domain, mallId } = getApp().globalData
  const query = Object.keys(params).filter(key => params[key] !== undefined && params[key] !== null)
    .map(key => `${key}=${encodeURIComponent(params[key])}`).join('&')
  return `${domain}a/custom/${mallId}/yunjingMap${query ? `?${query}` : ''}`
}
