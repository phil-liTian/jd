import instance from '../instance'
const uris = {
  getUserAndMallCard: 'api/custom/Common/GetUserAndMallCard',
  getUserInfo: 'api/user/user/GetUserInfo',
  getUserAndMallCardNew: 'api/user/user/GetUserAndMallCard',
}
export const customGetUserAndMallCard = function customGetUserAndMallCard (data) {
  return instance(uris.getUserAndMallCard, data)
}

export const userInfo = function userInfo (data) {
  return instance(uris.getUserInfo, data)
}

export const getUserAndMallCardNew = function getUserAndMallCardNew (data) {
  return instance(uris.getUserAndMallCardNew, data)
}
