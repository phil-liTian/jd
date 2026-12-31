import instance from '../../extra/apis/instance'
const customV3BaseUrl = 'api/customv3'
const baseOptions = [
  false,
  {
    mallIdKey: 'MallID',
  },
]
/**
 * @describe: 获取定制电商店铺
 * @user: holmes
 * @date: 2023/6/15
 * @return:
 */
export const getCustomShopList = data => instance(`${customV3BaseUrl}/YiDiGang/GetShopList`, data, ...baseOptions)
export const getCustomShopListPage = data => instance(`${customV3BaseUrl}/yidigang/GetShopPage`, data, ...baseOptions)
/**
 * @describe: 获取定制电商商品
 * @user: holmes
 * @date: 2023/6/15
 * @return:
 */
export const getCustomProductList = data => instance(`${customV3BaseUrl}/YiDiGang/GetProductList`, data, ...baseOptions)


/**
 * @describe: 根据店铺Ids获取店铺列表
 * @user: holmes
 * @date: 2023/6/15
 * @return:

 */

export const getShopListByIds = data => instance('api/shopping/ytg/shop/list',data)
/**
 * @describe: 根据店铺Id获取店铺下的商品
 * @user: holmes
 * @date: 2023/6/15
 * @return:
 */
export const getProductByShopIds = data => instance('api/shopping/ytg/shop/product/list', data)
/**
 * @describe: 根据商品Id获取人气臻品
 * @user: holmes
 * @date: 2023/6/15
 * @return:
 */
export const getHotProductByIds = data => instance('api/shopping/ytg/product/hot/list', data)
/**
 * @describe: 根据商品Id获取上新
 * @user: holmes
 * @date: 2023/6/15
 * @return:
 */
export const getNewProductByIds = data => instance('api/shopping/ytg/product/new/list', data)
/**
 * @describe: 根据商品ID获取商品优惠
 * @user: holmes
 * @date: 2023/6/15
 * @return:
 */
export const getExpandForList = data => instance('api/shopping/Product/GetExpandForList', data)
