/** 导出状态（后端码） */
export const ExportStatus = {
  Queue: 1,
  ExportIn: 2,
  ExportSuccess: 3,
  Failure: 4,
  Expired: 5,
} as const;
export type ExportStatus = (typeof ExportStatus)[keyof typeof ExportStatus];

/** 导出类型（后端码；无 4、8） */
export const ExportTaskType = {
  CardVoucherInfoList: 1,
  ThirdPartyVCode: 2,
  VoucherChannelList: 3,
  OfflineCouponList: 5,
  OfflineDeliveryList: 6,
  DeliveryPointList: 7,
  MPPutInCouponList: 9,
  CatSendVoucherList: 10,
  OpRecordList: 11,
  RecordList: 12,
  CancelList: 13,
  PutInChannelList: 14,
  CouponCodeExport_Code: 15,
  CouponCodeExport_ScanCode: 16,
  CouponDonationList: 17,
  McCardVoucherInfoList: 18,
} as const;
export type ExportTaskType = (typeof ExportTaskType)[keyof typeof ExportTaskType];

/** 导出任务列表项 */
export interface DownloadCenterItem {
  id: number;
  userName: string;
  exportTaskType: number;
  exportTaskTypeDesc: string;
  status: number;
  statusDesc: string;
  desc: string;
  exportInTime: string;
  downloadUrl?: string;
}

/** API 列表入参（未选枚举不传） */
export interface DownloadCenterListParams {
  exportTaskType?: ExportTaskType;
  status?: ExportStatus;
  exportTimeBegin?: string;
  exportTimeEnd?: string;
  pageIndex: number;
  pageSize: number;
}

/** 列表响应 */
export interface DownloadCenterListResult {
  list: DownloadCenterItem[];
  total: number;
}

/** UI 查询入参（未选枚举用 ''） */
export interface DownloadCenterQuery {
  exportTaskType: ExportTaskType | '';
  status: ExportStatus | '';
  exportTimeBegin: string;
  exportTimeEnd: string;
  page: number;
  pageSize: number;
}
