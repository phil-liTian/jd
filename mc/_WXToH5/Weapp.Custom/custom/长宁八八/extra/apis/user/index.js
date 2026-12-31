import instance from '../instance'
const uris = {
  getUserAndMallCard: 'api/custom/Common/GetUserAndMallCard',
}
export const customGetUserAndMallCard = function customGetUserAndMallCard(data) {
  return instance(uris.getUserAndMallCard, data)
}
