# CLAUDE.md

## 项目概述

**CardVoucher（卡券管理系统）** — 猫酷（Mallcoo）项目管理平台的卡券模块，正在从 .NET Razor MVC 前后端耦合架构迁移为**前端独立**的 Nunjucks 模板项目。

- **后端**：`Mc.CardVoucher.MP.WebSite/`，.NET 6 ASP.NET Core MVC 应用
- **前端**：项目根目录下的 Vite + Nunjucks 模板工程（`src/`、`public/`、`vite.config.js`）
- **迁移目标**：将 `Views/**/*.cshtml` 转换为 `src/**/*.njk`，实现前端独立运行

## 项目结构

```
cardvoucher/
├── Mc.CardVoucher.MP.WebSite/     # .NET 6 后端（原始项目，参考用）
│   ├── Controllers/               # MVC 控制器
│   ├── Areas/API/Controllers/     # API 接口控制器
│   ├── Areas/CVRuleTemp/          # 券规则模板区域
│   ├── Views/                     # Razor 视图（转换源）
│   ├── Core/                      # 核心工具类（WebConfig、Pager、权限等）
│   ├── wwwroot/                   # 原始静态资源
│   └── Program.cs                 # 应用入口
├── src/                           # Nunjucks 模板（转换目标）
│   ├── base/layout.njk            # 全局布局模板
│   ├── CardVoucher/               # 卡券模块页面
│   ├── Channel/                   # 渠道模块
│   ├── GroupBelong/               # 分组归属
│   ├── MPPutInCoupon/             # 投放优惠券
│   └── ...                        # 其他业务模块
├── public/                        # 静态资源（CSS/JS/图片/插件）
│   └── assets/
│       ├── css/                   # 样式文件
│       ├── scripts/               # 业务JS + nunjucks运行时 + 分页 + 权限
│       ├── plugins/               # jQuery、bootstrap-select 等插件
│       ├── img/                   # 图片资源
│       └── fonts/                 # 字体文件
├── config/                        # 环境配置 JSON（development/product）
├── prompts/                       # Razor→Nunjucks 转换规则文档
├── .env.development               # 开发环境变量（VITE_ 前缀）
├── .env.production                # 生产环境变量
├── vite.config.js                 # Vite 构建配置（核心）
├── package.json                   # 前端依赖
├── clean_cshtml.py                # cshtml 清理脚本
└── task.md                        # 页面转换任务追踪
```

## 技术栈

| 层面 | 技术 |
|------|------|
| 模板引擎 | Nunjucks（.njk 文件） |
| 构建工具 | Vite 5 + 自定义插件（Gulp/Nunjucks 编译） |
| 后端参考 | .NET 6 / ASP.NET Core MVC |
| 前端库 | jQuery 1.10/1.12/2.2、Bootstrap 3、Select2、DatePicker |
| 运行时渲染 | nunjucks.min.js（浏览器端动态模板渲染） |
| 分页 | mc_Pager.js（自定义分页组件） |
| 权限 | permission.js（权限检查与 DOM 控制） |

## 常用命令

```bash
# 开发服务器（端口 3000，含 Nunjucks 编译 + 热重载 + API 代理）
npm run dev

# 生产构建（编译 njk → html 到 dist/）
npm run build

# 清理 cshtml 冗余代码
python3 clean_cshtml.py <文件或目录> --apply
```

## Vite 构建体系（核心）

`vite.config.js` 包含三个自定义插件：

1. **nunjucksCompilePlugin**（开发模式）：监听 `src/**/*.njk` 变化，实时编译为 `dist/**/*.html`，触发浏览器热重载
2. **nunjucksBuildPlugin**（构建模式）：将所有 njk 编译为 html，生产环境自动替换 `/assets/` 路径为 `${SitePath}/assets/`
3. **apiProxyPlugin**（开发模式）：
   - 静态文件从 `dist/` 目录提供
   - 无扩展名 URL 自动查找 `.html` 文件
   - `/api/` 请求代理到 `https://mp-midend-t.mallcoo.net`

## 环境变量

通过 `.env.development` / `.env.production` 配置，所有变量以 `VITE_` 前缀定义。模板中去掉前缀后直接使用：

- `VITE_SiteDomain` → 模板中 `{{ SiteDomain }}`
- `VITE_SitePath` → `/a/coupon`（站点路径前缀）
- `VITE_Site_MP` → MP 管理平台地址
- `VITE_Service_Coupon2` → 券服务接口地址
- 其他 40+ 域名配置项用于各子系统

## Razor → Nunjucks 转换规则（重要）

### 文件映射
- `Views/Shared/_Layout.cshtml` → `src/base/layout.njk`
- `Views/<Module>/<Page>.cshtml` → `src/<Module>/<Page>.njk`
- `.cshtml` → `.njk`

### 核心转换原则
1. **不修改原始 cshtml 文件**
2. **JS/CSS 依赖位置与 cshtml 完全一致**
3. **Mock 数据直接写在 njk 文件中，不创建新 JS 文件**
4. **动态变量使用"动态 njk script 渲染模式"**（`<script type="text/template">` + `{% raw %}{% endraw %}` + `nunjucks.renderString`）

### 布局区块顺序（严格）
```njk
{% extends "base/layout.njk" %}
{% block title %}页面标题{% endblock %}
{% block css %}...{% endblock %}
{% block content %}...{% endblock %}
{% block scripts %}...{% endblock %}
```

### 语法转换
| Razor | Nunjucks |
|-------|----------|
| `@(WebConfig.SiteDomain)` | `{{ SiteDomain }}` |
| `@(ViewBag.xxx)` | `Tools.GetParam("xxx")` |
| `@if (condition) { }` | `{% if condition %} {% endif %}` |
| `@foreach (var item in list) { }` | `{% for item in list %} {% endfor %}` |
| `@section css { }` | `{% block css %} {% endblock %}` |
| `@section scripts { }` | `{% block scripts %} {% endblock %}` |
| `@RenderBody()` | `{% block content %}{% endblock %}` |

### 删除类语法
直接移除：`@using`、`@model`、`@inherits`、`@functions`、`@* 注释 *@`、`@version`

## 业务模块

| 模块 | 目录 | 说明 |
|------|------|------|
| CardVoucher | `src/CardVoucher/` | 卡券管理（编辑/列表/投放/核销/明细） |
| Channel | `src/Channel/` | 使用渠道管理 |
| GroupBelong | `src/GroupBelong/` | 分组归属管理 |
| GroupRule | `src/GroupRule/` | 分组规则 |
| GroupPICM | `src/GroupPICM/` | 分组投放渠道 |
| MPPutInCoupon | `src/MPPutInCoupon/` | MP 投放优惠券 |
| MPSendCoupon | `src/MPSendCoupon/` | MP 发送优惠券 |
| MPVerification | `src/MPVerification/` | MP 核销 |
| Cancellation | `src/Cancellation/` | 作废管理 |
| Export | `src/Export/` | 导出管理 |
| CouponDonation | `src/CouponDonation/` | 优惠券赠送 |
| Module | `src/Module/` | 项目/商铺展示模块 |
| Config | `src/Config/` | 商铺配置 |
| Manual | `src/Manual/` | 手动操作（券作废） |
| Home |`src/Home/` | 错误页 |

## 注意事项

- 所有页面转换任务已在 `task.md` 中跟踪，当前全部标记完成
- 转换规则详见 `prompts/` 目录：`base.md`（核心规则）、`syntax-examples.md`（语法对照）、`layout.md`（布局规则）
- `.gitignore` 排除了 `node_modules/`、`dist/`、`.joycode/`、`Mc.CardVoucher.MP.WebSite/`（后端代码）
- 后端 .NET 项目引用了 `Mc.CardVoucher.MP.Service` 项目（不在本仓库中）
- 权限系统通过 `permission.js` + `initPermissionSystem()` 初始化，在 `Menu.pageinit()` 之后调用