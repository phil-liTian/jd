import instance from '../instance'
import { getUserAndMallCard } from '../user/index'
// https://yapi.mallcoo.cn/project/411/interface/api/28915

const baseUrl = 'api/customv3/XTD/GreenIntegral/'
const baseOptions = [false, 'MallID']
/* 首页配置 */
export const getGreenPage = data => instance(`${baseUrl}GetGreenPage`, data, ...baseOptions)
/* 获取可以领取的绿心 */
export const getCanReceiveIntegral = data => instance(`${baseUrl}GetCanReceiveIntegral`, data, ...baseOptions)
/* 捐献排行榜 */
export const getContributeRankingList = data => instance(`${baseUrl}GetContributeRankingList`, data, ...baseOptions)
/*  积分排行榜 */
export const getGreenIntegralRankingList = data => instance(`${baseUrl}GetGreenIntegralRankingList`, data, ...baseOptions)
/* 获取用户信息（NickName/Avatar 优先取 getUserAndMallCard，更准确） */
export const getGreenUserInfo = data => {
  return Promise.all([
    instance(`${baseUrl}GetGreenUserInfo`, data, ...baseOptions).catch(() => null),
    getUserAndMallCard().catch(() => null),
  ]).then(([greenRes, cardRes]) => {
    const cardData = (cardRes && cardRes.d) || {}
    const green = greenRes || {}
    const greenData = (green.d && green.d.data) || {}
    return {
      ...green,
      d: {
        ...(green.d || {}),
        data: {
          ...greenData,
          NickName: cardData.NickName || greenData.NickName || '',
          Avatar: cardData.Avatar || greenData.Avatar || '',
        },
      },
    }
  })
}
/* 获取绿心兑换规则 */
export const getGreenIntegralExchangeRule = data => instance(`${baseUrl}GetGreenIntegralExchangeRule`, data, ...baseOptions)
/* 获取积分明细列表 */
export const getGreenIntegralChangeRecord = data => instance(`${baseUrl}GetGreenIntegralChangeRecordList`, data, ...baseOptions)
/* 获取积分明细 */
export const getGreenIntegralChangeRecordDetail = data => instance(`${baseUrl}GetGreenIntegralChangeRecord`, data, ...baseOptions)
/* 积分兑券 */
export const greenIntegralExchange = data => instance(`${baseUrl}GreenIntegralExchange`, data, ...baseOptions)
/* 证书列表 */
export const getDonationCertificateList = data => instance(`${baseUrl}GetDonationCertificateList`, data, ...baseOptions)
/* 获取捐赠活动列表 */
export const getDonationProjectList = data => instance(`${baseUrl}GetDonationProjectList`, data, ...baseOptions)
/* 捐赠活动详情 */
export const getDonationProject = data => instance(`${baseUrl}GetDonationProject`, data, ...baseOptions)
/* 捐赠 */
export const donateSubmit = data => instance(`${baseUrl}Donate`, data, ...baseOptions)
/* 商户列表 */
export const getGreenConventionShopList = data => instance(`${baseUrl}GetGreenConventionShopList`, data, ...baseOptions)
/* 商户详情 */
export const getGreenConventionShop = data => instance(`${baseUrl}GetGreenConventionShop`, data, ...baseOptions)
/* 商户列表banner */
export const GetGreenConventionShopPageConfig = data => instance(`${baseUrl}GetGreenConventionShopPageConfig`, data, ...baseOptions)
/* 公约商户名称 */
export const getGreenConventionShopNameList = data => instance(`${baseUrl}GetGreenConventionShopNameList`, data, ...baseOptions)
/* 领取绿心 */
export const receiveIntegral = data => instance(`${baseUrl}ReceiveIntegral`, data, ...baseOptions)
/* 领取攻略 */
export const getGreenStrategyPage = data => instance(`${baseUrl}getGreenStrategyPage`, data, ...baseOptions)
/* 个人中心配置 */
export const getGreenCenterPage = data => instance(`${baseUrl}GetGreenCenterPage`, data, ...baseOptions)
/* 获取积分换礼全局配置 */
export const getGreenGiftPageConfig = data => instance(`${baseUrl}GetGreenGiftPageConfig`, data, ...baseOptions)
/* 获取活动全局配置 */
export const getGreenActivityPageConfig = data => instance(`${baseUrl}GetGreenActivityPageConfig`, data, ...baseOptions)
/* 获取金额兑换比例 */
export const getAmountExchangeRule = data => instance(`${baseUrl}GetAmountExchangeRule`, data, ...baseOptions)