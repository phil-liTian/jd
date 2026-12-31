import instance from './instance'
/* 获取店铺相关内容 */
export const getShopAboutContent = data =>
  instance('api/home/Shop/GetPG_ByShop', data, false, {
    mallIdKey: 'MallId',
  })
/* shopId 查询店铺商品 */
export const getShopDetailProductList = data => {
  const { mallId } = getApp().globalData
  const { _sid, pi, ps } = data
  return instance(`api/shopping/Product/GetProductList?_mid=${mallId}&categoryId=&typeId=401&pi=${pi}&ps=${ps}&_sid=${_sid}`, data, false, {
    mallIdKey: 'MallId',
  })
}
/* 获取商户详情 */
export const getShopDetail = data => {
  return instance('api/home/shop/get', data, false, {
    mallIdKey: 'MallId',
  })
}
/* 搜索商品 */
export const getGoodsBySearch = data => {
  const { mallId } = getApp().globalData
  const { _sid, pi, ps, pNameLike } = data
  console.log(
    '%c ===>holmes',
    'font-size:20px;color:#5c5c;',
    `api/shopping/Product/GetList?_mid=${mallId}&categoryId=-1&typeId=1&pi=${pi}&ps=${ps}&pNameLike=${pNameLike}&_sid=${_sid}`,
  )
  return instance(`api/shopping/Product/GetList?_mid=${mallId}&categoryId=-1&typeId=1&pi=${pi}&ps=${ps}&pNameLike=${pNameLike}&_sid=${_sid}`, data, false, {
    mallIdKey: 'MallId',
  })
}
