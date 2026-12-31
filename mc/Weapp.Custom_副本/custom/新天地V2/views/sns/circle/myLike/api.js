import instance from '../../../../extra/apis/instance'
/**
 * @describe: 我的赞
 * @user: holmes
 * @date: 2023/10/16
 * @params:
 * @return:
 */
export const getListContentList = (data) => instance('/api/custom/Community/GetListContentList', data)
