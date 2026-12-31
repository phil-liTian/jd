import instance from './instance'
export const getMallCard = (data) => instance('api/user/user/GetMallCard', data)
export const groupamt = (data) => instance('api/customv3/WuShang/groupamt', data, false, {
  'mallIdKey': 'MallID',
})
