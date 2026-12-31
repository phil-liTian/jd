import request from '@/service';

export function listAdmin(query:any) {
  return request({
    url: '/admin/list',
    method: 'post',
    data: query,
  });
}

export function clerkList(query:any) {
  return request({
    url: '/admin/clerkList',
    method: 'post',
    data: query,
  });
}

export function createAdmin(data:any) {
  return request({
    url: '/admin/createAdmin',
    method: 'post',
    data,
  });
}

export function createClerkAccount(data:any) {
  return request({
    url: '/admin/createClerkAccount',
    method: 'post',
    data,
  });
}

export function readAdmin(query:any) {
  return request({
    url: '/admin/selectUsername',
    method: 'get',
    params: query,
  });
}

// 账号管理编辑
export function updateAdmin(data:any) {
  return request({
    url: '/admin/updateDeptManager',
    method: 'post',
    data,
  });
}

export function deleteAdmin(query:any) {
  return request({
    url: '/admin/deleteAdmin',
    method: 'get',
    params: query,
  });
}

export function deleteClerkAccount(query:any) {
  return request({
    url: '/admin/deleteClerkAccount',
    method: 'get',
    params: query,
  });
}

/**
 * 获取部门树状列表
 * @param data
 */
export function deptTreeList(data: any) {
  return request({
    url: '/admin/deptTreeList',
    method: 'post',
    data,
  });
}
/**
 * 获取部门树状列表
 */
export function shopCut(query: any) {
  return request({
    url: '/admin/shopCut',
    method: 'get',
    params: query,
  });
}

// 重置密码
export function resetPassword(data: any) {
  return request({
    url: '/admin/resetPassword',
    method: 'post',
    data,
  });
}
export function selectServiceDeptManager(data: any) {
  return request({
    url: '/admin/selectServiceDeptManager',
    method: 'get',
    params: data,
  });
}
