/*
 * @Author: phil
 * @Date: 2026-08-12 14:45:41
 */
import { useUserStore } from '@s/modules/user';

export default function checkPermission(value: any): boolean {
  if (value) {
    const { iPermissions } = useUserStore();

    const permissionRoles = value;

    const hasPermission = iPermissions.some((role: any) => {
      return permissionRoles === role.Name;
    });

    return hasPermission;
  } else {
    return false;
  }
}