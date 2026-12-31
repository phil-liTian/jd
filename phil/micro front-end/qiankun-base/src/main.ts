/*
 * @Author: phil
 * @Date: 2025-07-03 16:38:02
 */
import { createApp } from "vue";
import { registerMicroApps, start } from "../node_modules/qiankun/packages/qiankun/src/index";
import Antd from "ant-design-vue";
import "ant-design-vue/dist/reset.css";
import App from "./App.vue";
import { setupStore } from "./store";
import { setupRouter } from "./routes";
import apps from "./micro-app";

const app = createApp(App);
setupStore(app);
setupRouter(app);
app.use(Antd);
app.mount("#app");

registerMicroApps(apps);

window.addEventListener(
  "my-micro-app-event",
  (e: any) => {
    console.log("my-micro-app-event", e.detail);
  },
  false
);

// setDefaultMountApp("/app-vue");
start();
