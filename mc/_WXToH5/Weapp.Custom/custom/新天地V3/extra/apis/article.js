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
