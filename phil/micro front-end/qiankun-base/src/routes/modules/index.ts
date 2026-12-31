export const routes = [
  {
    path: "/app-vue",
    component: () => import("@/layout/index.vue"),
  },

  {
    path: "/app-react",
    component: () => import("@/layout/index.vue"),
  },
];
