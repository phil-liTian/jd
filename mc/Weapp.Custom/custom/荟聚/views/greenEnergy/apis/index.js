import instance from '../../../extra/apis/instance'
import { customV3BaseUrl, customV3Options } from '../../../extra/apis/apiConfig'

let themeConfigPromise = null

/**
* @describe: 绿能 https://yapi.mallcoo.cn/project/411/interface/api/53299
* @user: holmes
* @date: 2024/07/23 17:13:56
* @params:
* @return:
*/


export const getTaskList = data => instance(`${customV3BaseUrl}/HJEnergy/GetTaskList`,data, false, {
  ...customV3Options,
})

export const getUserEnergyInfo = (data,config = {}) => instance(`${customV3BaseUrl}/HJEnergy/GetUserEnergyInfo`,data, false, {
  ...customV3Options,
  ...config,
  apiName: 'getUserEnergyInfo',
  isSavePromise: !config.noCache,
  cache: 1000,
})


export const getConsumptionTaskList = data => instance(`${customV3BaseUrl}/HJEnergy/GetConsumptionTaskList`,data, true, {
  ...customV3Options,
  apiName: 'getConsumptionTaskList',
  isSavePromise: true,
})

export const getAvailableEnergy = (data) => instance(`${customV3BaseUrl}/HJEnergy/GetAvailableEnergy`,data, false, {
  ...customV3Options,
  noShowLoading: true,
})

export const getGreenEnergyThemeConfig = data =>  {
  if (!themeConfigPromise) {
    themeConfigPromise = instance(`${customV3BaseUrl}/HJEnergy/GetGreenEnergyConfig`, data, false, {
      ...customV3Options,
      apiName: 'GetGreenEnergyConfig',
      isSavePromise: true,
    })
  }
  return themeConfigPromise
}
export const getGreenEnergyConfig = data => instance(`${customV3BaseUrl}/HJEnergy/GetGreenEnergyConfig`, data, false, {
  ...customV3Options,
  apiName: 'GetGreenEnergyConfig',
  isSavePromise: true,
})




export const getTaskDetail = data => instance(`${customV3BaseUrl}/HJEnergy/GetTaskDetail`,data, false, {
  ...customV3Options,
})
export const completeTask = (data, options = {}) => instance(`${customV3BaseUrl}/HJEnergy/CompleteTask`,data, options.noShowError || false, {
  ...customV3Options,
  noShowLoading: options.noShowLoading,
})


export const receiveEnergy = data => instance(`${customV3BaseUrl}/HJEnergy/ReceiveEnergy`,data, false, {
  ...customV3Options,
})
export const getActivityGuide = data => instance(`${customV3BaseUrl}/HJEnergy/GetActivityGuide`,data, false, {
  ...customV3Options,
})
export const getUserCarbonList = data => instance(`${customV3BaseUrl}/HJEnergy/GetUserCarbonList`,data, false, {
  ...customV3Options,
})

export const getTaskProgressList = data => instance(`${customV3BaseUrl}/HJEnergy/GetTaskProgressList`,data, false, {
  ...customV3Options,
})

export const getInviteTaskDetail = data => instance(`${customV3BaseUrl}/HJEnergy/GetInviteTaskDetail`,data, false, {
  ...customV3Options,
})

export const getInviteList = data => instance(`${customV3BaseUrl}/HJEnergy/GetInviteList`,data, false, {
  ...customV3Options,
})
export const inviteNewHelp = data => instance(`${customV3BaseUrl}/HJEnergy/InviteNewHelp`,data, false, {
  ...customV3Options,
})

export const hasHelp = (data,options = {}) => instance(`${customV3BaseUrl}/HJEnergy/HasHelp`,data, true, {
  ...customV3Options,
  ...options,
})
export const getInvitedUser = data => instance(`${customV3BaseUrl}/HJEnergy/GetInvitedUser`,data, true, {
  ...customV3Options,
})
export const getEnergyRankList = data => instance(`${customV3BaseUrl}/HJEnergy/GetEnergyRankList`,data, true, {
  ...customV3Options,
})
export const getTaskAssociationList = data => instance(`${customV3BaseUrl}/HJEnergy/GetTaskAssociationList`, data, false, {
  ...customV3Options,
})
export const getWeChatStepInfo = data => instance(`${customV3BaseUrl}/HJEnergy/GetWeChatStepInfo`, data, false, {
  ...customV3Options,
})
export const getUserEnergyList = data => instance(`${customV3BaseUrl}/HJEnergy/GetUserEnergyList`, data, false, {
  ...customV3Options,
})
export const certificateInterfacesMK = data => instance(`${customV3BaseUrl}/HJEnergy/certificateInterfacesMK`, data, false, {
  ...customV3Options,
})
export const exchangeSapling = data => instance(`${customV3BaseUrl}/HJEnergy/ExchangeSapling`, data, false, {
  ...customV3Options,
})
export const getExchangeList = data => instance(`${customV3BaseUrl}/HJEnergy/GetExchangeList`, data, false, {
  ...customV3Options,
})
export const exchangeCarbon = data => instance(`${customV3BaseUrl}/HJEnergy/ExchangeCarbon`, data, false, {
  ...customV3Options,
})
export const exchangeBonus = data => instance(`${customV3BaseUrl}/HJEnergy/ExchangeBonus`, data, false, {
  ...customV3Options,
})
export const exchangeFund = data => instance(`${customV3BaseUrl}/HJEnergy/ExchangeFund`, data, false, {
  ...customV3Options,
})
export const getMyEnergyRank = data => instance(`${customV3BaseUrl}/HJEnergy/GetMyEnergyRank`, data, false, {
  ...customV3Options,
})
export const getUserEnergyDetail = data => instance(`${customV3BaseUrl}/HJEnergy/GetUserEnergyDetail`, data, false, {
  ...customV3Options,
})
export const getOfficeMember = data => instance(`${customV3BaseUrl}/HJEnergy/GetOfficeMember`, data, false, {
  ...customV3Options,
})
export const getEnergyTreeConfig = data => instance(`${customV3BaseUrl}/HJEnergy/GetEnergyTreeConfig`, data, false, {
  ...customV3Options,
})
export const receiveEnergyV2 = data => instance(`${customV3BaseUrl}/HJEnergy/ReceiveEnergyV2`, data, false, {
  ...customV3Options,
})
export const getTreeSaplingPop = data => instance(`${customV3BaseUrl}/HJEnergy/GetTreeSaplingPop`, data, false, {
  ...customV3Options,
})
export const popConfirm = data => instance(`${customV3BaseUrl}/HJEnergy/PopConfirm`, data, false, {
  ...customV3Options,
})

// 查询绿能清零提示
export const getClearTip = data => instance(`${customV3BaseUrl}/HJEnergy/GetClearTip`, data, true, {
  ...customV3Options,
  noShowLoading: true,
})
