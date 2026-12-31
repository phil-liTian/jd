/**
 * 撤销核销域接口 DTO（撤销核销管理 V2）
 */

/** 撤销原因类型：1 其他；2 服务人员失误；3 核销错了 */
export type CouponRevokeCancelType = 1 | 2 | 3;

export interface CouponRevokeCheckParams {
  VCode: string;
}

export interface CouponRevokeCheckDetail {
  Name: string;
  VCode: string;
  UserID: number;
  CviiD: number;
  NodeID: number;
  UseNodeType: number;
  UseNodeTypeName: string;
  UseNodeName: string;
  UseSourceName: string;
  OperatorTimeDesc: string;
  NickName: string;
  Mobile: string;
}

export interface CouponRevokeCheckResult {
  valid: boolean;
  message: string;
  detail?: CouponRevokeCheckDetail;
}

export interface CouponRevokeSubmitParams {
  VCode: string;
  UserID: number;
  CancelTypeList: CouponRevokeCancelType[];
  CancelDesc?: string;
}
