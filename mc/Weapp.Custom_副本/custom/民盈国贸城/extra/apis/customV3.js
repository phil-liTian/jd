import instance from './instance'
const baseUrl = 'api/customv3/'
const baseOptions = {
  mallIdKey: 'MallID',
}
/**
 * @describe: 获取提货卡金额
 * @user: holmes
 * @date: 2023/10/23
 * @params:
 * @return:
 */
export const getStoreAmount = (data) => instance(`${baseUrl}dgmygm/get_member_amount`, data, false,baseOptions)
