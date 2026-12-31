import router from "./router";
import store from "./store";
import { Message } from "element-ui";
import NProgress from "nprogress"; // progress bar
import "nprogress/nprogress.css"; // progress bar style
import { getToken } from "@/utils/auth"; // get token from cookie
import menu_pmsn from "@/utils/pmsn_menu";
import config from "@/utils/config";
import Vue from 'vue';
import LayComponent from 'mp.layout/index'
NProgress.configure({ showSpinner: false }); // NProgress Configuration

let propOptions = {
  baseUrl: config.mpBase,
  menuApi: '', //本地代理到 //mp-t.mallcoo.cn
  signoutUrl: config.signoutUrl,
  passwordUrl: config.passwordUrl,
  handleUrl: config.handleUrl,
  imgPath: config.picRoot,
  authConfigApi: config.authConfigApi
};
let menu_data = {
  AppID: 5,
  SiteID: 0,
  GroupID: 0,
  SubGroupID: 0,
  MallID: 0,
  ShopID: 0
};

// 平台枚举appid
let enum_appid = {
  mgroupID: "15",
  mallID: "5",
  operatorID: "4"
};
Vue.use(LayComponent, {
  router, propOptions: propOptions, menu_data: {
    appId: 5,
    siteId: 0,
    mallId: 0,
    subGroupId: 0,
    shopId: 0
  },
  beforeEachCallback: async (menu_data, { to, from, next, menuList }) => {
    // 组织架构页面
    menu_data = await beforeEach(to, from, next, menuList);
    return menu_data
  },
})
async function beforeEach (to, from, next, menuList) {
  NProgress.start();

  document.title = `${to.meta.title || ""} - 互动项目管理系统`;
  // determine whether the user has logged in

  const hasToken = getToken();
  // 层级类型
  const mgroupID = to.query.mgroupID;
  const mallId = to.query.mallID || to.query.mallID || to.query.mallid || to.query.mallId;

  // 默认是运营层
  let appId = "5";

  // meta 记录 项目层 mall:true, 不带mid时 跳404
  if (to.meta.mall) {
    if (!mallId) {
      next({ path: "/a/custom/404" });
      return;
    }
    appId = enum_appid["mallID"];
    menu_data.MallID = mallId;
  } else if (mgroupID) {
    appId = enum_appid["mgroupID"];
    menu_data.GroupID = mgroupID;
    await store.dispatch("user/resetMall");
  } else {
    await store.dispatch("user/resetMall");
  }

  menu_data.AppID = appId;
  await store.dispatch("user/setAppid", appId);
  await store.dispatch("user/setMallId", mallId);
  if (hasToken) {
    if (to.path === "/login") {
      // if is logged in, redirect to the home page
      next({ path: "/" });
      NProgress.done();
    } else {
      const hasGetMenu = store.getters.menus[appId];
      // 用户name
      const name = store.getters.name;
      if (hasGetMenu) {
        // next();
      } else {
        try {
          const isHas = menu_pmsn.some(item => {
            return to.path.includes(item.path);
          }),
            item = menu_pmsn.find(item => {
              return to.path.includes(item.path);
            });

          if (isHas) {
            menu_data.AppID = item.appId;
            menu_data.SiteID = item.siteId;
          } else {
            menu_data.SiteID = 19;
          }

          // get user info
          // const { MenuList } = await store.dispatch("user/getMenu", menu_data);

          // todo  接口得拆  用户（仅一次）|项目 两个
          // await store.dispatch("user/getBasic", mallId ? { MallID: mallId } : {});
          // 获取环境

          if (!name) {
            // await store.dispatch("user/getUserInfo", {});
            await store.dispatch("settings/changeEnv", location.host);
            // await store.dispatch("user/getPermission");
          }

          // next();
        } catch (error) {
          // remove token and go to login page to re-login
          await store.dispatch("user/resetToken");
          Message.error(error || "Has Error");
          location.href = `${config.loginUrl}/Login?callbackUrl=${encodeURIComponent(
            location.href
          )}`;
          NProgress.done();
        }
      }
    }
  } else {
    next();
    location.href = `${config.loginUrl}/Login?callbackUrl=${encodeURIComponent(
      location.href
    )}`;
  }
  menu_data = {
    appId: menu_data.AppID,
    siteId: menu_data.SiteID,
    mallId: menu_data.MallID,
    groupId: menu_data.GroupID,
    version: menu_data.Version
  }
  return menu_data
}
// URL 部分 mgroupID mallID shopID
// router.beforeEach(async (to, from, next) => {
//   // start progress bar

// });

router.afterEach(() => {
  // finish progress bar
  NProgress.done();
});
