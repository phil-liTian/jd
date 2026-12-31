/**
 * 鉴权域接口封装
 * 对接 /api/pmsn 下基座权限服务，由 defHttp（remoteApp/JDHttp）发起，
 * 默认 isTransformResponse 已将外层 { m, d, e } 解包为 d 直接返回。
 */
import { defHttp } from '@/apis/index';
import type { PermissionPoint, UserInfo } from '@/types/permission';

/**
 * 拉取当前用户全部权限点
 * 返回值即 d（权限点数组），每项 { Name, SiteID }
 */
export function getPermission(): Promise<PermissionPoint[]> {
  return defHttp.post({ url: '/api/pmsn/frame/user/get/permission' });
}

/**
 * 拉取当前用户信息
 * 返回值即 d（用户信息对象）
 */
export function getUserInfo(): Promise<UserInfo> {
  return defHttp.post({ url: '/api/pmsn/account/get/curr' });
}
