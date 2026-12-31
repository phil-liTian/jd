## 翻layout

### _Layout.cshtml 转换步骤（前后端分离）

#### 1. 文件位置
- **源文件**: `Mallcoo.Promotion/source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/Views/Shared/_Layout.cshtml`
- **目标文件**: `src/templates/layout.njk`

#### 2. 语法转换规则

**Razor → Nunjucks 基础语法替换：**
```csharp
// Razor
@ViewBag.Title
@RenderSection("css", false)
@RenderSection("scripts", false)
@RenderBody()
```

```nunjucks
// Nunjucks
{{ title }}
{% block css %}{% endblock %}
{% block scripts %}{% endblock %}
{% block content %}{% endblock %}
```

**变量替换规则：**
```csharp
// Razor C#变量
@WebConfig.SiteDomain_Res
@ViewBag.MallId
@version
@(staticJs)
```

```nunjucks
// Nunjucks 模板变量
{{ siteDomainRes }}
{{ mallID }}
{{ version }}
{{ staticJs }}
```

**C#代码块处理：**
```csharp
// Razor C#代码块
@{
    var staticJs = WebConfig.Site_JSBasePath + "cms/mp/plugins/";
    var mpStaticJs = WebConfig.Site_MpJSBasePath;
    Random rn = new Random();
    var version = rn.Next();
}
```

```nunjucks
// Nunjucks - 变量通过渲染时传入
// staticJs, mpStaticJs, version 等变量在渲染时通过context传入
```

#### 3. JavaScript变量转换
将C#变量转换为模板变量：
```javascript
// Razor
var Menu = {
    siteUrl: '@(WebConfig.SiteDomain)',
    mallID: @(ViewBag.MallId == null ? 0 : ViewBag.MallId),
    $SiteDomain_Res: '@(WebConfig.SiteDomain_Res)'
};

// Nunjucks
var Menu = {
    siteUrl: '{{ siteDomain }}',
    mallID: {{ mallID }},
    $SiteDomain_Res: '{{ siteDomainRes }}'
};
```

#### 4. 保留原有逻辑
- 保持完整的HTML结构和CSS/JS引用
- 保留原有的Menu对象结构和功能
- 保持原有的模态框和错误处理逻辑
- 保持原有的响应式设计和样式引用

#### 5. 静态资源变量处理
原Razor中的静态资源路径变量需要在模板顶部添加注释说明：
```nunjucks
{# 静态资源路径变量，通过环境变量处理 #}
{# staticJs = VITE_Site_JSBasePath + "cms/mp/plugins/" #}
{# mpStaticJs = VITE_Site_MpJSBasePath #}
{# version = Date.now() #}
```

这些变量通过nunjucks-dev-plugin在渲染时从环境变量获取：
```javascript
staticJs: process.env.VITE_Site_JSBasePath + "cms/mp/plugins/",
mpStaticJs: process.env.VITE_Site_MpJSBasePath,
version: Date.now(),
```


#### 6. 注意事项
- 使用Nunjucks的block语法替代Razor的section
- 三元运算符需要转换为完整的if-else语法
- 变量通过渲染时的context传入，保持与原ViewBag数据结构一致
- 保持原有的文件路径和静态资源引用方式
- 静态资源变量通过环境变量配置，保持与原逻辑一致

#### 7. 新增JavaScript文件引用处理
在layout模板中新增的三个JavaScript文件引用，使用固定的基地址路径：
```nunjucks
{# 新增的三个JavaScript文件引用 #}
<script src="/a/vip/assets/js/formatImg.js" type="text/javascript"></script>
<script src="/a/vip/assets/js/permissions.js" type="text/javascript"></script>
<script src="/a/vip/assets/js/nunjucks.min.js" type="text/javascript"></script>
```

注意：
- 这三个文件是新添加到模板中的JavaScript引用
- 使用固定的 `/a/vip/` 基地址前缀，根据vite配置自动处理
- 保持.ts扩展名，TypeScript文件在构建过程中会被处理
- 静态资源路径遵循项目结构规范

#### 8. data-href链接处理规则
在layout模板中新增data-href链接点击事件处理，用于处理路由跳转：
```nunjucks
<script type="text/javascript">
    // 处理data-href链接点击事件
    function handleDataHrefClick(e) {
        e.preventDefault();
        const baseUrl = $(this).data('href');
            
        let trackUrl;
        if (baseUrl.includes('?') && !baseUrl.includes('.html')) {
            // 如果有问号，在最后一个/和?之间插入.html
            trackUrl = baseUrl.replace(/(\/)([^\/\?]+)(\?)/, '$1$2.html$3');
        } else {
            // 如果没有问号，直接在最后加.html
            trackUrl = baseUrl + '.html';
        }

        location.href = trackUrl;
    }

    // 绑定data-href点击事件
    $(document).on('click', 'a[data-href]', handleDataHrefClick);
</script>
```

注意：
- 这段代码用于处理带有data-href属性的链接点击事件
- 自动为URL添加.html后缀以适配前后端分离路由
- 在layout.njk的脚本区域中添加
