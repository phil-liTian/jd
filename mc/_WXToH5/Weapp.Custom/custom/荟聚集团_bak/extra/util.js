export default {
  /**
   * 跳转百度地图
   * options配置对象中参数：
   * mid：商场ID
   * Type：1 商户地图
   * McShopID：商户ID
   * search：搜索关键字
   */
  goBaiduMap({ mid, Type, McShopID, search }) {
    console.log(mid)
    console.log(Type)
    console.log(McShopID)
    console.log(search)
    let appId = null
    let path = null
    switch (mid) {
      // 北京荟聚
      case 10435:
        appId = 'wx5cad0a5bb78bdcbc'
        break
      // 长沙荟聚
      case 11842:
        appId = 'wxca745b5a58bff102'
        break
      // 武汉荟聚
      case 10553:
        appId = 'wxfc4875f4c0c87747'
        break
      // 无锡荟聚
      case 10229:
        appId = 'wx5cad0a5bb78bdcbc'
        break
    }
    if (Type === 1) {
      if (McShopID) {
        path = `pages/h5map/index?e=${McShopID}`
      } else if (search) {
        path = `pages/h5map/index?search=${search}`
      } else {
        path = 'pages/h5map/index'
      }
    }
    wx.navigateToMiniProgram({
      appId,
      path,
      extraData: {},
    })
  },
}

/* 获取元素的宽高 */
export function getRect(context, selector) {
  return new Promise(resolve => {
    wx.createSelectorQuery()
      .in(context)
      .selectAll(selector)
      .boundingClientRect()
      .exec((rect = []) => resolve(rect[0]))
  })
}

/* 获取元素的宽高 */
export function getElement(context, selector, api = 'select') {
  const query = wx.createSelectorQuery().in(context)
  return query[api](selector)
}

export const loop = function loop() {}
