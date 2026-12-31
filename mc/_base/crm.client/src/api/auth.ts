import request_auth from '@/utils/request_auth'

const api = '/api/pmsn'

export function GetPermission(): Promise<unknown> {
  return request_auth({
    url: api + '/frame/user/get/permission',
    skipAuthRedirect: true,
  })
}

/**
 * 获取菜单（与基座 /api/pmsn/frame/get/menu2 同接口）
 * 返回 { m, e, d: { menuList, sysName, sysMenuType, ... } }，menuList 最多三层嵌套。
 * 参数：appId / siteId / mallId / subGroupId / shopId / groupId。
 * 沿用 API 层现有口径，暂不补严格类型。
 */
export function GetMenu(data: Record<string, any> = {}): Promise<any> {
  return request_auth({
    url: api + '/frame/get/menu2',
    data,
  })
}