import { RouteRecordRaw } from "vue-router";
import Layout from "@/layout/index.vue";

const productMaint: Array<RouteRecordRaw> = [
  {
    path: "/a/pms2/productMaint",
    component: Layout,
    children: [
      {
        path: "manage",
        name: "ProductMaintManage",
        meta: {
          title: "产品维保管理",
          permisstion: ['CheckMaintList'],
          keepAlive: true,
        },
        component: () => import("@/views/productMaint/manage.vue"),
      },
    ],
  },
];

export default productMaint;
