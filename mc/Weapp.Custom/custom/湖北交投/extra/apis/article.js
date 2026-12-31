import instance from './instance'

export const getList = data => instance('api/content/article/GetList', data, false, {
  noShowLoading: true,
})
export const getCategoryList = data => instance('api/content/Category/GetList', data, false)
