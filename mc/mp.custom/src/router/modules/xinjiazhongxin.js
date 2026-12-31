import Layout from "@/layout";
const xinjiazhongxin = [
  {
    path: "/a/custom/xinjiazhongxin/qrUpgrade",
    component: Layout,
    redirect: "/a/custom/xinjiazhongxin/qrUpgrade/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/xinjiazhongxin/qrUpgrade/list.vue"),
        name: "XJZXQRUpgradeList",
        meta: { title: "扫码升级活动", icon: "", affix: true, mall: true }
      },
      {
        path: "edit",
        component: () => import("@/views/custom/xinjiazhongxin/qrUpgrade/edit.vue"),
        name: "XJZXQRUpgradeEdit",
        meta: { title: "活动详情", icon: "", affix: true, mall: true, activeMenu: "XJZXQRUpgradeList" }
      },
      {
        path: "recordList",
        component: () => import("@/views/custom/xinjiazhongxin/qrUpgrade/recordList.vue"),
        name: "XJZXQRUpgradeRecordList",
        meta: { title: "扫码升级参与记录", icon: "", affix: true, mall: true, activeMenu: "XJZXQRUpgradeList" }
      }
    ]
  }
];
export default xinjiazhongxin;