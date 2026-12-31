/**
 * 定位工具
 * 1. 坐标系互转：GCJ-02（高德/腾讯）<-> BD-09（百度）
 * 2. 获取定位点：uni.getLocation + 坐标系转换 + 权限被拒后引导找回
 */
import { ensureScope } from '../app/permissionGuard'

// π * 3000 / 180，坐标系转换常量
const X_PI = (3.14159265358979324 * 3000.0) / 180.0

/**
 * 高德/腾讯坐标系 (GCJ-02) 转 百度坐标系 (BD-09)
 * @param {number} lng GCJ-02 经度
 * @param {number} lat GCJ-02 纬度
 * @returns {Array} [经度, 纬度] 转换后的BD-09坐标
 */
function gcj02tobd09(lng, lat) {
  const z = Math.sqrt(lng * lng + lat * lat) + 0.00002 * Math.sin(lat * X_PI)
  const theta = Math.atan2(lat, lng) + 0.000003 * Math.cos(lng * X_PI)
  const bd_lng = z * Math.cos(theta) + 0.0065
  const bd_lat = z * Math.sin(theta) + 0.006
  return [bd_lng, bd_lat]
}

/**
 * 百度坐标系 (BD-09) 转 腾讯/高德坐标系 (GCJ-02)
 * @param {number} lng BD-09 经度
 * @param {number} lat BD-09 纬度
 * @returns {Array} [经度, 纬度] 转换后的GCJ-02坐标
 */
function bd09togcj02(lng, lat) {
  const x = lng - 0.0065
  const y = lat - 0.006
  const z = Math.sqrt(x * x + y * y) - 0.00002 * Math.sin(y * X_PI)
  const theta = Math.atan2(y, x) - 0.000003 * Math.cos(x * X_PI)
  const gcj_lng = z * Math.cos(theta)
  const gcj_lat = z * Math.sin(theta)
  return [gcj_lng, gcj_lat]
}

/**
 * 获取定位点（支持坐标系转换）
 * uni.getLocation 首次调用时自动弹系统首询窗，无需前置预检。
 * - 历史拒绝（API fail 且 auth deny）：ensureScope 弹窗引导 openSetting，开启后重试一次
 * @param {Object} obj
 * @param {string} [obj.type] 传入的定位坐标系，默认 gcj02
 * @param {string} [obj.convertTo] 需要转换到的坐标系（如 bd09），不传则不转换
 * @param {Function} [obj.success] 成功回调，回参含 latitude/longitude/coordType/originRes
 * @param {Function} [obj.fail] 最终失败的回调
 * @param {Function} [obj.complete] 结束回调
 */
function getLocationPoint(obj = {}) {
  const { type, convertTo, fail, success, complete, ...params } = obj
  const fromType = type || 'gcj02'
  const toType = convertTo || ''

  function getResult(res) {
    const resData = res || {}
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

  function doLocate() {
    uni.getLocation({
      type: fromType,
      ...params,
      success(res) {
        if (typeof success === 'function') {
          success(getResult(res))
        }
      },
      fail(res) {
        ensureScope('location', { force: true, errMsg: res && res.errMsg }).then((ok) => {
          if (ok) doLocate()
          else if (typeof fail === 'function') fail(res)
        })
      },
      complete(res) {
        if (typeof complete === 'function') {
          complete(getResult(res))
        }
      },
    })
  }

  doLocate()
}

export default {
  gcj02tobd09,
  bd09togcj02,
  getLocationPoint,
}
