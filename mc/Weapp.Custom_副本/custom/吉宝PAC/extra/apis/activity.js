import instance from './instance'

const baseUrl = getApp().globalData.ApiRootUrl_Hui
export const getActivityInfoV2 = data => instance(`${baseUrl}Activity/GetActivityInfoV2`, data)

export const getSessionList = function getSessionList (data,configs) {
  return instance(`${baseUrl}Customized/getSessionList`, data, false, configs)
}
export const getChoiseSessionList = function getSessionList (data,configs) {
  return instance(`${baseUrl}Activity/GetChoiseSessionList`, data, true, configs)
}
