import instance from '../../../extra/apis/instance'

export const getTransactionHistory = (data) => instance('api/custom/hl/GetTransactionHistory', data)
