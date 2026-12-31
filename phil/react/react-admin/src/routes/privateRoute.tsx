/*
 * @Author: phil
 * @Date: 2025-07-04 20:56:49
 */
import type { FC } from 'react';
import { Result } from 'antd';
import type { RouteProps } from 'react-router';
import { useSelector } from 'react-redux';

const PrivateRoute: FC<RouteProps> = props => {
  const { logged } = useSelector((state: any) => state.user);
  if (logged) {
    return props.element;
  } else {
    return <Result status="403" />;
  }
};

export default PrivateRoute;
