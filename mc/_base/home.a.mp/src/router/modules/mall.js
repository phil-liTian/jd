import Layout from "@/layout";
const mall = [
  {
    path: "/a/home/mall",
    redirect: "/a/home/mall/index",
    component: Layout,
    children: [
      {
        path: "shop-migrate",
        name: "ShopMigrate",
        component: () => import("@/views/mall/shopMigrate"),
        meta: { title: "商户迁移", PermissionName: "--" }
      },
      {
        path: "index",
        name: "HomeIndex",
        component: () => import("@/views/mall/index"),
        meta: {
          title: "首页",
          mall: true,
          PermissionName: "--"
        }
      }
    ]
  },
  {
    path: "/a/home/mall",
    component: Layout,
    // redirect: "/a/home/mall/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/mall/malllist"),
        name: "MallList",
        meta: {
          title: "项目管理",
          icon: "malllist",
          PermissionName: "MallList"
        }
      }

    ]
  }
];
export default mall;
