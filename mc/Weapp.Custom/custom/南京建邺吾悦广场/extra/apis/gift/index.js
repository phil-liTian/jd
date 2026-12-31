import instance from '../instance';
const uris = {
    getGiftInfoList: 'api/gift/giftmanager/GetGiftInfoList',
    getGiftCategoryList: 'api/gift/giftmanager/GetGiftCategoryList',
};
export const getGiftInfoList = function (data) {
    return instance(uris.getGiftInfoList, data, false, { mallIdKey: 'mid' });
};
export const getGiftCategoryList = function () {
    return instance(uris.getGiftCategoryList, {}, false, { mallIdKey: 'mid' });
};
