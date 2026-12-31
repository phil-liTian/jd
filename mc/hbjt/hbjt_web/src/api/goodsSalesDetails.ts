import request from '@/service';


export function getGoodsCategoryOptions(data: any) {
  return request({
    url: '/goodsCategory/getCategories',
    method: 'get',
    params: data,
  });
}

export function getList(data: any) {
  return request({
    url: '/order/getGoodsSalesDetails',
    method: 'post',
    data,
  });
}

export function getShowTotalData(data: any) {
  return request({
    url: '/order/getShowTotalData',
    method: 'post',
    data,
  });
}

export function salesDetailsExportData(data: any) {
  return request({
    url: '/order/goodsSalesDetailsExport',
    method: 'post',
    responseType: 'blob',
    data,
  });
}
