import { customV3BaseUrl, customV3Options } from './apiConfig'
import instance from './instance'


export const getActivity = data => instance(`${customV3BaseUrl}/Owner/GetActivity`, data, true, customV3Options)
export const upgradeOneCard = data => instance(`${customV3BaseUrl}/Owner/UpgradeOneCard`, data, true, customV3Options)
export const getUserTagList = data => instance(`${customV3BaseUrl}/Common/GetUserTags`, data, false, customV3Options)