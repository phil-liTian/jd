/**
 * 券核销域接口 DTO
 * @description 与 mock/coupon-verify 响应结构对齐,供 host 与 remote 共享
 */

/** 券码来源 */
export type CouponCodeSource = 'internal' | 'thirdParty';

/** 券类型 */
export type CouponType = 'cash' | 'discount' | 'parking' | 'exchange' | 'entrance';

/** 券状态 */
export type CouponStatus = 'normal' | 'invalid' | 'frozen';

/** 券使用状态 */
export type CouponUseStatus = 'unused' | 'used' | 'expired';

/** 券核销记录 */
export interface CouponVerifyItem {
  /** 记录 id */
  id: string;
  /** 券模板编号 */
  templateNo: string;
  /** 券码来源 */
  codeSource: CouponCodeSource;
  /** 券模板创建方 */
  templateCreator: string;
  /** 三方名 */
  thirdPartyName: string;
  /** 券类型 */
  couponType: CouponType;
  /** 券名称 */
  couponName: string;
  /** 券码 */
  couponCode: string;
  /** 券状态 */
  couponStatus: CouponStatus;
  /** 券码有效期起 */
  validStart: string;
  /** 券码有效期止 */
  validEnd: string;
  /** 用户昵称 */
  userNickname: string;
  /** 手机号 */
  mobile: string;
  /** UID */
  uid: string;
  /** 券使用状态 */
  useStatus: CouponUseStatus;
  /** 券核销方类型 */
  verifierType: string;
  /** 券核销主体 */
  verifierSubject: string;
  /** 核销业务 */
  verifyBusiness: string;
  /** 核销时间（yyyy-MM-dd HH:mm:ss） */
  verifyTime: string;
  /** 核销人账号 */
  verifyAccount: string;
}

/** 列表查询接口参数（枚举字段未选时不传） */
export interface CouponVerifyListParams {
  /** 券模板编号 */
  templateNo?: string;
  /** 券名称 */
  couponName?: string;
  /** 券码 */
  couponCode?: string;
  /** 用户昵称 */
  userNickname?: string;
  /** 手机号 */
  mobile?: string;
  /** UID */
  uid?: string;
  /** 券类型 */
  couponType?: CouponType;
  /** 券状态 */
  couponStatus?: CouponStatus;
  /** 券使用状态 */
  useStatus?: CouponUseStatus;
  /** 券码来源 */
  codeSource?: CouponCodeSource;
  /** 券模板创建方 */
  templateCreator?: string;
  /** 券核销方 */
  verifier?: string;
  /** 核销业务 */
  verifyBusiness?: string;
  /** 核销时间起 */
  verifyTimeStart?: string;
  /** 核销时间止 */
  verifyTimeEnd?: string;
  /** 核销人账号 */
  verifyAccount?: string;
  /** 页码 */
  page: number;
  /** 每页条数 */
  pageSize: number;
}

/** 列表响应数据 */
export interface CouponVerifyListResult {
  list: CouponVerifyItem[];
  total: number;
}

/**
 * 列表查询入参(UI 侧,枚举字段未选时为空字符串)
 * @description 域内 List.vue 与 apis 层共享,apis 层负责将其转为 CouponVerifyListParams
 */
export interface CouponVerifyQuery {
  /** 券模板编号 */
  templateNo?: string;
  /** 券名称 */
  couponName?: string;
  /** 券码 */
  couponCode?: string;
  /** 用户昵称 */
  userNickname?: string;
  /** 手机号 */
  mobile?: string;
  /** UID */
  uid?: string;
  /** 券类型 */
  couponType?: CouponType | '';
  /** 券状态 */
  couponStatus?: CouponStatus | '';
  /** 券使用状态 */
  useStatus?: CouponUseStatus | '';
  /** 券码来源 */
  codeSource?: CouponCodeSource | '';
  /** 券模板创建方 */
  templateCreator?: string;
  /** 券核销方 */
  verifier?: string;
  /** 核销业务 */
  verifyBusiness?: string;
  /** 核销时间范围(与日期选择器直接对应) */
  verifyTimeRange?: [string, string] | null;
  /** 核销人账号 */
  verifyAccount?: string;
  /** 页码 */
  page: number;
  /** 每页条数 */
  pageSize: number;
}

/** 券码校验结果 */
export interface CouponVerifyCheckResult {
  /** 是否有效 */
  valid: boolean;
  /** 提示信息 */
  message: string;
}

/** defHttp 包装后的响应外壳 */
export interface ApiEnvelope<T> {
  m: number;
  e: string;
  d: T | null;
}
