import instance from './instance'
export const isPassIdCheck = data => instance('api/paas-custom/CYDYC/IsPassIdCheck', data)
export const getIdCheck = data => instance('api/paas-custom/CYDYC/GetIdCheck', data)
