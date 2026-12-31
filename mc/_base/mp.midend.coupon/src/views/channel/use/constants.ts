/*
 * @Author: phil
 * @Date: 2026-07-27 18:16:08
 */
/**
 * 投放渠道域展示映射常量
 */
import type { ChannelType } from './types';

/** 渠道类型映射 */
export const CHANNEL_TYPE_MAP: Record<ChannelType, string> = {
  1: '标准',
  2: '定制',
};

/** 渠道类型下拉选项 */
export const CHANNEL_TYPE_OPTIONS: Array<{ value: ChannelType; label: string }> = [
  { value: 1, label: '标准' },
  { value: 2, label: '定制' },
];
