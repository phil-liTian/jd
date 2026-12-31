import instance from './instance'
const uris = {
  getGiftInfoList: 'api/gift/giftmanager/GetGiftInfoList',
  getGiftCategoryList: 'api/gift/giftmanager/GetGiftCategoryList',
}
export const getGiftCategoryList = () => instance(uris.getGiftCategoryList, {}, false, { mallIdKey: 'mid' })
export const getGiftInfoList = data => instance(uris.getGiftInfoList, data, false, { mallIdKey: 'mid' ,noShowLoading: true})
