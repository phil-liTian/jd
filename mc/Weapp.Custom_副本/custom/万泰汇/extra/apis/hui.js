/**
* @describe:
* @user: holmes
* @date: 2025/11/25 15:29:07
* @params:
* @return:
*/
import instance from './instance'
const api = require('../../utils/config/api')
console.log('%c ===>', 'font-size:20px;color:#5c5c;', api)

export const getListType3 = function (data) {
  return instance(`${api.ApiRootUrl_Hui_Promotion}GetList?_type=3`, data, false, {
    mallIdKey: 'MallID',
  })
}