import instance from '../instance'
// eslint-disable-next-line no-unused-vars
import { ApiRes } from '../../../@types/apiRes'

const uris = {
  getGiftInfoList: 'api/gift/giftmanager/GetGiftInfoList',
  getGiftCategoryList: 'api/gift/giftmanager/GetGiftCategoryList',
}
/**
 * @describe: 积分换礼=>获取积分换礼列表
 * @user: holmes
 * @date: 2021/11/23
 * @params:
 * @return:
 */
type GiftInfoListItem = {
  id: number
  [key: string]: unknown
}
type GetGiftInfoListBody = {
  cid?: string | number
  ShopId?: number
  pi?: number
  ps?: number
}
export const getGiftInfoList = function(data: GetGiftInfoListBody): Promise<ApiRes<GiftInfoListItem[]>> {
  return instance(uris.getGiftInfoList, data, false, { mallIdKey: 'mid' })
}
/**
 * @describe: 积分换礼=>获取分类
 * @user: holmes
 * @date: 2021/11/30
 * @params:
 * @return:
 */
type GetGiftCategoryListItem = {
  n: string
  ID: number
  [key: string]: unknown
}
export const getGiftCategoryList = function(): Promise<ApiRes<GetGiftCategoryListItem[]>> {
  return instance(uris.getGiftCategoryList, {}, false, { mallIdKey: 'mid' })
}
