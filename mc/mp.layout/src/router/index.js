import store from '../store/index'
import NProgress from "nprogress"; // progress bar
import "nprogress/nprogress.css"; 
import { Message } from 'element-ui'
import { checkMenu } from '../utils/checkMenu.js'


// 平台枚举appid
const enum_appid = {
  mgroupID: "15",
  mallID: "5",
  operatorID: "4"
};

export async function setRouter({ to, from, next, options = {} }) {
  let { hasToken = false, menu_data = {}, beforeEachCallback, setStoreData,  } = options
  // start progress bar
  NProgress.start();

  document.title = `${to.meta.title || ""} - 互动商场管理系统`;
  // determine whether the user has logged in
  // 层级类型
  const mgroupID = to.query.mgroupID;
  const mallId = to.query.mallID;

  // 默认是运营层
  let appId = "4";

  // meta 记录 商场层 mall:true, 不带mid时 跳404
  if (mallId) {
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
  if ( beforeEachCallback ) {
    // TODO 这里可以处理特殊逻辑
    await beforeEachCallback(to, from, next, menu_data);
  }

  await store.dispatch("user/setAppid", appId);
  await store.dispatch("user/setGroupId", mgroupID);
  await store.dispatch("user/setMallId", mallId);
  const VUE_APP_LOGIN = store.state.app.VUE_APP_LOGIN || window.midendConfig?.loginUrl;
  const VUE_APP_COMMPAGE = store.state.app.VUE_APP_COMMPAGE;
  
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
        NProgress.done();
      } else {
        try {
          // get user info
          const { menuList = [] } = await store.dispatch("user/getMenu", menu_data);

          // todo  接口得拆  用户（仅一次）|商场 两个
          mallId && (await store.dispatch("user/getBasic", mallId ? { MallID: mallId } : {}));
          // 获取环境
          if (!name) {
            await store.dispatch("user/getUserInfo", {});
            await store.dispatch("settings/changeEnv", location.host);
            await store.dispatch("user/getPermission");
          }

          if ( setStoreData && store.state ) {
            setStoreData(store.state);
          }

          if (menuList.length) {
            if (checkMenu(to.meta.PermissionName)) {
              next();
              NProgress.done();
            } else {
              // next()
              location.href = `${VUE_APP_COMMPAGE}/noauth`;
              // next({ path: "/a/home/noauth/index" });
            }
          }
          
        } catch (error) {
          // remove token and go to login page to re-login
          await store.dispatch("user/resetToken");
          Message.error(error || "Has Error");
          
          // location.href = `${VUE_APP_LOGIN}/Login?callbackUrl=${encodeURIComponent(
          //   location.href
          // )}`;
          NProgress.done();
        }
      }

    }
  } else {
    location.href = `${VUE_APP_LOGIN}/Login?callbackUrl=${encodeURIComponent(
      location.href
    )}`;
  }
}
