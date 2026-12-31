/**
 * 活动表单域私有类型
 * @description 仅供本域 *.vue / composables 使用，禁止跨域 import
 *   接口实体类型已上提到 @/types/activity，此处 re-export 保持域内 import 路径稳定
 */
export type {
  ActivityFormData,
  ActivityDetail,
  CalcRule,
  RuleLevel,
  RuleItem,
  TimeItem,
} from '@/types/activity';
