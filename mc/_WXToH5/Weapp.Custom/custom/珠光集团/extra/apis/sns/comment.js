import instance from '../instance'
const uri = {
  getCommentsByContentId: 'api/custom/Community/GetCommentsByContentId',
}
/**
 * @describe:
 * @user: holmes
 * @date: 2022/5/11
 * @params: 获取评论
 * @return:
 */
export const getCommentsByContentId = data => instance(uri.getCommentsByContentId, data)
