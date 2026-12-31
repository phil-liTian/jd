import instance from './instance'

export const getDetail = data => instance('api/content/article/getdetail?_type=3', data, false, {
  noShowLoading: true,
})
