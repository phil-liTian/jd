import Layout from "@/layout";
const zhonghuan = [
    {
        path: "/a/custom/zhonghuan/reserveParkingSpace",
        component: Layout,
        redirect: "/a/custom/zhonghuan/reserveParkingSpace/config",
        children: [
            {
                path: "config",
                component: () => import("@/views/custom/zhonghuan/reserveParkingSpace/config.vue"),
                name: "zhonghuan-reserveParkingSpaceConfig",
                meta: { title: "预约车位配置", icon: "company", affix: true, mall: true }
            },
              {
                path: "record",
                component: () => import("@/views/custom/zhonghuan/reserveParkingSpace/record.vue"),
                name: "zhonghuan-reserveParkingSpaceRecord",
                meta: { title: "预约订单", icon: "company", affix: true, mall: true }
            },
        ]
    }
];
export default zhonghuan;