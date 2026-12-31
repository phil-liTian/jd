import Layout from '@/layout'
const operationcenter = {
  path: '/a/fun/Store/VProduct',
  component: Layout,
  name: 'operationcenter',
  alwaysShow: true,
  meta: { title: '运营中心', icon: 'contract' },
  children: [
    {
      path: 'List',
      name: 'vproductManage',
      component: () => import('@/views/virtualproduct/vproduct/list'),
      meta: { title: '虚拟商品管理', icon: 'dashboard' },
    },
    {
      path: 'VPMList',
      name: 'vproductmallManage',
      component: () => import('@/views/virtualproduct/vproductmall/list'),
      meta: { title: '虚拟商品分配', icon: 'dashboard' },
    },
    {
      path: 'VPMHistoryList',
      name: 'vproductmallHistoryListManage',
      component: () => import('@/views/virtualproduct/vproductmall/historylist'),
      meta: { title: '虚拟商品库存', icon: 'dashboard' },
    },
    {
      path: 'OrderList',
      name: 'vproductOrderList',
      component: () => import('@/views/virtualproduct/vproductmall/orderlist'),
      meta: { title: '虚拟商品订单', icon: 'dashboard' },
    },
    //
    
    
  ],
}
export default operationcenter
