import { createRouter, createWebHistory, RouteRecordRaw } from "vue-router";
import sample from "./modules/sample";
import liteapp from "./modules/pay";

export const routes: Array<RouteRecordRaw> = [
  ...sample,
  ...liteapp,
  { path: "/404", redirect: "/a/vpay/404" },
];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

export default router;
