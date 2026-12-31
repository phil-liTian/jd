export interface baseListResp<T> {
  // 列表
  bizCode: number
  msg: string
  data: {
    pageIndex: number
    pageSize: number
    totalCount: number
    data: T
  }
}
// 清算主体列表
export interface TlementUnitListResp {
  createTime: string
  groupId?: number | string
  projectId: number | string
  shops: { id: number | string; name: string }[]
  shopIds: number[]
  unitName: string
  unitType: number
  updateTime: string
  updater: string
  updaterId: number
  id: number | string
}
export interface TlementUnitListSearch {
  shopIds?: string
  unitName?: string
}
export interface TlementUnitListParams extends TlementUnitListSearch {
  // groupId: number | string
  projectId: number | string
  pageIndex: number
  pageSize: number
}
// 商户接口 下拉
export type TlementUnitSelectResp = Array<Omit<TlementUnitListResp, 'shopIds'> & { settlementDay: number | string }>
// 新增清算主体接口
export interface LementUnitParams {
  // groupId: number | string
  projectId: number | string
  shopIds: number[] | string
  shops?: { id: number | string; name: string }[]
  unitName: string
  unitType: number
  settlementDay: number | string
  bonusCommission: number | string
  zipPwd: string
  id?: number | string
}

export interface LementUnitResp {
  bizCode: number
  msg: string
  data?: string | number
}

// 积分清算单列表接口
export interface SettlementListSearch {
  startTime: string // 清算期间
  endTime: string
  settlementStartTime: string // 清算时间
  settlementEndTime: string
  exportType: number
  psuId: number
}
export interface SettlementListParams extends SettlementListSearch {
  pageIndex: number
  pageSize: number
}
export interface SettlementListResp {
  id: number | string
  createTime: string
  creater: string
  createrId: number
  updateTime: string
  updater: string
  updaterId: number
  groupId?: number | string
  projectId: number | string
  bizStatus: number
  isDelete: number
  remark: string
  psuId: number
  settlementOrder: string | undefined
  unitName: string
  startTime: string
  endTime: string
  settlementTime: string
  exportType: number
  settlementCommissionUrl: string
  settlementDetailsUrl: string
  settlementSingleUrl: string
  useBonus: number
  issueBonus: number
  returnUseBonus: number
  returnIssueBonus: number
  settlementBonus: number
  settlementAmount: number
  settlementCommission: number
  settlementSm: number
  isSettlement: number
}

// 删除主题清算
export interface DelSettlementUnitParams {
  id: number | string
}

// 商户接口
export interface ShopListParams {
  // groupId: number | string
  projectId: number | string
  psuId?: number | string
}
export interface ShopListRespData {
  shops: Array<{
    category: {
      id: number
      name: string
    }
    shops: Array<{
      id: number
      name: string
    }>
  }>
}
export interface ShopListRespBase<T> {
  bizCode: number
  msg: string
  data: T
}
export type ShopListSelectRespData = Array<{
  id: number | string
  name: string
}>
// 重新生成
export interface resetExportTypeParams {
  id: number | string
}

// 券清算单列表
export interface PageListParams {
  PeriodStart: string
  PeriodEnd: string
  OrderTimeStart: string
  OrderTimeEnd: string
  LdSubjectId: number | string
  LdStatus: number | string
  pageIndex: number
  pageSize: number
  MallID: number | string
}
export interface PageItemResp {
  ID: number | string
  No: string
  LdSubjectId: number | string
  LdSubjectName: string
  PeriodStart: string
  PeriodEnd: string
  LdStatus: string | number
  CreateTime: string
  settlementOrder?: string | undefined
  FileInfoList: Array<{
    FileTag: number | string
    DownLoadUrl: string
  }>
}
export interface PageListResp {
  LdOrderList: PageItemResp[]
  TotalCount: number
}
// 券重新生成
export interface RebuildStatisticsParams {
  // MallID: number | string
  LdOrderID: number | string
}
// 平台手续费 积分手续费明细
export interface commissionExportAddParams {
  exportTimeEnd: string
  exportTimeStart: string
  // groupId: number | string
  projectId: number | string
  psuId: number | string | undefined
}
// 平台手续费 积分手续费明细 列表
export type commissionExportListParams = Omit<TlementUnitListParams, 'unitName' | 'shopIds'>
