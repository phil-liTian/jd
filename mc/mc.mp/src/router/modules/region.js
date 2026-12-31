import Layout from "@/layout";
export const region = [
  {
    path: "/a/home/region",
    component: Layout,
    redirect: "/a/home/region/regionlist",
    children: [
      {
        path: "regionlist",
        component: () => import("@/views/region/regionlist.vue"),
        name: "regionList",
        meta: { title: "区域数据管理", icon: "", PermissionName: "RegionList" }
      },
      {
        path: "regionedit",
        component: () => import("@/views/region/region.vue"),
        name: "region",
        meta: {
          title: "区域数据管理",
          icon: "",
          activeMenu: "regionList",
          PermissionName: "RegionEdit"
        }
      }
    ]
  }
];
export default region;
