import Layout from "@/layout";
export const prodcategory = [
  {
    path: "/a/pms/product/category",
    component: Layout,
    redirect: "/a/pms/product/category/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/prodcategory/list.vue"),
        name: "categoryList",
        meta: {
          title: "产品分类管理",
          icon: "",
          PermissionName: "QueryCategoryList",
          activeMenu: "productList"
        }
      }
    ]
  }
];
export default prodcategory;
