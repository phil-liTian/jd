import instance from './instance'
/**
 * @describe: 开票
 * @user: holmes
 * @date: 2023/10/27
 * @params:
 * @return:
 */
export const applyInvoice = (data) => instance('/api/customv2/Park/ApplyInvoice', data)
