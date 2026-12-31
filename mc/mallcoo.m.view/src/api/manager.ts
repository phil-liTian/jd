import request from '@/utils/request'

// 获取客户经理数据
export function GetCMManager(data: any): Promise<unknown> {
  return request({
    url: 'api/cmx/CM/Manager/GetCMManager',
    data,
  })
}

// 填写留言
export function AddMessage(data: any): Promise<unknown> {
  return request({
    url: 'api/cmx/CM/Manager/AddMessage',
    data,
    cancelAuth: true,
  })
}

// 点赞
export function AddLand(data: any): Promise<unknown> {
  return request({
    url: 'api/cmx/CM/Manager/addLand',
    data,
    cancelAuth: true,
  })
}
