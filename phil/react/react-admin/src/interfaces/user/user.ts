/*
 * @Author: phil
 * @Date: 2025-06-23 18:39:47
 */
import { type Device } from '@i/layout/index.interface';
export type Locale = 'zh_CN' | 'en_US';

export interface UserState {
  // 语言
  locale: Locale;

  // 是否折叠
  collapsed: boolean;

  // 设备
  device: Device;

  // 是否登录
  logged: boolean;
}
