import instance from '../../../extra/apis/instance'
// 页面访问的总次数
// ViewTotal
// 帖观看的总时长
// ViewTimeTotal
// 主页访问的人数
// HomeDistinctTotal
// 主页访问的次数
// HomeTotal
// 点赞的总次数
//
// 收藏的总次数
//
// 用户评论数
//
// 订阅的总次数
//
// 帖转发的总次数


export const communityCircleOverview = data => instance('api/customv2/Report/CommunityCircleOverview', data)
// 推荐
// SourceRecommend
// 搜索
// SourceSearch
// 分享
// SourceShare
export const communityCircleOverviewBIData = data => instance('api/customv2/Report/CommunityCircleOverviewBIData', data)
