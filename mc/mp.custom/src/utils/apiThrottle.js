/**
 * API接口节流工具
 * 用于防止多个组件同时调用相同接口导致的重复请求问题
 * 
 * 功能特性:
 * 1. 基于接口URL和参数生成唯一key，防止重复请求
 * 2. 支持自定义节流时间间隔
 * 3. 支持Promise缓存，多个组件可以共享同一个请求结果
 * 4. 自动清理过期的缓存数据
 * 5. 支持强制刷新，绕过缓存机制
 */

// 存储正在进行的请求Promise
const pendingRequests=new Map()

// 存储请求结果缓存
const requestCache=new Map()

// 默认配置
const DEFAULT_CONFIG={
  // 默认节流时间：500毫秒
  throttleTime: 500,
  // 默认缓存时间：5秒
  cacheTime: 5*1000,
  // 是否启用缓存
  enableCache: true,
  // 是否启用调试日志
  debug: false
}

/**
 * 生成请求的唯一标识key
 * @param {string} url - 请求URL
 * @param {Object} params - 请求参数
 * @param {Object} options - 额外选项
 * @returns {string} 唯一标识key
 */
function generateRequestKey(url,params={},options={}) {
  const keyData={
    url,
    params: JSON.stringify(params),
    // 可以根据需要添加更多标识信息
    timestamp: options.forceRefresh? Date.now():undefined
  }

  // 直接使用JSON字符串作为key，避免截取导致的哈希碰撞
  // Map数据结构完全可以处理长字符串作为key
  return JSON.stringify(keyData)
}

/**
 * 清理过期的缓存数据
 */
function cleanExpiredCache() {
  const now=Date.now()

  for(const [key,cacheData] of requestCache.entries()) {
    if(now>cacheData.expireTime) {
      requestCache.delete(key)
    }
  }
}

/**
 * 记录调试日志
 * @param {boolean} debug - 是否启用调试
 * @param {string} message - 日志消息
 * @param {*} data - 附加数据
 */
function debugLog(debug,message,data=null) {
  if(debug) {
    console.log(`[ApiThrottle] ${message}`,data||'')
  }
}

/**
 * API节流包装器
 * @param {Function} apiFunc - 原始API函数
 * @param {Object} config - 配置选项
 * @returns {Function} 包装后的API函数
 */
export function createThrottledApi(apiFunc,config={}) {
  const finalConfig={...DEFAULT_CONFIG,...config}

  return async function throttledApiCall(params={},options={}) {
    const callOptions={...finalConfig,...options}
    const requestKey=generateRequestKey(
      apiFunc.name||'unknown',
      params,
      callOptions
    )

    debugLog(callOptions.debug,`API调用: ${apiFunc.name}`,{
      key: requestKey,
      params,
      options: callOptions
    })

    // 检查是否有正在进行的相同请求
    if(pendingRequests.has(requestKey)) {
      debugLog(callOptions.debug,`复用进行中的请求: ${requestKey}`)
      return pendingRequests.get(requestKey)
    }

    // 检查缓存
    if(callOptions.enableCache&&!callOptions.forceRefresh) {
      const cachedData=requestCache.get(requestKey)
      if(cachedData&&Date.now()<cachedData.expireTime) {
        debugLog(callOptions.debug,`使用缓存数据: ${requestKey}`)
        return Promise.resolve(cachedData.data)
      }
    }

    // 创建新的请求Promise
    const requestPromise=apiFunc(params)
      .then(response => {
        // 缓存成功的响应
        if(callOptions.enableCache) {
          requestCache.set(requestKey,{
            data: response,
            expireTime: Date.now()+callOptions.cacheTime
          })
          debugLog(callOptions.debug,`缓存响应数据: ${requestKey}`)
        }

        return response
      })
      .catch(error => {
        debugLog(callOptions.debug,`请求失败: ${requestKey}`,error)
        throw error
      })
      .finally(() => {
        // 清理进行中的请求记录
        pendingRequests.delete(requestKey)
        debugLog(callOptions.debug,`清理请求记录: ${requestKey}`)

        // 定期清理过期缓存
        if(Math.random()<0.1) {
          cleanExpiredCache()
        }
      })

    // 存储进行中的请求
    pendingRequests.set(requestKey,requestPromise)
    debugLog(callOptions.debug,`存储进行中请求: ${requestKey}`)

    return requestPromise
  }
}

/**
 * 简化的节流函数，用于快速包装API调用
 * @param {Function} apiFunc - API函数
 * @param {number} throttleTime - 节流时间（毫秒）
 * @returns {Function} 节流后的API函数
 */
export function throttleApi(apiFunc,throttleTime=500) {
  return createThrottledApi(apiFunc,{
    throttleTime,
    enableCache: true,
    cacheTime: throttleTime*2
  })
}

/**
 * 清除指定API的缓存
 * @param {string} apiName - API函数名
 * @param {Object} params - 请求参数（可选）
 */
export function clearApiCache(apiName,params=null) {
  if(params===null) {
    // 清除所有相关缓存
    for(const key of requestCache.keys()) {
      if(key.includes(apiName)) {
        requestCache.delete(key)
      }
    }
  } else {
    // 清除特定参数的缓存
    const requestKey=generateRequestKey(apiName,params)
    requestCache.delete(requestKey)
  }
}

/**
 * 清除所有API缓存
 */
export function clearAllApiCache() {
  requestCache.clear()
  pendingRequests.clear()
}

/**
 * 获取缓存统计信息
 * @returns {Object} 缓存统计
 */
export function getCacheStats() {
  cleanExpiredCache()

  return {
    pendingRequests: pendingRequests.size,
    cachedResponses: requestCache.size,
    cacheKeys: Array.from(requestCache.keys())
  }
}

// 默认导出主要函数
export default {
  createThrottledApi,
  throttleApi,
  clearApiCache,
  clearAllApiCache,
  getCacheStats
}