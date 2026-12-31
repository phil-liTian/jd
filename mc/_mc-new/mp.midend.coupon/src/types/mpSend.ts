import type { CardVoucherRuleOrgDTO, OrgNodeType } from './couponTemplate';

export interface MpSendListParams {
  pageIndex: number;
  pageSize: number;
  CouponName?: string;
  CouponRuleNo?: string;
  Title?: string;
  PutInState?: number;
  ThirdType?: number;
  PutInTimeEnd_Begin?: string;
  PutInTimeEnd_End?: string;
}

export interface MpSendTask {
  id: number;
  title: string;
  sendNodeName: string;
  sendNodeType: number;
  sendNodeId: number;
  putInState: number;
  targetCount: number;
  couponCount: number;
  putInTimeBegin: string;
  putInTimeEnd: string;
  successCount: number;
  failCount: number;
  exceptionCount: number;
  remark: string;
  createName: string;
  createTime: string;
  updateTime: string;
  updateName: string;
}

export interface MpSendListResult {
  list: MpSendTask[];
  total: number;
}

export interface MpSendCoupon {
  PICMID?: number;
  CVRID: number;
  CVRName: string;
  CVRRuleNo: string;
  StoreCount: number;
  EPMaxGet: number;
}

export interface MpSendRecipient {
  UserID?: number;
  PhoneNumber?: string;
  MenberCard?: string;
}

export interface ImportMpSendRecipientsParams {
  title: string;
  /** 发券方节点 ID，对应导入接口 query 参数 nodeid。 */
  nodeid: number;
  mppicrID?: number;
  desc?: string;
  file: File;
}

export interface ImportedMpSendRecipient {
  userID: number;
  phoneNumber: string;
  cardNumber: string;
}

export interface SaveMpSendParams {
  MPPICRID?: number;
  Title: string;
  Desc?: string;
  SendNodeType: OrgNodeType;
  SendNodeId: number;
  SendNodeName: string;
  PutInInfoList: MpSendCoupon[];
  InfoList: MpSendRecipient[];
}

export interface MpSendRule {
  title: string;
  desc: string;
  isUpdate: boolean;
  coupons: Array<
    MpSendCoupon & {
      typeName: string;
      storeOverCount: number;
      putInStoreCount: number;
      orgVerifyList: CardVoucherRuleOrgDTO[];
    }
  >;
}

export interface MpSendDetailParams {
  pageIndex: number;
  pageSize: number;
  MPPICRID: number;
}

export interface MpSendDetail {
  id: string;
  mpPutInCouponRuleID: number;
  userID: number;
  phoneNumber: string;
  cardNumber: string;
  nickName: string;
  isEnable: boolean;
  isSend: boolean;
  isSuccess: boolean;
  desc: string;
  cardVoucherInfoID: number;
  cardVoucherRuleID: number;
  rank: number;
}

export interface MpSendDetailResult {
  list: MpSendDetail[];
  total: number;
}

export interface ExportMpSendParams {
  MPPICRID: number;
  UserID?: number;
  UserCard?: string;
  UserPhone?: string;
  IsException?: boolean;
  SendStatus?: boolean;
}
