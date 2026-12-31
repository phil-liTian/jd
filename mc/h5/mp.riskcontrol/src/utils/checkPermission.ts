import { useUserStoreWithOut } from '@s/modules/user';

export default function checkPermission(arr: any): boolean {
  const { iPermissions, appId } = useUserStoreWithOut();
  const permissionItem = arr.find(item => item.appId == appId);
  if (permissionItem?.permissions) {
    const operator = permissionItem.operator || 'OR';
    if (operator === 'AND') {
      return permissionItem.permissions.every(permissionName => {
        return iPermissions.map(item => item.Name).includes(permissionName);
      });
    } else if (operator === 'OR') {
      return permissionItem.permissions.some(permissionName => {
        return iPermissions.map(item => item.Name).includes(permissionName);
      });
    }
  } else if (permissionItem?.validate) {
    return permissionItem.validate;
  }

  return false;
}
