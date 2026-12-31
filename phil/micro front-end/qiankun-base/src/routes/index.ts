import { createWebHistory, createRouter } from "vue-router";
import { routes } from "./modules/index";

const router = createRouter({
  history: createWebHistory(),
  routes,
});

export const setupRouter = (app: any) => {
  console.log("router", router);

  app.use(router);
};
