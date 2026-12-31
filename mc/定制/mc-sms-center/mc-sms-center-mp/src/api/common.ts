import request from '@/utils/request'
const api = '/api/smscenter'

/**
 * @Author: lxq
 * @Date: 2023-05-17
 * @Desc: 获取枚举字典
 */
export function getEnumDataDict(data: object): Promise<unknown> {
  return request({
    url: api + '/Common/GetEnumDataDict',
    data,
  })
}

/**
 * 获取全量商场
 * @returns 
 */
export function getAllMallList(): Promise<unknown> {
  let data={
    GetMallType:2
  }
  return request({
    url: api + '/Common/GetAllMallList',
    data,
  })
}

/**
 * 
 * @returns 获取当前用户可操作的商场
 */
export function getAllMallListV2(): Promise<unknown> {
  return request({
    url: api + '/Common/GetAllMallListV2',
  })
}