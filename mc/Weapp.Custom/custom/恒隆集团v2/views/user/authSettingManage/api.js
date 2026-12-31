import instance from '../../../extra/apis/instance'
/**
 * @describe: 同意配置
 * @user: holmes
 * @date: 2023/7/31
 * @params:
 * @return:
 */
export const getUserAgreementConfig =  (data) => instance('api/user/Agreement/GetUserAgreementConfig', data)
