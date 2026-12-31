<!--
 * @Author: phil
 * @Date: 2026-03-17 16:33:26
-->
# 项目规则 - 项目初始化

## 目录复制记录

### 2026-03-17: Assets 目录复制
- **源路径**: `mallcoo.tuan.net/source/Mc.Tuan.MP/Mc.Tuan.MP.WebSite/wwwroot/assets`
- **目标路径**: `public/assets`
- **状态**: ✅ 已完成

## 路径映射规则

| 原路径 | 新路径 |
|--------|--------|
| `/assets/css/` | `/public/assets/css/` |
| `/assets/scripts/` | `/public/assets/scripts/` |
| `/assets/img/` | `/public/assets/img/` |

### 创建.env文件
appsettings.product.json -> .env.production
appsettings.Development.json -> .env.development
保留一级key-value，主要是域名类的k-v, 变量均以vite_开头
不要合并任何k-v
如果环境变量中还有其他变量，则这个环境变量去掉
比如
```js
VITE_COUPONVERIFICATECONFIG_LINKURL=https://mp-t.mallcoo.cn/Mall/BasicSetting?mallID={mid}&groupID=4
```
注意
在开发环境，解决本地开发路由菜单请求的问题，使用proxy代理请求
```.env.development
VITE_SITE_DOMAIN_MP=/
```
在生产环境
```.env.production
VITE_SITE_DOMAIN_MP=https://mp.mallcoo.cn/
```

### 环境变量转换规则
1. 从 appsettings.json 提取配置到 .env.development
2. 从 appsettings.product.json 提取配置到 .env.production
3. 添加 VITE_ 前缀，保持原有大小写不变
4. 移除 MongoDB 相关配置（前端不需要）
5. 添加 NODE_ENV 基础配置

这种带{}包裹起来的环境变量 就要直接把这个环境变量去掉

忽略字段有：Mongo相关、Dependency、RabbitMQ_TraceLogs、EnvironmentType以及嵌套结构

### 添加vite配置
```ts
import { defineConfig, loadEnv } from 'vite';
import path from 'path';
import legacy from '@vitejs/plugin-legacy';
import { viteMockServe } from 'vite-plugin-mock';
import nunjucksDevPlugin from './src/plugins/nunjucks-dev-plugin';

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '');
  return {
    base: '/a/tuan/', // 添加基地址前缀
    plugins: [
      legacy({
        targets: ['defaults', 'not IE 11'],
      }),
      nunjucksDevPlugin({}, env),
      viteMockServe({
        mockPath: 'mock',
        enable: mode === 'development',
      }),
    ],
  
    optimizeDeps: {
      // 核心配置：排除 fsevents
      exclude: ['fsevents']
    },
  
    server: {
      port: 5173,
      // host: '0.0.0.0',
      open: true,
      fs: {
        strict: false,
      },
  
      proxy: {
        '/api/auth': {
          target: 'https://mp-t.mallcoo.cn',
          changeOrigin: true,
        },
        '/a/hui-demo': {
          target: 'https://mp-t.mallcoo.cn',
          changeOrigin: true,
          rewrite(url) {
            return url.replace('/a/hui-demo', '/a/hui');
          }
        },
      },
      // 添加静态文件服务配置
      middlewareMode: false,
    },
  
    publicDir: 'public',
  
    resolve: {
      alias: {
        '@': path.resolve(__dirname, 'src'),
        '@assets': path.resolve(__dirname, 'src/assets'),
        '@templates': path.resolve(__dirname, 'src/templates'),
      },
    },
  
    build: {
      outDir: 'dist',
      emptyOutDir: true,
      sourcemap: true,
      rollupOptions: {
        output: {
          assetFileNames: 'assets/[name].[hash][extname]',
          chunkFileNames: 'assets/[name].[hash].js',
          entryFileNames: 'assets/[name].[hash].js',
        },
      },
    },
  }
});
```

在src/mock/下创建demo.ts文件,内容如下
```ts
import { MockMethod } from 'vite-plugin-mock';
export default [
  {
    url: '/api/get',
    method: 'get',
    response: () => {
      return {
        code: 0,
        data: {
          name: 'phil',
        },
      };
    },
  },
] as MockMethod[];
```

将/Users/litian.phil/mc/_ mc-new/mp.tuan-njk/mallcoo.tuan.net/source/Mc.Tuan.MP/Mc.Tuan.MP.WebSite/Views/Shared/_Layout.cshtml翻成前后端分离, 保持原来的逻辑不动, 仅做语法转换 layout中的变量保持逻辑不变, 不要去掉

```js
<link href="@(staticJs)bootstrap/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
```
中基础变量staticJs保持不变,不要去掉，使用env中的环境变量处理
```js
var staticJs = process.env.VITE_Site_JSBasePath + "cms/mp/plugins/";
```

在src/plugins/nunjucks-dev-plugin添加 nunjucksDevPlugin.ts文件,注意这里的变量需要是env中的环境变量
```ts
import * as fs from 'fs';
import * as path from 'path';
import nunjucks from 'nunjucks';
import { Plugin } from 'vite';

interface NunjucksPluginOptions {
  templateDir?: string;
  dataDir?: string;
}

export default function nunjucksDevPlugin(options: NunjucksPluginOptions = {}, env): Plugin {
  const {
    templateDir = path.join(process.cwd(), 'src/templates'),
    dataDir = path.join(process.cwd(), 'src/config'),
  } = options;

  nunjucks.configure(templateDir, {
    autoescape: true,
    trimBlocks: true,
    lstripBlocks: true,
    watch: true,
  });

  return {
    name: 'vite-plugin-nunjucks-dev',
    configureServer(server) {

      const assetsDir = path.join(process.cwd(), 'src/assets');

      server.middlewares.use((req, res, next) => {
        if (req.method !== 'GET') {
          return next();
        }

        let url = req.url!;

        // 移除 /a/tuan/ 前缀以处理基地址
        if (url.startsWith('/a/tuan/')) {
          url = url.substring(7); // 移除 '/a/tuan/' 前缀
        }

        // 直接提供 assets 文件
        if (url.startsWith('/assets/')) {
          const filePath = path.join(process.cwd(), url);
          if (fs.existsSync(filePath)) {
            const ext = path.extname(filePath);
            const mimeTypes: Record<string, string> = {
              '.css': 'text/css',
              '.js': 'application/javascript',
              '.png': 'image/png',
              '.jpg': 'image/jpeg',
              '.jpeg': 'image/jpeg',
              '.gif': 'image/gif',
              '.svg': 'image/svg+xml',
              '.woff': 'font/woff',
              '.woff2': 'font/woff2',
              '.ttf': 'font/ttf',
              '.eot': 'application/vnd.ms-fontobject',
            };
            const contentType = mimeTypes[ext] || 'application/octet-stream';

            try {
              const content = fs.readFileSync(filePath);
              res.setHeader('Content-Type', `${contentType}; charset=utf-8`);
              res.end(content);
              return;
            } catch (error) {
              console.error('Error serving asset:', error);
            }
          }
        }
        // 跳过其他静态资源和 API 请求
        if (
          url.startsWith('/@') ||
          url.startsWith('/node_modules') ||
          url.startsWith('/api')
        ) {
          return next();
        }

        // 处理 HTML 请求 - 移除查询参数
        let templatePath = url.replace(/\?.*$/, '').replace(/^\//, '');

        // 如果没有 .html 或 .njk 扩展名，尝试添加 .html 再转换为 .njk
        if (!templatePath.endsWith('.html') && !templatePath.endsWith('.njk')) {
          templatePath = templatePath + '.html';
        }

        // 转换为 .njk 模板路径
        templatePath = templatePath.replace(/\.html$/, '.njk');

        // 处理根路径和index.html
        if (!templatePath || templatePath === '' || templatePath === 'index' || templatePath === 'index.njk') {
          templatePath = 'home.njk';
        }

        const fullTemplatePath = path.join(templateDir, templatePath);

        if (!fs.existsSync(fullTemplatePath)) {
          return next();
        }
        try {
          const html = nunjucks.render(templatePath, {
            // 这里的内容是根据layout中定义的变量动态生成的
            // 从环境变量获取配置 - 根据appsettings.Development.json映射
            siteDomainRes: process.env.VITE_SITE_DOMAIN_RES,
            siteDomainMP: process.env.VITE_SITE_DOMAIN_MP,
            siteDomainCurrent: process.env.VITE_SITE_DOMAIN_CURRENT,
            siteDomainPassport: process.env.VITE_SITE_DOMAIN_PASSPORT,
            siteDomainPMSN: process.env.VITE_SITE_DOMAIN_PMSN,
            siteDomainMPAuth: process.env.VITE_SITE_DOMAIN_MPAUTH,
            siteDomainCardVoucherMP: process.env.VITE_SITE_DOMAIN_CARD_VOUCHER_MP,
            siteDomainClientUserMP: process.env.VITE_SERVICE_CLIENTUSERMP,
            siteDomainAppletsUrl: process.env.VITE_SITE_DOMAIN_SPLAPP,
            siteDomainHomeUrl: process.env.VITE_SITE_DOMAIN_SPLAPP_HUI,
            siteDomainUserCenterUrl: process.env.VITE_SITE_DOMAIN_USERCENTER,
            siteAPIHome: process.env.VITE_API_BASE_URL,
            uploadBasePath: process.env.VITE_UPLOAD_BASE_PATH,
            dynamicImagePath: process.env.VITE_DYNAMIC_IMAGE_PATH,
            imgFolder: process.env.VITE_DYNAMIC_IMG_FOLDER,
            defaultSrc: process.env.VITE_DYNAMIC_DEFAULT_SRC,
            videoFilePath: process.env.VITE_VIDEO_FILE_PATH,
            domainPortUrl: '',
            environmentVersion: process.env.NODE_ENV === 'production' ? '' : '-t',
            version: Date.now(),
            mgroupID: 0,
            mallID: 0,
            shopID: 0,
            currentPagesUrl: '',
            siteAppletsUrl: process.env.VITE_SITE_APPLETSURL,
            siteHomeUrl: process.env.VITE_SITE_HOME_URL,
            siteUserCenterUrl: process.env.VITE_SITE_USERCENTER_URL,
            siteDomainCardVoucherService: process.env.VITE_SITE_DOMAIN_CARD_VOUCHER_SERVICE,
            siteDomainClientUserService: process.env.VITE_SITE_DOMAIN_CLIENT_USER_SERVICE,
            siteDomainLotteryService: process.env.VITE_SITE_DOMAIN_LOTTERY_SERVICE,
            siteDomainFunService: process.env.VITE_SITE_DOMAIN_FUN_SERVICE,
            siteDomainMallService: process.env.VITE_SITE_DOMAIN_MALL_SERVICE,
            siteDomainContentAPI: process.env.VITE_SITE_DOMAIN_CONTENT_API,
            siteDomainContentMP: process.env.VITE_SITE_DOMAIN_CONTENT_MP,
            siteDomainLappContent: process.env.VITE_SITE_DOMAIN_LAPP_CONTENT,
            siteDomainOpenPlatform: process.env.VITE_SITE_DOMAIN_OPEN_PLATFORM,
            siteDomainEyes: process.env.VITE_SITE_DOMAIN_EYES,
            mallcoo_api: process.env.VITE_MALLCOO_API,
            siteDomainCMS_XMB: process.env.VITE_SITE_DOMAIN_CMS_XMB,
            siteDomainLottery: process.env.VITE_SITE_DOMAIN_LOTTERY,
            service_MessageCenter: process.env.VITE_SERVICE_MESSAGE_CENTER,
            service_MessageCenter2: process.env.VITE_SERVICE_MESSAGE_CENTER2,
            siteDomainIncentive: process.env.VITE_SITE_DOMAIN_INCENTIVE,
            service_VIP: process.env.VITE_SERVICE_VIP,
            MP_VIP: process.env.VITE_MP_VIP,
            siteDomainServiceMarket: process.env.VITE_SITE_DOMAIN_SERVICE_MARKET,
            service_ServiceMarket: process.env.VITE_SERVICE_SERVICEMARKET,
            siteDomainExt_Coupon: process.env.VITE_SITE_DOMAIN_EXT_COUPON,
            couponthird_Service: process.env.VITE_COUPONTHIRD_SERVICE,
            siteDomainCustomService: process.env.VITE_SITE_DOMAIN_CUSTOM_SERVICE,
            siteDomainMeiTuanService: process.env.VITE_SITE_DOMAIN_MEITUAN_SERVICE,
            siteDomainCatering: process.env.VITE_SITE_DOMAIN_CATERING,
            gift_Api: process.env.VITE_GIFT_API,
            BI_MP: process.env.VITE_BI_MP,
            siteDomainOSS: process.env.VITE_SITE_DOMAIN_OSS,
            uploadFile_OSS: process.env.VITE_UPLOAD_FILE_OSS,
            downloadUrl_OSS: process.env.VITE_DOWNLOAD_URL_OSS,
            siteDomainCatering_API: process.env.VITE_SITE_DOMAIN_CATERING_API,
            liteapp_Service: process.env.VITE_LITEAPP_SERVICE,
            rabbitMQ_BzLog: process.env.VITE_RABBITMQ_BZLOG,
            service_Pay: process.env.VITE_SERVICE_PAY,
            shopping_Service: process.env.VITE_SHOPPING_SERVICE,
            site_Plugin: process.env.VITE_SITE_PLUGIN,
            site_AppletsUrl: process.env.VITE_SITE_APPLETSURL,
            site_API_Home: process.env.VITE_SITE_API_HOME,
            callUrl: {
              clientUserUrl: process.env.VITE_SITE_DOMAIN_CLIENT_USER_MP
            }
          });

          res.setHeader('Content-Type', 'text/html; charset=utf-8');
          res.end(html);
        } catch (error) {
          console.error('Error rendering template:', error);
          next(error);
        }
      });
    },
  };
}
```
### 使用pnpm安装依赖

### 创建gitignore文件

```
# Dependencies
node_modules/

# Build outputs
dist/
build/

# Environment files
.env
.env.local
.env.*.local

# IDE files
.vscode/
.idea/
*.swp
*.swo

# OS files
.DS_Store
Thumbs.db

# Logs
*.log
npm-debug.log*
yarn-debug.log*
yarn-error.log*

# Runtime data
pids
*.pid
*.seed
*.pid.lock

# Coverage directory used by tools like istanbul
coverage/
*.lcov

# nyc test coverage
.nyc_output
```


### package.json增加script脚本

```json
// ...
"scripts": {
  // ...
  "start": "npm run dev",
}
```

### 创建utils/permissions.ts文件
```ts
/**
 * 原生JS权限检查方法
 * @param {Array} requiredPermissions - 需要的权限数组，如 ['CMSUserList', 'RoleList']
 * @param {HTMLElement} element - 需要控制显示/隐藏的DOM元素（可选）
 * @returns {Boolean} - 是否有权限
 * @example
 * // 检查权限
 * checkPermission(['CMSUserList']);
 *
 * // 检查权限并控制DOM显示
 * checkPermission(['CMSUserList'], document.getElementById('admin-panel'));
 */
function checkPermission(requiredPermissions, element) {
  // 检查全局权限数组是否存在
  if (!window.permissionList || !Array.isArray(window.permissionList)) {
    console.error('window.permissionList 不存在或不是数组');
    if (element) {
      element.style.display = 'none';
    }
    return false;
  }

  // 检查传入的权限参数
  if (!requiredPermissions || !Array.isArray(requiredPermissions) || requiredPermissions.length === 0) {
    console.error('需要权限参数! 如: checkPermission(["CMSUserList", "RoleList"])');
    if (element) {
      element.style.display = 'none';
    }
    return false;
  }

  // 获取当前用户的权限名称数组
  const userPermissions = window.permissionList.map(item => item.Name);
  
  // 检查用户是否拥有所需的任意一个权限
  const hasPermission = requiredPermissions.some(permission => {
    return userPermissions.includes(permission);
  });

  // 如果有DOM元素参数，控制其显示/隐藏
  if (element) {
    if (hasPermission) {
      element.style.display = ''; // 显示元素
    } else {
      element.style.display = 'none'; // 隐藏元素
    }
  }

  return hasPermission;
}

/**
 * 从API获取用户权限数据
 * @returns {Promise<Array>} - 返回权限数据数组
 * @example
 * // 获取权限数据
 * fetchUserPermissions().then(permissions => {
 *   console.log('用户权限:', permissions);
 * });
 */
async function fetchUserPermissions() {
  try {
    const response = await fetch('/api/pmsn/frame/user/get/permission', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({})
    });
    
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    
    const data = await response.json();
    
    // 检查返回的数据结构
    if (data.m === 1 && Array.isArray(data.d)) {
      // 成功获取权限数据
      return data.d;
    } else {
      console.error('API返回数据格式错误:', data);
      return [];
    }
  } catch (error) {
    console.error('获取权限数据失败:', error);
    return [];
  }
}

/**
 * 初始化权限系统（从API获取数据）
 * @returns {Promise<Boolean>} - 是否成功初始化
 * @example
 * // 初始化权限系统
 * initPermissionSystem().then(success => {
 *   if (success) {
 *     console.log('权限系统初始化成功');
 *   }
 * });
 */
async function initPermissionSystem() {
  try {
    const permissions = await fetchUserPermissions();
    
    if (permissions.length > 0) {
      window.permissionList = permissions
      return true;
    } else {
      return false;
    }
  } catch (error) {
    return false;
  }
}

initPermissionSystem().then(success => {
  if (success) {
    console.log('权限系统初始化成功');
  }
});


// 将函数挂载到全局作用域
window.checkPermission = checkPermission;
```

## 后续步骤
- 更新模板文件中的静态资源引用路径
- 调整脚本加载路径配置