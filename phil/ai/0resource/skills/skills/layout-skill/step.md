1. 在 index.html 顶部 引入

实际链接地址
https://mpres-t.mallcoo.net/mp/layout/index.js?1766036454323

cli 项目

```html
<script src="<%= htmlWebpackPlugin.options.rPath %>/mp/layout/index.js?<%= htmlWebpackPlugin.options.cVersion %>"></script>
```

vite 项目

```html
<script src="<%= resUrl %>/mp/layout/index.js?v=<%= jsversion %>"></script>
```

2. 增加工程化配置
   <!-- vue cli 项目 -->
   2.1 在 vue.config.ts 中增加配置

```js
chainWebpack(config) {
  // config.when(true, options => {
  //   options[0].rPath = process.env.VUE_APP_RESOURCE_PATH;
  //   return options
  // })

  config.plugin("html").tap(options => {
    options[0].cVersion = Date.now();
    options[0].pPath = process.env.VUE_APP_PUBLIC_PATH;
    options[0].rPath = process.env.VUE_APP_RESOURCE_PATH;
    return options;
  });
}
```

2.2 在 vite.config.ts 中配置

```js
plugins: [
  createHtmlPlugin({
    inject: {
      data: {
        jsversion: Date.now(),
        resUrl: env.VUE_APP_RESOURCE_PATH,
      },
    },
  }),
];
```

3. 在 .env.development 中添加

```
# 资源路径
VUE_APP_RESOURCE_PATH = https://mpres-t.mallcoo.net
```

4. 在 .env.production 中添加

```
# 资源路径
VUE_APP_RESOURCE_PATH = https://mpres.mallcoo.net
```

5. 去掉 layout 中 mp.layout 的引入 换用当前 js 提供的 mp-layout 标签

```js
<mp-layout :app-id="appId" :menu-identify="menuidentify">
  <app-main />
</mp-layout>

// menuidentify 跟之前一样 为当前站点的基础路径
// 是当前appId 从store中取出 因为导航拦截器中有对appId的处理, 当appId发生变化时 会重新拉取菜单


export default {
  computed: {
    ...mapGetters(["appId"])
  }
}
```

6. 在 src/utils 中添加 mp-layout.js 文件, 引入地址自行调整

```js
import { constantRoutes } from "../router/index";
import router from "../router/index";
import store from "../store";

// 拼接路由路径的函数
function concatRoutePaths(routes) {
  const fullPaths = [];

  function processRoute(route, parentPath = "") {
    // 如果有children，处理每个子路由
    if (route.children && route.children.length > 0) {
      route.children.forEach(child => {
        // 拼接父路径和子路径
        const fullPath = parentPath + "/" + (child.path || "");

        fullPaths.push({
          fullPath,
          meta: child.meta || {},
        });

        // 递归处理子路由的children
        if (child.children && child.children.length > 0) {
          processRoute(child, fullPath + "/");
        }
      });
    }
  }

  // 处理所有路由
  routes.forEach(route => {
    processRoute(route, route.path || "");
  });

  return fullPaths;
}

// 获取所有完整路径
const fullRoutePaths = concatRoutePaths(constantRoutes);

document.addEventListener("submenu-click", event => {
  const { url } = event.detail;

  // 检查URL是否包含拼接后的路径
  for (const item of fullRoutePaths) {
    // TODO 权限控制

    if (url && url.includes(item.fullPath)) {
      // 分离路径和查询参数
      const [, queryString] = url.split("?");

      // 解析查询参数
      let query = {};
      if (queryString) {
        const params = new URLSearchParams(queryString);
        query = Object.fromEntries(params.entries());
      }

      // 使用router.push跳转，包含查询参数
      router
        .push({
          path: item.fullPath,
          query: query,
        })
        .catch(err => {
          console.error("路由跳转失败:", err);
        });
      break;
    }
  }
});

document.addEventListener("menu-loaded", event => {
  const { menuList } = event.detail;

  // 使用store的setMenu方法设置菜单内容
  if (menuList && menuList.length > 0) {
    store.dispatch("user/setMenu", { MenuList: menuList });
  }
});
```

7. 在 user 的 store 中添加 setMenu 方法

```js
const actions = {
  setMenu({ commit }, data) {
    commit("SET_MENU", data);
  },
};
```

8. 在 main.js 中引入当前 js

```js
import "./utils/mp-layout";
```

9. 如果导航拦截器中有对 menuList 的处理, 保留原有逻辑, 否则可去掉, 如果有的话 调用 menu 的接口换成 menu2, 参数换成 appId

文件路径：/Users/litian.phil/mc/mp.gift/src/permission.ts

```js
// permissions
const { menuList = [] } = await store.dispatch("user/getMenu", menu_data);

// auth
export function GetMenu(data) {
  return request_auth({
    url: apiurl + "/frame/get/menu2",
    data: {
      appId: data.AppID,
    },
  });
}
```

2. .net站点接入指南

2.1 在原来引入mp/layout.js的地方引入新的js

```js
<script src="@(WebConfig.SiteDomain_Res)mp/layout/index.js"></script>
```

2.2 layout.cshtml中做如下调整
关键点在自定义组件mp-layout, 将@RenderBody()放到mp-layout中即可。

```html
<div id="body_Content">
  <div class="page-container pagelayout" id="pageCon">
    @*
    <div id="sideBar" class="msidebar-out"></div>
    *@
    <div class="mcontainer" id="container">
      @*
      <div id="rightTop" class="righttop">
        <div class="fixedheader">
          <div class="leftmenu" id="leftMenu"></div>
          <div class="rightmenu" id="rightMenu"></div>
        </div>
      </div>
      *@
      <div class="mcontent">
        @*
        <div class="mcontent-in">@RenderBody()</div>
        *@
        <mp-layout app-id="@(WebConfig.AppID)">
          @RenderBody()

          <div class="footer">
            <div class="footer-tools" title="返回顶部">
              <span class="go-top">
                <i class="fa fa-arrow-up"></i> 返回顶部
              </span>
            </div>
          </div>
        </mp-layout>
      </div>
    </div>
  </div>
</div>
```
