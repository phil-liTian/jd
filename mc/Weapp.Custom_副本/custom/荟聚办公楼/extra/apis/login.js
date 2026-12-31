import instance from './instance'
import { customV3BaseUrl, customV3Options } from './apiConfig'

export const asyncCreateMember = data => instance(`${customV3BaseUrl}/HJ/asyncCreateMember`, data, false, customV3Options)

