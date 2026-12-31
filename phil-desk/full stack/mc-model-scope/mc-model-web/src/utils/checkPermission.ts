import { useUserStoreWithOut } from '@s/modules/user';

interface PermissionRecord {
  ID?: number;
  Name?: string;
}

/**
 * 判断当前用户是否拥有指定的菜单/按钮权限。
 * 兼容路由守卫传入权限名称，以及基座返回的权限对象。
 */
export default function checkPermission(permission: string | number | PermissionRecord): boolean {
  const userStore = useUserStoreWithOut();
  if (userStore.permissionFallback) return true;

  const permissions = userStore.iPermissions;
  if (typeof permission === 'string') {
    return permissions.some(item => item.Name === permission);
  }
  if (typeof permission === 'number') {
    return permissions.some(item => item.ID === permission);
  }
  return permissions.some(
    item =>
      (permission.Name !== undefined && item.Name === permission.Name) ||
      (permission.ID !== undefined && item.ID === permission.ID)
  );
}
