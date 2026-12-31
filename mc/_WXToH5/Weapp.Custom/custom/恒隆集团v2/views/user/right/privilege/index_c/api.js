import instance from '../../../../../extra/apis/instance'

export const getAvailablePrivileges =  (data) => instance('api/memberight/user/getAvailablePrivileges', data)
