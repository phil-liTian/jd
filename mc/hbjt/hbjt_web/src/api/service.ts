import request from '@/service';

// 获取服务区列表
export function getTreeList(data: any) {
  return request({
    url: '/serviceArea/list',
    method: 'post',
    data,
  });
}
// 获取城市列表
export function allCityList(data: any) {
  return request({
    url: '/serviceArea/allCityList',
    method: 'get',
    params: data,
  });
}
// 获取道路列表
export function allExpresswayList(data: any) {
  return request({
    url: '/serviceArea/allExpresswayList',
    method: 'get',
    params: data,
  });
}

// 获取服务区详情
export function getDetail(data: any) {
  return request({
    url: 'serviceArea/detail',
    method: 'get',
    params: data,
  });
}

// 获取服务信息列表
export function serviceTypeList(data: any) {
  return request({
    url: '/serviceArea/serviceTypeList',
    method: 'post',
    data,
  });
}

// 获取门店信息列表
export function serviceAllShopList(data: any) {
  return request({
    url: '/serviceArea/serviceAllShopList',
    method: 'post',
    data,
  });
}

// 获取门店详情
export function serviceShopDetail(data: any) {
  return request({
    url: '/serviceArea/serviceShopDetail',
    method: 'get',
    params: data,
  });
}

// 获取相同服务项门店列表
export function serviceShopList(data: any) {
  return request({
    url: '/serviceArea/serviceShopList',
    method: 'post',
    data,
  });
}
