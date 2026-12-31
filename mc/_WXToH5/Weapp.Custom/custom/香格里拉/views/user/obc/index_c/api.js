import instance from '../../../../extra/apis/instance'
const baseUrl = 'api/customv3/'
export const userRegisterInitData = (data) => instance(`${baseUrl}XGLL/userRegisterInitData`, data, false,{
  mallIdKey: 'MallID',
})


/**
 * @describe: 获取用户信息
 * @user: holmes
 * @date: 2023/6/6
 * @return:
 * @param { string } src 字符串
 */
export const userInitData = (data) => instance(`${baseUrl}xgll/userInitData`, data, false,{
  mallIdKey: 'MallID',
})
