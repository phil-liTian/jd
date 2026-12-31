import Layout from '@/layout'
const ims = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'ims',
  alwaysShow: true,
  meta: { title: '规则营销记录', icon: 'contract' },
  children: [
    {
      path: 'Ims/List',
      name: 'ImsList',
      component: () => import('@/views/lottery/ims/list'),
      meta: { title: '规则营销记录', icon: 'dashboard', mall: true },

    },
  ],
}
export default ims
