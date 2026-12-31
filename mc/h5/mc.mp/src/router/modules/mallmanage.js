import Layout from "@/layout";
export const mallmanage = [
  {
    path: "/a/home/mall/mallmanage",
    component: Layout,
    redirect: "/a/home/mall/mallmanage/malllist",
    children: [
      {
        path: "malllist",
        component: () => import("@/views/mallmanage/malllist.vue"),
        name: "malllist",
        meta: { title: "项目管理", icon: "", PermissionName: "QuerySimpleMallList" }
      },
      {
        path: "malladd",
        component: () => import("@/views/mallmanage/malladd.vue"),
        name: "malladd",
        meta: {
          title: "项目新增",
          icon: "",
          activeMenu: "malllist",
          PermissionName: "QuerySimpleMallAdd"
        }
      },
      {
        path: "malldetail",
        component: () => import("@/views/mallmanage/malldetail.vue"),
        name: "malldetail",
        meta: {
          title: "查看详情",
          icon: "",
          activeMenu: "malllist"
        }
      },
      {
        path: "projectlist",
        component: () => import("@/views/mallmanage/projectlist.vue"),
        name: "projectlist",
        meta: { title: "BI项目管理", icon: "", PermissionName: "QuerySimpleProjectList" }
      },
      {
        path: "projectadd",
        component: () => import("@/views/mallmanage/projectadd.vue"),
        name: "projectadd",
        meta: {
          title: "项目新增",
          icon: "",
          activeMenu: "projectlist",
          type: "id",
          PermissionName: "QuerySimpleProjectAdd",
          OtherPermissionName: "QuerySimpleProjectEdit"
        }
      },
      {
        path: "projectdetail",
        component: () => import("@/views/mallmanage/projectdetail.vue"),
        name: "projectdetail",
        meta: {
          title: "查看详情",
          icon: "",
          activeMenu: "projectlist",
          PermissionName: "QuerySimpleProjectGet"
        }
      }
    ]
  }
];
export default mallmanage;
