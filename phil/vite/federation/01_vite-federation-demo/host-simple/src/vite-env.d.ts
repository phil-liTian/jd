/*
 * @Author: phil
 * @Date: 2025-07-08 10:04:15
 */
/// <reference types="vite/client" />

// Add a type declaration for the module if necessary
declare module "remoteApp/*" {
  import { DefineComponent } from "vue";
  const component: DefineComponent<{}, {}, any>;
  export default component;
}
