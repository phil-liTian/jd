import instance from './instance'

const urls = {
  getHomeComponentConfig: 'api/customv3/RenHeng/GetHomeComponentConfig',
  getUserCenterComponentConfig: 'api/customv3/RenHeng/GetUserCenterComponentConfig',
}

/**
 * @describe: 获取分类轮播组件配置
 * @user: holmes
 * @date: 2022/7/7
 * @params:
 * @return:
 */
export const getHomeComponentConfig = data => instance(urls.getHomeComponentConfig, data, false, { mallIdKey: 'MallID' })
/**
 * @describe: 个人中心组件
 * @user: holmes
 * @date: 2022/7/18
 * @params:
 * @return:
 */
export const getUserCenterComponentConfig = data => instance(urls.getUserCenterComponentConfig, data, false, { mallIdKey: 'MallID' })
