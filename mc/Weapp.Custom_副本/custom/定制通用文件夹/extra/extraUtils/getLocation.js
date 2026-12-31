const common = require('../../utils/common') // 假设 common 模块在这个路径

let cachedPromise = null
let cacheTime = 0
const CACHE_DURATION = 60000 // 1分钟的缓存时间（毫秒）

export const getLocationPromise = () => {
  return new Promise((resolve, reject) => {
    common.getLocation({
      type: 'wgs84',
      succFunc: (res) => {
        resolve(res)
      },
      failFunc: (error) => {
        reject(error)
      },
    })
  })
}

export const getCachedLocation = () => {
  const now = Date.now()
  if (cachedPromise && now - cacheTime < CACHE_DURATION) {
    return cachedPromise
  }

  cachedPromise = getLocationPromise()
  cacheTime = now
  return cachedPromise
}


