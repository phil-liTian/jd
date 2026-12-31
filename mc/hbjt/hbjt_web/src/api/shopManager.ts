import request from '@/service';

/**
 * 分页条件查询数据
 * @param data
 */
export function getList(data: any) {
  return request({
    url: '/admin/allShopList',
    method: 'post',
    data,
  });
}

export function getShopList(data: any) {
  return request({
    url: '/thirdShop/getThirdShopList',
    method: 'post',
    data,
  });
}

export function getServiceAreaOptions() {
  return request({
    url: '/thirdShop/getServiceAreaOptions',
    method: 'get',
  });
}

export function addNewThirdShop(data: any) {
  return request({
    url: '/thirdShop/addThirdShop',
    method: 'post',
    data,
  });
}

export function statusChange(data: any) {
  return request({
    url: '/thirdShop/statusChange',
    method: 'get',
    params: data,
  });
}

export function updateThirdShop(data: any) {
  return request({
    url: '/thirdShop/updateThirdShop',
    method: 'post',
    data,
  });
}
