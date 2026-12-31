import instance from '../instance'

const uris = {
  getMemberUpLevel: 'api/customv2/InCity/GetMemberUpLevel',
}

export const getMemberUpLevel = function getMemberUpLevel(data) {
  return instance(uris.getMemberUpLevel, data, false)
}
