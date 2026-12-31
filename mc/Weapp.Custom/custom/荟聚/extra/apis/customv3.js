import { customV3Options, customV3BaseUrl } from './apiConfig'
import instance from './instance'
export const getYiJiaContentLivat = data => instance(`${customV3BaseUrl}/HJ/GetYiJiaContentLivat`, data, false, customV3Options)

export const consentHandler = data => instance(`${customV3BaseUrl}/HJ/Consent`, data, false, customV3Options)
export const getConsent = data => instance(`${customV3BaseUrl}/HJ/GetConsent`, data, false, customV3Options)