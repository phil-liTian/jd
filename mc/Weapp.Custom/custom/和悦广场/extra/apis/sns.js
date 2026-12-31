import instance from './instance'
const baseUrl = 'api/hetang/Community'
const baseOptions = [
  false,
  {
    mallIdKey: 'MallID',
  },
]
/* 获取兴趣标签 */
export const getCommunityTags = data => instance(`${baseUrl}/GetCommunityTags`, data, ...baseOptions)
/* 选择兴趣 */
export const selectTag = data => instance(`${baseUrl}/SelectTag`, data, ...baseOptions)
/* 获取推荐塘 */
export const getRecommendCircle = data => instance(`${baseUrl}/GetRecommendCircle`, data, ...baseOptions)
/* 获取用户创建的塘 */
export const getCreatedCircle = data => instance(`${baseUrl}/GetCreatedCircle`, data, ...baseOptions)
/* 获取用户加入的塘 */
export const getJoinCircle = data => instance(`${baseUrl}/GetJoinCircle`, data, ...baseOptions)
/* 创建塘 */
export const createCircle = data => instance(`${baseUrl}/NewCircle`, data, ...baseOptions)
/* 获取塘详情 */
export const getCircle = data => instance(`${baseUrl}/GetCircle`, data, ...baseOptions)
/* 编辑的时候查询塘详情 */
export const getCircleOrDraftCircle = data => instance(`${baseUrl}/GetCircleOrDraftCircle`, data, ...baseOptions)
/* 获取帖子详情 */
export const getArticle = data => instance(`${baseUrl}/GetArticle`, data, ...baseOptions)
/* 点赞帖子 */
export const likeArticle = data => instance(`${baseUrl}/LikeArticle`, data, ...baseOptions)
/* 收藏帖子 */
export const collectionArticle = data => instance(`${baseUrl}/CollectionArticle`, data, ...baseOptions)
/* 获取帖子评论 */
export const getCommentArticlePage = data => instance(`${baseUrl}/GetCommentArticlePage`, data, ...baseOptions)
/* 评论帖子 */
export const commentArticle = data => instance(`${baseUrl}/CommentArticle`, data, ...baseOptions)
/* 更新帖子状态 */
export const updateArticleStatus = data => instance(`${baseUrl}/UpdateArticleStatus`, data, ...baseOptions)
/* 获取贴列表 */
export const getAllArticle = data => instance(`${baseUrl}/GetAllArticle`, data, ...baseOptions)
/* 创建贴 */
export const publishArticle = data => instance(`${baseUrl}/PublishArticle`, data, ...baseOptions)
/* 订阅塘 */
export const joinCircle = data => instance(`${baseUrl}/JoinCircle`, data, ...baseOptions)
/* 首页Banner */
export const getHomeBanner = data => instance(`${baseUrl}/GetBanner`, data, ...baseOptions)
/* 获取塘相册 */
export const getAlbumsPage = data => instance(`${baseUrl}/GetAlbumsPage`, data, ...baseOptions)
/* 塘列表推荐塘 */
export const getMallRecommendCircle = data => instance(`${baseUrl}/GetMallRecommendCircle`, data, ...baseOptions)
/* 获取当前用户发布的帖子 */
export const getPublishArticle = data => instance(`${baseUrl}/GetPublishArticle`, data, ...baseOptions)
/* 获取当前用户相册 */
export const getAlbums = data => instance(`${baseUrl}/GetAlbums`, data, ...baseOptions)
/* 获取用户数据 类型（1:我的获赞；2:我被收藏；3:我的收藏） */
export const getPersonalDataByArticle = data => instance(`${baseUrl}/GetPersonalDataByArticle`, data, ...baseOptions)
/* 获取用户数据-评论点赞 */
export const getPersonalDataByComment = data => instance(`${baseUrl}/GetPersonalDataByComment`, data, ...baseOptions)
/* 我被订阅 */
export const getPersonalDataByCircle = data => instance(`${baseUrl}/GetPersonalDataByCircle`, data, ...baseOptions)
/* 获取用户信息 */
export const getCommunityUser = data => instance(`${baseUrl}/GetCommunityUser`, data, ...baseOptions)
/* 获取首页分页推荐 */
export const getRecommendArticle = data => instance(`${baseUrl}/GetRecommendArticle`, data, ...baseOptions)
/* 获取频道 */
export const getChannel = data => instance(`${baseUrl}/GetChannel`, data, ...baseOptions)
/* 获取话题 */
export const getTopicList = data => instance(`${baseUrl}/GetTopicList`, data, ...baseOptions)
/* 获取草稿箱 */
export const getDraftArticle = data => instance(`${baseUrl}/GetDraftArticle`, data, true, baseOptions[1])
/* 关注 */
export const getFollowArticle = data => instance(`${baseUrl}/GetFollowArticle`, data, ...baseOptions)
/* 点赞取消评论 */
export const likeComment = data => instance(`${baseUrl}/LikeComment`, data, ...baseOptions)
/* 占位符  */
export const getPlaceholderPicture = data => instance(`${baseUrl}/GetPlaceholderPicture`, data, ...baseOptions)
/* 置顶 */
export const updateCommentStatus = data => instance(`${baseUrl}/UpdateCommentStatus`, data, ...baseOptions)
export const getAllCircle = data => instance(`${baseUrl}/GetAllCircle`, data, ...baseOptions)
/* 推荐塘 */
export const getCircleRecommend = data => instance(`${baseUrl}/GetCircleRecommend`, data, ...baseOptions)
/* 审核中的塘取消审核 */
export const cancelDraftCircle = data => instance(`${baseUrl}/CancelDraftCircle`, data, ...baseOptions)
/* 帖子阅读判断 */
export const ReadArticle = data => instance(`${baseUrl}/ReadArticle`, data, true, baseOptions[1])
/* 标记分享 */
export const shareArticle = data => instance(`${baseUrl}/ShareArticle`, data, true, baseOptions[1])
/* 文章浏览时长记录 */
export const articleDuration = data => instance(`${baseUrl}/ArticleDuration`, data, true, baseOptions[1])


/* 获取第三方链接 */
export const getCommunityExternalLinks = data => {
  const { mallId } = getApp().globalData
  const { pageSize, CircleId, Title, pageIndex } = data
  return instance(
    `${baseUrl}/GetCommunityExternalLinks?CircleId=${CircleId}&Title=${Title}&MallID=${mallId}&pageIndex=${pageIndex}&pageSize=${pageSize}`,
    data,
    ...baseOptions,
  )
}
