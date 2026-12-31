/**
 * 选券组件接口 DTO
 * @description 与 /CardVoucher/V2/selectlist 对齐
 */

import type { CardVoucherRuleOrgDTO } from './couponTemplate';

/** 选券分页查询请求 */
export interface CouponSelectListParams {
  pageSize: number;
  pageIndex: number;
  /** 券模板编号 */
  ruleNo?: string;
  /** 券名称 */
  name?: string;
  /** 券类型（逗号分隔） */
  type?: string | number;
  /** 适用业务（逗号分隔） */
  applyChannel?: string;
  /** 创建方类型 */
  createNodeType?: number;
  /** 创建方ID */
  createNodeId?: number;
  /** 券可核销方ID */
  orgVerifyNodeId?: number;
  /** 项目ID */
  MallID?: number;
}

/** 选券列表行 */
export interface CouponSelectItem {
  /** 券模板ID */
  id: number;
  /** 券类型 */
  type: number;
  /** 券模板编号 */
  ruleNo: string;
  /** 券名称 */
  name: string;
  /** 券创建方类型 */
  createNodeType: number;
  /** 券创建方ID */
  createNodeId: number;
  /** 券创建方 */
  createNodeName: string;
  /** 券码有效期描述 */
  indateDesc: string;
  /** 券可核销方 */
  orgVerifyList: CardVoucherRuleOrgDTO[];
  /** 总库存 */
  storeCount: number;
  /** 可用库存 */
  storeOverCount: number;
  /** 最后修改时间 */
  updateTime: string;
}

/** 选券列表响应 */
export interface CouponSelectListResult {
  total: number;
  list: CouponSelectItem[];
}
