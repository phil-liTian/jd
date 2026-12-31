import request from '@/utils/request'

// 事件发布消息
export function exeCRMEvent(data: any) {
  return request({
    url: '/api/ims/testOnly/exeCRMEvent',
    method: 'post',
    data,
  })
}

// 定时/主动营销补发
export function reissueTimingMarketing(data: any) {
  return request({
    url: '/api/ims/testOnly/reissueTimingMarketing',
    method: 'post',
    data,
  })
}

// 发送请求
export function sendRequest(params: any) {
  return request({
    url: '/api/ims/testonly/sendRequest',
    method: 'get',
    params,
    extraData: { showLoading: false },
  })
}

// 选择商户
export function getShopList(data: any) {
  return request({
    url: '/api/home/shop/getSimList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
