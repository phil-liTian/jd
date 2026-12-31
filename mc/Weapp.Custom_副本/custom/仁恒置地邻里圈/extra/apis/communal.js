import instance from './instance'
const baseUrl = 'api/customv3'
const baseOptions = {
  mallIdKey: 'MallID',
}
/**
 * @describe: 获取社区 https://yapi.mallcoo.cn/project/411/interface/api/48475
 * @user: holmes
 * @date: 2023/10/26
 * @params:
 * @return:
 */
export const getCommunityList = (data) => instance(`${baseUrl}/RenHeng/GetCommunityList`, data, false, baseOptions)
/**
 * @describe: 选择社区
 * @user: holmes
 * @date: 2023/10/26
 * @params:
 * @return:
 */
export const selectCommunity = (data) => instance(`${baseUrl}/RenHeng/SelectCommunity`, data, false, baseOptions)
