import router from "./router";
import store from "./store";
import { Message } from "element-ui";
import NProgress from "nprogress"; // progress bar
import "nprogress/nprogress.css"; // progress bar style
import { getToken } from "@/utils/auth"; // get token from cookie
import { checkMenu } from "@/utils/checkMenu";
import Vue from 'vue'
let propOptions = {
  baseUrl: process.env.VUE_APP_ROOT,
  menuApi: '', //本地代理到 //mp-t.mallcoo.cn
  signoutUrl: `${process.env.VUE_APP_ROOT}a/passport/LoginOut`,
  passwordUrl: `${process.env.VUE_APP_ROOT}a/pmsn`,
  handleUrl: `${process.env.VUE_APP_ROOT}a/publicpage/service`,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  authConfigApi: `${process.env.VUE_APP_ROOT}api/pmsn/frame/authConfig/current`
};
import LayComponent from 'mp.layout/index'
NProgress.configure({ showSpinner: false }); // NProgress Configuration

// {
//   "AppID": 5,
//   "SiteID": 0,
//   "GroupID": 0,
//   "SubGroupID": 0,
//   "MallID": 11482,
//   "ShopID": 0,
// }
/**
 * 路由层级 (不同层级获取不同menu, 进行重置)
 * 运营  AppID: 4
 * 集团  AppID: 15
 * 商场  AppID: 5
 * 商户  AppID: _
 */
Vue.use(LayComponent, {
  router, propOptions, menu_data: {
    appId: 4,
    siteId: 0,
    mallId: 0,
    subGroupId: 0,
    mallId: 0,
    shopId: 0
  },
  beforeEachCallback: async (menu_data, { to, from, next, menuList }) => {
    menu_data = await routerBeforeEach(to, from, next, menuList);
    return menu_data
  },
})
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
async function routerBeforeEach (to, from, next, menuList) {
  // start progress bar
  NProgress.start();

  document.title = `${to.meta.title || ""} - 互动商场管理系统`;
  // determine whether the user has logged in
  const hasToken = getToken();
  // 层级类型
  const mgroupID = to.query.mgroupID;
  const mallId = to.query.mallID || to.query.mallId || to.query.mallid;
  
   // 默认是运营层
   let appId = "4";
   // survey 页面强制商场层 appId:5（无需 mallId，也不依赖 meta.mall）
   if (/\/survey/.test(to.path) || to.meta.appId === 5) {
     appId = enum_appid["mallID"];
     // 切换到 survey 时重置 Mall 以避免残留状态
     await store.dispatch("user/resetMall");
   } else if (to.meta.mall) {
     // meta 记录 商场层 mall:true, 不带 mid 时跳 404
     if (!mallId) {
       next({ path: "/a/sample/404" });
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
  await store.dispatch("user/setGroupId", mgroupID);
  await store.dispatch("user/setMallId", mallId);
  // next()
  // return
  if (hasToken) {
    if (to.path === "/login") {
      // if is logged in, redirect to the home page
      next({ path: "/" });
      NProgress.done();
    } else {
      // 用户name
      const name = store.getters.name;
      try {
        mallId && (await store.dispatch("user/getBasic", mallId ? { MallID: mallId } : {}));
        // 获取环境
        if (!name) {
          await store.dispatch("user/getUserInfo", {});
          await store.dispatch("settings/changeEnv", location.host);
          await store.dispatch("user/getPermission");
        }
        if (menuList.length) {
          if (checkMenu(to.meta.PermissionName)) {
            // next();
          } else {
            location.href = `${process.env.VUE_APP_COMMPAGE}/noauth`;
            //next({ path: "/a/home/noauth/index" });
          }
        }
        if (to.path === "/a/home/noauth/index") {
          next();
        }
      } catch (error) {
        // remove token and go to login page to re-login
        await store.dispatch("user/resetToken");
        Message.error(error || "Has Error");
        location.href = `${process.env.VUE_APP_LOGIN}/Login?callbackUrl=${encodeURIComponent(
          location.href
        )}`;
        NProgress.done();
      }
    }
  } else {
    location.href = `${process.env.VUE_APP_LOGIN}/Login?callbackUrl=${encodeURIComponent(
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


// });

router.afterEach(() => {
  // finish progress bar
  NProgress.done();
});
