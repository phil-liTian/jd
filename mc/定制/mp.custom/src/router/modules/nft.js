import Layout from "@/layout";
const nft = [
  {
    path: "/a/custom/nft",
    component: Layout,
    redirect: "/a/custom/nft/collectionList",
    children: [
      {
        path: "collectionList",
        component: () => import("@/views/custom/nft/collectionList.vue"),
        name: "collectionList",
        meta: { title: "数字藏品列表", icon: "collectionList", affix: true, mall: true }
      },
      {
        path: "digitalCollectionEdit",
        component: () => import("@/views/custom/nft/collectionEdit.vue"),
        name: "digitalCollectionEdit",
        meta: { title: "新建数字藏品", icon: "digitalCollectionEdit", affix: true, mall: true,activeMenu: "collectionList" }
      },
      {
        path: "digitalConfig",
        component: () => import("@/views/custom/nft/digitalConfig.vue"),
        name: "digitalConfig",
        meta: { title: "数字藏品配置", icon: "digitalConfig", affix: true, mall: true }
      },
      {
        path: "orderList",
        component: () => import("@/views/custom/nft/orderList.vue"),
        name: "orderList",
        meta: { title: "购买订单列表", icon: "orderList", affix: true, mall: true }
      },
      {
        path: "exOrderList",
        component: () => import("@/views/custom/nft/exOrderList.vue"),
        name: "exOrderList",
        meta: { title: "兑换单列表", icon: "exOrderList", affix: true, mall: true }
      },
      {
        path: "identityList",
        component: () => import("@/views/custom/nft/identityList.vue"),
        name: "identityList",
        meta: { title: "认证用户列表", icon: "orderList", affix: true, mall: true }
      },
    ]
  }
];
export default nft;
