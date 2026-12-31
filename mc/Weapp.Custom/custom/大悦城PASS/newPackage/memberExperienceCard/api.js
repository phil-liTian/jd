import instance from '../../extra/apis/instance'
import {customV3BaseUrl, customV3Options} from '../../extra/apis/apiConfig'

export const getActivityDetail = data => instance(`${customV3BaseUrl}/experience/getActivityDetail`, data, false) //活动详情
export const claimExperienceCard = data => instance(`${customV3BaseUrl}/experience/claimExperienceCard`, data, false) //兑换活动
