import type { RouteRecordRaw } from 'vue-router'
import Layout from '@/layout/index.vue'
const pages = import.meta.glob('../../views/**/page.ts', { eager: true, import: 'default' })
const pageComps = import.meta.glob('../../views/**/index.vue')
const routes = Object.entries(pages).map(([path, meta]) => {
  const pageTSPath = path
  path = path.replace('../../views', '').replace('/page.ts', '')
  path = path || '/'
  path = path.substring(1, path.length)
  const name = path.split('/').filter(Boolean).join('-') || 'index'
  const compPath = pageTSPath.replace('page.ts', 'index.vue')
  console.log(name)
  return {
    path,
    name,
    component: pageComps[compPath],
    meta,
  }
})
console.log(routes)
const routData: Array<RouteRecordRaw> = [
  {
    path: '/a/paas-custom',
    component: Layout,
    meta: {
      title: '',
    },
    children: routes,
  },
]

export default routData
