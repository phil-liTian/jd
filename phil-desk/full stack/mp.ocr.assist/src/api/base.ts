import request from '@/utils/request'
import request1 from '@/utils/request1'

// 基础信息
export function getBaseInfo() {
  return request({
    url: '/home/getBaseInfo',
    method: 'get',
  })
}

// 公告
export function getNewNotice() {
  return request({
    url: '/home/getNewNotice',
    method: 'get',
  })
}

// 消息 2.0 获取计划 id
export function getNextPlanID(url: string) {
  return request({
    url: url,
    method: 'get',
  })
}

export function getUserInfo() {
  return request1({
    url: '/pmsn/account/get/curr',
  })
}
