import instance from '../../extra/apis/instance'
const customV3Options = {
  mallIdKey: 'MallID',
}

/**
 * @describe: 获取用户状态
 * @user: holmes
 * @date: 2023/11/6
 * @params:
 * @return:
 */
export const getUserAuditInfo = (data) => instance('api/customv2/YiDiGang/GetUserAuditInfo', data)
export const isCompanyInside = (data, isShowLoading) => instance('api/customv3/YiDiGang/IsCompanyInside', data, false,{
  customV3Options,
  noShowLoading: !isShowLoading,
})
export const getMonthConfig = (data) => instance('api/customv3/YiDiGang/getMonthConfig', data, false,customV3Options)
/**
 * @describe: 获取月租类型
 * @user: holmes
 * @date: 2023/11/13
 * @params:
 * @return:
 */
export const getUserType = (data) => instance('api/customv3/YiDiGang/getUserType', data, false,customV3Options)
export const getUserTypeById = (data, isShowLoading) => instance('api/customv3/YiDiGang/getUserTypeById', {
  validate: false,
  ...data,
}, false,{
  ...customV3Options,
  noShowLoading: !isShowLoading,
})
/**
 * @describe: 申请
 * @user: holmes
 * @date: 2023/11/14
 * @params:
 * @return:
 */
export const applyMonthCard = (data) => instance('api/customv3/YiDiGang/ApplyMonthCard', data, false,customV3Options)
