import instance from './instance'

export const getCategoryList = (data) => instance('api/content/Category/GetList?_type=3', data)
export const getList = (data) => instance('api/content/article/GetList?_type=3', data, true, {
  apiName: `getArticleList${data.cid}_${data.scid}`,
  isSavePromise: true,
  isShowLoading: false,
})
