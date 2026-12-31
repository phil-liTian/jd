import instance from  './instance'

export const getGradeChangeRuleListV2 = data=> instance('api/user/User/GetGradeChangeRuleListV2', data, false)
export const getMallCardUpCondition = data=> instance('api/user/User/GetMallCardUpCondition', data, false)
