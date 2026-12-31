import Layout from '@/layout'
const globalconfig = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'globalconfig',
  alwaysShow: true,
  meta: { title: '全局配置', icon: 'contract' },
  children: [
    {
      path: 'GlobalConfig/Edit',
      name: 'GlobalConfigEdit',
      component: () => import('@/views/lottery/globalconfig/edit'),
      meta: { title: '全局配置', icon: 'dashboard', mall: true },

    },
  ],
}
export default globalconfig
