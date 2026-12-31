import instance from '../instance'

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getMallCardUpCondition: 'api/user/User/GetMallCardUpCondition',
}

export const getMallExtentionConfig = function(data) {
  return instance(uris.getMallExtentionConfig, data)
}
export const getUserAndMallCard = function(data) {
  return instance(uris.getUserAndMallCard, data, false)
}
export const getMallCardUpCondition = function(data) {
  return instance(uris.getMallCardUpCondition, data, false)
}
