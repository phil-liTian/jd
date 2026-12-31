/*
 * @Author: phil
 * @Date: 2026-07-27 17:24:36
 */
/**
 * 券发放渠道域展示映射常量
 */
import type { ChannelState, ChannelType } from './types';

type TagType = 'success' | 'info' | 'warning' | 'danger' | 'primary';

/** 渠道类型映射 */
export const CHANNEL_TYPE_MAP: Record<ChannelType, string> = {
  1: '标准',
  2: '定制',
};

/** 渠道状态映射 */
export const CHANNEL_STATE_MAP: Record<ChannelState, { label: string; tagType: TagType }> = {
  2: { label: '冻结', tagType: 'warning' },
  3: { label: '正常', tagType: 'success' },
};

/** 通用下拉选项生成 */
function toOptions<T extends string | number>(
  map: Record<T & (string | number), string | { label: string }>
): Array<{ value: T; label: string }> {
  return (Object.keys(map) as unknown as T[]).map(key => {
    const value = (Number.isNaN(Number(key)) ? key : Number(key)) as T;
    const item = map[key as T & (string | number)];
    return {
      value,
      label: typeof item === 'string' ? item : item.label,
    };
  });
}

/** 渠道类型下拉选项 */
export const CHANNEL_TYPE_OPTIONS = toOptions(CHANNEL_TYPE_MAP);

/** 渠道状态下拉选项（含全部） */
export const CHANNEL_STATE_OPTIONS = [
  { value: '', label: '全部' },
  { value: 3, label: '正常' },
  { value: 2, label: '冻结' },
];
