import Layout from "@/layout/index.vue";
import { RouteRecordRaw } from "vue-router";

const Sample: Array<RouteRecordRaw> = [
  {
    path: "/a/liteapp2/sample",
    component: Layout,
    children: [
      {
        path: "index",
        name: "SampleIndex",
        component: () => import("@/views/sample/index.vue"),
        meta: {
          title: "页面示例",
        },
      },
      {
        path: "detail",
        name: "SampleDetail",
        component: () => import("@/views/sample/detail.vue"),
        meta: {
          title: "页面示例",
          mall: true,
        },
      },
    ],
  },
];

export default Sample;
