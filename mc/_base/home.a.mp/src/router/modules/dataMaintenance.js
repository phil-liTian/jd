// 登录后独立直达，不增加菜单权限点或依赖Layout。
const dataMaintenance = [
  {
    path: "/a/home/dataMaintenance/index",
    name: "DataMaintenance",
    component: () => import("@/views/dataMaintenance/index"),
    meta: { title: "MongoDB 数据维护" }
  }
];
export default dataMaintenance;
