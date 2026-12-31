/**
 * 券转赠域接口 DTO 类型
 * @description 与 /CouponDonation/V2/getList、/CouponDonation/V2/RequestExport 接口文档对齐
 */

/** 券转赠列表查询参数（API 层转换为 PascalCase 请求体） */
export interface CouponDonationListParams {
  pageIndex: number;
  pageSize: number;
  /** 券模板编号 */
  cvrNo?: string;
  /** 券名称 */
  cviName?: string;
  /** 券码 */
  vCode?: string;
  /** 券渠道 */
  platformType?: number;
  /** 商场券模板 ID */
  cvrId?: number;
  /** 卡券类型 */
  type?: number;
  /** 赠与人 UID */
  bestowUserID?: number;
  /** 赠与人手机号 */
  bestowMobile?: string;
  /** 受赠人 UID */
  acceptUserID?: number;
  /** 受赠人手机号 */
  acceptMobile?: string;
  /** 转赠状态 1=待领取 2=已领取 */
  donationState?: number;
  /** 发券时间起 */
  issueTimeBegin?: string;
  /** 发券时间止 */
  issueTimeEnd?: string;
  /** 券发放方类型 */
  sendNodeType?: number;
  /** 发放方 */
  sendNodeName?: string;
  /** 发放业务 */
  sendBusiness?: string;
  /** 发放业务一级渠道 ID */
  thirdPartyChannelID1?: string;
  /** 发放业务二级渠道 ID */
  thirdPartyChannelID2?: string;
  /** 发放业务三级渠道 ID */
  thirdPartyChannelID3?: string;
  /** 发放业务四级渠道 ID */
  thirdPartyChannelID4?: string;
  /** 赠与发起时间起 */
  createTimeBegin?: string;
  /** 赠与发起时间止 */
  createTimeEnd?: string;
  /** 受赠领取时间起 */
  acceptTimeBegin?: string;
  /** 受赠领取时间止 */
  acceptTimeEnd?: string;
}

/** 券转赠列表单条记录（前端 camelCase，由 API 层从 PascalCase 转换） */
export interface CouponDonationListItem {
  id: number;
  cvrId: number;
  cvrNo: string;
  cviId: number;
  cviName: string;
  vCode: string;
  type: number;
  typeDesc: string;
  useState: number;
  useStateDesc: string;
  donationNo: string;
  bestowUserID: number;
  bestowMobile: string;
  acceptUserID: number;
  acceptMobile: string;
  acceptTime: string;
  donationState: number;
  donationStateDesc: string;
  platformType: number;
  platformTypeDesc: string;
  createTime: string;
  issueTime: string;
  sendNodeType: number;
  sendNodeTypeDesc: string;
  sendNodeName: string;
  sendChannel: number;
  sendBusinessDesc: string;
  thirdPartyChannelID1: string;
  thirdPartyChannelID2: string;
  thirdPartyChannelID3: string;
  thirdPartyChannelID4: string;
}

/** 券转赠列表响应 */
export interface CouponDonationListResult {
  total: number;
  list: CouponDonationListItem[];
}
