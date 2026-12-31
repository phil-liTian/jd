import instance from '../../../extra/apis/instance'
/**
 * @describe: 获取用户信息
 * @user: holmes
 * @date: 2023/6/6
 * @return:
 * @param { string } src 字符串
 */
export const slcUserInfo = (data) => instance('api/customv3/XGLL/slcUserInfo', data, false,{
  mallIdKey: 'MallID',
})
/**
 * @describe: 绑定
 * @user: holmes
 * @date: 2023/6/6
 * @return:
 * @param { string } src 字符串
 */
export const slcUserBind = (data) => instance('api/customv3/XGLL/slcUserBind', data, false,{
  mallIdKey: 'MallID',
})
export const slcExchangeBind = (data) => instance('api/customv3/XGLL/slcExchangeBind', data, false,{
  mallIdKey: 'MallID',
})
/**
 * @describe: 激活
 * @user: holmes
 * @date: 2023/6/7
 * @return:
 * @param { string } src 字符串
 */
export const slcUserActivite = (data) => instance('api/customv3/XGLL/slcUserActivite', data, false,{
  mallIdKey: 'MallID',
})
/**
 * @describe: 用户状态
 * @user: holmes
 * @date: 2023/6/6
 * @return:
 * @param { string } src 字符串
 */
export const slcUserStatus = (data) => instance('api/customv3/XGLL/slcUserStatus', data, false,{
  mallIdKey: 'MallID',
})
/**
 * @describe: 解绑
 * @user: holmes
 * @date: 2023/6/7
 * @return:
 * @param { string } src 字符串
 */
export const slcUserUnbind = (data) => instance('api/customv3/XGLL/slcUserUnbind', data, false,{
  mallIdKey: 'MallID',
})
