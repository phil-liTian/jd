import instance from './instance'
/**
 * @description 获取轮播图片
 * @param data
 * @returns
 */
export const getFocusPhotos = function (data) {
  return instance('api/custom/YDYun/GetFocusPhotos', data)
}

