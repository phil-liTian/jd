import instance from '../instance'

const uri = {
  getCommunityContentList: 'api/custom/Community/GetCommunityContentList',
}

/**
 * @describe: 获取社群内容列表（朋友圈/种草笔记）
 * @date: 2022/5/11
 *
 * @param {Object} data 请求参数
 * @param {number} [data.PageIndex=1] 页码
 * @param {number} [data.PageSize=10] 每页数量
 * @param {boolean} [data.IsRecommend] 是否推荐
 * @returns {Promise<CommunityContentResponse>} 响应结果
 *
 * @typedef {Object} CommunityContentResponse
 * @property {CommunityContent[]} d - 内容列表
 * @property {number} m - 消息码，1表示成功
 * @property {string|null} e - 错误信息
 *
 * @typedef {Object} CommunityContent
 * @property {number} ID - 内容ID
 * @property {number} UID - 用户ID
 * @property {string} UserAvatar - 用户头像URL
 * @property {string} NickName - 用户昵称
 * @property {number} LikeCount - 点赞数量
 * @property {string} CircleName - 所属圈子名称
 * @property {string|null} TopicName - 话题名称
 * @property {string|null} ShopName - 关联店铺名称
 * @property {string} OriginalPhoto - 内容图片地址
 * @property {string} Content - 内容文本
 * @property {boolean} IsOwnerPublish - 是否为自己发布
 * @property {boolean} IsLike - 当前用户是否已点赞
 * @property {string} Title - 内容标题
 * @property {number} Type - 内容类型
 *
 * @example
 * getCommunityContentList({ PageIndex: 1, PageSize: 10, IsRecommend: true })
 */
export const getCommunityContentList = data => instance(uri.getCommunityContentList, data)
