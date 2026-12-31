import { RouteRecordRaw } from "vue-router";
import Layout from "@/layout/index.vue";

const product: Array<RouteRecordRaw> = [
  {
    path: "/a/pms2/product",
    component: Layout,
    children: [
      {
        path: "manage",
        name: "ProductManage",
        meta: {
          title: "产品子订单管理",
          permisstion: ['CheckPmsOrderList'],
          keepAlive: true,
        },
        component: () => import("@/views/product/manage.vue"),
      },
    ],
  },
];

export default product;
