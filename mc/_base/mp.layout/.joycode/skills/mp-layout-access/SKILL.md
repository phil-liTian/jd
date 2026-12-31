---
name: layout-skill
description: 快速接入布局系统的指南，支持Vue.js和.NET项目集成mp-layout组件，提供完整的工程化配置和路由集成方案。
license: 完整条款见LICENSE.txt
---

# 布局系统快速接入指南
[saas layout菜单迁移.md](saas%20layout%E8%8F%9C%E5%8D%95%E8%BF%81%E7%A7%BB.md)
## 概述

本技能提供快速接入布局系统的完整解决方案，支持 Vue.js (CLI 和 Vite) 以及.NET 项目的 mp-layout 组件集成。包含工程化配置、路由集成、菜单管理和事件处理等核心功能。

---

## 使用场景

当需要为项目快速集成统一的布局系统时，使用此技能可以：

- 快速配置 mp-layout 组件
- 集成菜单管理和路由跳转
- 处理布局相关的事件和状态
- 适配不同技术栈(Vue.js/.NET)

---

## 集成步骤

### 1. 引入布局脚本

#### Vue CLI 项目

在`index.html`顶部添加：

```html
<script src="<%= htmlWebpackPlugin.options.rPath %>/mp/layout/index.js?<%= htmlWebpackPlugin.options.cVersion %>"></script>
```

#### Vite 项目

在`index.html`顶部添加：

```html
<script src="<%= resUrl %>/mp/layout/index.js?v=<%= jsversion %>"></script>
```

### 2. 工程化配置

#### Vue CLI 项目配置

在`vue.config.ts`中添加：

```js
chainWebpack(config) {
  config.plugin("html").tap(options => {
    options[0].cVersion = Date.now();
    options[0].pPath = process.env.VUE_APP_PUBLIC_PATH;
    options[0].rPath = process.env.VUE_APP_RESOURCE_PATH;
    return options;
  });
}
```

#### Vite 项目配置

在`vite.config.ts`中配置：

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

### 3. 环境变量配置

#### 开发环境 (.env.development)

```
# 资源路径
VUE_APP_RESOURCE_PATH = https://bmp-mpres-t.gxyylp.com
```

#### 生产环境 (.env.production)

```
# 资源路径
VUE_APP_RESOURCE_PATH = https://bmp-mpres.gxyylp.com
```

### 4. 组件集成

#### 替换原有布局

使用`mp-layout`组件替换原有布局：

```js
<mp-layout :app-id="appId" :menu-identify="menuidentify">
  <app-main />
</mp-layout>

export default {
  computed: {
    ...mapGetters(["appId"])
  }
}
```

### 5. 路由事件处理

创建`src/utils/mp-layout.js`文件：

```js
import { constantRoutes } from "../router/index";
import router from "../router/index";
import store from "../store";

// 拼接路由路径的函数
function concatRoutePaths(routes) {
  const fullPaths = [];

  function processRoute(route, parentPath = "") {
    if (route.children && route.children.length > 0) {
      route.children.forEach((child) => {
        const fullPath = parentPath + "/" + (child.path || "");

        fullPaths.push({
          fullPath,
          meta: child.meta || {},
        });

        if (child.children && child.children.length > 0) {
          processRoute(child, fullPath + "/");
        }
      });
    }
  }

  routes.forEach((route) => {
    processRoute(route, route.path || "");
  });

  return fullPaths;
}

const fullRoutePaths = concatRoutePaths(constantRoutes);

document.addEventListener("submenu-click", (event) => {
  const { url } = event.detail;

  for (const item of fullRoutePaths) {
    if (url && url.includes(item.fullPath)) {
      const [, queryString] = url.split("?");

      let query = {};
      if (queryString) {
        const params = new URLSearchParams(queryString);
        query = Object.fromEntries(params.entries());
      }

      router
        .push({
          path: item.fullPath,
          query: query,
        })
        .catch((err) => {
          console.error("路由跳转失败:", err);
        });
      break;
    }
  }
});

document.addEventListener("menu-loaded", (event) => {
  const { menuList } = event.detail;

  if (menuList && menuList.length > 0) {
    store.dispatch("user/setMenu", { MenuList: menuList });
  }
});
```

### 6. Store 配置

在 user store 中添加 setMenu 方法：

```js
const actions = {
  setMenu({ commit }, data) {
    commit("SET_MENU", data);
  },
};
```

### 7. 主文件引入

在`main.js`中引入：

```js
import "./utils/mp-layout";
```

### 8. 权限接口调整

更新菜单获取接口：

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

---

## .NET 项目集成

### 1. 脚本引入

在原来引入 mp/layout.js 的地方引入新的 js：

```js
<script src="@(WebConfig.SiteDomain_Res)mp/layout/index.js"></script>
```

### 2. Layout 调整

在`layout.cshtml`中做如下调整：

```html
<div id="body_Content">
  <div class="page-container pagelayout" id="pageCon">
    <div class="mcontainer" id="container">
      <div class="mcontent">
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

---

## 核心特性

- **多技术栈支持**: 同时支持 Vue.js 和.NET 项目
- **工程化配置**: 完整的构建工具集成方案
- **路由集成**: 自动处理菜单点击和路由跳转
- **状态管理**: 与 Vuex 集成，管理菜单状态
- **事件驱动**: 基于自定义事件的处理机制
- **权限控制**: 支持基于 appId 的菜单获取

---

## 最佳实践

1. **版本管理**: 使用时间戳确保脚本最新版本
2. **环境分离**: 开发/生产环境使用不同的资源路径
3. **错误处理**: 路由跳转添加错误捕获
4. **性能优化**: 合理的路由路径匹配算法
5. **扩展性**: 模块化的代码结构便于扩展

---

## 注意事项

- 确保 appId 从 store 正确获取
- menuidentify 设置为当前站点基础路径
- 导航拦截器中的 appId 变化会触发菜单重新加载
- 权限控制逻辑可根据实际需求扩展
