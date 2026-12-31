import request from '@/service';

export function getList(data: any) {
  return request({
    url: '/serviceCategory/getList',
    method: 'post',
    data,
  });
}

/**
 * 未使用 未加权限
 */
export function addOne(data: any) {
  return request({
    url: '/serviceCategory/add',
    method: 'post',
    data,
  });
}

/**
 * 未使用 未加权限
 */
export function updateOne(data: any) {
  return request({
    url: '/serviceCategory/update',
    method: 'post',
    data,
  });
}

/**
 * 未使用 未加权限
 */
export function updateStatus(data: any) {
  return request({
    url: '/serviceCategory/status',
    method: 'post',
    data,
  });
}

/**
 * 未使用 未加权限
 */
export function deleteOne(data: any) {
  return request({
    url: '/serviceCategory/delete',
    method: 'post',
    data,
  });
}
export function sort(query: any) {
  return request({
    url: '/serviceCategory/sort',
    method: 'get',
    params: query,
  });
}
