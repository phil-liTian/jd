import instance from '../instance'

const uris = {
  getMyOrder: 'api/customv2/jywy/MyOrder',
}

export const getMyOrder = function(data) {
  return instance(uris.getMyOrder, data, true)
}
