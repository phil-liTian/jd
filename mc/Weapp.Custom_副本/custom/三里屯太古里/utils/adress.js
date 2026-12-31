// 券核销依据定位限制核销范围 - 根据距离校验逻辑
import common from './common'
import { confirmAuth } from './weRunData'

function getLocationPromise () {
  return new Promise((resolve, reject) => {
    common.getLocation({
      type: 'gcj02',
      isHighAccuracy: true,
      compFunc: (res) => {
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)
        if (res.errMsg === 'getLocation:ok' || res.errMsg === 'authorize:ok') {
          resolve(res)
        } else if (res.errMsg.includes('getLocation:fail 频繁调用会增加电量损耗')) {
          const res = wx.getStorageSync('userLocation')
          if (res) {
            resolve(res)
          } else {
            common.showToast('请开启定位，并于一分钟后重试')
            reject('请开启定位，并于一分钟后重试')
          }
        } else if(res.errMsg.includes('getLocation:fail auth deny')){
          confirmAuth.call(this, '提示', '您未开启地理位置授权，请点击确定去开启权限.', 'scope.address')
          reject('未开启地理位置，请在设置中打开')
        } else {
          common.showToast('请开启定位，并于一分钟后重试')
          reject('请开启定位，并于一分钟后重试')
        }
      },
    })
  })
}
function gcj02ToWGS84 (lng, lat) {
  const x = lng - 0.0065
  const y = lat - 0.006
  const z = Math.sqrt(x * x + y * y) - 0.00002 * Math.sin(y * Math.PI / 180)
  const theta = Math.atan2(y, x) - 0.000003 * Math.cos(x * Math.PI / 180)
  const wgs84Lng = z * Math.cos(theta)
  const wgs84Lat = z * Math.sin(theta)
  return {
    latitude: wgs84Lat,
    longitude: wgs84Lng,
  }
}
export default function checkDistance ({
  hasGPS, gpsRadius, location,
}) {
  return new Promise(async (resolve,reject) => {
    if (!hasGPS) {
      resolve({
        res: true,
      })
      return 
    }
    let [res1] = []
    try{
      [res1] = await Promise.all([getLocationPromise() ])
    } catch(e) {
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', e)
      return
    }
    const { latitude, longitude } = res1
    const { longitude: lo, latitude: la } = gcj02ToWGS84(location.longitude,location.latitude)
    const dis = common.getDistance(latitude, longitude, la, lo) * 1000
    console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', dis)
    if (dis < gpsRadius){
      resolve({
        res: true,
      })
    }else{
      reject({
        res: false,
        message: '非常抱歉，到达预约地址才能打开预约码',
      })
    }
  })
}
