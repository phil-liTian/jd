/*
 * @Author: phil
 * @Date: 2026-03-06
 * 活动分类mock接口
 */
import { MockMethod } from 'vite-plugin-mock';
import { getActivityCategories, getSubCategories } from './activity-category-api';

export default [
  {
    url: '/api/activity/categories',
    method: 'get',
    response: () => {
      return getActivityCategories();
    },
  },
  {
    url: '/api/activity/subcategories',
    method: 'get',
    response: ({ query }) => {
      const parentId = parseInt(query.parentId as string) || 0;
      return getSubCategories(parentId);
    },
  },
] as MockMethod[];