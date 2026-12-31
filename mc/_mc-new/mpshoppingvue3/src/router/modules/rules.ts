import type { RouteRecordRaw } from 'vue-router'
const Layout = () => import('@/layout/index.vue')
const pages = import.meta.glob('../../views/**/page.ts', { eager: true, import: 'default' })
const pageComps = import.meta.glob('../../views/**/index.vue')
const routes = Object.entries(pages).map(([path, meta]) => {
  const pageTSPath = path
  path = path.replace('../../views', '').replace('/page.ts', '')
  path = path || '/'
  path = path.substring(1, path.length)
  // console.log(path,'ggggggg')
  const name = path.split('/').filter(Boolean).map(s => s.charAt(0).toUpperCase() + s.slice(1)).join('-') || 'index'
  // console.log(name,'kkkkkkkk')
    //const name = path.split('/').filter(Boolean).join('-') || 'index'
  const compPath = pageTSPath.replace('page.ts', 'index.vue')
  return {
    path,
    name,
    component: pageComps[compPath],
    meta,
  }
})
const routData: Array<RouteRecordRaw> = [
  {
    path: '/a/shopping',
    component: Layout,
    meta: {
      title: '',
    },
    children: routes,
  },
]

export default routData
