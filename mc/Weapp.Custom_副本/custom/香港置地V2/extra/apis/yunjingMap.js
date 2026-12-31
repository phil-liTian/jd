import common from '../../utils/common'

function parseShopPOIResponse (res) {
  const { m, d, e } = res || {}
  if (m !== 1 || !d || d.bizCode !== 1) {
    throw new Error((d && d.msg) || e || '店铺地图点位查询失败')
  }
  const poi = d.data && typeof d.data.poi === 'string' ? d.data.poi.trim() : ''
  // 插件选中 POI 要求建筑 ID,楼层 ID,POI ID，不能把单独的 ShopID 当终点。
  if (!/^\d+,\d+,\d+$/.test(poi)) throw new Error('店铺地图点位未配置或格式错误')
  return poi
}

// 复用旧 H5 地图的商户点位接口，字段大小写与旧接口保持一致。
export function getShopPOI (shopId) {
  const { domain, mallId } = getApp().globalData
  return new Promise((resolve, reject) => {
    const timer = setTimeout(() => reject(new Error('店铺地图点位查询超时，请重试')), 30000)
    const fail = error => {
      clearTimeout(timer)
      reject(error)
    }
    Promise.resolve(common.invokeAPI(`${domain}api/customv3/GH/GetShopPOID`, {
      MallID: mallId,
      ShopId: shopId,
    }, {
      successCallback: res => {
        try {
          const poi = parseShopPOIResponse(res)
          clearTimeout(timer)
          resolve(poi)
        } catch (error) {
          fail(error)
        }
      },
      errorCallback: res => fail(new Error((res && res.e) || '店铺地图点位查询失败，请重试')),
    })).catch(fail)
  })
}
