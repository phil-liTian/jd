import instance from './instance'
import {customV3BaseUrl, customV3Options} from './apiConfig'

export const applyHJEmployee = data => instance(`${customV3BaseUrl}/HJ/applyHJEmployee`, data, false, customV3Options)

export const hJOfficeConfigList = data => instance(`${customV3BaseUrl}/HJ/HJOfficeConfigList`, data, false, customV3Options)

export const applyHJEmployeeResult = data => instance(`${customV3BaseUrl}/HJ/applyHJEmployeeResult`, data, false, customV3Options)
