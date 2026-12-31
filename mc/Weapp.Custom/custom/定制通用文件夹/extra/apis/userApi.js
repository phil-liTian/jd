import instance from './instance'

export const getMallCard = (data) => instance('api/user/User/getMallCard',data,true)

export const mallCardGet = (data) => instance('api/user/MallCard/Get', data, true, {
  isSavePromise: true,
  apiName: 'mallCardGet',
})

export const getUserInfo = data => instance('api/user/user/GetUserInfo', data,false)