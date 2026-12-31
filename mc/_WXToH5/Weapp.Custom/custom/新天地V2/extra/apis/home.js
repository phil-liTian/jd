import instance from './instance'

const uris = {
  getXTDComponents: 'api/custom/xtd/GetXTDComponents',
}
/**
 * @describe: 获取头部组件配置
 * @user: holmes
 * @date: 2022/3/28
 * @params:
 * @return:
 */

export const getXTDComponents = function(data) {
  return instance(uris.getXTDComponents, data, true, 'MallID')
}
