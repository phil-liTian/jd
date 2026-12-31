import instance from '../instance'
const uri = {
  getCommunityContentList: 'api/custom/Community/GetCommunityContentList',
}
/**
 * @describe: 获取内容列表
 * @user: holmes
 * @date: 2022/5/11
 * @params:
 * @return:
 */
export const getCommunityContentList = data => instance(uri.getCommunityContentList, data)
