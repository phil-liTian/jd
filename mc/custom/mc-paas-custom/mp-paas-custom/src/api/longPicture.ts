import request from '@/utils/request'

/**
 * 分页获取数据
 * @param data
 * @returns
 */
export function getLongPicturePageList(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/LongPicture/GetLongPicturePageList`,
    data,
  })
}

/**
 * 获取详情
 * @param data
 * @returns
 */
export function getLongPicture(data: any): Promise<unknown> {
    return request({
      url: `/api/paas-custom/LongPicture/GetLongPicture`,
      data,
    })
  }

  /**
 * 更新状态
 * @param data
 * @returns
 */
export function updateLongPictureStatus(data: any): Promise<unknown> {
    return request({
      url: `/api/paas-custom/LongPicture/UpdateLongPictureStatus`,
      data,
    })
  }

    /**
 * 编辑
 * @param data
 * @returns
 */
export function updateLongPicture(data: any): Promise<unknown> {
    return request({
      url: `/api/paas-custom/LongPicture/UpdateLongPicture`,
      data,
    })
  }

      /**
 * 编辑
 * @param data
 * @returns
 */
export function getShopAllList(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/service/shopAllList`,
    data,
  })
}