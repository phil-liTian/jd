import request from '@/service';

/**
 * 分页条件查询数据
 * @param data
 */
export function getList(data: any) {
  return request({
    url: '/order/listOfOther',
    method: 'post',
    data,
  });
}

// 获取订单详情
export function getDetail(data: any) {
  return request({
    url: 'order/detail',
    method: 'get',
    params: data,
  });
}

// 获取服务区列表
export function serviceAreaOptions() {
  return request({
    url: 'thirdShop/getServiceAreaOptions',
    method: 'get',
  });
}

// 获取服务区列表
export function shopOptions(data: any) {
  return request({
    url: 'thirdShop/getShopOptions',
    method: 'get',
    params: data,
  });
}
