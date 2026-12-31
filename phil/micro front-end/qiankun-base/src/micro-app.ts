/*
 * @Author: phil
 * @Date: 2025-07-04 10:37:12
 */
import { useAppStoreWithOut } from "./store/modules/app";
import { watch } from "vue";

export const microApps = [
  {
    name: "reactApp",
    entry: "//localhost:3001",
    container: "#subapp-viewport",
    activeRule: "/app-react",
  },
  {
    name: "vueApp",
    entry: "//localhost:8080",
    container: "#subapp-viewport",
    activeRule: "/app-vue",
  },
  {
    name: "vueCliApp",
    entry: "//localhost:3002",
    container: "#subapp-viewport",
    activeRule: "/app-vue-cli",
  },
  {
    name: "HomeApp",
    entry: "http://f.mp-t.mallcoo.cn:8088/a/home/",
    container: "#subapp-viewport",
    activeRule: "/home",
  },
];

const app = useAppStoreWithOut();
const onChangeStore = (fn: any) => {
  return watch(
    () => app.$state,
    (state) => {
      fn(state);
    },
    { deep: true }
  );
};
const apps = microApps.map((item) => {
  return {
    ...item,
    sandbox: {
      strictStyleIsolation: true, // 启用严格样式隔离
    },
    props: () => ({
      routerBase: item.activeRule, // 下发基础路由
      onChangeStore, // 下发一个方法，用于子应用更新store
      getGlobalState: {
        ...app.$state,
      }, // 下发getGlobalState方法
    }),
  };
});

export default apps;
