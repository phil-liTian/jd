import instance from './instance'
import { customV3BaseUrl, customV3Options } from './apiConfig'

/**
 * 获取型动计划活动
 * @param {object} data 
 * @param {number} data.id 活动ID
 * @returns {Promise<{
 *   bizCode: number,
 *   msg: string,
 *   data: {
 *     Categories: Array<{
 *       DisplayName: string,
 *       Id: number,
 *       Name: string,
 *       Sort: number
 *     }>,
 *     EndTime: string,
 *     Levels: Array<{
 *       Image: string,
 *       MedalId: number,
 *       Name: string,
 *       SkinIndex: number,
 *       NeedMedal: boolean
 *     }>,
 *     Name: string,
 *     Rule: string,
 *     ShareImage: string,
 *     ShareTitle: string,
 *     StartTime: string,
 *     Status: number
 *   }
 * }>}
 */
export const getActivity = data =>
  instance(`${customV3BaseUrl}/TH/Xingdong/GetActivity`, data, true,  {
    ...customV3Options,
    noShowLoading: true,
  })

/**
 * 根据活动ID和等级ID获取分类列表
 * @param {object} data
 * @param {number} data.activityId 活动ID
 * @param {number} data.level 等级ID
 * @returns {Promise<{
 *   bizCode: number,
 *   msg: string,
 *   data: Array<{
 *     ActivityId: number,
 *     ActivityName: string,
 *     Icon: string,
 *     Level: number,
 *     LevelName: string,
 *     Name: string,
 *     Rank: number,
 *     Status: number,
 *     Type: number
 *   }>
 * }>}
 */
export const getCategoryListByActivityAndLevel = data =>
  instance(`${customV3BaseUrl}/TH/Xingdong/GetCategoryListByActivityAndLevel`, data, false, {
    ...customV3Options,
    noShowLoading: true,
  })

/**
 * 根据分类ID获取权益信息
 * @param {object} data
 * @param {number} data.categoryId 分类ID
 * @param {number} data.pageIndex 页索引，从1开始
 * @param {number} data.pageSize 每页数量，最小为1
 * @param {number} data.prePageIndex 上一次的页索引，可以与当前页索引相同
 * @param {number} [data.lastId] 上一次所在页的最后一条数据id
 * @returns {Promise<{
 *   bizCode: number,
 *   msg: string,
 *   data: {
 *     data: Array<{
 *       CategoryId: number,
 *       CategoryName: string,
 *       CouponId: number,
 *       CouponName: string,
 *       Description: string,
 *       Icon: string,
 *       IsShow: boolean,
 *       MonthlyLimit: number,
 *       Name: string,
 *       PutInTime: string,
 *       Rank: number,
 *       SendCouponCount: number,
 *       Status: number, 1启用 2 禁用
 *       StockCount: number,
 *       Type: number,
 *       UsableCount: number
 *     }>,
 *     pageIndex: number,
 *     pageSize: number,
 *     totalCount: number
 *   }
 * }>}
 */
export const getRightsByCategory = data =>
  instance(`${customV3BaseUrl}/TH/Xingdong/GetRightsByCategory`, data, false,  {
    ...customV3Options,
    noShowLoading: true,
  })

/**
 * 领取券
 * @param {object} data
 * @param {number} data.RightsId 权益ID
 * @param {string} data.OpenId openid
 * @param {string} data.MiniOpenId miniOpenId
 * @returns {Promise<{
 *   bizCode: number,
 *   msg: string,
 *   data: string
 * }>}
 */
export const receiveCoupon = data =>
  instance(`${customV3BaseUrl}/TH/Xingdong/ReceiveCoupon`, data, false,  {
    ...customV3Options,
    noShowLoading: true,
    noShowError: true,
  })

/**
 * 获取权益详情
 * @param {object} data
 * @param {number} data.id 权益ID
 * @returns {Promise<{
 *   bizCode: number,
 *   msg: string,
 *   data: {
 *     Id: number,
 *     Name: string,
 *     Description: string,
 *     Introduction: string,
 *     Icon: string,
 *     Type: number,
 *     CategoryId: number,
 *     CategoryName: string
 *   }
 * }>}
 */
export const getRightsDetail = data =>
  instance(`${customV3BaseUrl}/TH/Xingdong/GetRightsDetail`, data, false, {
    ...customV3Options,
    noShowLoading: true,
  })


/**
 * @describe: 获取勋章分组任务列表
 * @user: holmes
 * @date: 2023/5/8
 * @return:
 * @param { string } src 字符串
 */
export const getMedalListByUserID = data => instance('api/medal/medalClassify/getListByUserId', data, false,  {
  noShowLoading: true,
})

/**
 * 获取勋章详情
 * @param {object} data
 * @param {number} data.medalId 勋章ID
 * @returns {Promise<{
 *   bizCode: number,
 *   msg: string,
 *   data: {
 *     id: number,
 *     name: string,
 *     photo: string,
 *     photoType: number,
 *     greyPhoto: string,
 *     desc: string,
 *     remark: string,
 *     expireTime: string,
 *     showEndTime: string,
 *     hasObtained: boolean,
 *     obtainedCount: number,
 *     showAcquireNum: boolean,
 *     shareBanner: string,
 *     medalDescImg: string,
 *     missionList: Array<{
 *       missionID: number,
 *       missionName: string,
 *       missionDesc: string,
 *       missionStatus: number,
 *       missionUrl: string,
 *       showProgress: boolean,
 *       progressCount: number,
 *       targetCount: number,
 *       unitType: string,
 *       photo: string,
 *       sort: number,
 *       missionDisplayForm: string
 *     }>,
 *     type: number,
 *     level: number,
 *     showAcquireTime: boolean,
 *     acquireTime: string,
 *     previousMedal: {
 *       id: number,
 *       name: string,
 *       photo: string,
 *       photoType: number,
 *       greyPhoto: string,
 *       desc: string,
 *       remark: string,
 *       expireTime: string,
 *       showEndTime: string,
 *       hasObtained: boolean,
 *       obtainedCount: number,
 *       showAcquireNum: boolean,
 *       shareBanner: string,
 *       medalDescImg: string,
 *       missionList: any,
 *       type: number,
 *       level: number,
 *       showAcquireTime: boolean,
 *       acquireTime: string,
 *       previousMedal: any,
 *       nextMedal: any,
 *       hasEnded: any,
 *       isShare: boolean
 *     },
 *     nextMedal: any,
 *     hasEnded: any,
 *     isShare: boolean
 *   }
 * }>}
 */
export const getMedalDetail = data =>
  instance('api/medal/medal/getMedalDetail', data, false,  {
    noShowLoading: true,
  })