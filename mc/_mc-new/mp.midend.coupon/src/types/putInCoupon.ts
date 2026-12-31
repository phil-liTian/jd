/**
 * 卡券投放情况域接口 DTO
 * @description 对接 /PutInCouponManage/v2/putinpage 与 /Service/v2/autocompletesuggestforruleall
 */

/** 券模板编号/名称自动补全项 */
export interface RuleAutoCompleteItem {
  /** 券模板 ID；默认提示项为 -1 */
  id: number;
  /** 券模板编号 */
  ruleNo: string;
  /** 券名称 */
  name: string;
}

/** 投放情况列表项 */
export interface PutInCouponItem {
  /** 投放 ID */
  id: number;
  /** 投放节点 ID */
  nodeID: number;
  /** 卡券模板 ID */
  cardVoucherRuleID: number;
  /** 商场券模板编号 */
  ruleNo: string;
  /** 券名称 */
  ruleName: string;
  /** 卡券类型码 */
  type: number;
  /** 卡券类型名称 */
  cardVoucherTypeName: string;
  /** 使用有效期描述 */
  useSpanDsc: string;
  /** 投放渠道 ID */
  putInChannelID: number;
  /** 投放渠道名称 */
  putInChannelName: string;
  /** 一级渠道 ID（第三方 ID） */
  thirdPartyID: string;
  /** 一级渠道名称（第三方名称） */
  thirdPartyName: string;
  /** 模板库存总数 */
  storeCount: number;
  /** 模板剩余库存 */
  storeOverCount: number;
  /** 最后修改描述（时间 + 修改人） */
  userModifiedDesc: string;
  /** 券平台类别 */
  platformType: number;
  /** 券渠道（平台类别描述） */
  platformTypeDesc: string;
  /** 券属性（后端若未返回则为空） */
  couponAttribute: string;
  /** 集团券模板编号（后端若未返回则为空） */
  groupRuleNo: string;
  /** 商户券模板编号（后端若未返回则为空） */
  shopRuleNo: string;
}

/** 列表查询 UI 入参 */
export interface PutInCouponQuery {
  /** 商场券模板编号 */
  ruleNo: string;
  /** 券名称（仅 UI 联动展示，列表查询以 ruleNo / cardVoucherRuleID 为准） */
  ruleName: string;
  /** 卡券模板 ID（自动补全选中时写入） */
  cardVoucherRuleID: number | '';
  /** 卡券类型 */
  type: number | '';
  /** 投放渠道 ID */
  putInChannelID: number | '';
  /** 一级渠道（对应 thirdPartyName） */
  thirdPartyName: string;
  /** 页码 */
  pageIndex: number;
  /** 每页条数 */
  pageSize: number;
}

/** 列表查询接口参数（空枚举转为 undefined） */
export interface PutInCouponListParams {
  pageIndex: number;
  pageSize: number;
  ruleNo?: string;
  cardVoucherRuleID?: number;
  type?: number;
  putInChannelID?: number;
  thirdPartyName?: string;
}

/** 列表响应 */
export interface PutInCouponListResult {
  list: PutInCouponItem[];
  total: number;
}

/** 自动补全请求 */
export interface RuleAutoCompleteParams {
  fieldName: 'ruleNo' | 'name';
  fieldValue: string;
  maxSelectSize?: number;
}
