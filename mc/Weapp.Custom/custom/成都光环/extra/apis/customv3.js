import { customV3Options, customV3BaseUrl } from './apiConfig'
import instance from './instance'
export const certificationHandler = data => instance(`${customV3BaseUrl}/HuaXi/isOwner`, data, false, customV3Options)