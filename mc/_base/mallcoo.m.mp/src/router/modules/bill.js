const router = [
  {
    path: "/m/bill/shopList/index",
    component: () => import("@/views/bill/shopList/index"),
    meta: { title: "商户列表", auth: true, keepAlive: false },
  },
  {
    path: "/m/bill/detail/index",
    component: () => import("@/views/bill/detail/index"),
    meta: { title: "票据配置", auth: true, keepAlive: false },
  },
  {
    path: "/m/bill/camera/index",
    component: () => import("@/views/bill/camera/index"),
    meta: { title: "调整票据方向", auth: true, keepAlive: false },
  },
  {
    path: "/m/bill/shopConfig/index",
    component: () => import("@/views/bill/shopConfig/index"),
    name: "BillShopConfig",
    meta: { title: "商户识别配置", auth: true, keepAlive: false },
  },
  {
    path: "/m/bill/mallConfig/index",
    component: () => import("@/views/bill/mallConfig/index"),
    meta: { title: "商场识别配置", auth: true, keepAlive: false },
  },
  {
    path: "/m/bill/guide/index",
    component: () => import("@/views/bill/guide/index"),
    meta: { title: "使用须知", auth: false, keepAlive: false },
  },
  {
    path: "/m/bill/selectShop/index",
    component: () => import("@/views/bill/selectShop/index"),
    meta: { title: "选择商户", auth: true, keepAlive: false },
  },
]
export default router
