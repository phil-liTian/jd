import instance from './instance'
import { customV3Options, customV3BaseUrl } from './apiConfig'
import { getOpenId } from '../extraUtils/getOpenId'
const urls = {
  // 扫码入场
  entryScan: `${customV3BaseUrl}/unlicensed/entry/scan`,
  // 扫码出场
  leaveScan: `${customV3BaseUrl}/unlicensed/leave/scan`,
  // 入场结果查询
  entryResult: `${customV3BaseUrl}/unlicensed/entry/result`,
}



/**
 * @describe: 扫码入场
 * @params: { openId, channelId }
 * @return: Promise
 */
export const entryScan = async (data) => {
  const baseData = {
    openId: (await getOpenId())?.replace(/[-_]/g, '') || '',
  }
  return instance(urls.entryScan, {
    ...data,
    ...baseData,
  }, false, {
    ...customV3Options,
  })
}


/**
 * @describe: 扫码出场
 * @params: { openId, channelId }
 * @return: Promise
 */
export const leaveScan = async (data) => {
  const baseData = {
    openId: (await getOpenId())?.replace(/[-_]/g, '') || '',
  }
  return instance(urls.leaveScan, {

    ...data,
    ...baseData,
  },false, {
    ...customV3Options,
  })
}

/**
 * @describe: 入场结果查询
 * @params: { openId, channelId }
 * @return: Promise
 */
export const entryResult =  async (data) => {
  const baseData = {
    openId: (await getOpenId())?.replace(/[-_]/g, '') || '',
  }
  return instance(urls.entryResult, {
    ...data,
    ...baseData,
  }, false, {
    ...customV3Options,
  })
}