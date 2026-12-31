/*
 * @Author: phil
 * @Date: 2025-05-08 18:15:59
 */
import LayComponent from "./laycomponent/index.vue";

const LayComponentPlugin = {
  name: "LayComponentPlugin11111",
  install(app) {
    console.log("LayComponent", LayComponent);

    app.component("LayComponent", LayComponent);
  },
};

window.LayComponentPlugin = LayComponentPlugin;
