const HOST_PAGES = {
  '/views/shop/detail/detail': 'id',
  '/newPackage/apartment/BrandDetail/index': 'apartmentBrandId',
  '/newPackage/office/BuildingDetail/index': 'officeBuildingId',
}

let registered = false
let navigate = null

export function buildHostDetailUrl ({ path, query = {} } = {}) {
  const idKey = HOST_PAGES[path]
  if (!Object.prototype.hasOwnProperty.call(HOST_PAGES, path)) throw new Error('暂未配置详情页')
  const id = query && query[idKey]
  if (!['string', 'number'].includes(typeof id) || !String(id).trim()) throw new Error('详情参数不完整')
  const qs = Object.keys(query).filter(key => query[key] !== undefined && query[key] !== null && query[key] !== '')
    .map(key => `${encodeURIComponent(key)}=${encodeURIComponent(query[key])}`).join('&')
  return `${path}?${qs}`
}

export function registerHostNavigator (plugin, handler) {
  if (typeof plugin.setHostNavigator !== 'function') throw new Error('地图插件版本不支持详情跳转')
  // 分包插件在首次进入地图前注册一次，每次进入更新当前中转页处理函数。
  navigate = handler
  if (registered) return
  plugin.setHostNavigator(options => {
    try {
      // home 没有 path/query，必须先于详情页路径校验分流。
      if (options && options.action === 'home') {
        if (navigate) navigate(null, null, 'home')
        return
      }
      const url = buildHostDetailUrl(options)
      // 指南 2.2/2.3：回调带现场快照 scene，由中转页保存在内存，详情返回时交回插件恢复现场。
      if (navigate) navigate(url, options && options.scene)
    } catch (error) {
      console.warn('[yunjingMap] 宿主详情跳转失败', error)
      wx.showToast({ title: error.message || '详情暂时无法打开', icon: 'none' })
    }
  })
  registered = true
}
