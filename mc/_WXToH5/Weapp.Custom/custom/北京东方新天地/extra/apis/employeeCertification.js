import instance from './instance'

export const getCompanyList = data => instance('api/customv2/DFXTD/GetCompanies', data)

export const postAudit = data => instance('api/customv2/DFXTD/PostAudit', data)
export const getUserAuditInfo = (data) => instance('api/customv2/DFXTD/GetUserAuditInfo', data)
