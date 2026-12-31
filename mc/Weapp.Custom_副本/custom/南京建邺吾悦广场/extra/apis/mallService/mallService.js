import instance from '../instance'

const uris = {
  getMallService: 'api/customv2/JYWY/GetMallService',
}

export const getMallService = function(data) {
  return instance(uris.getMallService, data, true)
}
