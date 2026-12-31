import request from '@/utils/request'
import config from '@/utils/config'
import type { 
  MedalFormData, 
  MallMedal, 
  MedalActivityDetail, 
  SamePeriodData, 
  CardLevelModel 
} from './etypes'

// 获取商场勋章列表
export const getMallMedals = (mallId: number) => {
  return request<any, MallMedal[]>({
    url: `/api/shopping/MemberActivity/GetMallMedals?mallId=${mallId}`,
    method: 'post'
  })
}

// 保存勋章活动
export const saveMedalActivity = (data: MedalFormData, mallId: number) => {
  return request<any, any>({
    url: `/api/shopping/MemberActivity/Save?mallId=${mallId}`,
    method: 'post',
    data:{...data,mallId}
  })
}

// 获取勋章活动详情
export const getMedalActivity = (activityId: number, mallId: number) => {
  return request<any, MedalActivityDetail>({
    url: `/api/shopping/MemberActivity/GetInfo?mallId=${mallId}`,
    method: 'post',
    data: { ActivityId: activityId,mallId }
  })
}

// 保存会员权益活动
export const saveMemberActivity = (data: MedalFormData, mallId: number) => {
  return request<any, any>({
    url: `/api/shopping/MemberActivity/SaveMemebrAct?mallId=${mallId}`,
    method: 'post',
    data:{...data,mallId}
  })
}

// 获取会员权益活动详情
export const getMemberActivity = (activityId: number, mallId: number) => {
  return request<any, MedalActivityDetail>({
    url: `/api/shopping/MemberActivity/GetMemberAct?mallId=${mallId}`,
    method: 'post',
    data: { ActivityId: activityId,mallId }
  })
}

// 获取相同时期参与的商品与商户
export const getSamePeriod = (data: any, mallId: number) => {
  return request<any, SamePeriodData>({
    url: `/api/shopping/MemberActivity/GetSamePeriod?mallId=${mallId}`,
    method: 'post',
    data
  })
}

// 获取卡级
export const getCardLevel = (mallId: number) => {
  return request<any, CardLevelModel>({
    url: `/api/shopping/mallconfig/GetCardLevel?mallId=${mallId}`,
    method: 'post',
    data: {}
  })
}

// 获取商户列表（按业态分组）
export const getShopItems = (mallId: number) => {
  return request<any, any>({
    url: `/SelBusiness/GetShopItem`,
    baseURL: config.local,
    params:{mallId},
    withCredentials: true,
    method: 'post',
  })
}

// 获取商品列表（用于选择商品弹窗）
// CMSAPIUrlConfig.Product_GetSkuForSelect = "product/GetSkuForSelect"
export const getSkuForSelect = (data: {
  mallId: number
  keyword?: string
  shopId?: number
  pageIndex: number
  pageSize: number
  ShopIdList?: number[]
  includePCL?: boolean
  IncludeGroupPCL?: boolean
}) => {
  return request<any, any>({
    url: '/api/shopping/product/GetSkuForSelect',
    method: 'post',
    data
  })
}

// 获取商品弹窗中的商户下拉列表
// CMSAPIUrlConfig.MallProduct_GetShops = "MallProduct/GetShops/{0}?excludeDel={1}&includeGroup={2}"
export const getProductShops = (mallId: number, includeGroup: boolean = false) => {
  return request<any, any>({
    url: `/api/shopping/MallProduct/GetShops/${mallId}?excludeDel=true&includeGroup=${includeGroup}`,
    method: 'get'
  })
}