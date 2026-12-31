import request from '@/service';

export function getList(data: any) {
  return request({
    url: '/order/statement',
    method: 'post',
    data,
  });
}

export function orderDetailsExportData(data: any) {
  return request({
    url: '/order/orderDetailsExport',
    method: 'post',
    responseType: 'blob',
    data,
  });
}
