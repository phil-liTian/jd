
import instance from './instance'
import api from '../../utils/config/api'

export const isUploadUserInfo = data => instance(`${api.ApiRootUrl_User}user/IsUploadUserInfo`, data, false)


export const registerPosTicket = data => instance(`${api.ApiRootUrl_User}user/RegisterPosTicket`, data, false)

export const applyRecordRevoke = data => instance(`${api.ApiRootUrl_User}user/ApplyRecordRevoke`, data, true)