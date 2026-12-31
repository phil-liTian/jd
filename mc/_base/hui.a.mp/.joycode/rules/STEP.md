# 项目规则 - 项目初始化

## 路径映射规则

| 原路径 | 新路径 |
|--------|--------|
| `/assets/css/` | `/public/assets/css/` |
| `/assets/scripts/` | `/public/assets/scripts/` |
| `/assets/img/` | `/public/assets/img/` |


在根目录/mock下创建demo.ts文件,内容如下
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

将Mallcoo.Promotion/source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/Views/Shared/_Layout.cshtml翻成前后端分离, 保持原来的逻辑不动, 仅做语法转换 layout中的变量保持逻辑不变, 不要去掉

```js
<link href="@(staticJs)bootstrap/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
```
中基础变量staticJs保持不变,不要去掉，使用env中的环境变量处理，这个都是在插件中处理的，当前只是一个参考
```js
var staticJs = process.env.VITE_Site_JSBasePath + "cms/mp/plugins/";
```

注意: layout.njk中Menu的变量需要跟原来_Layout.cshtml中的变量保持一致


### 创建.env文件
env中的环境变量需要跟layout中menu变量保持一一对应关系，多余的变量在env中就不用定义了！

appsettings.product.json -> .env.production
appsettings.Development.json -> .env.development
保留一级key-value，主要是域名类的k-v, 变量均以vite_开头
不要合并任何k-v,保持原来的大小写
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

修改 nunjucks-dev-plugin.ts和 nunjucks-build-plugin.ts中的变量跟 env中的变量保持一致,这里只要改变量取值逻辑，确保取的值都是env中定义的变量，映射关系跟_layout.cshtml保持一致 其它内容不要改动


### 使用pnpm安装依赖

### 创建gitignore文件

```.gitignore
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

## 后续步骤
- 更新模板文件中的静态资源引用路径
- 调整脚本加载路径配置