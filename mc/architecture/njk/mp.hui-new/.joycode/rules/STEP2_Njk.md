# Razor to Nunjucks 转换规范


## 一、项目背景

本项目为前端分离项目，将 `.NET Razor (.cshtml)` 模板转换为 `Nunjucks (.njk)` 模板。

**核心原则：**
- 产出 `.njk` 文件，构建生成静态 HTML
- 页面动态数据通过运行时注入（非构建时注入）
- 仅 WebConfig 变量从构建配置文件注入
- 保证js、css资源的加载顺序、完整性
- cshtml中包含 Layout = null; 禁止转 njk
- 禁止生成test测试html

---

## 二、目录映射规则

| Razor 目录 | Nunjucks 目录 | 说明 |
|-----------|--------------|------|
| `Views/Shared/_Layout.cshtml` | `src/base/layout.njk` | 共享布局模板 |
| `Views/Order/xxx.cshtml` | `src/Order/xxx.njk` | 业务模块视图 |
| `Views/Shared/xxx.cshtml` | `src/base/xxx.njk` | 共享组件 |

**规则：**
1. 移除 `Views/` 前缀
2. 文件扩展名：`.cshtml` → `.njk`
3. 共享模板：`Views/Shared/` → `src/base/`

---

## 三、语法转换规则



## layout 全局
<!-- 引入分页脚本 -->
<script src="/assets/scripts/mc_Pager.js"></script>

<!-- 引入权限控制脚本 -->
<script src="/assets/scripts/permission.js"></script>
<!-- 获取权限 -->
initPermissionSystem()
放在Menu.init();下方



### 3.1 删除类规则

| 原始语法 | 操作 | 说明 |
|---------|------|------|
| `@using Namespace;` | **删除** | 无需转换 |
| `@* 注释 *@` | **删除** | Razor 注释不保留 |
| `@version` | **删除** | 由构建时注入 |
| `ViewBag.version` | **删除** | 版本号由构建生成 |

### 3.2 WebConfig 变量（构建时注入）

| .NET 语法 | Nunjucks 语法 | 数据来源 |
|-----------|--------------|---------|
| `@(WebConfig.SiteDomain)` | `{{ SiteDomain }}` | config.json |
| `@(WebConfig.SiteDomain_Res)` | `{{ SiteDomain_Res }}` | config.json |
| `@(WebConfig.SiteDomain_MP)` | `{{ SiteDomain_MP }}` | config.json |
| `@(WebConfig.SiteDomain_MPAuth)` | `{{ SiteDomain_MPAuth }}` | config.json |
| `@(WebConfig.Site_Upload)` | `{{ Site_Upload }}` | config.json |

**注意：**
- 找不到对应变量时，分析 `WebConfig.cs` 是否有映射
- `CommonBLL` 变量视为 WebConfig 处理

### 3.3 ViewBag 变量（运行时注入）

| .NET 语法 | Nunjucks 语法 | 说明 |
|-----------|--------------|------|
| `@(ViewBag.Title)` | `{% block title %}{% endblock %}` | 页面标题块 |
| `@(ViewBag.Xxx)` | `{{ Xxx }}` | 单个字段，优先从 URL query 获取 |
| `@(ViewBag.mallID == null ? 0 : ViewBag.mallID)` | `{{ mallID }}` | 三元表达式简化，默认值由后端控制 |

### 3.4 Razor 结构转换

| Razor 语法 | Nunjucks 语法 |
|-----------|--------------|
| `@{ ... }` 代码块 | 内容移至 `<script>` 中，WebConfig 用 `{{ }}` 注入 |
| `@RenderBody()` | `{% block content %}{% endblock %}` |
| `@RenderSection("css", false)` | `{% block css %}{% endblock %}` |
| `@RenderSection("scripts", false)` | `{% block scripts %}{% endblock %}` |

### 3.5 HTML 处理规则

| 场景 | 规则 |
|------|------|
| 纯 HTML | 直接复制，无需转换 |
| HTML 中的 `@变量` | 使用 JS 模板字符串或变量定义，必要时 mock |
| Hidden Input 的 `value="@Xxx"` | 移除 value，用 JS 赋值 |
| 链接中的 `href="?id=@Xxx"` | 使用 `data-href` + JS 运行时替换 |

---

## 四、特殊场景处理

### 场景1：Hidden Input 的动态值

**Razor:**
```razor
<input id="mallID" name="MallID" type="hidden" value="@ViewBag.MallID" />
```

**Nunjucks:**
```njk
<input id="mallID" name="MallID" type="hidden" />

<script>
function initPageParams() {
    $('#mallID').val(getUrlParam('mallID'));
}
</script>
```

### 场景2：链接中的 URL 参数

**Razor:**
```razor
<a href="/Order/OrderList?MallId=@ViewBag.MallID">订单列表</a>
```

**Nunjucks:**
```njk
<a data-href="/Order/OrderList?MallId=0">订单列表</a>

<script>
function initPageParams() {
    var mallId = getUrlParam('mallID');
    $('a[data-href]').each(function() {
        var href = $(this).attr('data-href');
        if (href && href.indexOf('MallId=') !== -1) {
            $(this).attr('data-href', href.replace(/MallId=\d+/, 'MallId=' + mallId));
        }
    });
}
</script>
```

### 场景3：@{} 代码块中的对象处理

**Razor:**
```razor
@{
    Layout = "~/Views/Shared/_LayoutMapMP.cshtml";
    ViewBag.Title = "街区地图配置";
    var user = ViewBag.user as CMSUserSModel;
    var isSuperAdmin = CheckLoginUtil.IsSupperAdmin(user.ID);
    var mall = ViewBag.Mall == null ? new MallInfoModel() : ViewBag.Mall as MallInfoModel;
}
```

**处理规则：**
- `Layout` → `{% extends "base/layout.njk" %}`
- `ViewBag.Title` → `{% block title %}街区地图配置{% endblock %}`
- `new 对象()` → 删除，JS 无需实现，仅需 mock 数据
- 方法调用（如 `CheckLoginUtil`）→ 放入 JS 中，相关数据 mock

### 场景4：Layout 中 Menu 对象转换

**Razor:**
```razor
var Menu = {
    siteUrl: '@(WebConfig.SiteDomain)',
    siteUrl_Menu: '@(WebConfig.SiteDomain_MPAuth)',
    currentPagesUrl: '@(ViewBag.currentPagesUrl)',
    mallID: @(ViewBag.mallID == null ? 0 : ViewBag.mallID),
    shopID: @(ViewBag.shopID == null ? 0 : ViewBag.shopID),
    APPID: function() {
        var appid = @ViewBag.appID;
        return appid;
    },
    groupID: function() {
        var groupid = @ViewBag.GroupID;
        return groupid;
    }
};
```

**Nunjucks:**
```njk
var Menu = {
    // WebConfig 变量：构建时注入
    siteUrl: '{{ SiteDomain }}',
    siteUrl_CardVoucherMP: '{{ SiteDomain_Coupon_MP }}',
    
    // ViewBag 变量：运行时从 URL 获取
    currentPagesUrl: window.location.pathname.replace(/^\//, '').replace(/\.html$/, ''),
    mallID: getUrlParam('mallID'),
    shopID: getUrlParam('shopID'),
    
    APPID: function() {
        var mallId = getUrlParam('mallID');
        return mallId > 0 ? 5 : 4;
    },
    groupID: function() {
        return getUrlParam('groupID');
    }
};

// 全局变量
var PayCenter_MP = '{{ PayCenter_MP }}';
var PayCenter_MP_GroupId = '{{ PayCenter_MP_GroupId }}';
```

**转换规则：**
- WebConfig 变量 → `{{ 变量名 }}` 构建时注入
- ViewBag 变量 → `PageParams.GetXxx()` 运行时从 URL 获取
- ID 类变量（mallID、shopID）→ 使用 `PageParams.GetXxx()` 方法
- 业务逻辑变量（APPID）→ 封装到 PageParams 方法中

### 场景5：客户端模板引擎

**规则：** 保留 doT、EJS 等客户端模板，使用 `{% raw %}` 包裹防止 Nunjucks 解析

```njk
{% raw %}
<script id="tmpl-list" type="text/x-dot-template">
    {{~it.data :item:index}}
    <li>{{=item.name}}</li>
    {{~}}
</script>
{% endraw %}
```

---

## 五、URL参数获取工具函数

**用途：** 运行时从 URL 获取页面参数，替代 ViewBag 服务端注入

```javascript
// URL参数获取工具函数（替代Tools.GetParam）
function getUrlParam(name) {
    var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
    var r = window.location.search.substr(1).match(reg);
    if (r != null) return unescape(r[2]);
    return null;
}
```

**使用场景映射：**

| 原始 ViewBag | 新的调用方式 | 说明 |
|-------------|---------------|------|
| `ViewBag.mallID` | `getUrlParam('mallID')` | 从 URL 获取 mallID |
| `ViewBag.shopID` | `getUrlParam('shopID')` | 从 URL 获取 shopID |
| `ViewBag.GroupID` | `getUrlParam('groupID')` | 从 URL 获取 groupID |
| `ViewBag.appID` | `getUrlParam('appID')` | 从 URL 获取 appID |
| `ViewBag.currentPagesUrl` | `window.location.pathname` | 从 pathname 获取 |

---

## 七、禁止操作

| 禁止项 | 说明 |
|-------|------|
| 修改 `public/` 中的 js、css | 如需修改，记录到 `todo.md` 人工介入 |
| 在 HTML 中使用 njk 控制语法 | 一律走 JS 逻辑 |
| 构建时注入非 WebConfig 数据 | 其他数据运行时注入或 mock |
| 遗漏任何 Razor 语法 | 必须完整转换 |

---

## 八、输出要求

### 8.1 每个页面输出内容

1. **`.njk` 文件** - 转换后的模板文件
<!-- 2. **`.md` 文档** - 同名文档，记录：
   - 变量来源清单（WebConfig/ViewBag）
   - 转换检查清单
   - Mock 数据（如有，不超过 3 条） -->

### 8.2 页面模板示例

```njk
{% extends "base/layout.njk" %}

{% block title %}订单列表{% endblock %}

{% block css %}
<style>
    .portlet { margin-bottom: 20px; }
</style>
{% endblock %}

{% block content %}
<div class="portlet">
    <input id="mallID" name="MallID" type="hidden" />
    <input id="activityId" type="hidden" />
    <div class="portlet-body">
        <table class="table">
            <tbody id="orderListBody"></tbody>
        </table>
    </div>
</div>
{% endblock %}

{% block scripts %}
<script>
function initPageParams() {
    $('#mallID').val(PageParams.GetMallId());
}
</script>
{% endblock %}
```

---

## 九、转换检查清单

- [ ] `@using` 已删除
- [ ] `@* 注释 *@` 已删除
- [ ] `@version` / `ViewBag.version` 已删除
- [ ] WebConfig 变量转换为 `{{ 变量名 }}`
- [ ] ViewBag 变量转换为 `{{ 变量名 }}` 或 `{% block %}`
- [ ] `@RenderBody()` 转换为 `{% block content %}`
- [ ] `@RenderSection()` 转换为 `{% block %}`
- [ ] `@{}` 代码块内容移至 JS 中
- [ ] Hidden Input 的 value 已移除，改用 JS 赋值
- [ ] 链接参数使用 `data-href` + JS 处理
- [ ] 客户端模板（doT/EJS）已用 `{% raw %}` 包裹
- [ ] 未修改 `public/` 中的 js、css
- [ ] 已创建对应的 `.md` 文档
- [ ] `{% block %}` 包裹正确
- [ ] 保证js、css资源的加载顺序、完整性
