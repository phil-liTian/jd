import instance from './instance'
import { customV3BaseUrl, customV3Options } from './apiConfig'

export const getCouponList = data => instance(`${customV3BaseUrl}/HJ/getCouponList`, data, false, customV3Options)

export const consentHandler = data => instance(`${customV3BaseUrl}/HJ/Consent`, data, false, customV3Options)
export const getConsent = data => instance(`${customV3BaseUrl}/HJ/GetConsent`, data, false, customV3Options)