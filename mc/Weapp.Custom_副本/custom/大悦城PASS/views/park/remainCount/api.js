import instance from '../../../extra/apis/instance'
import {customV3BaseUrl, customV3Options} from '../../../extra/apis/apiConfig'

export const freeSpaceNum = data => instance(`${customV3BaseUrl}/XADYC/freeSpaceNum`, data, false, customV3Options)
