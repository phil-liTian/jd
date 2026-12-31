import type { PermissionPoint } from '@/types/permission';
import { useUserStoreWithOut } from '@s/modules/user';

/**
 * 权限码校验
 * @param value  权限码，如 'CV_PUT_IN_CHANNEL_LIST'
 * @param siteId 可选，按站点收窄；不传则只按 Name 匹配
 * @returns 当前用户是否拥有该权限码
 */
export function checkPermission(value: string, siteId?: number): boolean {
  if (!value || value.length === 0) return false;
  const roles: PermissionPoint[] = useUserStoreWithOut().roles;
  return roles.some(role =>
    siteId || siteId === 0 ? role.Name === value && role.SiteID === siteId : role.Name === value
  );
}
