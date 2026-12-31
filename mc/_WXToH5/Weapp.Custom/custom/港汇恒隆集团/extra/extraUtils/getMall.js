import {getMallExtentionConfig} from '../apis/common'
import {getCustomUserInfo} from '../apis/user'
import {getCookie} from '../../utils/common'
/**
 * @describe: 获取商场列表配置
 * @user: holmes
 * @date: 2023/8/15
 * @params:
 * @return:
 */
export const getMallInfoList = async function () {
  const {mallInfoList} = getApp().globalData
  if(mallInfoList) {
    return mallInfoList
  }
  try {
    const res = await getMallExtentionConfig({
      ConfigKey: wx.getAccountInfoSync().miniProgram.envVersion ===  'release' ? 'Custom_HL_MallInfoList' : 'Custom_HL_MallInfoList_test',
      MallId: 10000,
    })
    if(!res.d) {
      return []
    }
    const infoList = JSON.parse(res.d.ConfigValue || '[]')
    if(infoList?.length > 0) {
      getApp().globalData.mallInfoList = infoList
      return  infoList
    }
    return []
  }catch (e) {
    throw new Error(e)
  }
}

/**
 * @describe: 获取商场列表
 * @user: holmes
 * @date: 2023/8/15
 * @params:
 * @return:
 */
export const getMallList = async function () {
  try {
    const mallInfo = await getMallInfoList()
    return mallInfo.reduce((res, n) => res.concat(n.Mall), [])
  }catch (e) {
    throw new Error(e)
  }
}

/**
 * @describe: 获取当前商场详情
 * @user: holmes
 * @date: 2023/8/15
 * @params:
 * @return:
 */
export const getCurrentMall = async function () {
  try {
    const list = await getMallList()
    const {mallId} = getApp().globalData
    return list.find(n => mallId === n.MallId)
  }catch (e) {
    throw new Error(e)
  }
}

/**
 * @describe: 获取所属商场
 * @user: holmes
 * @date: 2023/8/15
 * @params:
 * @return:
 */
export const getMainMall = async function () {
  const globalData = getApp().globalData

  const token = getCookie('_token')
  const mainMall = globalData.mainMall?.[token]
  if(mainMall) {
    return mainMall
  }
  try {
    const [userInfoRes, mallList] = await Promise.all([getCustomUserInfo() , getMallList()])
    if(!userInfoRes.d) {
      return Promise.reject(userInfoRes)
    }
    const remark20 = userInfoRes?.d?.Remark20
    const mainMall = mallList.find(n => n.MallId === +remark20)
    if(!globalData.mainMall) {
      globalData.mainMall = {
        [token]: mainMall,
      }
    }else {
      globalData.mainMall[token] = mainMall
    }
    return mainMall
  }catch (e) {
    return Promise.reject(e)
  }
}
