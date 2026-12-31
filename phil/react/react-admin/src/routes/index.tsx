/*
 * @Author: phil
 * @Date: 2025-06-23 20:10:29
 */
import { type RouteObject } from 'react-router';
import { useRoutes, Navigate } from 'react-router-dom';
import { lazy } from 'react';
import type { FC } from 'react';
import LoginPage from '@p/login';
import LayoutPage from '@/layout/index';
import WrapperRouteComponent from './config';

const NotFound = lazy(() => import('@p/404'));
const Dashboard = lazy(() => import('@p/dashboard/index'));
const Documentation = lazy(() => import('@p/documentation/index'));

const routerList: RouteObject[] = [
  {
    path: '/login',
    element: <WrapperRouteComponent element={<LoginPage />} titleId="title.login" />,
  },
  {
    path: '/',
    element: <WrapperRouteComponent element={<LayoutPage />} titleId="" />,
    children: [
      {
        path: '',
        element: <Navigate to="/dashboard" replace />,
      },
      {
        path: 'dashboard',
        element: <WrapperRouteComponent element={<Dashboard />} titleId="title.dashboard" />,
      },
      {
        path: 'documentation',
        element: <WrapperRouteComponent element={<Documentation />} titleId="title.documentation" />,
      },
      {
        path: '*',
        element: <WrapperRouteComponent element={<NotFound />} titleId="title.notFount" />,
      },
    ],
  },
];

const RenderRouter: FC = () => {
  const element = useRoutes(routerList);

  return element;
};

export default RenderRouter;
