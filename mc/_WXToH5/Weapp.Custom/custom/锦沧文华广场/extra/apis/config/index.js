import instance from '../instance';
const uris = {
    getFocusPhotos: 'api/custom/YDYun/GetFocusPhotos',
};
/**
 * @description 获取轮播图片
 * @param data
 * @returns
 */
export const getFocusPhotos = function (data) {
    return instance(uris.getFocusPhotos, data);
};
