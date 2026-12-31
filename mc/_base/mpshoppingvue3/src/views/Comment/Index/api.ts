import request from '@/utils/request'

const API_BASE = '/api/shopping/Comment'

/**
 * POST /api/shopping/Comment/CommentSearch
 * 获取评论列表
 * @param data - 查询参数
 */
export function CommentsAPI(data: any) {
  return request({
    url: `${API_BASE}/CommentSearch`,
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Comment/CommentDelete
 * 删除评论
 * @param id - 评论ID
 * @param mallID - 商场ID
 */
export function CommentDeleteAPI(id: string, mallID: number) {
  return request({
    url: `${API_BASE}/CommentDelete/${id}?mallID=${mallID}`,
    method: 'post',
    data: { id, mallid: mallID },
  })
}

/**
 * POST /api/shopping/Comment/setCommontConfig
 * 保存评论配置
 * @param mallId - 商场ID
 * @param isHideCommont - 是否隐藏评论
 */
export function SetConfigAPI(mallId: number, isHideCommont: boolean) {
  return request({
    url: `${API_BASE}/setCommontConfig`,
    method: 'post',
    params: { mallId, isHideCommont },
  })
}