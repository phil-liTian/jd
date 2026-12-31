import router from "./router";
import store from "./store";
import { Message } from "element-ui";
import NProgress from "nprogress"; // progress bar
import "nprogress/nprogress.css"; // progress bar style
import { getToken } from "@/utils/auth"; // get token from cookie
import menu_pmsn from "@/utils/pmsn_menu";
import { checkMenu } from "@/utils/checkMenu";

NProgress.configure({ showSpinner: false }); // NProgress Configuration

/**
 * 路由层级 (不同层级获取不同menu, 进行重置)
 * 运营  AppID: 4
 * 集团  AppID: 8
 * 商场  AppID: 11 (项目层)
 */

const menu_data = {
  SiteID: 52,
  AppID: "", // 运营
  GroupID: 0, // 集团
  MallID: 0 // 项目
};

// 平台枚举appid
const menu_enum = {
  appId: 4, // 运营
  groupId: 8, // 集团
  projectId: 11 // 项目
};

// URL 部分 groupId mallId shopID
router.beforeEach(async (to, from, next) => {
  // start progress bar
  NProgress.start();
  document.title = `${to.meta.title || ""} - 后台用户管理系统`;

  // determine whether the user has logged in
  const hasToken = getToken();
  const query = to.query;

  if (hasToken) {
    let { appId: urlAppId, groupId, projectId, userId, memberId } = query,
      metaAppId = to.meta.appid,
      appId = menu_enum["projectId"],
      MenuList = [];

    menu_data.MallID = projectId;
    menu_data.GroupID = groupId;

    // 系统层集团管理组织架构在集团层出现（组织机构配置）或者无权限页（只有这两种情况url后面跟appId来表示哪个层级）
    if (urlAppId) {
      appId = urlAppId;
    } else if (metaAppId == menu_enum["appId"]) {
      // 系统运营层
      appId = 4;
    } else if (metaAppId == menu_enum["groupId"]) {
      // 集团层
      appId = 8;
    }

    menu_data.AppID = appId;

    const gbool = groupId && isNaN(groupId),
      pbool = projectId && isNaN(projectId),
      abool = gbool && pbool;

    if (appId != 4 && to.path != "/systempro/index") {
      if (gbool || pbool || abool) {
        next({ path: "/systempro/index" });
      }
    }

    if (to.path === "/systempro/index") {
      next();
    }

    appId = parseInt(appId);
    groupId = parseInt(groupId);
    projectId = parseInt(projectId);
    userId = parseInt(userId);
    memberId = parseInt(memberId);

    await store.dispatch("user/setAppid", appId);
    await store.dispatch("user/setGroupId", groupId);
    await store.dispatch("user/setProjectId", projectId);
    await store.dispatch("user/setUserId", userId);
    await store.dispatch("user/setMemberId", memberId);
    await store.dispatch("settings/setVersion", window.MallcooApi.version);
    await store.dispatch("settings/setEsSearch", window.MallcooApi.esSearch);

    groupId = groupId || "";
    projectId = projectId || "";
    const key = `${appId}-${groupId}-${projectId}`;

    const hasGetMenu = store.getters.menus[key];
    const name = store.getters.name;

    // get user info
    if (!name) {
      await store.dispatch("user/getUserInfo", {});
    }

    const userType = store.getters.userType;
    // 1：内部用户，2：商场用户，3：商户用户，4：多商场用户，5：连锁商户用户，6：运营用户，7：供应商用户，8：集团用户(4\5\7不存在)
    // 输入mp-t.mallcoo.cn/a/crm不带groupId和projectId进入页面
    if (!groupId && !projectId) {
      switch (userType) {
        case 1:
        case 6:
          menu_data.AppID = 4; // 系统运营层
          break;
        case 8:
          menu_data.AppID = 8; // 集团层
          break;
        case 2:
        case 3:
          menu_data.AppID = 11; // 项目层
          break;
      }
    }

    // 下载中心页面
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
      menu_data.SiteID = 52;
    }

    try {
      if (!hasGetMenu || isHas) {
        const res = await store.dispatch("user/getMenu", menu_data);
        MenuList = res.MenuList || [];
      } else {
        MenuList = hasGetMenu;
      }

      const data = projectId ? { groupId, projectId } : { groupId };
      let projectInfo = store.getters.projectInfo,
        hasInfo = {};

      switch (appId) {
        case 8:
          if (projectInfo[groupId]) {
            hasInfo = projectInfo[groupId];
          }

          if (!hasInfo.groupName) {
            await store.dispatch("user/getBaseInfo", data);
          }
          break;
        case 11:
          if (projectInfo[projectId]) {
            hasInfo = projectInfo[projectId];
          }
          if (!hasInfo.projectName) {
            await store.dispatch("user/getBaseInfo", data);
          }
          break;
      }

      // if (projectId) {
      //   let data = projectId ? { MallID: projectId } : {};
      //   await store.dispatch("user/getBasic", data);
      // }

      // 获取环境
      if (!name) {
        await store.dispatch("settings/changeEnv", location.host);
        await store.dispatch("user/getPermission");
      }

      if (MenuList.length && !gbool && !pbool && !abool) {
        if (checkMenu(MenuList, to.meta.PermissionName)) {
          next();
        } else {
          let query = {};
          if (groupId) query = { groupId };
          if (groupId && projectId) query = { groupId, projectId };
          query = { ...query, appId: to.meta.appid };
          next({ path: "/noauth/index", query: query });
        }
      }

      if (to.path === "/noauth/index") {
        next();
      }
    } catch (error) {
      Message({
        message: error || "Error",
        type: "error",
        duration: 5 * 1000,
        onClose: () => {
          const href = window.MallcooApi.loginUrl;
          location.href =
            href ||
            `${process.env.VUE_APP_LOGIN}/login?callbackUrl=${encodeURIComponent(location.href)}`;
        }
      });
      NProgress.done();
    }
  } else {
    if (to.path === "/gologin/index") {
      await store.dispatch("settings/changeEnv", location.host);
      next();
    } else {
      const href = window.MallcooApi.loginUrl;
      location.href =
        href ||
        `${process.env.VUE_APP_LOGIN}/login?callbackUrl=${encodeURIComponent(location.href)}`;
    }
  }
});

router.afterEach(() => {
  // finish progress bar
  NProgress.done();
});
