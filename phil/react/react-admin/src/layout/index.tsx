/*
 * @Author: phil
 * @Date: 2025-06-25 17:03:43
 */
import type { FC } from 'react';
import { useCallback, useEffect, useState } from 'react';
import { Outlet } from 'react-router-dom';
import { useSelector, useDispatch } from 'react-redux';
import { Layout, theme as antTheme } from 'antd';
import { getMenuList } from '@api/layout.api';
import HeaderComponent from './header';
import MenuComponent from './menu';
import './index.less';

const { Sider, Content } = Layout;

const LayoutPage: FC = () => {
  const { collapsed } = useSelector((state: any) => state.user);
  const dispatch = useDispatch();
  const { token } = antTheme.useToken();
  const [menuList, setMenuList] = useState([]);

  const fetchMenuList = useCallback(async () => {
    const menuList = await getMenuList();

    setMenuList(menuList);
  }, [dispatch]);

  useEffect(() => {
    fetchMenuList();
  }, [fetchMenuList]);

  return (
    <Layout className="layout-page">
      <HeaderComponent collapsed={collapsed} />
      <Layout>
        <Sider className="layout-page-sider" style={{ backgroundColor: token.colorBgContainer }}>
          <MenuComponent menuList={menuList} />
        </Sider>
        <Content className="layout-page-content">
          {/* tag处理 */}
          <Outlet />
        </Content>
      </Layout>
    </Layout>
  );
};

export default LayoutPage;
