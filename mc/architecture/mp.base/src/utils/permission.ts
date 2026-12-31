// import { useAppStoreWithOut } from '@s/modules/app';
import { get } from './local';

interface RolesInfo {
	ID: number;
	SiteID: number;
	Name: string;
}
/*
 * @Author: phil
 * @Date: 2025-09-18 16:24:48
 */
export function checkPermission(value: string, siteId?: number): boolean {
	if (value && value.length > 0) {
		const roles = get('roles') || [];
		const permissionRoles = value;

		const hasPermission = roles.some((role: RolesInfo) => {
			return siteId || siteId === 0 ? permissionRoles === role.Name && siteId === role.SiteID : permissionRoles === role.Name;
		});

		if (!hasPermission) {
			return false;
		}
		return true;
	} else {
		return false;
	}
}

// export function formatRoles(list: any[]) {
// 	const { getMenuIdentify } = useAppStoreWithOut();
// 	console.log('getMe', getMenuIdentify, list);
// }
