import instance from './instance'
import {customV3Options, customV3BaseUrl} from './apiConfig'
export const getMallCard = data => instance('api/user/MallCard/Get', data)
export const getStafferCard = data => instance(`${customV3BaseUrl}/IFC/GetStafferCard`,data, false, customV3Options)


export const stafferAuth = data =>
  instance(`${customV3BaseUrl}/IFC/StafferAuth`, data, false, customV3Options)
export const stafferRefresh = data =>
  instance(`${customV3BaseUrl}/IFC/StafferRefresh`, data, false, customV3Options)
