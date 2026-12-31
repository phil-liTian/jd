export function getRect(context, selector) {
  return new Promise(resolve => {
    wx.createSelectorQuery()
      .in(context)
      .select(selector)
      .boundingClientRect()
      .exec((rect = []) => resolve(rect[0]))
  })
}

function compareVersion(v1, v2) {
  v1 = v1.split('.')
  v2 = v2.split('.')
  const len = Math.max(v1.length, v2.length)
  while (v1.length < len) {
    v1.push('0')
  }
  while (v2.length < len) {
    v2.push('0')
  }
  for (let i = 0; i < len; i++) {
    const num1 = parseInt(v1[i], 10)
    const num2 = parseInt(v2[i], 10)
    if (num1 > num2) {
      return 1
    }
    if (num1 < num2) {
      return -1
    }
  }
  return 0
}

function gte(version) {
  const system = wx.getSystemInfoSync()
  return compareVersion(system.SDKVersion, version) >= 0
}
export function canIUseModel() {
  return gte('2.9.3')
}
export function canIUseFormFieldButton() {
  return gte('2.10.3')
}
export function canIUseAnimate() {
  return gte('2.9.0')
}

export function dealWidthImage(src) {
  if (src.indexOf('http') < 0) {
    return (
      getApp().globalData.domain_dynamicImagePath +
      src
        .replace(/\//g, '')
        .replace(/sp_mall/g, 'sp_mall/')
        .replace(/mc/g, 'mc/')
    )
  }
  return src
}
