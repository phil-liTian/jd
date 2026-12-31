/**
 * 替换URL中的5位数字ID为当前mallId
 * @param {string} url - 需要替换的URL
 * @returns {string} - 替换后的URL
 */
export function replaceMallIdInUrl (url) {
  if (!url || typeof url !== 'string' || !url.includes('mallcoo.cn')) {
    return url
  }
  // 匹配5位数字的正则表达式
  const mallIdRegex = /\/(\d{5})(?=\/|$|\?)/g
  
  // 获取当前的mallId
  const currentMallId = getApp().globalData.mallId
  
  // 替换URL中的5位数字为当前mallId
  return url.replace(mallIdRegex, `/${currentMallId}`)
}