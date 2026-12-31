# layout

### Compiles and minifies for production
```
npm run build
```

1. 动态ajax请求域名
2. 动态服务器baseUrl
3. 静态资源域名

### 开发人员
erp: litian.phil

### 4.0改版背景
1. 历史版本git管理切出分支之后单独管理了，没有合并回主分支。这样就导致了一个问题，例如mc.mp项目使用的dev_1.0.52，后续其他项目都是围绕master分支切出子分支开发，开发的功能与dev_1.0.52无关, 相当于并行的两个项目，导致最后想用同一个js困难重重。
2. 目前当前项目数据依赖宿主项目的store中的数据, 这样会导致一个问题, 项目中需要的数据不明确，数据来源不清晰，组件接入较麻烦。

### 解决方案
1. 基于线上2.1.0(线上最新分支)开发,完全做到向前兼容，将中间遗漏的部分补回来。
2. 舍弃原来使用store共享数据的思路，全部显性传递数据，比如appId、userInfo、mallInfo等数据。因为store共享的数据来源不清晰，会导致维护困难，组件对接困难。

### 参数约定

```ts
interface configOptions {
  mpVersion: string // 由于dev_1.0.52版本与主分支区别较大，所以此处需要做逻辑上的区分, 此参数舍弃！1.0.52版本将调整与2.1.0一致，有问题会兼容处理
  // 1.0.53 版本 还是做一个交互的区分，目前发现1.0.52和2.1.0菜单的href属性的判断逻辑区别较大，采用参数区分, 业务的话还是保持2.1.0主分支逻辑一致

  customHost: string // 动态ajax请求域名
  customPrefixUrl: string // 默认 /api/pms
  staticDefUrl: string // 默认 i1.mallcoo.cn 指定 静态资源服务器地址, 定制项目会将静态资源拉到客户的服务器中, 例如可用到默认的avatarUrl中
  // TODO
  appId: string | number // 根据appId获取到当前menu的内容（项目业务设计）
  // userInfo: any, 
  // mallInfo: any
  // mallToDoList: any
  // mallId: any
  // sysInfo: any  
  // siteId: any
  // sidebar: any
  // routes_map: any



  envConfig: {
    VUE_APP_LOGIN: string // 当没有token时默认跳转的登录页, 考虑到新鸿基项目默认配置到了config中，兼容处理window.midendConfig?.loginUrl
  }
}

// setRouterHandler 方法
// 第四个参数类型为
interface routerOptions {
  menu_data: {},
  hasToken: boolean,
  beforeEachCallback: Promise // 期望返回一个promise类型 resolve后 后续逻辑可继续执行(需要插件内部支持的话 联系 litian.phil)
}
```

### 操作步骤: 宿主环境调整步骤分四步走
1. 在index.html中引入静态资源文件
```js
<script type="module" src="https://res-t.mallcoo.net/mp/js/mp.layout.js"></script>
<link rel="stylesheet" href="https://res-t.mallcoo.net/mp/css/mp.layout.css">
```

2. 增加mp.layout.js文件, menu_data、appId保持原宿主项目一致即可, beforeEachCallback可处理定制化需求

```js
import Vue from "vue";
import router, { constantRoutes } from "../router";
import { getToken } from "@/utils/auth";

let menu_data = {
  appId: '5',
  siteId: 0,
  groupId: 0,
  subGroupId: 0,
  mallId: 0,
  shopId: 0
};

// 平台枚举appid
// let enum_appid = {
//   mgroupID: "15",
//   mallID: "5",
//   operatorID: "4"
// };

router.beforeEach((to, from, next) => {
  setTimeout(async () => {
    const options = {
      hasToken: getToken(),
      menu_data,
      beforeEachCallback: async (to, from, next, menu_data) => {
        // 例如
        // return Promise.resolve().then(() => {
        //   console.log('menu_data', menu_data);
        // })
        // 或者
        // menu_data.appId = '';
      }
    };
    window.setRouterHandler({ to, from, next, options });
  }, 100);
})

window.onload = function() {
  if (window.LayComponentPlugin) {
    Vue.use(window.LayComponentPlugin, {
      // process变量
      envConfig: process.env,
      router,
      appId: "4",
      menu_data: {},
      constantRoutes,
    });
  }
};
```

3. 在main.js中引入mp.layout.js文件，去除原项目中的permission文件

4. 在layout/index.vue 中移除 LayComponent 导入逻辑

5. 考虑到store中部分数据可能宿主环境与插件共用, 在setRouter中添加setStoreData方法, 向外暴露插件中store所有共享数据, 可根据需求处理



### 对接过程中自测注意事项
需自查原项目store中是否用到roles(可能用于处理权限), userInfo、name、userType等用户字段, mallInfo、mallToDoList等商场相关字段, sysInfo和其他具体可查看store各模块的state中定义.
上述字段内容均可通过setStoreData得到。
