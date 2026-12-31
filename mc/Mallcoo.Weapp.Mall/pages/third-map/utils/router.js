/**
 * 第三方地图聚合页跳转逻辑
 * 负责参数解析、目标路由确定、跳转执行
 */
var PROVIDER_REGISTRY = require('./provider-config.js')

// 默认值
var DEFAULT_MAP_PROVIDER = 'aibee'
var DEFAULT_SCENE = '1'

/**
 * 从 options 中提取参数，兼容下划线/驼峰两种命名
 */
function parseParams(options) {
  return {
    mapProvider: options.map_provider || DEFAULT_MAP_PROVIDER,
    mapScene: options.map_scene || DEFAULT_SCENE,
    id: options.id || '',
    group: options.group || '',
    projectId: options.project_id || '',
    type: options.type || '',
    scene: options.scene || '',
    storeId: options.store_id || '',
    thirdId: options.third_id || '',
    memberId: options.member_id || '',
    floor: options.floor || '',
    qid: options.qid || '',
    source: options.source || '',
    carPlate: options.car_plate || '',
    carNum: options.car_num || '',
    carPoi: options.car_poi || '',
    endPosition: options.end_position || '',
    endName: options.end_name || '',
    roomId: options.room_id || '',
  }
}

/**
 * 组装查询参数字符串
 */
function buildQueryString(params) {
  var mapParams = []
  if (params.id) mapParams.push(`id=${params.id}`)
  if (params.group) mapParams.push(`group=${params.group}`)
  if (params.projectId) mapParams.push(`project_id=${params.projectId}`)
  if (params.memberId) mapParams.push(`member_id=${params.memberId}`)
  if (params.thirdId) mapParams.push(`third_id=${params.thirdId}`)
  if (params.type) mapParams.push(`type=${params.type}`)
  if (params.scene) mapParams.push(`scene=${params.scene}`)
  if (params.storeId) mapParams.push(`store_id=${params.storeId}`)
  if (params.floor) mapParams.push(`floor=${params.floor}`)
  if (params.qid) mapParams.push(`qid=${params.qid}`)
  if (params.source) mapParams.push(`source=${params.source}`)
  if (params.carPlate) mapParams.push(`car_plate=${params.carPlate}`)
  if (params.carNum) mapParams.push(`car_num=${params.carNum}`)
  if (params.carPoi) mapParams.push(`car_poi=${params.carPoi}`)
  if (params.endPosition) mapParams.push(`end_position=${params.endPosition}`)
  if (params.endName) mapParams.push(`end_name=${params.endName}`)
  if (params.roomId) mapParams.push(`room_id=${params.roomId}`)
  return mapParams.length > 0 ? `?${mapParams.join('&')}` : ''
}

/**
 * 主入口：处理导航跳转
 * @param {Object} options 页面 onLoad 参数
 */
function handleNavigation(options) {
  var params = parseParams(options)
  var provider = PROVIDER_REGISTRY[params.mapProvider]

  if (!provider) {
    console.error('[third-map] 未知的地图厂商:', params.mapProvider)
    return
  }

  var targetPath = provider.resolvePath(params.mapScene, params.thirdId)

  if (!targetPath) {
    console.error('[third-map] 厂商', params.mapProvider, '未配置', params.mapScene, '对应的页面路径')
    return
  }

  var queryString = buildQueryString(params)
  var url = targetPath + queryString

  wx.redirectTo({
    url: url,
    fail: function(err) {
      console.error('[third-map] 跳转失败:', url, err)
    },
  })
}

module.exports = {
  handleNavigation: handleNavigation,
}
