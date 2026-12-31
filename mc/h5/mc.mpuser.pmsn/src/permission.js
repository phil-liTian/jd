import router from "./router";
import store from "./store";
import { Message } from "element-ui";
import NProgress from "nprogress"; // progress bar
import "nprogress/nprogress.css"; // progress bar style

import { getToken } from "@/utils/auth"; // get token from cookie
import mp_menu from "@/utils/mp_menu";
import { checkMenu } from "@/utils/checkmenu";
// 注意：该文件只有默认导出，必须按默认导出导入
import checkPermission from "@/utils/permission";

NProgress.configure({
  showSpinner: false,
}); // NProgress Configuration

const menu_data = {
  SiteID: 57,
  AppID: 7,
  GroupID: 0,
  MallID: 0,
};

const appId = menu_data.AppID;

// 白名单路径，不交验任何条件就可以进入页面
const whiteList = ["/dingtalauth"];

// URL 部分 mgroupID mallID shopID
router.beforeEach(async (to, from, next) => {
  // start progress bar
  NProgress.start();
  const { appID: urlAppId, mgroupID } = to.query;
  const rightTitle = ["4", "15"].includes(urlAppId)
    ? "互动商场系统"
    : "后台用户管理系统";

  document.title = `${to.meta.title || ""} -` + rightTitle;

  // 检查是否在白名单中，白名单路径不交验任何条件直接放行
  if (whiteList.includes(to.path)) {
    next();
    return;
  }

  // determine whether the user has logged in
  const hasToken = getToken();

  await store.dispatch("user/setAppid", urlAppId || appId);
  await store.dispatch("user/setGroupId", mgroupID);

  if (hasToken) {
    if (to.path === "/login") {
      // if is logged in, redirect to the home page
      next({
        path: "/",
      });
      NProgress.done();
    } else {
      let MenuList = [];
      const hasGetMenu = store.getters.menus[appId] || [];

      // 用户name
      const name = store.getters.name;

      // get user info
      if (!name) {
        await store.dispatch("user/getCurrentUser", {});
      }

      // 组织架构页面
      const item = mp_menu.find((item) => {
        return to.path.includes(item.path);
      });
      if (item) {
        menu_data.AppID = item.appId;
        menu_data.SiteID = item.siteId;
      }

      if (urlAppId === "15") {
        // 集团层
        menu_data.AppID = urlAppId;
        menu_data.GroupID = mgroupID;
      }
      if (urlAppId === "8") {
        menu_data.AppID = urlAppId;
        menu_data.GroupID = mgroupID;
        menu_data.SiteID = 74;
      }

      try {
        if (!hasGetMenu.length) {
          const res = await store.dispatch("user/getMenu", menu_data);
          MenuList = res.MenuList || [];
        } else {
          MenuList = hasGetMenu;
        }

        if (!name) {
          await store.dispatch("settings/changeEnv", location.host);
          await store.dispatch("user/getPermission");
        }

        // 配置了PermissionPoint的页面：没有对应权限点时进入无权限页
        if (to.meta.PermissionPoint) {
          if (!checkPermission(to.meta.PermissionPoint)) {
            next({
              path: "/noauth",
            });
            NProgress.done();
            return;
          }
        }

        if (to.path === "/noauth/index") {
          next();
        }
        if (to.path !== "/organization/list") {
          if (MenuList.length) {
            if (checkMenu(MenuList, to.meta.PermissionName)) {
              next();
            } else {
              next({
                path: "/noauth/index",
              });
            }
          }
        }
        next();
      } catch (error) {
        Message({
          message: error || "Error",
          type: "error",
          duration: 1 * 1000,
          onClose: () => {
            const href = window.MallcooApi.loginUrl;
            location.href =
              href ||
              `${
                process.env.VUE_APP_LOGIN
              }/login?callbackUrl=${encodeURIComponent(location.href)}`;
          },
        });
        NProgress.done();
      }
    }
  } else {
    if (to.path === "/gologin/index") {
      await store.dispatch("settings/changeEnv", location.host);
      next();
    } else {
      const href = window.MallcooApi.loginUrl;
      location.href =
        href ||
        `${process.env.VUE_APP_LOGIN}/login?callbackUrl=${encodeURIComponent(
          location.href,
        )}`;
    }
  }
});

router.afterEach(() => {
  // finish progress bar
  NProgress.done();
});
