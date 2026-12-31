import instance from './instance'
import { customV3BaseUrl, customV3Options } from './apiConfig'

const getParkExtendListUrl = `${customV3BaseUrl}/ZhongHuan/Park/GetParkExtendList`

/**
 * 获取启用的停车场配置列表
 * @param {{ParkName?: string}} data 请求参数
 * @returns {Promise}
 */
export const getParkExtendList = data => instance(
  getParkExtendListUrl,
  data,
  false,
  {
    ...customV3Options,
    noShowLoading: true,
  }
)
