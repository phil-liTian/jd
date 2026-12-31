import instance from './instance'
export const getMallCard = () => instance('api/user/user/GetMallCard')
export const getUserAndMallCard = () => instance('api/user/user/GetUserAndMallCard')
export const getNoticeFavoriteAndCheckinCount = () => instance('api/user/user/GetNoticeFavoriteAndCheckinCount')
