import instance from '../instance'
import { customV3Options, customV3BaseUrl } from '../apiConfig'
const uris = {
  getBlockAndFloor: 'api/home/shop/GetBlockAndFloor',
  getListMallCategory: 'api/home/shop/GetListMallCategory',
 
}
/**
 * @describe: 商户总览首页筛选区选项
 * @user: holmes
 * @date: 2021/11/23
 * @params:
 * @return:
 */

export const getBlockAndFloor = function (data) {
  return instance(uris.getBlockAndFloor, data, false)
}
/**
 * @describe: 商户分类
 * @user: holmes
 * @date: 2021/11/24
 * @params:
 * @return:
 */

export const getListMallCategory = function (data) {
  return instance(uris.getListMallCategory, data, false)
}
export const getListSearch = function (data, config = {}) {
  return instance('api/home/shop/GetListSearch', data,false, config)
}

/**
 * @describe: 获取店铺扫码积分配置
 * @user: holmes
 * @date: 2023/9/7
 * @params:
 * @return:
 */
export const getStoreCode = function (data ) {
  return instance('api/customv3/YiDiGang/GetStoreCode', data,false, {
    mallIdKey: 'MallID',
  })
}


export const getShopPointConfig = data => instance(`${customV3BaseUrl}/ShopPointConfig/GetShopPointConfig`, data, false, customV3Options)
