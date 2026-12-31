import instance from './instance'

export const getMallCard = (data) => instance('api/user/User/getMallCard_Encrypt', data, true)
