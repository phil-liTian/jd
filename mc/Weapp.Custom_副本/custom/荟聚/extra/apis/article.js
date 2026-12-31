import instance from './instance'

/**
 * 获取文章分类列表
 * @param {Object} data 
 * @returns Promise<ApiRes>
 */
export const getArticleCategoryList = data => 
  instance('api/content/Category/GetList', data, false)

/**
 * 获取文章列表
 * @param {Object} data { cid, scid, pi, ps, showArt }
 * @returns Promise<ApiRes>
 */
export const getArticleList = data => 
  instance('api/content/article/GetList', data, false, {
    noShowLoading: true,
  })
