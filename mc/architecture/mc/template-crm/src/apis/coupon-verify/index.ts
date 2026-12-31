/**
 * 券核销域接口封装
 * @description 调用 defHttp,承担三件事:
 *   1. 响应解包:ApiEnvelope<T> → 业务模型 T
 *   2. UI 入参 → API 入参转换:CouponVerifyQuery → CouponVerifyListParams
 *   3. DTO 转换(占位):后端原始数据 → 前端业务模型
 *   禁止在 views/components 直接 import defHttp,统一走本模块
 */
import { defHttp } from '@/apis/index';
import type {
  ApiEnvelope,
  CouponVerifyCheckResult,
  CouponVerifyListParams,
  CouponVerifyListResult,
  CouponVerifyQuery,
} from '@/types/coupon-verify';

/**
 * DTO 转换层(占位)
 * @description 后端返回原始数据 → 前端业务模型的统一转换点
 *   当前 mock 已是目标格式(驼峰 / 字符串时间 / 字符串枚举),以下函数为 no-op 透传
 *   真实后端对接时按需在以下三处扩展,无需改动调用方:
 *   1. 蛇形 → 驼峰:后端 snake_case 字段 → 前端 camelCase
 *   2. 时间戳 → Date:后端返回时间戳(ms 或 s) → 前端 Date 或 yyyy-MM-dd HH:mm:ss 字符串
 *   3. 状态码 → 枚举:后端返回数字状态码 → 前端字符串字面量联合类型
 */
function transformItem(raw: unknown): CouponVerifyListResult['list'][number] {
  // TODO: 真实后端对接时,在此处实现字段映射(蛇形→驼峰 / 时间戳→Date / 状态码→枚举)
  return raw as CouponVerifyListResult['list'][number];
}

/** 校验券码 */
export async function checkCouponCode(couponCode: string): Promise<CouponVerifyCheckResult> {
  const res = await defHttp.get({
    url: '/api/coupon-verify/check',
    params: { couponCode },
  });
  const d = (res as ApiEnvelope<CouponVerifyCheckResult> | null)?.d;
  return { valid: d?.valid ?? false, message: d?.message ?? '' };
}

/** 查询券核销记录列表 */
export async function fetchVerifyList(query: CouponVerifyQuery): Promise<CouponVerifyListResult> {
  const params: CouponVerifyListParams = {
    templateNo: query.templateNo,
    couponName: query.couponName,
    couponCode: query.couponCode,
    userNickname: query.userNickname,
    mobile: query.mobile,
    uid: query.uid,
    couponType: query.couponType || undefined,
    couponStatus: query.couponStatus || undefined,
    useStatus: query.useStatus || undefined,
    codeSource: query.codeSource || undefined,
    verifyBusiness: query.verifyBusiness,
    verifyAccount: query.verifyAccount,
    verifyTimeStart: query.verifyTimeRange?.[0],
    verifyTimeEnd: query.verifyTimeRange?.[1],
    page: query.page,
    pageSize: query.pageSize,
  };
  const res = await defHttp.get({
    url: '/api/coupon-verify/list',
    params,
  });
  const d = (res as ApiEnvelope<CouponVerifyListResult> | null)?.d;
  return {
    list: (d?.list ?? []).map(transformItem),
    total: d?.total ?? 0,
  };
}
