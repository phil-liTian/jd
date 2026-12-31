/**
 * 分销业务类型枚举
 */
export enum DBusinessTypeEnum {
  None = 0, // 未选择
  ShoppingMall = 1 // 到家电商
}

/**
 * 分销员来源枚举
 */
export enum DistributerTypeEnum {
  All = 0,
  Mall = 1, // 商场
  Shop = 2, // 商户
  User = 3 // 用户
}

/**
 * 分销交易单状态枚举
 */
export enum DTradeStatusEnum {
  UnRelease = 1, // 待发放
  Released = 3, // 已发放
  ReleaseFail = 4, // 发放失败
  Canceled = 5, // 已取消
  WithDrawed = 6 // 已提现
}

/**
 * 分销订单明细状态枚举
 */
export enum DOrderDetailStatusEnum {
  UnRelease = 1, // 待发放
  Released = 3, // 已发放
  ReleaseFail = 4, // 发放失败
  Canceled = 5, // 已取消
  WithDrawed = 6 // 已提现
}

/**
 * 佣金计算方式枚举
 */
export enum CommissionTypeEnum {
  None = 0,
  ByRate = 1, // 按比例
  ByAmount = 2 // 按金额
}

/**
 * 分销交易模型
 */
export interface DisTradeModel {
  ID: number
  TransferOrderId: string
  DBusinessType: number
  Distributor: string
  DistributerMobile: string
  DistributerType: number
  DistributerSourceName: string
  TotalDisAmount: number
  SubDisAmount: number
  ReleaseTime?: string
  WithdrawTime?: string
  DTradeStatus: number
  DOrderNo?: string
}

/**
 * 分销订单模型
 */
export interface DisOrderModel {
  ID: number
  DOrderNo: string
  DBusinessType: number
  DisTrades: DisTradeModel[]
}

/**
 * 分销订单明细模型
 */
export interface DisOrderDetailModel {
  ProductName: string
  ShopName: string
  OrderNo: string
  DAName: string
  Quantity: number
  BackQuantity: number
  Distributor: string
  DistributerMobile: string
  UserMobile: string
  SumPrice: number
  CommissionType: number
  DItemRate: number
  DItemAmount: number
  TotalDisAmount: number
  SubDisAmount: number
  DOrderDetailStatus: number
  Comment: string
}

/**
 * 商户模型
 */
export interface ShopModel {
  ID: number
  Name: string
}

/**
 * 搜索表单
 */
export interface SearchForm {
  DAID?: number
  MallID?: number
  DOrderNo?: string
  TransferOrderId?: string
  ShopID?: number
  Distributor?: string
  DistributerMobile?: string
  DTradeStatus?: number
  DistributerType?: number
  PageIndex: number
  PageSize: number
}

/**
 * 分销订单列表响应
 */
export interface DisOrderListResponse {
  DisOrders: DisOrderModel[]
  TotalCount: number
}

/**
 * 分销订单明细列表响应
 */
export interface DisOrderDetailListResponse {
  DisOrderDetails: DisOrderDetailModel[]
}