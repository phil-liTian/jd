import instance from './instance'

/**
 * 获取文章列表
 * @param {Object} data { cid, scid, pi, ps }
 * @returns Promise<ApiRes>
 */
export const getArticleList = data => instance('api/content/article/GetList', data, false, {
  noShowLoading: true,
  apiName: 'getArticleList',
})

/**
 * 获取文章详情
 * @param {Object} data { id }
 * @returns Promise<ApiRes>
 */
export const getArticleDetail = data => instance('api/content/article/getdetail?_type=3', data, false, {
  noShowLoading: true,
  apiName: 'getArticleDetail',
})

export default {
  getArticleList,
  getArticleDetail,
}