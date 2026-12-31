import Layout from "@/layout";
const report = [
  {
    path: "/a/custom/report",
    component: Layout,
    redirect: "/a/custom/report/xianxianyangairportshoprent",
    children: [
      {
        path: "XiAnXianYangAirportShopRent",
        component: () => import("@/views/custom/report/XiAnXianYangAirportShopRent.vue"),
        name: "XiAnXianYangAirportShopRent",
        meta: {
          title: "店铺经营报表",
          icon: "XiAnXianYangAirportShopRent",
          affix: true,
          mall: true
        }
      }
    ]
  },
  {
    path: "/a/custom/report",
    component: Layout,
    redirect: "/a/custom/report/brookfieldMemberMonthlyReport",
    children: [
      {
        path: "brookfieldMemberMonthlyReport",
        component: () => import("@/views/custom/report/brookfield/memberMonthlyReport.vue"),
        name: "brookfieldMemberMonthlyReport",
        meta: {
          title: "会员运营概览",
          icon: "brookfieldMemberMonthlyReport",
          affix: true,
          mall: true
        }
      }
    ]
  },
  {
    path: "/a/custom/report",
    component: Layout,
    redirect: "/a/custom/report/brookfieldMemberMonthlyReportByGender",
    children: [
      {
        path: "brookfieldMemberMonthlyReportByGender",
        component: () => import("@/views/custom/report/brookfield/memberMonthlyReportByGender.vue"),
        name: "brookfieldMemberMonthlyReportByGender",
        meta: {
          title: "会员画像-性别属性",
          icon: "brookfieldMemberMonthlyReportByGender",
          affix: true,
          mall: true
        }
      }
    ]
  },
  {
    path: "/a/custom/report",
    component: Layout,
    redirect: "/a/custom/report/brookfieldMemberMonthlyReportByAge",
    children: [
      {
        path: "brookfieldMemberMonthlyReportByAge",
        component: () => import("@/views/custom/report/brookfield/memberMonthlyReportByAge.vue"),
        name: "brookfieldMemberMonthlyReportByAge",
        meta: {
          title: "会员画像-年龄属性",
          icon: "brookfieldMemberMonthlyReportByAge",
          affix: true,
          mall: true
        }
      }
    ]
  },
  {
    path: "/a/custom/report",
    component: Layout,
    redirect: "/a/custom/report/brookfieldMemberMonthlyReportBonus",
    children: [
      {
        path: "brookfieldMemberMonthlyReportBonus",
        component: () => import("@/views/custom/report/brookfield/memberMonthlyReportBonus.vue"),
        name: "brookfieldMemberMonthlyReportBonus",
        meta: {
          title: "会员积分情况概览",
          icon: "brookfieldMemberMonthlyReportBonus",
          affix: true,
          mall: true
        }
      }
    ]
  }
];
export default report;
