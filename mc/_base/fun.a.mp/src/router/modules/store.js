import Layout from '@/layout'
const store = [
  {
    path: '/a/fun/Store',
    component: Layout,
    name: 'store',
    alwaysShow: true,
    redirect: '/a/fun/Store/Product/List',
    meta: { title: '实物商品管理', icon: 'contract' },
    children: [
      {
        path: 'Product/List',
        name: 'productManage',
        component: () => import('@/views/store/product/list'),
        meta: { title: '商品管理', icon: 'dashboard', mall: true },
      },
      {
        path: 'Product/Add',
        name: 'productAdd',
        component: () => import('@/views/store/product/add'),
        hidden: true,
        meta: { title: '添加商品', icon: 'dashboard', mall: true, activeMenu: 'productManage' },
      },
      {
        path: 'Product/CategoryList',
        name: 'productcatgoryManage',
        component: () => import('@/views/store/productcategory/list'),
        meta: { title: '商品类别管理', icon: 'dashboard', mall: true },
      },
      {
        path: 'VProductMall/OrderList',
        name: 'VProductOrderList',
        component: () => import('@/views/store/product/orderlist'),
        meta: { title: '虚拟商品订单', icon: 'dashboard', mall: true },
      },
      {
        path: 'Prize/DeliverList',
        name: 'PrizeDeliverList',
        component: () => import('@/views/store/product/deliver'),
        meta: { title: '奖品发货管理', icon: 'dashboard', mall: true },
      },
      {
        path: 'Product/HistoryList',
        name: 'productHistoryList',
        component: () => import('@/views/store/product/historylist'),
        meta: { title: '库存流水', icon: 'dashboard', mall: true },
      },
    ],
  },
  // {
  //   path: '/a/fun/Store/VProductOfMall',
  //   component: Layout,
  //   name: 'store',
  //   alwaysShow: true,
  //   redirect: '/a/fun/Store/VProductOfMall/ListOfMall',
  //   meta: { title: '虚拟商品管理', icon: 'contract' },
  //   children: [
  //     {
  //       path: 'ListOfMall',
  //       name: 'vproductListOfMallManage',
  //       component: () => import('@/views/virtualproduct/vproductmall/listofmall'),
  //       meta: { title: '商品列表', icon: 'dashboard', mall: true },
  //     },
  //     {
  //       path: 'HistoryListOfMall',
  //       name: 'vproductHistoryListOfMall',
  //       component: () => import('@/views/virtualproduct/vproductmall/historylistofmall'),
  //       meta: { title: '商品库存', icon: 'dashboard', mall: true },
  //     },
  //   ],
  // },
]
//项目层
export default store
