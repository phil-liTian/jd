import Vue from "vue";
import router, { constantRoutes } from "../router";
import { getToken } from "@/utils/auth";

let menu_data = {
  appId: '4',
  siteId: 0,
  groupId: 0,
  subGroupId: 0,
  mallId: 0,
  shopId: 0
};

// 平台枚举appid
// let enum_appid = {
//   mgroupID: "15",
//   mallID: "5",
//   operatorID: "4"
// };

router.beforeEach((to, from, next) => {
  setTimeout(async () => {
    const options = {
      hasToken: getToken(),
      menu_data,
      beforeEachCallback: async (to, from, next, menu_data) => {
        // 例如
        // return Promise.resolve().then(() => {
        //   console.log('menu_data', menu_data);
        // })
        // 或者
        // menu_data.appId = '';
      }
    };
    window.setRouterHandler({ to, from, next, options });
  }, 100);
})

window.onload = function() {
  if (window.LayComponentPlugin) {
    Vue.use(window.LayComponentPlugin, {
      // process变量
      envConfig: process.env,
      router,
      appId: "4",
      menu_data: {},
      constantRoutes,
    });
  }
};

