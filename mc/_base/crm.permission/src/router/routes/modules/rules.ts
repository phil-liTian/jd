/*
 * @Author: phil
 * @Date: 2025-12-05 16:39:30
 */
import type { RouteRecordRaw } from 'vue-router';
import Layout from '@/layout/index.vue';
const pages = import.meta.glob('../../../views/**/page.ts', { eager: true, import: 'default' });
const pageComps = import.meta.glob('../../../views/**/index.vue');

const routes = Object.entries(pages)
  .map(([path, meta]) => {
    const pageTSPath = path;
    path = path.replace('../../../views', '').replace('/page.ts', '');
    path = path || '/';
    path = path.substring(1, path.length);
    const name = path.split('/').filter(Boolean).join('-') || 'index';
    const compPath = pageTSPath.replace('page.ts', 'index.vue');

    return {
      path,
      name,
      component: pageComps[compPath],
      meta,
      redirect: '',
    };
  })
  .filter(v => v.name !== 'demo' || import.meta.env.DEV);

const routData: Array<RouteRecordRaw> = [
  {
    path: '/',
    component: Layout,
    redirect: '/demo',
    children: routes as any,
  },
];

export default routData;
