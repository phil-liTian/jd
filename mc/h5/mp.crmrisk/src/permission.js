
import router from "./router";
import store from "./store";
import { Message } from "element-ui";
import NProgress from "nprogress"; // progress bar
import "nprogress/nprogress.css"; // progress bar style
import { getToken } from "@/utils/auth"; // get token from cookie
import { checkMenu } from "@/utils/checkMenu";
import LayComponent from 'mp.layout/index'
import Vue from 'vue'
NProgress.configure({ showSpinner: false }); // NProgress Configuration

/**
 * 路由层级 (不同层级获取不同menu, 进行重置)
 * 运营  AppID: 4
 * 集团  AppID: 9
 * 商场  AppID: 11 (项目层)
 */

let menu_data = {
  Version: "103",
  SiteID: window.MallcooApi.siteid,
  AppID: "", //运营
  GroupID: 0, //集团
  MallID: 0, //项目
};

// 平台枚举appid
let menu_enum = {
  appId: 4, //运营
  groupId: 9, //集团
  projectId: 5, //项目
};
let propOptions = {
  baseUrl: process.env.VUE_APP_AUTHCONFIG + '/',
  menuApi: process.env.VUE_APP_AUTHCONFIG + '/', //本地代理到 //mp-t.mallcoo.cn
  signoutUrl: `${process.env.VUE_APP_AUTHCONFIG}/a/passport/LoginOut`,
  passwordUrl: `${process.env.VUE_APP_AUTHCONFIG}/a/passport`,
  handleUrl: `${process.env.VUE_APP_AUTHCONFIG}/a/publicpage/service`,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  authConfigApi: `${process.env.VUE_APP_AUTHCONFIG}/api/pmsn/frame/authConfig/current`
};
if ( !window.__POWERED_BY_QIANKUN__ ) {
  Vue.use(LayComponent, {
    router, propOptions: propOptions, menu_data: {
      appId: 7,
      siteId: window.MallcooApi.siteid,
      mallId: 0,
      subGroupId: 0,
      mallId: 0,
      shopId: 0
    },
    beforeEachCallback: async (menu_data, { to, from, next, menuList }) => {
      // 组织架构页面
      menu_data = await beforeEach(to, from, next, menuList);
      return menu_data
    },
  })
} else {
  const menuList = JSON.parse(localStorage.getItem('menuList') || '[]')

  router.beforeEach((to, from, next) => {
    beforeEach(to, from, next, menuList)
  }) 
}

async function beforeEach (to, from, next, menuList) {
  const baseUrl = window.__POWERED_BY_QIANKUN__ ? '/a/basic/crmrisk3' : '/a/crmrisk3'

  if ( !to.path.startsWith(baseUrl) ) {
    next( { path: baseUrl + to.path, query: to.query } )
    return

  }
  // start progress bar
  NProgress.start();
  document.title = `${to.meta.title || ""} - 后台用户管理系统`;

  // determine whether the user has logged in
  const hasToken = getToken();
  const query = to.query;

  console.log('hasToken', hasToken);
  
  if (hasToken) {

    let { appId: urlAppId = '', groupId, projectId, userId, memberId } = query,
      metaAppId = to.meta.appid,
      appId = window.MallcooApi.projectApp.appid || menu_enum["projectId"],
      siteId = window.MallcooApi.projectApp.siteid, MenuList = [];
    groupId = query.orgId;

    menu_data.MallID = projectId;
    menu_data.GroupID = groupId;
    menu_data.SiteID = siteId ? siteId : menu_data.SiteID;

    //无权限页面菜单是哪个层级的菜单
    if (urlAppId) {
      appId = urlAppId;
    }
    else if (metaAppId == menu_enum["appId"]) {
      //系统运营层
      appId = 4;
      //menu_data.GroupID = 0;
    } else if (metaAppId == menu_enum["groupId"]) {
      //集团层
      appId = window.MallcooApi.groupApp.appid || 9;
      //menu_data.GroupID = groupId;
    }

    menu_data.AppID = appId;
    if (appId == 5) {
      menu_data.SiteID = 0
    }


    let gbool = groupId && isNaN(groupId),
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
    console.log('projectId', projectId);
    
    await store.dispatch("user/setAppid", appId);
    // await store.dispatch("user/setGroupId", groupId);
    await store.dispatch("user/setProjectId", projectId);
    await store.dispatch("user/setUserId", userId);
    await store.dispatch("user/setMemberId", memberId);



    groupId = groupId || "";
    projectId = projectId || "";
    let key = `${appId}-${groupId}-${projectId}`;

    const hasGetMenu = menuList;
    const name = store.getters.name;

    // get user info
    if (!name) {
      await store.dispatch("user/getUserInfo", {});
    }

    try {
      if (!hasGetMenu) {
        // const res = await store.dispatch("user/getMenu", menu_data);
        // menuList = res.menuList || [];
      } else {
        MenuList = hasGetMenu;
      }

      const data = projectId ? { groupId, projectId } : { groupId };
      let projectInfo = store.getters.projectInfo,
        hasInfo = {};

      if (window.MallcooApi.isHasChange) {
        switch (appId) {
          case 9:
            if (projectInfo[groupId]) {
              hasInfo = projectInfo[groupId];
            }

            if (!hasInfo.groupName) {
              await store.dispatch("user/getBaseInfo", data);
            }
            break;
          case 5:
            if (projectInfo[projectId]) {
              hasInfo = projectInfo[projectId];
            }
            if (!hasInfo.projectName) {
              await store.dispatch("user/getBaseInfo", data);
            }
            break;
        }
      }

      const checkData = {
        groupId: store.getters.groupId,
        projectId: store.getters.projectId,
        pageRoute: to.path
      };
      await store.dispatch("user/maintCheck", checkData);

      // if (projectId) {
      //   let data = projectId ? { MallID: projectId } : {};
      //   await store.dispatch("user/getBasic", data);
      // }

      // 获取环境
      if (!name) {
        await store.dispatch("settings/changeEnv", location.host);
        await store.dispatch("user/getPermission");
      }
      if (to.path === "/noauth/index") {
        next({ name: 'noAuthPage' });
        return
      }
      
      if (menuList.length && !gbool && !pbool && !abool) {
        if (checkMenu(to.meta.PermissionName)) {
          next();
        } else {
          let query = {};
          if (groupId) query = { groupId };
          if (groupId && projectId) query = { groupId, projectId };
          query = { ...query, appId: to.meta.appid }
          next({ path: "/noauth/index", query: query });
        }
      } 

      // if (!menuList.length) {
      //   next()
      // }

      

    } catch (error) {

      Message({
        message: error || "Error",
        type: "error",
        duration: 5 * 1000,
        onClose: () => {

          const href = window.MallcooApi.loginUrl;
          location.href = href
            ? href
            : `${process.env.VUE_APP_LOGIN
            }/login?callbackUrl=${encodeURIComponent(location.href)}`;
        },
      });
      NProgress.done();
    }

  } else {

    if (to.path === "/gologin/index") {
      await store.dispatch("settings/changeEnv", location.host);
      next();
    } else {

      const href = window.MallcooApi.loginUrl;
      location.href = href
        ? href
        : `${process.env.VUE_APP_LOGIN
        }/login?callbackUrl=${encodeURIComponent(location.href)}`;
    }
  }
  menu_data = {
    appId: menu_data.AppID,
    siteId: menu_data.SiteID,
    mallId: menu_data.MallID,
    groupId: menu_data.GroupID,
    version: menu_data.Version
  }
  console.log('>>>>返回参数<<<<<', menu_data)
  return menu_data
}

// URL 部分 groupId mallId shopID


router.afterEach(() => {
  // finish progress bar
  NProgress.done();
});
