/**
 * 高德/腾讯坐标系 (GCJ-02) 转 百度坐标系 (BD-09)
 * @param {number} lng GCJ-02 经度
 * @param {number} lat GCJ-02 纬度
 * @returns {Array} [经度, 纬度] 转换后的BD-09坐标
 */
function gcj02tobd09(lng, lat) {
  // 定义常量
  var x_PI = (3.14159265358979324 * 3000.0) / 180.0
  var z = Math.sqrt(lng * lng + lat * lat) + 0.00002 * Math.sin(lat * x_PI)
  var theta = Math.atan2(lat, lng) + 0.000003 * Math.cos(lng * x_PI)
  var bd_lng = z * Math.cos(theta) + 0.0065
  var bd_lat = z * Math.sin(theta) + 0.006
  return [bd_lng, bd_lat]
}

/**
 * 百度坐标系 (BD-09) 转 腾讯/高德坐标系 (GCJ-02)
 * @param {number} lng BD-09 经度
 * @param {number} lat BD-09 纬度
 * @returns {Array} [经度, 纬度] 转换后的GCJ-02坐标
 */
function bd09togcj02(lng, lat) {
  // 定义常量
  var x_PI = (3.14159265358979324 * 3000.0) / 180.0
  var x = lng - 0.0065
  var y = lat - 0.006
  var z = Math.sqrt(x * x + y * y) - 0.00002 * Math.sin(y * x_PI)
  var theta = Math.atan2(y, x) - 0.000003 * Math.cos(x * x_PI)
  var gcj_lng = z * Math.cos(theta)
  var gcj_lat = z * Math.sin(theta)
  return [gcj_lng, gcj_lat]
}

/**
 * 获取定位点（支持坐标系转换）
 * @param {Object} obj
 */
function getLocationPoint(obj) {
  let { type, convertTo, fail, success, complete, ...params } = obj
  const fromType = type || 'gcj02'
  const toType = convertTo || ''

  if (!params) {
    params = {}
  }

  function getResult(res) {
    let resData = res || {}
    let latitude = resData.latitude
    let longitude = resData.longitude

    if (type === 'gcj02' && toType === 'bd09') {
      const bd09 = gcj02tobd09(longitude, latitude)
      longitude = bd09[0]
      latitude = bd09[1]
    }

    return {
      ...resData,
      latitude,
      longitude,
      coordType: toType || type,
      originRes: res,
    }
  }

  wx.getLocation({
    type: fromType,
    ...params,
    success: function(res) {
      if (typeof success == 'function') {
        const result = getResult(res)
        success(result)
      }
    },
    fail: function(res) {
      if (typeof fail == 'function') {
        fail(res)
      }
    },
    complete: function(res) {
      if (typeof complete == 'function') {
        const result = getResult(res)
        complete(result)
      }
    },
  })
}

module.exports = {
  gcj02tobd09,
  bd09togcj02,
  getLocationPoint,
}
