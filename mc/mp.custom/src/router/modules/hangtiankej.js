export default [
  {
    path: "/a/custom/hangtiankej",
    redirect: "/a/custom/hangtiankej",
    component: () => import("@/layout"),
    children: [
      {
        path: "hotelAuditList",
        name: "hotelAuditList",
        component: () => import("@/views/custom/hangtiankej/hotelAuditList"),
        meta: {
          title: "酒店认证审核",
          mall: true
        }
      },
      {
        path: "certificationRecordList",
        name: "certificationRecordList",
        component: () => import("@/views/custom/hangtiankej/certificationRecordList"),
        meta: {
          title: "业主认证记录",
          mall: true
        }
      }
    ]
  }
];
