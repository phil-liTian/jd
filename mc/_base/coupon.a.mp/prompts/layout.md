只转换 Views/Shared/Layout.cshtml，请勿修改cshtml文件


#### 2. 目录映射规则
| Razor 源路径 | 目标路径 | 说明 |
|--------------|----------|------|
| `Views/Shared/_Layout.cshtml` | `src/base/layout.njk` | 共享布局模板

##### 有 Layout 的视图转换规则
- 转换为 `.njk` 文件，使用 Nunjucks 模板继承。
- 原视图中的 `@ViewBag.Title` 替换为 `{% block title %}{% endblock %}`。
- 原视图中的 `@RenderBody()` 替换为 `{% block content %}{% endblock %}`。
- 原视图中的 `@RenderSection("css", false)` 替换为 `{% block css %}{% endblock %}`。
- 原视图中的 `@RenderSection("scripts", false)` 替换为 `{% block scripts %}{% endblock %}`。
- 如果原视图指定了 `Layout = "~/Views/Shared/_Layout.cshtml"`，则在 `.njk` 文件顶部添加 `{% extends "src/base/layout.njk" %}`。
- 如果原视图指定了 `Layout = "~/Views/Shared/_ShopLayout.cshtml"`,则在 `.njk` 文件顶部添加 `{% extends "src/base/_shopLayout.njk" %}`。
- 如果原视图没有指定 `Layout = "~/Views/Shared/_ShopLayout.cshtml"`,则在 `.njk` 文件顶部添加 `{% extends "src/base/_shopLayout.njk" %}`。


##### 删除类语法（直接移除，不保留任何内容）
| 原始语法 | 操作 |
|----------|------|
| `@using Namespace;` | 删除整行 |
| `@version` / `ViewBag.version` | 删除（若单独成行则删除整行，若在标签内则移除该属性） |
| `@inherits`、`@model`、`@functions` 等 | 删除 |

### WebConfig变量（构建时注入）
| .NET 语法 | Nunjucks 语法 | 数据来源 | 验证方法 |
|-----------|--------------|---------|----------|
| `@(WebConfig.SiteDomain)` | `{{ SiteDomain }}` 

### CommonBLL变量（构建时注入） 
查找依赖变量 "@(CommonBLL.UploadBasePath)" 转成 `{{ UploadBasePath }}`
@(Mc.CardVoucher.MP.WebSite.Core.WebConfig.Site_JSBasePath2) 转换成 `{{Site_JSBasePath2}}`
@(Mc.CardVoucher.MP.WebSite.Core.WebConfig.SiteDomain_Res) 转换成 `{{SiteDomain_Res}}`
@(Mc.CardVoucher.MP.WebSite.Core.WebConfig.Site_JSBasePath) 转换成 `{{Site_JSBasePath}}`
@(Mc.CardVoucher.MP.WebSite.Core.WebConfig.SiteDomain_MpRes) 转换成 `{{SiteDomain_MpRes}}`

WebConfig之外的忽略，保持原样
- js css依赖位置不能随意动，完全和cshtml保持一致
ViewBag.xx 转为Tools.GetParam("xx")

# 场景
```Razor
mallID: @(ViewBag.mallID == null ? 0 : ViewBag.mallID),
转换后
```Html
mallID: Tools.GetParam("mallID"),
```

webconfig之前的忽略，之后的保留如下
```Razor
Mc.CardVoucher.MP.WebSite.Core.WebConfig.Site_MP_Tuan 
```
转换后
```Html
{{Site_MP_Tuan}}
```


## layout 全局
把prompts中的上面3个js 一键复制public/assets/scripts目录下，无需读取并一行行写入
<!-- 引入njk渲染脚本 -->
<script src="/assets/scripts/nunjucks.min.js"></script>

<!-- 引入分页脚本 -->
<script src="/assets/scripts/mc_Pager.js"></script>

<!-- 引入权限控制脚本 -->
<script src="/assets/scripts/permission.js"></script>
<!-- 获取权限 -->
initPermissionSystem()
放在Menu.pageinit();下方


### 创建.env文件
appsettings.product.json -> config/product.json
appsettings.Development.json -> .config/development.json
保留一级key-value，主要是域名类的k-v
不要合并任何k-v,保持原来的大小写
如果环境变量中还有其他变量，则这个环境变量去掉

