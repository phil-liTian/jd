import Layout from "@/layout";
export const order = [
  {
    path: "/a/pms/order",
    component: Layout,
    redirect: "/a/pms/order/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/order/list.vue"),
        name: "orderList",
        meta: { title: "产品开通管理", icon: "", PermissionName: "GetOrderList" }
      },
      {
        path: "itemlist",
        component: () => import("@/views/order/itemList.vue"),
        name: "itemlist",
        meta: { title: "产品订单管理", icon: "", PermissionName: "GetOrderList" }
      },
      {
        path: "add",
        component: () => import("@/views/order/add.vue"),
        name: "orderAdd",
        meta: {
          title: "产品开通管理",
          activeMenu: "orderList",
          icon: "",
          PermissionName: "AddOrder"
        }
      },
      {
        path: "edit",
        component: () => import("@/views/order/add.vue"),
        name: "orderEdit",
        meta: {
          title: "产品开通管理",
          activeMenu: "orderList",
          icon: "",
          PermissionName: "UpdateOrder"
        }
      },
      {
        path: "approve",
        component: () => import("@/views/order/approve.vue"),
        name: "orderApprove",
        meta: {
          title: "产品开通管理",
          activeMenu: "orderList",
          icon: "",
          PermissionName: "ApproveOrder"
        }
      },
      {
        path: "detail",
        component: () => import("@/views/order/detail.vue"),
        name: "orderDetail",
        meta: {
          title: "产品开通管理",
          activeMenu: "orderList",
          icon: "",
          PermissionName: "--"
        }
      },
      {
        path: "finish",
        component: () => import("@/views/order/finish.vue"),
        name: "orderFinish",
        meta: { title: "产品开通管理", activeMenu: "orderList", icon: "", PermissionName: "--" }
      }
    ]
  }
];
export default order;
