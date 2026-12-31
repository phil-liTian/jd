import instance from '../instance'
import {customV3BaseUrl, customV3Options} from '../apiConfig'

export const getUserTagList = data => {
  return instance(`${customV3BaseUrl}/Common/GetUserTags`, data, false, customV3Options)
}
