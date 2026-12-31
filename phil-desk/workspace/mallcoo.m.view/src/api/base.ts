import request from '@/utils/request'

// 获取客户经理数据
export function MallGet(data: any): Promise<unknown> {
  return request({
    url: 'api/home/Mall/Get',
    data,
  })
}
