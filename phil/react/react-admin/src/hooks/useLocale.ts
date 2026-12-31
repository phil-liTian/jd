/*
 * @Author: phil
 * @Date: 2025-06-23 18:31:12
 */
import dayjs from 'dayjs';
import { useSelector } from 'react-redux';
import enUS from 'antd/es/locale/en_US';
import zhCN from 'antd/es/locale/zh_CN';

export const useLocale = () => {
  const locale = useSelector((state: any) => state.user.locale);
  return dayjs.locale(locale);
};

export const useAntdLocale = () => {
  const locale = useSelector((state: any) => state.user.locale);
  return locale === 'zh_CN' ? zhCN : enUS;
};
