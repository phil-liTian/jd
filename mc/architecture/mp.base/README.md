<!--
 * @Author: phil
 * @Date: 2025-07-09 17:25:59
-->

### 使用 qiankun 实现微前端架构

#### 架构重构背景

项目原本公共组件使用 npm 维护，面临升级麻烦的问题；由于 npm 包涉及到业务，npm 包一迭代所有使用该包的项目都要跟着升级，这也是 npm 的通病，使用微前端架构可以解决此类问题，MF 也可解决 npm 公共组件更新麻烦的问题。考虑到沙箱性、技术栈支持、成熟度等问题，基座采用 qiankun 实现。新项目可以使用 MF 实现组件共享。

#### 目的

将 1 次改动 50 次发布，降低至 1 次改动 1 次发布。解放生产力。跨项目组件共享

#### 接入步骤

新增项目需要在主应用中增加 microAppItem, 可联系 litian.phil 添加

1. 在子应用 vite.config.ts 中引入 vite-plugin-qiankun

````js
import qiankun from 'vite-plugin-jd-qiankun';

如果安装报错,尝试清空npm缓存后重试
```node
 npm cache clean --force
````

// plugins 添加插件
plugins: [qiankun('HbciApp', { useDevMode: true })];

````

    注意：改造过程中发现有的项目 package.json 中没有指定 type 为 module, 可能会导致打包报错.可在最外层添加如下配置

```json
{
	"type": "module"
}
````

原项目如果使用了 commonjs 的 module.exports, 需要修改成 esm 规范 可借助 ai

2. 在子应用 main.ts 中进行如下改造

需要注意的是所有挂到 app 上的元素都需要在 render 函数中处理。 这里每个项目处理不同，不可直接复制，下面只是个示例。核心思路是 挂载逻辑放到 render 函数中执行，render 函数可接收基座项目中的参数, 用于逻辑处理

```js
function render(props: any = {}) {
	const { sendEvent = () => {}, checkPermission: baseCheckPermission = null } = props;

	// 将子组件的路由暴露给父组件使用, 将子应用中的routes导出, 此处需要注意的是, 如果在基座环境中需要在a后面加一个'basic/'
	sendEvent(routes);
	app = createMyApp();
	const { container } = props;
	app.use(router).use(store).use(ElementPlus, { locale: zhCn });
	app.config.globalProperties.checkPermission = baseCheckPermission || checkPermission;
	app.config.globalProperties.qyPermisstion = qyPermisstion;
	registerComponents(app);
	app.mount(container ? container.querySelector('#parent-app') : '#parent-app');
}
```

3. 移除项目中 mp.menu, 如果想不在基座中仍保留之前 mp.menu 的逻辑, 在此处可以使用插件中提供的 qiankunWindow 进行处理

```js
npm uninstanll mp.menu
```

脱离基座, 维持原来的 mp.menu 逻辑，主要用作过渡使用

```js
	<template>
		<LayComponent v-if="!isQiankun" :menuidentify="menuidentify" :propOptions="propOptions">
			<app-main />
		</LayComponent>

		<app-main v-else />
	</template>

	const isQiankun = computed(() => {
      return qiankunWindow.__POWERED_BY_QIANKUN__
  })
```

新项目结构应该就是直接没有 mp.menu, 留一个 app-main 即可

```js
<app-main />
```

5. 权限问题, 考虑到权限逻辑 基本是相同的, 故基座中对权限进行统一处理, 原来判断权限的函数(checkPermission) 也放到基座中处理, 在 props 中接收，例如上面的 baseCheckPermission

```ts
// 同样的 如果想要脱离基座使用需保留当前permission, 反之无需当前import
import '@/permission.ts';
```

6. 如果之前项目中路由跳转是以 path 的形式跳转的, 可以增加路由拦截器处理, 在基座环境中动态加载这个 js

```js
import router from '../index';

// 增加基座后基地址会发生变化，在基座中处理的话 页面会闪一下
router.beforeEach(async (to: any, from: any, next: any) => {
	if (to.path.indexOf('/a/basic/') === -1) {
		const path = to.path.replace('/a/', '/a/basic/');
		next({ path, query: to.query });

		return;
	}

	next();
});
```

7. 之前从 store 中获取 mallId 的, 如果之前是在导航守卫中处理的。 在 store 的 getters 中处理下

```ts
mallId: (state: Record<Keys, StateInfo>): number => state.user.mallId || localStorage.getItem('mallId'),
```

注册默认值 类似之前 propOptions 的配置

```js
renderWithQiankun({
	bootstrap() {
		console.log('bootstrap');
	},
	mount(props) {
		props.initDefData(() => {
			return {
				appId: '5', // 对应之前的appId
				menuidentify: '/a/gift/' // 项目之前的基础路径 用来匹配高亮的逻辑
			};
		});
		render(props);
	},
	unmount(props) {
		console.log('props', props);
	},
	update() {
		console.log('update');
	}
});
```

<!-- 5. 在 utils 中新增 microApp.ts, 处理 route

```js
export const sendEvent = (data: any) => {
	const customEvent = new CustomEvent('jd-micro-app-event', { detail: data });
	window.dispatchEvent(customEvent);
};
``` -->

#### 针对 cli 项目

方案一 (升级到 vite)：
升级 vite 项目, 由于 cli 是基于 webpack 的，webpack 在处理代码时会

1. 自动通过 DefinePlugin 插件，将 process.env 等 Node.js 环境变量静态注入到代码中（替换为具体值）；
2. 对依赖的 CommonJS 模块进行转译时，会模拟 Node.js 环境的全局变量（包括 process），以兼容传统 Node 生态的代码。

而 vite 项目： 是原生 ES 模块驱动

1. 开发环境：Vite 不打包代码，直接通过浏览器原生的 <script type="module"> 加载 ES 模块，完全基于浏览器环境运行，不会模拟 Node.js 的 process 全局变量；
2. 生产环境：Vite 虽然会用 Rollup 打包，但默认遵循原生 ES 模块规范，不引入 Node.js 环境的全局变量（如 process），避免非标准 API 对浏览器环境的污染；
3. 环境变量处理：Vite 采用 ES 模块原生的 import.meta.env 替代 process.env，并要求环境变量以 VITE\_ 为前缀（如 VITE_TITLE），通过专门的插件在构建时注入，更符合浏览器规范。

所以在升级时，需要将之前的 process 都换成 import。之前的 mp.menu 也是依赖宿主环境的，与宿主项目的环境是共享的，所以这里 vite 环境一变，mp.menu 也要升级。

1. env 中的配置都要升级 使用 VITE_APP 开头
2. 之前的 require.context 这种在 node 环境中使用到的对象 都需要替换成 import 处理...

方案二(维持原 cli 脚手架)：

1. 引入 public-path
   这里的**webpack_public_path**就是微应用的基础路径, 用于处理基座环境中资源加载; 这个必须在 main.js 的最上面

```js
(function () {
	if (window.__POWERED_BY_QIANKUN__) {
		if (process.env.NODE_ENV === 'development') {
			// eslint-disable-next-line
			__webpack_public_path__ = `http://f.mp-t.mallcoo.cn:8088/a/home/`;
			return;
		}
		// eslint-disable-next-line
		__webpack_public_path__ = window.__INJECTED_PUBLIC_PATH_BY_QIANKUN__;
		// __webpack_public_path__ = `${process.env.BASE_URL}/`
	}
})();

// 解决不同版本路由冲突的问题
// 子应用入口（main.js 顶部）
if (window.__POWERED_BY_QIANKUN__) {
  // 保存原生 pushState
  const originalPushState = window.history.pushState;
  // 重写 pushState，兼容基座 state 结构
  window.history.pushState = function(state, title, url) {
    // 子应用的 state 补充基座需要的 _key 字段（值可复用子应用的 key 或生成新值）
    const compatibleState = {
			current: url,
      _key: state.key || `app1-${Date.now()}`, // 确保 _key 存在
      ...state,
    };
    // 调用原生方法
    return originalPushState.call(this, compatibleState, title, url);
  };

  // 同理处理 replaceState
  const originalReplaceState = window.history.replaceState;
  window.history.replaceState = function(state, title, url) {
    const compatibleState = {
			current: url,
      _key: state.key || `app1-${Date.now()}`,
      ...state,
    };
    return originalReplaceState.call(this, compatibleState, title, url);
  };
}
```

2. 在 vue.config.js 中添加如下配置

```js
// 允许跨域访问
devServer: {
	headers: {
		'Access-Control-Allow-Origin': '*' // 允许跨域（关键，否则基座无法加载子应用资源）
	},
}

// 配置输出格式为 UMD 模块，确保与乾坤微应用的加载方式兼容
configureWebpack: {
	output: {
		library: 'HomeApp', // 子应用名称（需与主应用注册的 name 一致）
		libraryTarget: 'umd', // 输出格式为 UMD
		jsonpFunction: 'webpackJsonp_HomeApp' // 避免与其他应用冲突
	}
}
```

3. 在 main.js 中导出生命周期函数

```js
let instance = null;

function render(props = {}) {
	const { container, sendEvent = () => {}, setMenuData = () => {} } = props;

	sendEvent(routes);
	// loadScript('https://mpres.mallcoo.net/mp/js/vue.sdk.js?v=1760950426854')
	instance = new Vue({
		router,
		store,
		render: (h) => h(App)
	});

	instance.$mount(container ? container.querySelector('#app') : '#app');
}
// 独立运行时需要加载permission
if (!window.__POWERED_BY_QIANKUN__) {
	import('./permission').then(() => {
		render();
	});
}
export async function bootstrap() {
	console.log('[vue] app bootstraped');
}

export async function mount(props) {
	props.initDefData(() => {
		return {
			appId: '4',
			menuidentify: '/home/' // 站点名字
		};
	});
	render(props);
}

export async function unmount() {
	if (instance) {
		instance.$destroy();
		instance.$el.innerHTML = '';
		instance = null;
	}
}
```

4. 移除 layout 中 LayComponent 组件, 兼容脱离基座使用

````js
<template>
  <LayComponent v-if="!isQiankun" :menuidentify="menuidentify" :isNet="false" :propOptions='propOptions'>
    <app-main />
  </LayComponent>
  <app-main v-else />
</template>

5. 修改routes

```js
export const routes = !window.__POWERED_BY_QIANKUN__ ? constantRoutes : constantRoutes.map(traverseRoutes)

function traverseRoutes(item) {
  if (item.path) {
    item.path = item.path.replace('/a/home/', '/a/basic/home/')
  }
  if (item.children) {
    item.children.map(traverseRoutes)
  }
  return item
}


// 针对配置了base的URL 可以使用下面的方法
function transBaseUrl(url, appName) {
  return window.__POWERED_BY_QIANKUN__ ? (`/a/basic/${appName}` + url) : `/a/${appName}` + url
}

````

6. 解决子应用 element-ui 中 element-icons 图标不显示问题,在 vue.config.js 中添加如下配置

```js
chainWebpack(config) {
	// 修复 qiankun 环境中 element-ui 字体路径问题
	config.module
		.rule('fonts')
		.test(/\.(woff2?|eot|ttf|otf)(\?.*)?$/)
		.use('url-loader')
		.loader('url-loader')
		.options({
			limit: 10000,
			name: 'fonts/[name].[hash:7].[ext]',
			// 在 qiankun 环境中使用绝对路径
			publicPath: process.env.NODE_ENV !== 'development' ? `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/fun/` : 'https://fun1.mp-t.mallcoo.cn:8082/a/fun/'
		})
		.end();
}

// 个别项目图片资源就是放到项目内的，在基座中加载子应用相对路径的图片资源 会出现加载不到的问题
// 修复 qiankun 环境中图片资源路径问题 选择性添加
chainWebpack(config) {
	config.module
		.rule('images')
		.test(/\.(png|jpe?g|gif|webp)(\?.*)?$/)
		.use('url-loader')
		.loader('url-loader')
		.options({
			limit: 10000,
			name: 'img/[name].[hash:7].[ext]',
			// 在 qiankun 环境中使用绝对路径
			publicPath: process.env.NODE_ENV !== 'development' ? 
				`https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/crm3/` : 
				'https://f.mp-t.mallcoo.cn:8099/a/crm3/'
		})
		.end();
}
```

others
```js
// 权限问题 可调整store中roles的默认逻辑
roles: JSON.parse(localStorage.getItem('roles') || '[]'),
```

#### 针对.net 项目

1. 如何实现路由跳转
2. 多页应用如何实现入口匹配

#### element-plus 样式冲突处理方案, 在基座中调整

1.在 vite.config.js 中添加如下配置

```js
css: {
	preprocessorOptions: {
		scss: {
			silenceDeprecations: ['legacy-js-api'],
			additionalData: `@use "${path.resolve(__dirname, 'src/styles/element/index.scss')}" as *;`,
			// implementation: require('sass') // 可选：指定 Sass 实现
		}
	}
}
```

2. 修改组件 class el-button => jd-button

```js
app.use(ElementPlus, {
	namespace: 'jd'
});
```

3. 样式导入

```js
// import 'element-plus/dist/index.css';
import 'element-plus/theme-chalk/src/index.scss';
```

子应用 element-ui 的 table sortOrders 类型报错处理

```js
import ElementUI from 'element-ui';

ElementUI.TableColumn.props.sortOrders.validator = () => {
	return true;
};
```

重要体会
```
1. 代码一定要注意解耦, mp.menu 的深度耦合，维护困难，理解困难
2. 基础方法一定要封装，否则修改起来，束手束脚，限制很多 比如：$router.push
```

1. 点击子应用内部路由后 基座路由跳转会undefined
	不同版本vue-router  pushState的参数不一样 -> 重写pushState方法
2. qiankun 不同子应用之前路由跳转参数如何传递 
	window.open处理的参数 可逻辑处理
3. 应用之间切换时 偶尔会出现找不到基座应用的容器的问题
	


#### 已接入站点

积分换礼 Mallcoo.Gift 项目层
文档平台 mp.doc 运营层
支付平台 mp.pay 项目层
商场首页 mc.mp 运营层
个人信息管理 mc.mpuser.pmsn 商场层
mp.fun 项目层
mc.pms 运营层
mp.msg 消息中心

<!-- TODO -->

项目层
营销活动 marketing https://mp-t.mallcoo.cn/a/marketing/index?mallID=10008
领券中心 cougethub https://mp-t.mallcoo.cn/a/cougethub/orderlist?mallID=10008
微信公众号配置 & 授权管理 opapp https://mp-t.mallcoo.cn/a/opapp/weixin/defaultReply/?mallID=10008&groupID=4
发票中心 invoicecenter https://mp-t.mallcoo.cn/a/invoicecenter/invoicefield/invoicefieldsetlist?mallID=10008&groupID=3

日志 crm3 项目层 https://crm.mp-t.mallcoo.cn/a/crm3/point/abnormallist?projectId=12506&groupID=5
风控 crmrisk3 项目层 https://crm.mp-t.mallcoo.cn/a/crmrisk3/projectriskcontrol/list?keytime=1761557625500&projectId=12506&groupID=5

<!-- 运营层 -->

开放平台管理 open2 // https://mp-t.mallcoo.cn/a/open2/apiNotify/list
邮件营销管理 email // https://mp-t.mallcoo.cn/a/email/tpllist

