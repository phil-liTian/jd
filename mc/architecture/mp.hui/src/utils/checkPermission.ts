/*
 * @Author: phil
 * @Date: 2025-12-09 13:47:27
 */
import { useUserStore } from '@s/modules/user';

export default function checkPermission(value: any): boolean {
  if (value) {
    const { iPermissions } = useUserStore();

    const permissionRoles = value;
    return true

    const hasPermission = iPermissions.some((role: any) => {
      return permissionRoles === role.Name;
    });

    return hasPermission;
  } else {
    return false;
  }
}
