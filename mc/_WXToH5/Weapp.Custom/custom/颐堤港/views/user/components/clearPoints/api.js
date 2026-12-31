import instance from '../../../../extra/apis/instance'
/**
 * @describe: 清零积分查询
 * @user: holmes
 * @date: 2024/1/3
 * @params:
 * @return:
 */
export const queryCleanupBonus = data => instance('api/user/Bonus/GetUserExpiredBonus', data, false)
