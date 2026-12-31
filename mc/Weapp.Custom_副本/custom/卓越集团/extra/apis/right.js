import instance from './instance'
import {customV3BaseUrl,customV3Options} from './apiConfig'

export const getNewMallCardPreDeCondition = data => instance(`${customV3BaseUrl}/Shared/GetNewMallCardPreDeCondition`,data, false, customV3Options)
