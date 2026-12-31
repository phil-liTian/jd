
import store from "../store/index";
import { Message } from "element-ui";
import { getToken } from "../utils/auth";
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

let menu_data = {
  appId: 15,
  siteId: 0,
  mallId: 0,
  subGroupId: 0,
  mallId: 0,
  shopId: 0
};

// 平台枚举appid
let enum_appid = {
  mgroupID: "15",
  mallID: "5",
  operatorID: "4"
};
/**
 * 初始化路由守卫。
 * @param {Object} router Vue路由实例
 * @description 在路由跳转前进行权限校验、动态设置页面标题、处理用户登录状态等。
 */
function setRouter (router, menu_data = {
  appId: 4,
  siteId: 0,
  mallId: 0,
  subGroupId: 0,
  mallId: 0,
  shopId: 0
}, beforeEachCallback) {
  router.beforeEach(async (to, from, next) => {
    if (to.path == '/auth/index' || to.path == '/auth/Index') {
      next()
      return
    }
    document.title = `${to.meta.title || ""} - 互动商场管理系统`;
    // determine whether the user has logged in
    const hasToken = getToken();
    // 层级类型
    const mgroupID = to.query.mgroupID;
    const mallId = to.query.mallID || to.query.mallId;
    // 商场id
    // 默认是运营层
    let appId = menu_data.appId;
    // meta 记录 商场层 mall:true, 不带mid时 跳404
    if (to.meta.mall) {
      if (!mallId) {
        Message.error('mallId错误' || "Has Error");
        return;
      }
      appId = enum_appid["mallID"];
      menu_data.mallId = mallId;
    } else if (mgroupID) {
      appId = enum_appid["mgroupID"];
      menu_data.groupId = mgroupID;
      // await store.dispatch("user/resetMall");
    } else {
      // await store.dispatch("user/resetMall");
    }
    menu_data.appId = appId;
    if (typeof beforeEachCallback === 'function') {
      // 提供一个路由前置钩子
      let menuList = store.getters.menus[menu_data.appId] || []
      menu_data = beforeEachCallback(menu_data, { to, from, next, menuList: menuList })
      if (menu_data instanceof Promise) {
        menu_data = await menu_data
      } else {
        menu_data = menu_data
      }
      if (!menu_data || (menu_data && !menu_data.appId)) {
        next()
        return
      }
    }
    await store.dispatch("user/setAppid", menu_data.appId);
    await store.dispatch("user/setMallId", menu_data.mallId);
    // next()
    // return
    if (hasToken) {
      if (to.path === "/login") {
        // if is logged in, redirect to the home page
        next({ path: "/" });
      } else {
        appId = menu_data.appId
        const hasGetMenu = store.getters.menus[appId];
        // 用户name
        const name = store.getters.name;
        if (hasGetMenu) {
          next();
        } else {
          try {
            // get user info
            await store.dispatch("user/getMenu", menu_data);
            // todo  接口得拆  用户（仅一次）|商场 两个
            mallId && (await store.dispatch("user/getBasic", mallId ? { MallID: mallId } : {}));
            // 获取环境
            if (!name) {
              await store.dispatch("user/getUserInfo", {});
              // await store.dispatch("settings/changeEnv", location.host);
              await store.dispatch("user/getPermission");
            }
            next();
          } catch (error) {
            // remove token and go to login page to re-login
            await store.dispatch("user/resetToken");
            Message.error(error || "Has Error");
            // location.href = `${store.state.app.propOptions.passwordUrl}/Login?callbackUrl=${encodeURIComponent(
            //   location.href
            // )}`;
            console.log(error, '菜单调用失败')
            next()
          }
        }
      }
    }
  });
}

export default setRouter

