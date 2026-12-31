# 互动商场管理系统 - 前端模板系统

仿照 .NET 6 MVC 架构设计的前后端分离模板系统，支持静态站点生成和 Vite 开发服务器。

## 项目结构

```
src/
├── config/                  # 配置（类似 appsettings.json）
│   ├── appSettings.ts      # 应用配置类
│   └── pages.ts            # 页面配置定义
├── viewModels/             # 视图模型（类似 ViewModel）
│   └── layoutViewModel.ts  # 布局视图模型
├── services/               # 服务层
│   └── nunjucksRenderer.ts # Nunjucks 渲染服务
├── controllers/            # 控制器（类似 .NET Controller）
│   └── baseController.ts  # 控制器基类
├── templates/             # Nunjucks 模板（类似 .cshtml）
│   ├── layout.njk         # 布局模板
│   ├── home.njk           # 首页
│   ├── promotion/         # 活动模块
│   ├── coupon/            # 优惠券模块
│   ├── member/            # 会员模块
│   └── report/            # 报表模块
├── assets/                # 静态资源
│   ├── css/              # 样式文件
│   ├── plugins/          # jQuery 插件
│   └── scripts/          # 自定义脚本
├── plugins/              # Vite 插件
│   └── nunjucks-dev-plugin.ts
├── utils/               # 工具函数
│   └── dev.ts          # 开发工具
├── build.ts            # 静态站点构建脚本
└── index.ts           # 应用入口（类似 Program.cs）
```

## 快速开始

### 开发模式（推荐）

使用 Vite 开发服务器，支持热更新和代理：

```bash
npm run dev
```

访问 http://localhost:5173

**开发服务器特性：**
- ✅ 热更新（HMR）
- ✅ Nunjucks 模板实时渲染
- ✅ 接口代理到后端服务
- ✅ 静态资源直接访问
- ✅ 支持旧版浏览器

### 构建静态页面

```bash
npm run build:static
```

生成的 HTML 文件将输出到 `public/` 目录，可以直接访问：

- `public/index.html` - 首页
- `public/mall.html` - 商场首页
- `public/promotion-list.html` - 活动列表
- `public/promotion-create.html` - 创建活动
- `public/coupon-list.html` - 优惠券列表
- `public/member-list.html` - 会员列表
- `public/report-analysis.html` - 数据分析

### 安装依赖

```bash
npm install
```

## 配置说明

### 环境变量

**开发环境** (`.env.development`):
```bash
VITE_API_BASE_URL=http://localhost:3000
VITE_SITE_DOMAIN_RES=http://localhost:5173/assets
VITE_SITE_DOMAIN_MP=http://localhost:3000
VITE_UPLOAD_BASE_URL=http://localhost:5173/uploads
VITE_IMAGE_BASE_URL=http://localhost:5173/images
VITE_ENABLE_PROXY=true
```

**生产环境** (`.env.production`):
```bash
VITE_API_BASE_URL=https://api.example.com
VITE_SITE_DOMAIN_RES=https://cdn.example.com
VITE_SITE_DOMAIN_MP=https://mp.example.com
VITE_UPLOAD_BASE_URL=https://cdn.example.com/uploads
VITE_IMAGE_BASE_URL=https://cdn.example.com/images
VITE_ENABLE_PROXY=false
```

### 代理配置

在 `vite.config.ts` 中配置代理规则：

```typescript
server: {
  proxy: {
    '/api': {
      target: 'http://localhost:3000',
      changeOrigin: true,
      rewrite: (path) => path.replace(/^\/api/, ''),
    },
    '/uploads': {
      target: 'http://localhost:3000',
      changeOrigin: true,
    },
  },
}
```

**代理规则：**
- `/api/*` → 后端 API 接口
- `/uploads/*` → 上传的文件
- `/images/*` → 图片资源
- `/mp/*` → 商场服务接口

## 使用说明

### 在开发服务器中访问

开发模式下，直接访问 `.njk` 模板文件：

```
http://localhost:5173               # 首页（home.njk）
http://localhost:5173/promotion-list.html  # 活动列表
http://localhost:5173/coupon-list.html     # 优惠券列表
```

### 添加新页面

**步骤 1**: 在 `src/config/pages.ts` 中添加页面配置

```typescript
export const pageConfigs: IPageConfig[] = [
  {
    name: 'new-page',
    title: '新页面标题',
    template: 'newpage.njk',
    isIndex: false,
    isMall: false,
    params: {
      mgroupID: 1,
      mallID: 100,
    },
    data: {
      customData: '自定义数据',
    },
  },
  // ... 其他页面
];
```

**步骤 2**: 在 `src/templates/` 创建模板文件

```nunjucks
{% extends "layout.njk" %}

{% block content %}
<div>
  <h1>{{ customData }}</h1>
  <p>当前 GroupID: {{ mgroupID }}</p>
</div>
{% endblock %}

{% block scripts %}
<script>
  $(function() {
    console.log('Page loaded');
  });
</script>
{% endblock %}
```

**步骤 3**: 重新构建

```bash
npm run build:static
```

**开发模式**: 模板自动热更新，无需重新构建

### 模板变量

所有页面可用的变量：

- `title` - 页面标题
- `bodyId` - body 标签 ID
- `version` - 版本号（随机生成，用于缓存刷新）
- `environmentVersion` - 环境标识
- `currentPagesUrl` - 当前页面 URL
- `mgroupID`, `mallID`, `shopID` - 业务 ID
- 所有域名配置（`siteDomainRes`, `siteDomainMP` 等）
- 所有路径配置（`imgFolder`, `uploadBasePath` 等）

### 模板块

- `{% block css %}` - 页面级 CSS
- `{% block content %}` - 主内容区
- `{% block scripts %}` - 页面级脚本

### 静态资源引用

在模板中引用资源：

```nunjucks
<!-- CSS -->
<link href="/assets/css/style.css" rel="stylesheet" />

<!-- 插件 JS -->
<script src="/assets/plugins/jquery-1.10.2.min.js"></script>

<!-- 自定义 JS -->
<script src="/assets/scripts/DataDict.js"></script>
```

开发服务器会自动代理 `/assets/*` 到 `src/assets/`

### 接口请求

前端接口请求示例：

```javascript
// 调用后端 API（通过代理）
fetch('/api/user/list')
  .then(res => res.json())
  .then(data => console.log(data));

// 直接访问后端服务
fetch('/mp/promotion/list')
  .then(res => res.json())
  .then(data => console.log(data));
```

### 开发工具

在 TypeScript 文件中使用开发工具：

```typescript
import { getAssetPath, getImagePath, isDev } from '@/utils/dev';

const cssPath = getAssetPath('css/style.css');
const imagePath = getImagePath('logo.png');

if (isDev) {
  console.log('Running in development mode');
}
```

## 开发命令

```bash
npm run dev              # 启动 Vite 开发服务器（推荐）
npm run dev:legacy       # 启动支持旧版浏览器的开发服务器
npm run build:static     # 构建所有静态页面到 public/
npm run build:vite       # Vite 构建（用于 SPA）
npm run build            # TypeScript 编译
npm run preview          # 预览生产构建
npm run watch            # TypeScript 监听模式
```

## 部署

### 静态部署

将 `public/` 目录部署到 Nginx/CDN/静态托管：

```bash
npm run build:static
# 部署 public/ 目录
```

### Nginx 配置示例

```nginx
server {
    listen 80;
    server_name example.com;

    root /var/www/public;
    index index.html;

    location / {
        try_files $uri $uri/ /index.html;
    }

    location /api {
        proxy_pass http://localhost:3000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection 'upgrade';
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
    }
}
```

## 与 .NET 6 对应关系

| .NET 6 | TypeScript |
|--------|-----------|
| appsettings.json | config/appSettings.ts + .env |
| ViewModel | viewModels/*.ts |
| Controller | controllers/*.ts |
| @RenderBody() | {% block content %}{% endblock %} |
| @RenderSection() | {% block name %}{% endblock %} |
| @ViewBag, ViewData | pageConfig.data |
| DI 容器 | ServiceProvider |
| Program.cs | index.ts |
| View() | renderer.renderPage() |
| 静态文件输出 | public/*.html |
| 开发服务器 | Vite Dev Server |
| 代理配置 | vite.config.ts |

## 目录说明

- `public/` - 静态 HTML 输出目录（构建后）
- `src/assets/` - 源代码中的静态资源（CSS, JS, 图片等）
- `src/templates/` - Nunjucks 模板源文件
- `src/config/pages.ts` - 定义所有页面及其参数
- `vite.config.ts` - Vite 配置（开发服务器、代理等）
- `.env.development` - 开发环境变量
- `.env.production` - 生产环境变量
- `.env` - 本地环境变量（从 .env.example 复制）

## 常见问题

**Q: 开发服务器如何访问 assets？**

A: 开发服务器自动将 `/assets/*` 代理到 `src/assets/`，直接在浏览器中访问即可。

**Q: 如何配置不同的后端服务？**

A: 修改 `vite.config.ts` 中的 `server.proxy` 配置。

**Q: 开发模式和静态构建有什么区别？**

A:
- 开发模式：支持热更新，模板实时渲染，代理接口
- 静态构建：生成纯静态 HTML，适合部署到 CDN



1活动 2优惠