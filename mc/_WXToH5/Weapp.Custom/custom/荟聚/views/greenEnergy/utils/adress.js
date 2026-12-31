// 券核销依据定位限制核销范围 - 根据距离校验逻辑
import common from '../../../utils/common'
import { confirmAuth } from './weRunData'
import { getMall } from '../../../extra/apis/common'

function getMallPromise () {
  const { mallId, getMallPromise } = getApp().globalData
  if (!getMallPromise) {
    getApp().globalData.getMallPromise = getMall({
      ID: mallId,
    })
  }
  return getApp().globalData.getMallPromise
}

function getLocationPromise () {
  return new Promise((resolve, reject) => {
    common.getLocation({
      type: 'gcj02',
      isHighAccuracy: true,
      compFunc: (res) => {
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', res)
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
  hasGPS, gpsRadius,
}) {
  return new Promise(async (resolve,reject) => {
    if (!hasGPS) {
      resolve(true)
      return 
    }
    let [res1,res2] = []
    try{
      [res1, res2] = await Promise.all([getLocationPromise(), getMallPromise()])
    }catch(e) {
      return
    }
    const { latitude, longitude } = res1
    const { longitude: lo, latitude: la } = gcj02ToWGS84(res2.d.Location.longitude,res2.d.Location.latitude)
    const dis = common.getDistance(latitude, longitude, la, lo) * 1000
    console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', dis)
    if (dis < gpsRadius){
      resolve(true)
    }else{
      common.showToast('非常抱歉，到达商场才能完成任务')
      reject(false)
    }
  })
}
