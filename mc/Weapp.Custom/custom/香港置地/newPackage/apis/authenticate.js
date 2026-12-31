import instance from '../../extra/apis/instance'
import { customV3BaseUrl, customV3Options } from '../../extra/apis/apiConfig'

export const getBindList = data => instance(`${customV3BaseUrl}/XAJRC/bindData`, data, false, customV3Options)

export const removeTag = data => instance(`${customV3BaseUrl}/XAJRC/removeTag`, data, true, customV3Options)

export const bindAddTag = data => instance(`${customV3BaseUrl}/XAJRC/bindAddTag`, data, true, customV3Options)

export const applyQrCode = data => instance(`${customV3BaseUrl}/XAJRC/applyQrCode`, data, false, customV3Options)