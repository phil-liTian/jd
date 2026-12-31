import request from '@/utils/request'

export function getWeChatActListAPI(data: any) {
  return request({
    url: '/api/shopping/WeChatAct/GetList',
    method: 'post',
    data,
  })
}

export function importExcelAPI(data: any) {
  return request({
    url: '/api/shopping/WeChatAct/ImportExcel',
    method: 'post',
    data,
  })
}
