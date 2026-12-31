import instance from '../../../extra/apis/instance'
/**
 * @describe: 积分兑换规则
 * @user: holmes
 * @date: 2023/6/14
 * @return:
 * @param { string } src 字符串
 */
export const exChangeRule = (data) => instance('api/customv3/XGLL/exChangeRule', data, true,{
  mallIdKey: 'MallID',
})

export const doExChange = (data) => instance('api/customv3/XGLL/doExChange', data, true,{
  mallIdKey: 'MallID',
})

