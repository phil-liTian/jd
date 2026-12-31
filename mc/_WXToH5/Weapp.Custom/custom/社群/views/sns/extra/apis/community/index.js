import instance from '../instance'
const uri = {
  getList: 'api/custom/Community/GetCircleList',
  getConfig: 'api/custom/Community/GetCommunityConfig',
  getContentList: 'api/custom/Community/GetCommunityContentList',
  getRecommendCircle: 'api/custom/Community/GetRecommendCircle',
  getPublishContentList: 'api/custom/Community/GetPublishContentList',
}
/**
 * @describe:
 * @user: holmes
 * @date: 2022/5/11
 * @params: 获取圈子列表
 * @return:
 */
export const getList = data => instance(uri.getList, data)
export const getConfig = data => instance(uri.getConfig, data)
export const getContentList = data => instance(uri.getContentList, data)
export const getRecommendCircle = data => instance(uri.getRecommendCircle, data)
/* 我的文章 */
export const getPublishContentList = data => instance(uri.getPublishContentList, data)
