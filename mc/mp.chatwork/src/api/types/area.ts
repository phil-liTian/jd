/*
 * @Author: phil
 * @Date: 2025-05-23 17:18:25
 * @LastEditTime: 2025-05-28 16:44:48
 */

export enum IArea {
  ServiceArea = 1, // 服务区
  TollStation = 2, // 收费站
  ScenicSpot = 3   // 文旅景区
}

export type IAreaType = IArea

// 查询地点列表参数
export interface  IAreaListParams {
  pageIndex: number // 页索引，从1开始
  pageSize: number // 每页数量，最小为1
  usePage?: boolean // 是否使用分页,默认使用
  areaType?: IAreaType // 地点类型
  areaStatus?: 0 | 1 // 0: 关闭 1: 开启
  areaId?: string // 地点ID/地点名称
}
// 添加地点参数
export interface IAddAreaParams {
  areaType: IAreaType
}

// 服务区返回类
export interface IHighwayServiceAreaDto {
  id: number
  mallId: number
  areaNo: string
  areaType: number
  areaStatus: number
  serviceAreaCode: string
  serviceAreaName: string
  mainPicture: string
  publicizePicture: string
  longitude: string
  latitude: string
  serviceAreaAddress: string
  linkman: string
  contactNumber: string
  serviceAreaBrief: string
  highWayCode: string
  highWaySimpleName: string
  highWayDirection: string
  serviceAreaSimpleCode: string
  serviceAreaType: string
  officePhone: string
  sortWeight: number
  businessHours: string
  inOutFlag: number
  scenicTicketAppletAppid: string
  scenicTicketAppletPath: string
  scenicStartingPrice: number
  scenicScore: number
  scenicTags: string
  creatorId: number
  creator: string
  updatorId: number
  updator: string
  createTime: string
  updateTime: string
}

// 分页查询服务区列表响应
export interface IAreaListResponse {
  bizCode: number
  msg: string
  data: IHighwayServiceAreaDto[]
}
