/**
 * 第三方券域接口 DTO
 * @description 与后端 /thirdpartycoupon/v2/list(复用券明细V2 约定)对接。
 *   券类型复用 crm.base 的 coupon 枚举（remoteApp/JDEnums，值与后端码一致），
 *   券使用状态 / 券状态因业务取值子集与 crm.base 不完全一致，按后端码本地定义。
 */

import type { CouponType } from 'remoteApp/JDEnums';

/**
 * 第三方券使用状态（按后端 UseCouponState 码取值：已使用=1 / 未使用=3）
 * @description 本域仅含 未使用 / 已使用，不直接复用 crm.base CouponUseState
 */
export const ThirdPartyUseState = {
  Used: 1,
  Unused: 3,
} as const;
export type ThirdPartyUseState = (typeof ThirdPartyUseState)[keyof typeof ThirdPartyUseState];

/**
 * 第三方券状态（库存维度，按后端 State 码取值：删除=1 / 正常=3）
 * @description crm.base CouponStatus 与后端 State 取值不一致，此处直接用后端码
 */
export const ThirdPartyStatus = {
  Deleted: 1,
  Normal: 3,
} as const;
export type ThirdPartyStatus = (typeof ThirdPartyStatus)[keyof typeof ThirdPartyStatus];

/** 第三方券记录 */
export interface ThirdPartyCouponItem {
  /** 记录 id */
  id: string;
  /** 券模板编号 */
  templateNo: string;
  /** 券种类(券类型)；V2 某些券类型不在集合时为 undefined */
  couponType?: CouponType;
  /** 券名称 */
  couponName: string;
  /** 券码(验证码) */
  couponCode: string;
  /** 使用状态；V2 某些使用状态不在集合时为 undefined */
  useStatus?: ThirdPartyUseState;
  /** 状态(库存维度：删除=1 / 正常=3，按后端 State 码原值保留) */
  status?: number;
  /** 三方名 */
  thirdPartyName?: string;
  /** 三方券模板编号（后端 TprNo） */
  thirdRuleNo?: string;
  /** 三方券业务参数（后端 TprCustomParam） */
  thirdBusinessParam?: string;
}

/** 列表查询接口参数(枚举字段未选时不传) */
export interface ThirdPartyCouponListParams {
  /** 券模板编号 */
  templateNo?: string;
  /** 券名称 */
  couponName?: string;
  /** 券码(验证码) */
  couponCode?: string;
  /** 三方券模板编号 */
  thirdRuleNo?: string;
  /** 三方名 */
  thirdPartyName?: string;
  /** 券类型 */
  couponType?: CouponType;
  /** 使用状态 */
  useStatus?: ThirdPartyUseState;
  /** 状态 */
  status?: ThirdPartyStatus;
  /** 页码 */
  page: number;
  /** 每页条数 */
  pageSize: number;
}

/** 列表响应数据 */
export interface ThirdPartyCouponListResult {
  list: ThirdPartyCouponItem[];
  total: number;
}

/**
 * 列表查询入参(UI 侧,枚举字段未选时为空字符串)
 * @description 域内 List.vue 与 apis 层共享,apis 层负责将其转为 ThirdPartyCouponListParams
 */
export interface ThirdPartyCouponQuery {
  /** 券模板编号 */
  templateNo?: string;
  /** 券名称 */
  couponName?: string;
  /** 券码(验证码) */
  couponCode?: string;
  /** 三方券模板编号 */
  thirdRuleNo?: string;
  /** 三方名 */
  thirdPartyName?: string;
  /** 券类型 */
  couponType?: CouponType | undefined;
  /** 使用状态 */
  useStatus?: ThirdPartyUseState | undefined;
  /** 状态 */
  status?: ThirdPartyStatus | undefined;
  /** 页码 */
  page: number;
  /** 每页条数 */
  pageSize: number;
}
