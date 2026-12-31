import { createRouter, createWebHistory, RouteRecordRaw } from "vue-router";
import wecom from "./modules/wecom";

export const routes: Array<RouteRecordRaw> = [
  ...wecom,
  { path: "/404", redirect: "/a/wecom/404" },
];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

export default router;
