import { defHttp } from '../index';

/**
 * 功能权限管理相关接口
 */

/**
 * 获取菜单权限树
 */
export function requestGetMenuPermissionTree() {
  return defHttp.get({
    url: '/api/pmsn/functionPermission/getMenuPermissionTree',
  });
}

/**
 * 根据角色ID获取权限列表
 * @param roleId - 角色ID
 */
export function requestGetPermissionsByRoleId(roleId: number) {
  return defHttp.get({
    url: '/api/pmsn/functionPermission/getPermissionsByRoleId',
    params: { roleId },
  });
}

/**
 * 保存角色功能权限
 * @param params - 保存权限参数
 */
export function requestSaveFunctionPermission(params: {
  /** 角色ID */
  roleId: number;
  /** 站点ID列表 */
  siteIds: number[];
  /** 权限ID列表 */
  permissionIds: number[];
  appIds: string[];
  menuIds: string[];
}) {
  return defHttp.post({
    url: '/api/pmsn/functionPermission/savePermission',
    data: params,
  });
}
