import instance from  './instance'
export const getMemberCardConfig = data=> instance('api/custom/common/GetMemberCardConfig', data, false)
