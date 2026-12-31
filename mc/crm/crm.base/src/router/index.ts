/*
 * @Author: phil
 * @Date: 2025-12-03 14:11:26
 */
import { createRouter, createWebHistory } from 'vue-router';
import type { RouteRecordRaw } from 'vue-router';
import Layout from '@c/mp-layout/default/index.vue';

// 路由配置 - 通过环境变量 VITE_APP_ENABLE_DEMO_ROUTES 控制是否注册
// 默认开发与预览环境开启，生产关闭以减小产物体积
const routes: RouteRecordRaw[] = import.meta.env.VITE_APP_ENABLE_DEMO_ROUTES === 'true' ? [
  {
    path: '/',
    redirect: '/demo'
  },
  {
    path: '/demo',
    component: () => import('@/views/demo/index.vue'),
    name: 'Demo',
    children: [
      {
        path: '',
        name: 'DemoWelcome',
        component: () => import('@/views/welcome/index.vue'),
      },
      {
        path: 'form',
        name: 'DemoForm',
        component: () => import('@/views/form/simple-demo.vue'),
      },
      {
        path: 'table',
        name: 'DemoTable',
        component: () => import('@/views/table/simple-demo.vue'),
      },
      {
        path: 'modal',
        name: 'DemoModal',
        component: () => import('@/views/modal/simple-demo.vue'),
      },
      {
        path: 'menu',
        name: 'DemoMenu',
        component: () => import('@/views/menu/demo.vue'),
      },
      {
        path: 'http',
        name: 'DemoHttp',
        component: () => import('@/views/http/demo.vue'),
      },
      {
        path: 'enum',
        name: 'DemoEnum',
        component: () => import('@/views/enum/demo.vue'),
      },
      {
        path: 'utils',
        name: 'DemoUtils',
        component: () => import('@/views/utils/demo.vue'),
      },
      {
        path: 'page',
        name: 'DemoPage',
        component: () => import('@/views/page/simple-demo.vue'),
      },
      {
        path: 'layout',
        name: 'DemoLayout',
        component: () => import('@/views/layout/simple-demo.vue'),
      },
      {
        path: 'organization',
        name: 'DemoOrganization',
        component: () => import('@/views/business/organization/index.vue'),
      },
      {
        path: 'cropper',
        name: 'DemoCropper',
        component: () => import('@/views/business/cropper/index.vue'),
      },
      {
        path: 'richtext',
        name: 'DemoRichText',
        component: () => import('@/views/business/richtext/index.vue'),
      },
      {
        path: 'pagination',
        name: 'DemoPagination',
        component: () => import('@/views/business/pagination/index.vue'),
      },
      {
        path: 'architecture',
        name: 'DemoArchitecture',
        component: () => import('@/views/architecture/index.vue'),
      },
    ],
  },
  {
    path: '/intro',
    name: 'Intro',
    component: () => import('@/views/introduce/index.vue'),
  },
  {
    path: '/frontend-tools',
    component: () => import('@/views/frontend-tools/index.vue'),
    name: 'FrontendTools',
    children: [
      {
        path: '',
        redirect: '/frontend-tools/auto-publish',
      },
      {
        path: 'auto-publish',
        name: 'FrontendToolsAutoPublish',
        component: () => import('@/views/frontend-tools/auto-publish/index.vue'),
        meta: { title: '自动发布（分支选择）' },
      },
      {
        path: 'auto-publish-base',
        name: 'FrontendToolsAutoPublishBase',
        component: () => import('@/views/frontend-tools/auto-publish/base.vue'),
        meta: { title: '自动发布（最新分支）' },
      },
    ],
  },
  // 兼容旧路径
  { path: '/welcome', redirect: '/demo' },
  { path: '/form', redirect: '/demo/form' },
  { path: '/table', redirect: '/demo/table' },
  { path: '/modal', redirect: '/demo/modal' },
  { path: '/menu', redirect: '/demo/menu' },
  { path: '/page', redirect: '/demo/page' },
  { path: '/business/organization', redirect: '/demo/organization' },
  {
    path: '/layout',
    component: Layout,
    name: 'Layout',
    children: [
      {
        path: '/layout/index',
        component: () => import('@/views/layout/simple-demo.vue'),
        name: 'LayoutIndex',
      },
    ],
  },
  {
    path: '/business',
    name: 'Business',
    meta: {
      title: '业务管理',
      icon: 'business'
    },
    children: [
      {
        path: '/business/organization',
        name: 'Organization',
        component: () => import('@/views/business/organization/index.vue'),
        meta: {
          title: '组织管理',
          icon: 'organization'
        }
      }
    ]
  },
] : [];

// 创建路由实例
const router = createRouter({
  history: createWebHistory('/a/base'),
  routes,
});

export default router;
