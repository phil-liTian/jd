import request2 from '@/utils/request2'

// 分页查询黑名单
export function queryBlacklist(data: {
  pageIndex: number
  pageSize: number
  mallId?: number | string
  shopId?: number | string
  status?: number
  lastId?: number
  prePageIndex?: number
}) {
  return request2({
    url: '/check/blacklist/page',
    method: 'post',
    data,
  })
}

// 添加黑名单图片
export function addBlacklist(data: {
  mallId: number 
  shopId: number 
  imageUrl: string
  similarityThreshold?: number
  remark?: string
}) {
  return request2({
    url: '/check/blacklist/add',
    method: 'post',
    data,
  })
}

// 更新黑名单状态
export function updateBlacklistStatus(data: {
  id: number
  status: number
  remark?: string
}) {
  return request2({
    url: '/check/blacklist/updateStatus',
    method: 'post',
    data,
  })
}

export function removeBlacklist(data: {
  id: number
  status: number
  remark?: string
}) {
  return request2({
    url: '/check/blacklist/delete',
    method: 'post',
    data,
  })
}