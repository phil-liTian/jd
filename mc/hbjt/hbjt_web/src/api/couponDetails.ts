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
    url: '/dataCenter/getList',
    method: 'post',
    data,
  });
}

export function getCouponTotal(data: any) {
  return request({
    url: '/dataCenter/getCouponTotal',
    method: 'post',
    data,
  });
}

export function couponDetailsExportData(data: any) {
  return request({
    url: '/dataCenter/export',
    method: 'post',
    responseType: 'blob',
    data,
  });
}
