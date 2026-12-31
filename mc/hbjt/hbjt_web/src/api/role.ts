import request from '@/service';

export function listRole(query: any) {
  return request({
    url: '/role/list',
    method: 'get',
    params: query,
  });
}

export function clerkRoleList(query: any) {
  return request({
    url: '/role/clerkRoleList',
    method: 'get',
    params: query,
  });
}

export function createRole(data: any) {
  return request({
    url: '/role/create',
    method: 'post',
    data,
  });
}

export function createClerkRole(data: any) {
  return request({
    url: '/role/createClerk',
    method: 'post',
    data,
  });
}

export function readRole(data: any) {
  return request({
    url: '/role/read',
    method: 'get',
    data,
  });
}

export function updateRole(data: any) {
  return request({
    url: '/role/update',
    method: 'post',
    data,
  });
}

export function deleteRole(data: any) {
  return request({
    url: '/role/delete',
    method: 'post',
    data,
  });
}

export function getPermission(query: any) {
  return request({
    url: '/role/permissions',
    method: 'get',
    params: query,
  });
}

export function updatePermission(data: any) {
  return request({
    url: '/role/permissions',
    method: 'post',
    data,
  });
}

export function roleOptions(query: any) {
  return request({
    url: '/role/options',
    method: 'get',
    params: query,
  });
}

export function clerkRoleOptions(query: any) {
  return request({
    url: '/role/clerkOptions',
    method: 'get',
    params: query,
  });
}
