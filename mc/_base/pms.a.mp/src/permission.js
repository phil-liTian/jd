import router from "./router";
import store from "./store";
import { Message } from "element-ui";
import NProgress from "nprogress"; // progress bar
import "nprogress/nprogress.css"; // progress bar style
import { getToken } from "@/utils/auth"; // get token from cookie
import { checkMenu } from "@/utils/checkMenu";
import config from "@/utils/config";

NProgress.configure({ showSpinner: false }); // NProgress Configuration

// {
//   "appId": 5,
//   "siteId": 0,
//   "groupId": 0,
//   "subgroupId": 0,
//   "mallId": 11482,
//   "shopId": 0,
// }
/**
 * 路由层级 (不同层级获取不同menu, 进行重置)
 * 运营  appId: 4
 * 集团  appId: 15
 * 项目  appId: 5
 * 商户  appId: _
 */

let menu_data = {
  appId: 5,
  siteId: 0,
  groupId: 0,
  subgroupId: 0,
  mallId: 0,
  shopId: 0
};

// 平台枚举appid
let enum_appid = {
  mgroupID: "15",
  mallID: "5",
  operatorID: "4"
};
const getPermisstion = to => {
  const { type, PermissionName, OtherPermissionName } = to.meta;
  if (type && OtherPermissionName) {
    return to.query[type] ? OtherPermissionName : PermissionName;
  }
  return PermissionName;
};
// URL 部分 mgroupID mallID shopID
router.beforeEach(async (to, from, next) => {
  // start progress bar
  NProgress.start();

  document.title = `${to.meta.title || ""} - 互动项目管理系统`;
  // determine whether the user has logged in
  const hasToken = getToken();
  // 层级类型
  const mgroupID = to.query.mgroupID;
  const mallId = to.query.mallID;

  // 默认是运营层
  let appId = "4";

  // meta 记录 项目层 mall:true, 不带mid时 跳404
  if (to.meta.mall) {
    appId = enum_appid["mallID"];
    menu_data.mallId = mallId;
  } else if (mgroupID) {
    appId = enum_appid["mgroupID"];
    menu_data.groupId = mgroupID;
    await store.dispatch("user/resetMall");
  } else {
    await store.dispatch("user/resetMall");
  }

  menu_data.appId = appId;
  await store.dispatch("user/setAppid", appId);
  await store.dispatch("user/setMallId", mallId);

  // next()
  // return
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
        next();
      } else {
        try {
          if (to.meta.title == "紧急延期") {
            next();
            return;
          }
          // get user info
          // const { menuList } = await store.dispatch("user/getMenu", menu_data);
          let menuList = []
          if ( !window.__POWERED_BY_QIANKUN__ ) {
            const res = await store.dispatch("user/getMenu", menu_data);
            menuList = res.menuList
          }

          // todo  接口得拆  用户（仅一次）|项目 两个

          mallId && (await store.dispatch("user/getBasic", mallId ? { MallID: mallId } : {}));
          // 获取环境

          if (!name) {
            await store.dispatch("user/getUserInfo", {});
            await store.dispatch("settings/changeEnv", location.host);
            await store.dispatch("user/getPermission");
          }

          if ( window.__POWERED_BY_QIANKUN__ ) {
            menuList = JSON.parse(localStorage.getItem('menuList') || '[]')
            // next()
          }

          if (menuList.length) {
            if (!to.meta.PermissionName || checkMenu(getPermisstion(to))) {
              next();
            } else {
              next({ path: "/a/pms/noauth/index" });
            }
          }

          if (to.path === "/a/pms/noauth/index") {
            next();
          }
        } catch (error) {
          // remove token and go to login page to re-login
          // await store.dispatch("user/resetToken");
          Message.error(error || "Has Error");
          // location.href = `${process.env.VUE_APP_LOGIN}/Login?callbackUrl=${encodeURIComponent(
          // location.href
          // )}`;
          NProgress.done();
        }
      }
    }
  } else {
    location.href = `${config.loginUrl}/Login?callbackUrl=${encodeURIComponent(
      location.href
    )}`;
  }
});

router.afterEach(() => {
  // finish progress bar
  NProgress.done();
});
