import instance from '../../../extra/apis/instance'

export const getList = (data) => instance('api/content/article/GetList?_type=3', data)
