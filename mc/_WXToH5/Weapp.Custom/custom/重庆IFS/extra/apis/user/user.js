import instance from '../instance'

const uri = {
  getMallCardUpConditionStandard: 'api/user/User/GetMallCardUpCondition',
}

export const getMallCardUpConditionStandard = data => {
  return instance(uri.getMallCardUpConditionStandard, data)
}
export const getNewMallCardPreDeCondition = data => {
  return instance('api/customv3/Shared/GetNewMallCardPreDeCondition', data, true)
}
