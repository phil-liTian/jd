/*
 * @Author: phil
 * @Date: 2025-07-01 21:22:29
 */
import type { FC } from 'react';
import { UserOutlined, LockOutlined } from '@ant-design/icons';

interface CustomIconProps {
  type: string;
}

export const CustomIcon: FC<CustomIconProps> = props => {
  const { type } = props;
  let com = <UserOutlined />;

  if (type === 'permission') {
    com = <LockOutlined />;
  }

  return <span className="anticon">{com}</span>;
};
