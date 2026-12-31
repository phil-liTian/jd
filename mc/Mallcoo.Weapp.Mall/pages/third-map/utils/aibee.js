/**
 * aibee 厂商路由配置与路径解析
 * 新增其他厂商时参考此文件创建独立的厂商文件即可
 */
var AIBEE_CONFIG = {
  findCar: '/aibee-vr/pages/mini-car-plate/index',
  mapView: '/aibee-vr/pages/map/index',
  guide: '/aibee-vr/pages/guide/subview',
}

/**
 * 根据 mapScene 和 thirdId 确定目标页面路径
 * 有 thirdId 时走 mapView，无 thirdId 时走 guide
 */
function resolvePath(mapScene, thirdId) {
  if (mapScene === '1') {
    return thirdId ? AIBEE_CONFIG.mapView : AIBEE_CONFIG.guide
  }
  if (mapScene === '2') {
    return AIBEE_CONFIG.findCar
  }
  return ''
}

module.exports = {
  resolvePath: resolvePath,
}