import instance from '../instance'
const uri = {
  getCircleList: 'api/custom/Community/GetCircleList',
}
/**
 * @describe:
 * @user: holmes
 * @date: 2022/5/11
 * @params: 话题列表
 * @return:
 */
export const getCircleList = data => instance(uri.getCircleList, data)
