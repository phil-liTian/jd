import request from '@/service';

/**
 * @description 查询当前登陆人所属组织
 *
 * @tags 中升会员管理
 * @name checkDept
 */
export function getDeptList(params?: any) {
  return request({
    url: '/crmMemberStaff/checkDept',
    method: 'get',
    params,
  });
}
