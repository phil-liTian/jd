/* 获取元素的宽高 */
export function getRect (context, selector) {
  return new Promise(resolve => {
    wx.createSelectorQuery()
      .in(context)
      .selectAll(selector)
      .boundingClientRect()
      .exec((rect = []) => resolve(rect[0]))
  })
}

/* 获取元素的宽高 */
export function getElement (context, selector, api = 'select') {
  const query = wx.createSelectorQuery().in(context)
  return query[api](selector)
}

export const loop = function loop () {}
