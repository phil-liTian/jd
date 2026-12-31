import instance from './instance'

const CUSTOM_V3_BASE_URL = 'api/customv3'

// 公共请求参数：MallID（商场 ID）
const baseOptions = {
  mallIdKey: 'MallID',
  // baseUrl: 'http://localhost:8082',
}

/**
 * 查询 Tab 配置（树形结构：Tab -> ItemList）
 * @describe: POST /SYTGL/GetTabConfig
 * @params: { MallID }
 * @return: res.d.data[] => [{ ID, TabName, ItemList: [{ ID, ImageUrl, Title, SubTitle, Link }] }]
 */
export const getTabConfig = function (data) {
  return instance(`${CUSTOM_V3_BASE_URL}/SYTGL/GetTabConfig`, data, false, baseOptions)
}

/**
 * 查询车场聚合页配置（图片与跳转列表）
 * @describe: POST /SYTGL/GetParkingAggConfig
 * @params: { MallID }
 * @return: res.d.data[] => [{ ID, ImageUrl, Link }]
 */
export const getParkingAggConfig = function (data) {
  return instance(`${CUSTOM_V3_BASE_URL}/SYTGL/GetParkingAggConfig`, data, false, baseOptions)
}


export const getMallExtentionConfig = function (data) {
  return instance('api/custom/MallExtentionConfig/GetMallExtentionConfig', data, true)
}