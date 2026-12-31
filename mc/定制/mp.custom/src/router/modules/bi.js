import Layout from "@/layout";
const report = [
  {
    path: "/a/custom/bi",
    component: Layout,
    redirect: "/a/custom/bi/taikoolimallsalesimporttobi",
    children: [
      {
        path: "TaikooliMallSalesImportToBI",
        component: () => import("@/views/custom/bi/TaikooliMallSalesImportToBI.vue"),
        name: "TaikooliMallSalesImportToBI",
        meta: {
          title: "太古里店铺销售导入BI",
          icon: "TaikooliMallSalesImportToBI",
          affix: true,
          mall: true
        }
      }
    ]
  }
];
export default report;
