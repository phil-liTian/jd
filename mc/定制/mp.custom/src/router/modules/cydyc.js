import Layout from "@/layout";
const cydyc = [
  {
    path: "/a/custom/cydyc",
    component: Layout,
    redirect: "/a/custom/cydyc/rentalList",
    children: [
      {
        path: "rentalApply",
        component: () => import("@/views/custom/cydyc/rentalApply.vue"),
        name: "CYDYCRentalApply",
        meta: { title: "租赁申请记录", icon: "custom", affix: true, mall: true }
      },
      {
        path: "rentalList",
        component: () => import("@/views/custom/cydyc/rentalList.vue"),
        name: "CYDYCRentalList",
        meta: { title: "租赁列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "rentalEdit",
        component: () => import("@/views/custom/cydyc/rentalEdit.vue"),
        name: "CYDYCRentalEdit",
        meta: { title: "租赁编辑", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default cydyc;