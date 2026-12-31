import instance from './instance'

/**
 * 店铺相关接口
 * YApi id=83683：获取商户额外字段列表
 * 接口路径：/XTD/Shop/GetShopExtraFieldList （POST + JSON）
 *
 * 请求体（JSON）：
 *   MallID, blockID, commercialTypeID, subCommercialTypeID,
 *   pageIndex, pageSize, prePageIndex, queryModel,
 *   shopName, shopType(int), shopTypeNot(bool), sortType(int),
 *   tagList(string[]), lastId, Header
 *
 * 响应：res.d.data[] -> [{ HasDiscount, Logo, OpeningTime, ShopID, ShopName }, ...]
 *
 * 业务规则：
 *   - shopType === 2 为美食/品牌
 *   - 美食：shopType=2 且 shopTypeNot=true
 *   - 品牌：shopType=2 且 shopTypeNot 不为 true
 */

const SHOP_LIST_URI = 'api/customv3/XTD/Shop/GetShopExtraFieldList'

/**
 * 获取商户额外字段列表
 * @param {Object} params
 * @param {boolean} [params.shopTypeNot]  true=美食，false=品牌（默认 shopType=2）
 * @returns {Promise<Array>}  字段映射后的店铺列表 [{ shopId, title, image, hasDiscount, openingTime }]
 */
export function getShopExtraFieldList (params = {}) {
  const data = {
    pageIndex: params.pageIndex || 1,
    pageSize: params.pageSize || 12,
    shopType: params.shopType,
    shopTypeNot: params.shopTypeNot,
    lastId: params.lastId || '',
    ...params,
  }

  return instance(SHOP_LIST_URI, data, false, 'MallID').then(res => {
    const list = (res && res.d && res.d.data.data) || []
    return list.map(item => ({
      ...item,
      shopId: item.ShopID,
      title: item.ShopName || '',
      image: item.Logo || '',
      hasDiscount: !!item.HasDiscount,
      openingTime: item.OpeningTime || '',
    }))
  })
}