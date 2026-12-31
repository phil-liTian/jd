/*
 * @Author: phil
 * @Date: 2025-08-01 13:31:35
 */
/// <reference types="vite/client" />

declare module "remoteApp/*" {
  import { DefineComponent } from "vue";
  const component: DefineComponent<{}, {}, any>;
  export default component;
}
