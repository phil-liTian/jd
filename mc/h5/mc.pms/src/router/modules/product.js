import Layout from "@/layout";
export const product = [
  {
    path: "/a/pms/product",
    component: Layout,
    redirect: "/a/pms/product/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/product/list.vue"),
        name: "productList",
        meta: { title: "产品库管理", icon: "", PermissionName: "QueryProductList" }
      },
      {
        path: "add",
        component: () => import("@/views/product/add.vue"),
        name: "productAdd",
        meta: {
          title: "新增产品",
          icon: "",
          activeMenu: "productList",
          PermissionName: "AddProduct"
        }
      },
      {
        path: "edit",
        component: () => import("@/views/product/add.vue"),
        name: "productEdit",
        meta: {
          title: "编辑产品",
          icon: "",
          activeMenu: "productList",
          PermissionName: "UpdateProduct"
        }
      }
    ]
  }
];
export default product;
