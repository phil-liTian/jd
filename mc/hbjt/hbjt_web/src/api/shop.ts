import request from '@/service';

export function listShop(query: any) {
  return request({
    url: '/shop/list',
    method: 'get',
    params: query,
  });
}

export function createShop(data: any) {
  return request({
    url: '/shop/create',
    method: 'post',
    data,
  });
}

export function readShop(data: any) {
  return request({
    url: '/shop/readmin',
    method: 'get',
    data,
  });
}

export function updateShop(data: any) {
  return request({
    url: '/shop/update',
    method: 'post',
    data,
  });
}

export function deleteShop(data: any) {
  return request({
    url: '/shop/delete',
    method: 'post',
    data,
  });
}
