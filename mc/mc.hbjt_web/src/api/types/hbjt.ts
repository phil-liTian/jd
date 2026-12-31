// import { string } from "vue-types"

export interface IAreaListParams {
  prePageIndex: number
  pageIndex: number
  pageSize: number

  usePage?: boolean // 是否分页
  areaType?: string // 地点类型
  areaStatus?: 0 | 1 // 0: 关闭 1: 开启
  areaId?: string // 地点ID/地点名称
  MallID?: string // 商场ID
}

export interface BaseResp<T> {
  bizCode: number,
  msg: string
  data: {
    pageIndex: number,
    pageSize: number,
    totalCount: number,
    data: T
  }
}
// 获取失物招领，认领列表
export interface LostArticleRegistrationResp {
  orderNo: string,
  serviceAreaId: string,
  categoryId: string,
  categoryName: string,
  address: string,
  time: string,
  desc: string,
  mobile: string,
  userId: string,
  userName: string,
  registrant: string,
  registrationStatus: number,
  recruitmentStatus: number,
  lostArticleStatus: number,
  orderStatus: number,
  recruitmentOrderNo: string,
  recipient: string,
  recipientId: string,
  recipientMobile: string,
  photos: string[],
  displayPicture:number,
  localDate: string,
  id: string,
  creatorId: string,
  creator: string,
  updatorId: string,
  updator: string,
  createTime: string,
  updateTime: string,
  isDel: boolean
}
export interface SearchTypeParams { // 搜索
  projectType?: number, // 1：客服台失物招领,2：失物登记
  serviceAreaId?: string, // 服务区
  categoryId?: string, // 物品分类
  mobile?: string,
  recruitmentStatus?: number, // 领取状态
  orderStatus: number, // 订单状态
  createTimeStart?: string,// 登记起始时间
  createTimeEnd?: string,// 登记结束时间
  timeStart?: string, // 开始捡拾日期
  timeEnd?: string,// 结束捡拾日期
  pageSize: number,
  pageIndex: number
}
// 新增认领登记 入参
export interface AddRegistrationParams {
  serviceAreaId: string,
  categoryId:string,
  time:string,
  address:string,
  desc:string,
  photos:string[],
  displayPicture: number,
  userName: string,
  mobile: string
}
// 变更失物状态 参数
export interface UpdateLostParams {
  id: string, 
  lostArticleStatus: number, // 失物状态
}
// 取消失物订单
export interface CancelLostParams {
  id: string, 
  remark: string, // 原因
}

// 查询失物订单
export interface LostParameterParams {
  mobile: string, 
}
// 变更领取状态
export interface UpdateRegistrationStatusParams {
  recruitmentStatus: number,
  recipientMobile?:string,
  recipient?:string,
  recipientNo?:string,
  recruitmentOrderNo?:string,
  id:string
}