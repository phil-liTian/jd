/*
 * @Author: phil
 * @Date: 2025-06-26 18:21:26
 */
import { useIntl, type MessageDescriptor } from 'react-intl';
import { en_US } from './en-US/index';
import { zh_CN } from './zh-CN/index';

type Id = keyof typeof en_US;

interface Props extends MessageDescriptor {
  id: Id;
}

export const localeConfig = {
  zh_CN,
  en_US,
};

type FormatMessageProps = (descriptor: Props) => string;

export const useLocale = () => {
  const { formatMessage: _formatMessage, ...res } = useIntl();

  const formatMessage: FormatMessageProps = _formatMessage;

  return {
    ...res,
    formatMessage,
  };
};
