import instance from './instance'

const uris = {
  getHomePageList: '/api/customv2/IFS/HomePageList',
  getMallConfig: 'api/home/mall/get',
  getIconList: 'api/custom/Common/GetIconList',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getHomePageList = function getHomePageList(data, config) {
  return instance(uris.getHomePageList, data, true, {}, config)
}
/**
 * @describe: 商场配置
 * @user: holmes
 * @date: 2022/4/27
 * @params:
 * @return:
 */

export const getMallConfig = function getMallConfig(data, config) {
  return instance(uris.getMallConfig, data, false, {}, config)
}
/**
 * @describe: 定制图标管理
 * @user: holmes
 * @date: 2022/5/20
 * @params:
 * @return:
 */

export const getIconList = (data, config) => instance(uris.getIconList, data, true, {}, config)
