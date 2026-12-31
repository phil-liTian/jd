import instance from './instance'
import { customV3Options } from './apiConfig'

const urls = {
  getNodeCarInfo: 'api/customv3/Park/GetNodeCarInfo',
  getParkID: 'api/park/Park/GetParkID',
}

/**
 * @describe: keytop 车牌查询（后端代理，customv3 接口）
 * @params: { channelId, pid }
 *   - channelId: 停车场通道ID（对应 keytop nodeId）
 *   - pid: 第三方车场ID（即 keytop parkId 值，字段名沿用后端契约）
 * @return: Promise<ApiRes<{ carPlateNum: string }>>
 */
export const getNodeCarInfo = (data) =>
  instance(urls.getNodeCarInfo, data, false, {
    ...customV3Options,
    apiName: 'getNodeCarInfo',
    notShowError: true,
  })

/**
 * @describe: 第三方车场ID(parkId) → 猫酷车场ID(pid) 转换
 * @params: { parkId }
 *   - parkId: 第三方车场ID（作为 ParkCode 传入）
 * @return: Promise<ApiRes<number>>  res.d 即猫酷 pid
 */
export const getParkID = (data) =>
  instance(urls.getParkID, { ParkCode: data.parkId }, false, {
    ...customV3Options,
    notShowError: true,
  })
