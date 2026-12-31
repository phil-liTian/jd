import { registerHostNavigator } from './hostNavigator'

let plugin = null

export function initMapPlugin (onHostNavigate) {
  // 分包插件仅在进入地图时加载，蓝牙和 GPS 权限由插件内部处理。
  if (!plugin) plugin = requirePlugin('yunjingMap')
  registerHostNavigator(plugin, onHostNavigate)
}

// 详情返回时原样交回内存快照，必须在 navigateTo 插件页之前调用。
export function restoreMapScene (scene) {
  if (!plugin || !scene) return false
  if (typeof plugin.restoreScene !== 'function') {
    console.warn('[yunjingMap] 当前插件版本不支持地图现场恢复，按普通方式重新打开')
    return false
  }
  try {
    plugin.restoreScene(scene)
    return true
  } catch (error) {
    console.warn('[yunjingMap] 恢复地图现场失败', error)
    return false
  }
}
