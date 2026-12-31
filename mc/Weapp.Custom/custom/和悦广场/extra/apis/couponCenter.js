import instance from './instance'
const baseUrl = 'api/cougethub/'
/**
 * @describe: 获取领券分类
 * @user: holmes
 * @date: 2023/11/7
 * @params:
 * @return:
 */
export const getCouponCenterTags = (data) => instance(`${baseUrl}tag/getAll`,data)
/**
 * @describe: 券列表
 * @user: holmes
 * @date: 2023/11/8
 * @params:
 * @return:
 */
export const getCouponCenterRuleList = (data) => instance(`${baseUrl}rule/getList`,data)
