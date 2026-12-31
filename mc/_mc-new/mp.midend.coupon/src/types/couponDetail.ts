/**
 * 券明细域接口 DTO 类型
 * @description 与 /cardvoucherinfo/v2/list、/cardvoucherinfo/v2/lifecycle 接口文档对齐
 */

import type { CardVoucherRuleOrgDTO } from './couponTemplate';

/** 券明细列表查询参数（字段名与接口文档 CardVoucherInfoV2ListRequest 一致） */
export interface CouponDetailListParams {
  pageSize: number;
  pageIndex: number;
  /** 券模板编号 */
  ruleNo?: string;
  /** 券码来源（false=内部券 true=三方券） */
  isThirdVCode?: boolean;
  /** 券创建方类型 1=集团 2=项目组 3=项目 4=项目子节点 */
  createNodeType?: number;
  /** 券创建方 nodeId */
  createNodeId?: number;
  /** 三方名 */
  thirdPartyName?: string;
  /** 券类型 1=代金券 2=折扣券 3=兑换券 4=优惠券 5=停车券 7=入场券 */
  type?: number;
  /** 券名称 */
  name?: string;
  /** 券状态 1=删除 2=冻结 3=正常 */
  state?: number;
  /** 转赠功能状态（false=不可转赠 true=允许转赠） */
  isDonation?: boolean;
  /** 券码生效时间起 */
  enableTimeBegin?: string;
  /** 券码生效时间止 */
  enableTimeEnd?: string;
  /** 券码失效时间起 */
  overdueTimeBegin?: string;
  /** 券码失效时间止 */
  overdueTimeEnd?: string;
  /** 手机号 */
  mobile?: string;
  /** UID */
  userID?: number;
  /** 券使用须知 */
  useInfo?: string;
  /** 券可核销业务 */
  verificationSource?: number;
  /** 券模板可核销方 nodeId */
  orgVerifyNodeId?: number;
  /** 券可发放业务 channelId */
  putInChannelId?: number;
  /** 券模板可发放方 nodeId */
  orgSendNodeId?: number;
  /** 发放时间起 */
  createTimeBegin?: string;
  /** 发放时间止 */
  createTimeEnd?: string;
  /** 券发放方类型 */
  sendNodeType?: number;
  /** 券发放方 nodeId */
  sendNodeId?: number;
  /** 发放业务 */
  thirdPartyID?: string;
  /** 发放业务一级渠道ID */
  thirdPartyChannelID1?: string;
  /** 发放业务二级渠道ID */
  thirdPartyChannelID2?: string;
  /** 发放业务三级渠道ID */
  thirdPartyChannelID3?: string;
  /** 发放业务四级渠道ID */
  thirdPartyChannelID4?: string;
  /** 券使用状态 1=已使用 2=已过期 3=未使用 4=转赠 5=已作废 6=废弃 */
  useState?: number;
  /** 券核销方类型 */
  useNodeType?: number;
  /** 券核销方 nodeId */
  useNodeId?: number;
  /** 核销业务 */
  useChannelID1?: string;
  /** 核销时间起 */
  operatorTimeBegin?: string;
  /** 核销时间止 */
  operatorTimeEnd?: string;
  /** 核销人账号 */
  operatorName?: string;
  /** 核销业务一级渠道ID（筛选字段名与列表字段名不同） */
  useChannelID1Filter?: string;
  /** 核销业务二级渠道ID */
  useChannelID2?: string;
  /** 核销业务三级渠道ID */
  useChannelID3?: string;
  /** 核销业务四级渠道ID */
  useChannelID4?: string;
  /** 券码 */
  vcode?: string;
  /** 商场ID */
  MallID?: number;
}

/** 券明细列表单条记录（前端 camelCase，由 API 层从 PascalCase 转换） */
export interface CouponDetailListItem {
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
  /** 可核销业务（中文名称列表） */
  useChannels: string[];
  /** 可发放业务（中文名称列表） */
  sendChannels: string[];
  sendOrgs: CardVoucherRuleOrgDTO[];
  verifyOrgs: CardVoucherRuleOrgDTO[];
}

/** 券明细列表响应 */
export interface CouponDetailListResult {
  total: number;
  list: CouponDetailListItem[];
}

/** 券生命周期查询请求 */
export interface CouponLifeCycleParams {
  couponID: number;
}

/** 券生命周期事件项 */
export interface CouponLifeCycleItem {
  /** 节点 */
  operateNodeName: string;
  /** 发生时间 */
  changeTime: string;
  /** 操作业务 */
  changeChannel: number;
  /** 操作主体 */
  changePeople: string;
  /** 操作账号类型 */
  operationType: number;
  /** 变更类型 */
  changeType: number;
}

/** 券生命周期响应 */
export interface CouponLifeCycleResult {
  /** 券渠道 */
  thirdPartyID: string;
  name: string;
  ruleNo: string;
  type: number;
  useState: number;
  vcode: string;
  lifeCycleList: CouponLifeCycleItem[];
}
