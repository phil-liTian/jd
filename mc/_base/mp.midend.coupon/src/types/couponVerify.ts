/**
 * 券核销域接口 DTO
 * @description 与 mock/couponVerify 响应结构对齐,供 host 与 remote 共享
 */

import type { CardVoucherRuleOrgDTO } from './couponTemplate';

/** 券核销列表查询参数（字段名与接口文档一致） */
export interface CouponVerifyListParams {
  pageSize: number;
  pageIndex: number;
  ruleNo?: string;
  isThirdVCode?: boolean;
  createNodeType?: number;
  createNodeId?: number;
  thirdPartyName?: string;
  type?: number;
  name?: string;
  state?: number;
  isDonation?: boolean;
  enableTimeBegin?: string;
  enableTimeEnd?: string;
  overdueTimeBegin?: string;
  overdueTimeEnd?: string;
  mobile?: string;
  userID?: number;
  /** 用户昵称（产品字段，接口文档未列，联调字段名 nickName） */
  nickName?: string;
  useInfo?: string;
  verificationSource?: number;
  orgVerifyNodeId?: number;
  putInChannelId?: number;
  orgSendNodeId?: number;
  createTimeBegin?: string;
  createTimeEnd?: string;
  sendNodeType?: number;
  sendNodeId?: number;
  thirdPartyID?: string;
  thirdPartyChannelID1?: string;
  thirdPartyChannelID2?: string;
  thirdPartyChannelID3?: string;
  thirdPartyChannelID4?: string;
  useState?: number;
  useNodeType?: number;
  useNodeId?: number;
  useChannelID1?: string;
  operatorTimeBegin?: string;
  operatorTimeEnd?: string;
  operatorName?: string;
  useChannelID1Filter?: string;
  useChannelID2?: string;
  useChannelID3?: string;
  useChannelID4?: string;
  vcode?: string;
  MallID?: number;
}

/** 券核销列表单条记录（前端 camelCase） */
export interface CouponVerifyListItem {
  id: number;
  ruleNo: string;
  isThirdVCode: boolean;
  createNodeType: number;
  createNodeID: number;
  /** 创建方名称 */
  createNodeName: string;
  thirdPartyName: string;
  type: number;
  name: string;
  vcode: string;
  state: number;
  enableTime: string;
  overdueTime: string;
  availableTime: string;
  singleCosts: number;
  subsidy: number;
  mobile: string;
  userID: number;
  /** 用户昵称 */
  nickName: string;
  useInfo: string;
  verificationSource: number;
  createTime: string;
  sendNodeType: number;
  sendNodeID: number;
  sendNodeName: string;
  sendSource: number;
  thirdPartyChannelID1: string;
  thirdPartyChannelID2: string;
  thirdPartyChannelID3: string;
  thirdPartyChannelID4: string;
  isDonation: boolean;
  donationCount: number;
  useState: number;
  useNodeType: number;
  useNodeID: number;
  useNodeName: string;
  operatorTime: string;
  operatorName: string;
  useSource: number;
  useChannelID1: string;
  useChannelID2: string;
  useChannelID3: string;
  useChannelID4: string;
  useChannels: string[];
  sendChannels: string[];
  sendOrgs: CardVoucherRuleOrgDTO[];
  verifyOrgs: CardVoucherRuleOrgDTO[];
}

export interface CouponVerifyListResult {
  total: number;
  list: CouponVerifyListItem[];
}

/** 券码校验结果（顶部操作区，独立接口） */
export interface CouponVerifyCheckResult {
  valid: boolean;
  message: string;
}

/** 券核销前校验（V2） */
export interface CouponVerifyPrecheckDetail {
  ruleNo: string;
  isThirdVCode: boolean;
  codeSource: string;
  createNodeName: string;
  tprName: string;
  type: number;
  typeName: string;
  name: string;
  state: number;
  desc: string;
  enableTime: string;
  overdueTime: string;
  usePartTime: string;
  nickName: string;
  mobile: string;
  userID: number;
  useState: number;
  availableCount: number;
  nodeList: CardVoucherRuleOrgDTO[];
  useSourceName: string;
  operatorAccount: string;
  relatedVCodes: string[];
  VCode: string;
}

export interface CouponVerifyPrecheckResult {
  valid: boolean;
  message: string;
  detail?: CouponVerifyPrecheckDetail;
}

/** 券核销（V2） */
export interface CouponVerifyWriteOffParams {
  NodeID: number;
  NodeType: number;
  NodeName: string;
  VCodeList: string[];
}

export interface CouponVerifyWriteOffRecord {
  VCode: string;
  OperatorBodyName: string;
  OperatorName: string;
  UseStateDesc: string;
  ReceiveTimeDesc: string;
  OperatorTimeDesc: string;
  Mobile: string;
}

export interface CouponVerifyWriteOffResult {
  RuleNo: string;
  Name: string;
  TypeDesc: string;
  Desc: string;
  CouponList: CouponVerifyWriteOffRecord[];
}
