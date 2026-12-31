import request from '@/utils/request'

/**
 * 保存图片信息
 * @param data 图片数据
 * @returns Promise<any>
 */
export function PhotoManageSaveAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/PhotoManage/Save',
    method: 'post',
    data
  })
}

/**
 * 删除图片
 * @param id 图片ID
 * @returns Promise<any>
 */
export function PhotoManageDeleteAPI(id: number): Promise<unknown> {
  return request({
    url: `/api/shopping/PhotoManage/Delete?id=${id}`,
    method: 'post'
  })
}