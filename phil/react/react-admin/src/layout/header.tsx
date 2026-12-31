/*
 * @Author: phil
 * @Date: 2025-06-25 17:15:40
 */
import { Layout, theme as antTheme } from 'antd';
import { MenuUnfoldOutlined, MenuFoldOutlined } from '@ant-design/icons';
import AntSvg from '@/assets/logo/antd.svg';
import ReactSvg from '@/assets/logo/react.svg';
import type { FC } from 'react';
const { Header } = Layout;

interface HeaderProps {
  collapsed: boolean;
}

const HeaderComponent: FC<HeaderProps> = ({ collapsed }) => {
  const { token } = antTheme.useToken();
  return (
    <Header style={{ backgroundColor: token.colorBgContainer }} className="layout-page-header">
      <div className="logo" style={{ width: collapsed ? 80 : 200 }}>
        {/* <img src={ReactSvg} alt="react" /> */}
        <img src={AntSvg} alt="antd" />
      </div>

      <div className="layout-page-header-main">
        <div>
          <span>{collapsed ? <MenuFoldOutlined /> : <MenuUnfoldOutlined />}</span>
        </div>
      </div>
    </Header>
  );
};

export default HeaderComponent;
