import instance from './instance'
import {customV3BaseUrl,customV3Options} from './apiConfig'

/**
 * @describe: 搜索电商商品
 * @user: holmes
 * @date: 2025/2/13
 * @params:
 * @return:
 */
export const getProductList = data => instance('api/shopping/Product/Search', data, false, {
  mallIdKey: 'MallID',
})
/* 查询团购 */
export const getTuanListByKeyWord = data => instance('api/custom/Internal/GetTuanListByKeyWord', data, false, { mallIdKey: 'MallId'})
export const getShopList = data => instance('api/home/shop/GetList', data, false, { mallIdKey: 'MallId'})
export const getGiftInfoList = data => instance('api/gift/giftmanager/GetGiftInfoList', data, false, { mallIdKey: 'mid'})

export const GetSearchFoundList = data => instance(`${customV3BaseUrl}/ZhuoYue/GetSearchFoundList`, data, false, customV3Options)
