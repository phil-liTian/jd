import { customV3Options, customV3BaseUrl } from './apiConfig'
import instance from './instance'
export const queryMemberVerify = data => instance(`${customV3BaseUrl}/LJSG/QueryMemberVerify`, data, true, customV3Options)