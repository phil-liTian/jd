import instance from '../../../extra/apis/instance'

export const getCategoryList = (data) => instance('api/content/Category/GetList?_type=3', data)
export const getList = (data) => instance('api/content/article/GetList?_type=3', data)
