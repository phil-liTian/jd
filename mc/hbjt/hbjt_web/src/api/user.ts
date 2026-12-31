import request from '@/service';

export function fetchList(query: any) {
  return request({
    url: '/user/list',
    method: 'get',
    params: query,
  });
}

export function promoterList(query: any) {
  return request({
    url: '/user/promoter/list',
    method: 'get',
    params: query,
  });
}

export function promoterListAll() {
  return request({
    url: '/user/promoter/listAll',
    method: 'get',
  });
}

export function promoterListByGoods(query: any) {
  return request({
    url: '/user/promoter/listByGoods',
    method: 'get',
    params: query,
  });
}

export function promoterEnable(data: any) {
  return request({
    url: '/user/promoter/enable',
    method: 'post',
    data,
  });
}

export function promoterChangeType(data: any) {
  return request({
    url: '/user/promoter/change',
    method: 'post',
    data,
  });
}

export function promoterDisable(data: any) {
  return request({
    url: '/user/promoter/disable',
    method: 'post',
    data,
  });
}

export function listAddress(query: any) {
  return request({
    url: '/address/list',
    method: 'get',
    params: query,
  });
}

export function listCollect(query: any) {
  return request({
    url: '/collect/list',
    method: 'get',
    params: query,
  });
}

export function listFeedback(query: any) {
  return request({
    url: '/feedback/list',
    method: 'get',
    params: query,
  });
}

export function listFootprint(query: any) {
  return request({
    url: '/footprint/list',
    method: 'get',
    params: query,
  });
}

export function listHistory(query: any) {
  return request({
    url: '/history/list',
    method: 'get',
    params: query,
  });
}
