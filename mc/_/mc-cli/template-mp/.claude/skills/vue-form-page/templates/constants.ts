/**
 * 活动表单域展示映射常量
 */
import type { CalcRule, RuleLevel } from './types';

/** 通用下拉选项生成 */
function toOptions<T extends string | number>(
  map: Record<T & (string | number), string | { label: string }>
): Array<{ value: T; label: string }> {
  return (Object.keys(map) as unknown as T[]).map(value => {
    const item = map[value as T & (string | number)];
    return {
      value,
      label: typeof item === 'string' ? item : item.label,
    };
  });
}

/** 计算规则映射 */
export const CALC_RULE_MAP: Record<CalcRule, string> = {
  1: '活动期间累计消费',
  2: '每日累计消费',
  3: '单笔消费',
};

/** 计算规则下拉选项 */
export const CALC_RULE_OPTIONS = toOptions(CALC_RULE_MAP);

/** 规划层级映射 */
export const RULE_LEVEL_MAP: Record<RuleLevel, string> = {
  mall: '商场层',
  merchant: '商户层',
  format: '业态层',
  block: '街区层',
};

/** 规划层级下拉选项 */
export const RULE_LEVEL_OPTIONS = toOptions(RULE_LEVEL_MAP);

/** 参与项目下拉选项（示例，实际业务中可能从接口获取） */
export const PROJECT_OPTIONS = [
  { value: 'projectA', label: '演示项目A' },
  { value: 'projectB', label: '演示项目B' },
  { value: 'projectC', label: '演示项目C' },
  { value: 'projectD', label: '演示项目D' },
];

/** 星期选项 */
export const WEEKDAY_OPTIONS = [
  { value: 1, label: '周一' },
  { value: 2, label: '周二' },
  { value: 3, label: '周三' },
  { value: 4, label: '周四' },
  { value: 5, label: '周五' },
  { value: 6, label: '周六' },
  { value: 7, label: '周日' },
];
