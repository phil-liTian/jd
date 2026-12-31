/* 获取元素的宽高 */
export function getRect(context: WechatMiniprogram.Component.TrivialInstance, selector: string) {
  return new Promise<WechatMiniprogram.BoundingClientRectCallbackResult>(resolve => {
    wx.createSelectorQuery()
      .in(context)
      .select(selector)
      .boundingClientRect()
      .exec((rect = []) => resolve(rect[0]))
  })
}
/* 判断是否存在 */
export function isDef(value: unknown): boolean {
  return value !== undefined && value !== null
}

/* 判断是否是数字 */
export function isNumber(value: string) {
  return /^\d+(\.\d+)?$/.test(value)
}
// 是否是对象
export function isObj(x: unknown): x is Record<string, unknown> {
  const type = typeof x
  return x !== null && (type === 'object' || type === 'function')
}
export function addUnit(value?: string | number): string | undefined {
  if (!isDef(value)) {
    return undefined
  }

  value = String(value)
  return isNumber(value) ? `${value}px` : value
}

export function requestAnimationFrame(cb: () => void) {
  const systemInfo: any = wx.getSystemInfoSync()

  if (systemInfo.platform === 'devtools') {
    return setTimeout(() => {
      cb()
    }, 1000 / 30)
  }

  return wx
    .createSelectorQuery()
    .selectViewport()
    .boundingClientRect()
    .exec(() => {
      cb()
    })
}
