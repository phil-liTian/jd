import instance from './instance'
const baseUrl = 'a/coupon/'
/**
 * @describe: 更加id获取券列表
 * @user: holmes
 * @date: 2023/11/7
 * @params:
 * @return:
 */
export const getRuleByPutIDs = (data) => instance(`${baseUrl}API/CouponRule/GetRuleByPutIDs`,data)

