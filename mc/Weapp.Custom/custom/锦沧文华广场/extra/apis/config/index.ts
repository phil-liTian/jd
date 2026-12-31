import instance from '../instance'
import { ApiRes } from '../../../@types/apiRes'
const uris = {
  getFocusPhotos: 'api/custom/YDYun/GetFocusPhotos',
}

type FocusPhotosParams = {
  Code: string,
  [key: string]: unknown
}

/**
 * @description 获取轮播图片
 * @param data 
 * @returns 
 */
export const getFocusPhotos = function(data:FocusPhotosParams):Promise<ApiRes<unknown>> {
  return instance(uris.getFocusPhotos, data)
}
