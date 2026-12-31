// 导入快递任务模型
export interface ImportDeliveryTask {
  OrderNo: string
  ExpressCompany: string
  ExpressNum: string
  CreateTime: string
  DeliveryStatus: DeliveryStatusEnum
  Message: string
  Creator: string
}

// 导入快递记录搜索条件
export interface ImportDeliveryRecordsSearch {
  PageIndex: number
  PageSize: number
  OrderNo?: string
  StartTime?: string
  EndTime?: string
  mallId?: number
  shopId?: number
  groupId?: number
  DeliveryStatus?: number
}

// 发货状态枚举
export enum DeliveryStatusEnum {
  All = 0,
  Delivering = 1,
  Success = 2,
  Fail = 3
}

// 发货状态映射
export const DeliveryStatusMap = {
  [DeliveryStatusEnum.All]: '全部',
  [DeliveryStatusEnum.Delivering]: '发货中',
  [DeliveryStatusEnum.Success]: '发货成功',
  [DeliveryStatusEnum.Fail]: '发货失败'
}