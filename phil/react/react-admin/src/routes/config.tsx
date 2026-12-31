/*
 * @Author: phil
 * @Date: 2025-07-04 20:36:22
 */
import type { FC, ReactElement } from 'react';
import type { RouteProps } from 'react-router';
import { useIntl } from 'react-intl';
import PrivateRoute from './privateRoute';

type WrapperRouteProps = RouteProps & {
  titleId: string;
  auth?: boolean;
};

const WrapperRouteComponent: FC<WrapperRouteProps> = ({ auth, titleId, ...props }) => {
  const { formatMessage } = useIntl();

  if (titleId) {
    // 设置页面标题
    document.title = formatMessage({ id: titleId });
  }

  return auth ? <PrivateRoute {...props} /> : (props.element as ReactElement);
};

export default WrapperRouteComponent;
