import instance from './instance'
import {customV3BaseUrl, customV3Options} from './apiConfig'

export const realNameStatus = data => instance(`${customV3BaseUrl}/BJGM/realNameStatus`, data, true,customV3Options)
export const realNameVerify = data => instance(`${customV3BaseUrl}/BJGM/realNameVerify`, data, false, {
  ...customV3Options,
  noShowLoading: true,
})
