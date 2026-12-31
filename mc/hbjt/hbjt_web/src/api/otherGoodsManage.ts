import request from '@/service';

//获取所属类目下拉数据
export function goodsCategoryOptions(data: any) {
  return request({
    url: '/goodsCategory/getCategories',
    method: 'get',
    params: data,
  });
}
// 获取售卖服务区下拉数据
export function serviceOptions() {
  return request({
    url: 'thirdShop/getServiceAreaOptions',
    method: 'get',
  });
}
// 获取售卖门店下拉数据
export function otherShopOptions(data: any) {
  return request({
    url: '/admin/getALLShopSelect',
    method: 'get',
    params: data,
  });
}

export function getList(data: any) {
  return request({
    url: '/goodsManage/getThirdPartyList',
    method: 'post',
    data,
  });
}

export function getDetail(data: any) {
  return request({
    url: '/goodsManage/getThirdPartyDetail',
    method: 'get',
    params: data,
  });
}
