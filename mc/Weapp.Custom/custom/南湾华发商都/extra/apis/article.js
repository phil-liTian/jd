import instance from './instance'

export const getArticleList = data =>
  instance('api/content/article/GetList', data, false, {
    noShowLoading: true,
    apiName: 'getArticleList',
  })
