import instance from '../../../extra/apis/instance'
const baseUrl = 'api/community'
const baseOptions = {
  mallIdKey: 'MallID',
}
/**
 * @describe: https://yapi.mallcoo.cn/project/27/interface/api/33373
 * @user: holmes
 * @date: 2024/5/9
 * @params:
 * @return:
 */

export const getCommunityContentList = (data, config ={}) => instance(`${baseUrl}/Community/GetCommunityContentList`,data, false, {
  ...baseOptions,
  noShowLoading: config.noShowLoading,
})
export const getCommunityConfig = data => instance(`${baseUrl}/Community/GetHomeConfig`,data, false, baseOptions)
export const publishContent = data => instance(`${baseUrl}/Community/PublishContent`,data, false, baseOptions)
export const getCommunityContent = data => instance(`${baseUrl}/Community/GetCommunityContent`,data, false, baseOptions)
export const getCommentsByContentId = data => instance(`${baseUrl}/Community/GetCommentList`,data, false, baseOptions)
export const addComment = data => instance(`${baseUrl}/Community/AddComment`,data, false, baseOptions)
export const laudContent = data => instance(`${baseUrl}/Community/LaudContent`,data, false, baseOptions)
export const laudComment = data => instance(`${baseUrl}/Community/LaudComment`,data, false, baseOptions)
export const getCommunityUser = data => instance(`${baseUrl}/Community/GetCommunityUser`,data, false, baseOptions)
export const getPublishContentList = data => instance(`${baseUrl}/Community/GetPublishContentList`,data, false, baseOptions)
export const getListContentList = data => instance(`${baseUrl}/Community/GetListContentList`,data, false, baseOptions)
export const getSelectTopicList = data => instance(`${baseUrl}/Community/GetSelectTopicList`,data, false, baseOptions)
export const getCurrentUser = data => instance(`${baseUrl}/Community/GetCurrentUser`,data, false, baseOptions)
export const getLikeContentList = data => instance(`${baseUrl}/Community/GetLikeContentList`,data, false, baseOptions)
export const getCommentContentList = data => instance(`${baseUrl}/Community/GetCommentContentList`,data, false, baseOptions)
export const getCommunityContentByEdit = data => instance(`${baseUrl}/Community/GetCommunityContentByEdit`,data, false, baseOptions)
export const followedUser = data => instance(`${baseUrl}/Community/FollowedUser`,data, false, baseOptions)
