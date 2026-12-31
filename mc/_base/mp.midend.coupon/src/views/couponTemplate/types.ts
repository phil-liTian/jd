/**
 * 券模板域私有类型
 * @description 仅供本域 *.vue / composables 使用，禁止跨域 import
 *   接口实体类型已上提到 @/types/couponTemplate，此处 re-export 保持域内 import 路径稳定
 */
export type {
  VoucherType,
  IndateType,
  ShowType,
  DateCycleType,
  JumpType,
  OrgNodeType,
  ValidityMode,
  CodeDisplayMode,
  CtaType,
  JumpButton,
  CardVoucherRuleOrgDTO,
  DailyPeriodTimeDTO,
  CardVoucherRuleV2DTO,
  VoucherFormData,
  VoucherEditDataResult,
  VoucherDetailResult,
  VoucherAddParams,
  VoucherModifyParams,
} from '@/types/couponTemplate';
