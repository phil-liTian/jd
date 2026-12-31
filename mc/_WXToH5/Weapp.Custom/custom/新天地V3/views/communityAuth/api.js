/**
 * 社区身份认证 API
 */
import instance from '../../extra/apis/instance'

const BASE_URL = 'api/customv3/Xtd3IdentityAuth'
const CONFIG_URL = 'api/customv3/Xtd3Community'

/**
 * 获取所有认证类型状态列表
 * 返回3种类型(ruianOwner/ruianOffice/nearbyOffice)的最新状态
 */
export const getStatusList = () =>
  instance(`${BASE_URL}/GetStatusList`, {}, false, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    apiName: 'authGetStatusList',
  })

/**
 * 获取认证状态（单个类型）
 * @param {string} authType  认证类型
 */
export const getStatus = (authType) =>
  instance(`${BASE_URL}/GetStatus`, { AuthType: authType }, false, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    apiName: `authGetStatus_${authType}`,
  })

/**
 * 提交认证申请
 * @param {Object} data
 * @param {string} data.AuthType        认证类型
 * @param {string} data.OfficeBuilding   办公楼宇
 * @param {string} data.CompanyName      公司名称
 * @param {string} [data.CardImage]      名片图片URL
 * @param {string} [data.RealName]       真实姓名
 * @param {string} [data.Mobile]         手机号
 */
export const submitAuth = (data) =>
  instance(`${BASE_URL}/Submit`, data, false, {
    mallIdKey: 'MallID',
    noShowLoading: false,
    apiName: 'authSubmit',
  })

/**
 * 获取认证详情
 * @param {string} authType  认证类型
 */
export const getDetail = (authType) =>
  instance(`${BASE_URL}/GetDetail`, { AuthType: authType }, false, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    apiName: `authGetDetail_${authType}`,
  })

/**
 * 获取申请历史列表
 */
export const getHistory = () =>
  instance(`${BASE_URL}/GetHistory`, {}, false, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    apiName: 'authGetHistory',
  })

/**
 * 获取社区认证页配置卡片列表（后端配置）
 * 返回 poster / nearbyOffice 类型的卡片
 */
export const getConfigList = () =>
  instance(`${CONFIG_URL}/GetConfigList`, {}, false, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    apiName: 'authGetConfigList',
  })

/**
 * 获取周边办公楼宇列表（后端配置，按拼音首字母分组）
 */
export const getBuildingList = () =>
  instance(`${CONFIG_URL}/GetBuildingList`, {}, false, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    apiName: 'authGetBuildingList',
  })
