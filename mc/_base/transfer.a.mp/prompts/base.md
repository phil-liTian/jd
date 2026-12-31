# .NET Razor (.cshtml) 转 Nunjucks (.njk) 转换规则

## 项目概述
本项目为前端分离项目，将 `.NET Razor (.cshtml)` 模板转换为 `Nunjucks (.njk)` 模板。

### 核心原则（必须遵守）
- **不要修改任何 C# cshtml 代码**
- **不要生成任何 test.html 测试文件**
- **js/css 依赖位置不能随意动，完全和 cshtml 保持一致**
- 布局处理 RenderBody、scripts、css
- 遇到动态变量时采用动态njk script模式渲染
- **mock数据直接生成在njk文件中，不要创建新的js文件**
- 详细的语法转换请参考 [syntax-examples.md](./syntax-examples.md)

---

## 1. 目录与文件映射规则

### 1.1 文件路径映射

| Razor 目录 | Nunjucks 目录 | 说明 |
|-----------|--------------|------|
| `Views/Shared/_Layout.cshtml` | `src/base/layout.njk` | 共享布局模板 |
| `Views/Order/xxx.cshtml` | `src/Order/xxx.njk` | 业务模块视图 |
| `Views/Shared/xxx.cshtml` | `src/base/xxx.njk` | 共享组件 |

### 1.2 映射规则
- 移除 `Views/` 前缀
- 文件扩展名：`.cshtml` → `.njk`
- 共享模板：`Views/Shared/` → `src/base/`
---

## 2. 删除类规则

以下语法直接删除，不留痕迹：

| 原始语法 | 操作 | 检验标准 |
|---------|------|----------|
| `@using Namespace;` | **删除** | 转换后不含 @using |
| `@* 注释 *@` | **删除** | 无 Razor 注释语法 |
| `@model`、`@inherits`、`@functions`、`@implements` | **删除** | - |
| `@ViewBag.Title` | **删除** | 可用 `{% block title %}` 替代 |
| `@version` / `ViewBag.version` | **删除** | - |

---

## 3. 布局与区块注入规则（重点）

### 3.1 布局继承

**转换前（Razor）：**
```razor
@{
    Layout = "~/Views/Shared/_Layout.cshtml";
}
```

**转换后（Nunjucks）：**
```njk
{% extends "base/layout.njk" %}
```

**位置规则：**
- 必须在文件**第一行**
- 之前不能有任何内容（包括注释、空行）

---

### 3.2 标题区块（title）

**转换前（Razor）：**
```razor
@{
    ViewBag.Title = "页面标题";
}
```

**转换后（Nunjucks）：**
```njk
{% block title %}页面标题{% endblock %}
```

**位置规则：**
- 紧跟在 `{% extends %}` 之后
- 不需要缩进

---

### 3.3 CSS 区块注入

**转换前（Razor）：**
```razor
@section css
{
    <link href="@(WebConfig.AssetsHost)public/cms/mp/css/custom.css" rel="stylesheet" type="text/css" />
    <style>
        .custom-class {
            background: #fff;
        }
    </style>
}
```

**转换后（Nunjucks）：**
```njk
{% block css %}
    <link href="{{ AssetsHost }}public/cms/mp/css/custom.css" rel="stylesheet" type="text/css" />
    <style>
        .custom-class {
            background: #fff;
        }
    </style>
{% endblock %}
```

**位置规则：**
- 紧跟在 `{% block title %}` 之后
- 保持原有 css 链接的顺序和位置不变
- WebConfig 变量转换为 `{{ 变量名 }}`

---

### 3.4 内容区块（content）

**转换前（Razor）：**
```razor
@{
    Layout = "~/Views/Shared/_Layout.cshtml";
}

<div class="row">
    <div class="col-md-12">
        页面内容
    </div>
</div>
```

**转换后（Nunjucks）：**
```njk
{% extends "base/layout.njk" %}
{% block title %}页面标题{% endblock %}
{% block css %}{% endblock %}

{% block content %}
<div class="row">
    <div class="col-md-12">
        页面内容
    </div>
</div>
{% endblock %}
```

**位置规则：**
- 在 CSS 区块之后，Scripts 区块之前
- 包含页面的主要内容

---

### 3.5 Scripts 区块注入

**转换前（Razor）：**
```razor
@section scripts
{
    <script src="@(WebConfig.SiteDomain_MP_Res)mp/js/page.js"></script>
    <script type="text/javascript">
        Window.appInit = function () {
            // 初始化逻辑
        };
    </script>
}
```

**转换后（Nunjucks）：**
```njk
{% block scripts %}
    <script src="{{ SiteDomain_MP_Res }}mp/js/page.js"></script>
    <script type="text/javascript">
        Window.appInit = function () {
            // 初始化逻辑
        };
        
        // 动态渲染脚本（如果需要）
        (function() {
            var container = document.getElementById('xxx-container');
            var template = document.getElementById('xxx-template').innerHTML;
            var data = {
                // 运行时动态数据
            };
            container.innerHTML = nunjucks.renderString(template, data);
        })();
    </script>
{% endblock %}
```

**位置规则：**
- 文件最后部分
- 保持原有 script 的顺序和位置不变
- 动态渲染脚本放在 `{% block scripts %}` 内部

---

### 3.6 完整布局结构示例

**转换前（完整 Razor）：**
```razor
@using Mc.Invite.Entity.Invite;
@model InvitingActivity
@{
    Layout = "~/Views/Shared/_Layout.cshtml";
    ViewBag.Title = "页面标题";
    var HasPermission = CheckLoginUtil.IsHasPermission(PermissionList.Add);
}

@section css
{
    <link href="@(WebConfig.AssetsHost)css/custom.css" rel="stylesheet" />
}

<div class="row">
    <div class="col-md-12">
        页面内容
    </div>
</div>

@section scripts
{
    <script src="~/assets/scripts/page.js"></script>
    <script type="text/javascript">
        Window.appInit = function () {
            Edit.init();
        };
    </script>
}
```

**转换后（完整 Nunjucks）：**
```njk
{% extends "base/layout.njk" %}
{% block title %}页面标题{% endblock %}

{% block css %}
    <link href="{{ AssetsHost }}css/custom.css" rel="stylesheet" />
{% endblock %}

{% block content %}
<div class="row">
    <div class="col-md-12">
        页面内容
    </div>
</div>
{% endblock %}

{% block scripts %}
    <script src="/assets/scripts/page.js"></script>
    <script type="text/javascript">
        // Mock 数据（直接在 njk 文件中生成）
        const mockData = {
            ID: '001',
            Name: '测试活动',
            HasPermission: true
        };
        
        Window.appInit = function () {
            // 初始化逻辑
            Edit.init();
        };
    </script>
{% endblock %}
```

**结构顺序（严格遵守）：**
1. `{% extends %}` - 第一行
2. `{% block title %}` - 第二行
3. `{% block css %}` - 第三部分
4. `{% block content %}` - 第四部分（页面主体）
5. `{% block scripts %}` - 最后部分

---

## 4. @{} 代码块变量转换

### 4.1 转换规则

**原则：** 将 `@{ ... }` 代码块中定义的所有变量（包括从 ViewBag 提取的变量、条件判断变量等）全部迁移到 JavaScript Mock 数据层，在模板中不再保留任何 C# 代码块。

### 4.2 转换示例

**原始 Razor 示例：**
```razor
@{
    Layout = "~/Views/Shared/_LayoutMapMP.cshtml";
    ViewBag.Title = "楼层配置";

    List<MallFloorPlan> mallFloorPlanList = ViewBag.MalFloorPlanList as List<MallFloorPlan>;
    var mall = ViewBag.Mall == null ? new MallInfoModel() : ViewBag.Mall as MallInfoModel;
    var HasPMS_DeleteFloorPlan = CheckLoginUtil.IsHasPermission(string.Join(",", MPPermissionList.DeleteFloorPlan));

    bool IsUseBlockMap = false;
    bool IsUseFengMap = ViewBag.IsUseFengMap;
    bool IsBaseNavigate2 = ViewBag.IsBaseNavigate2 ?? false;
}
```

**转换后（在 {% block scripts %} 中生成 Mock 数据）：**
```njk
{% extends "base/layout.njk" %}
{% block title %}楼层配置{% endblock %}
{% block css %}{% endblock %}

{% block content %}
<div class="portlet-title">
    <div class="caption">
        <i class="icon-reorder"></i>楼层配置
    </div>
</div>

<input type="hidden" id="MallID" value="{{ mall.MallID }}" />

{% if not IsUseBlockMap %}
    <th>楼层平面图</th>
{% endif %}
{% endblock %}

{% block scripts %}
    <script type="text/javascript">
        // Mock 数据（直接在 njk 文件中生成，不要创建新的 js 文件）
        const mockData = {
            // 从 ViewBag 提取的变量
            mall: {
                MallID: 'M001',
                FloorList: [
                    { ID: 0, Name: 'F1', Tag: '购物', IsHavePark: false, IsHaveShop: true, IsEntrance: false }
                ]
            },
            
            // 布尔变量
            IsUseBlockMap: false,
            IsUseFengMap: true,
            IsBaseNavigate2: true,
            
            // 列表数据
            mallFloorPlanList: [
                { FloorID: 0, ID: 'FP001' }
            ]
        };
        
        // 将 mock 数据挂载到全局（如果需要）
        window.mockData = mockData;
        
        Window.appInit = function () {
            // 初始化逻辑
        };
    </script>
{% endblock %}
```

### 4.3 注意事项
- `Layout` 语句转换为 `{% extends "base/layout.njk" %}`
- `ViewBag.Title` 转换为 `{% block title %}楼层配置{% endblock %}`
- 所有变量都从 JS Mock 数据对象中读取，不在模板中定义
- 复杂的数据结构（如 List、对象）在 JS 中模拟，模板直接访问
- **Mock 数据必须直接生成在 njk 文件的 `{% block scripts %}` 中，不要创建新的 js 文件**

---

## 5. 动态njk script渲染模式（重点）

### 5.1 使用场景

**必须使用动态njk script模式的场景：**

1. **URL 需要运行时动态拼接参数**
   - 例如：`/InviteActivity/Add?mallID={{ Menu.mallID }}&groupID={{ Menu.groupID() }}`
   - mallID、groupID 等需要从 Menu 对象获取

2. **onclick 事件中包含动态变量**
   - 例如：`onclick="editFloorPlan('@floorID','@floorPlanID')"`
   - 变量值需要运行时获取

3. **WebConfig.UserHostAddress + ViewBag 拼接**
   - 例如：`@(WebConfig.UserHostAddress)/a/custom/@MallID/invite/index`
   - 需要运行时动态拼接

4. **权限控制显示/隐藏**
   - 例如：`style="display:@(HasPermission?"":"none")"`
   - 需要根据权限动态控制

### 5.2 标准转换模式

**模式结构：**
```njk
<!-- 1. 为需要动态渲染的区域添加容器 id -->
<div class="row" id="xxx-container">
    <!-- 2. 将需要动态渲染的内容用 script type="text/template" 包裹 -->
    <script type="text/template" id="xxx-template">
        {% raw %}
        <!-- 3. 保留原有的 njk 语法 -->
        <div class="col-md-12">
            <a href="{{ dynamicUrl }}" class="btn">新增</a>
        </div>
        {% endraw %}
    </script>
</div>

<!-- 4. 在 {% block scripts %} 中添加动态渲染脚本 -->
{% block scripts %}
    <script type="text/javascript">
        (function() {
            var container = document.getElementById('xxx-container');
            var template = document.getElementById('xxx-template').innerHTML;
            var data = {
                // 5. 提供运行时动态数据
                dynamicUrl: '/InviteActivity/Add?mallID=' + Menu.mallID + '&groupID=' + Menu.groupID()
            };
            container.innerHTML = nunjucks.renderString(template, data);
        })();
    </script>
{% endblock %}
```

### 5.3 具体转换示例

#### 示例 1：动态 URL 按钮

**原始 Razor：**
```razor
<div class="actions">
    <a href="/InviteActivity/Add?mallID=@(ViewBag.MallID)&groupID=@(ViewBag.GroupID)" class="btn green">
        <i class="icon-plus"></i>新增
    </a>
</div>
```

**转换后（动态njk script模式）：**
```njk
<div class="actions" id="add-button-container">
    <script type="text/template" id="add-button-template">
        {% raw %}
        <a href="{{ addInviteUrl }}" class="btn green">
            <i class="icon-plus"></i>新增
        </a>
        {% endraw %}
    </script>
</div>

{% block scripts %}
    <script type="text/javascript">
        (function() {
            var container = document.getElementById('add-button-container');
            var template = document.getElementById('add-button-template').innerHTML;
            var data = {
                addInviteUrl: '/InviteActivity/Add?mallID=' + Menu.mallID + '&groupID=' + Menu.groupID()
            };
            container.innerHTML = nunjucks.renderString(template, data);
        })();
    </script>
{% endblock %}
```

#### 示例 2：链接地址动态拼接

**原始 Razor：**
```razor
<div class="form-group">
    <input id="txtLinkUrl" readonly class="form-control" 
           value="@(WebConfig.UserHostAddress)/a/custom/@(ViewBag.MallID)/invite/index" />
</div>
```

**转换后（动态njk script模式）：**
```njk
<div class="form-group" id="link-container">
    <script type="text/template" id="link-template">
        {% raw %}
        <input id="txtLinkUrl" readonly class="form-control" 
               value="{{ inviteLink }}" />
        {% endraw %}
    </script>
</div>

{% block scripts %}
    <script type="text/javascript">
        (function() {
            var container = document.getElementById('link-container');
            var template = document.getElementById('link-template').innerHTML;
            var data = {
                inviteLink: Menu.siteUrl + '/a/custom/' + Menu.mallID + '/invite/index'
            };
            container.innerHTML = nunjucks.renderString(template, data);
        })();
    </script>
{% endblock %}
```

#### 示例 3：权限控制显示

**原始 Razor：**
```razor
<div class="form-group">
    <button style="display:@(HasPermission?"":"none")">操作</button>
</div>
```

**转换后（使用权限检查函数）：**
```njk
<div class="form-group">
    <button id="btn-operation">操作</button>
</div>

{% block scripts %}
    <script type="text/javascript">
        checkPermission(['PermissionName'], document.getElementById('btn-operation'));
    </script>
{% endblock %}
```

### 5.4 注意事项

1. **必须使用 `{% raw %}` 和 `{% endraw %}`**
   - 防止 template 标签内的 njk 语法被提前渲染

2. **容器 id 命名规范**
   - 格式：`{功能名}-container`
   - 例如：`add-button-container`、`link-container`

3. **模板 id 命名规范**
   - 格式：`{功能名}-template`
   - 例如：`add-button-template`、`link-template`

4. **保持原有的 DOM 结构和属性**
   - 不要随意新增、删除或修改容器上的其他属性
   - 只添加必要的 id 属性

5. **性能考虑**
   - 只对需要动态数据的区域使用此模式
   - 静态内容保持原样，不要包裹

6. **依赖确保**
   - 确保 `nunjucks.min.js` 已在 `layout.njk` 中引入
   - 动态渲染脚本在 DOM 加载后执行

---

## 6. 权限检查转换

### 6.1 转换规则

遇到 `CheckLoginUtil.IsHasPermission()` 或类似权限检查方法，使用 `prompts/permission.js` 中提供的 `checkPermission()` 方法。

**注意：** `layout.njk` 中已经引入了 `permission.js`，无需再次引入。

### 6.2 转换示例

**原始 Razor 示例：**
```razor
@{
    var HasPMS_DeleteFloorPlan = CheckLoginUtil.IsHasPermission(string.Join(",", MPPermissionList.DeleteFloorPlan));
}

<div class="form-group">
    @if (HasPMS_DeleteFloorPlan)
    {
        <label class="col-md-3 control-label">删除原有地图</label>
        <div class="col-md-9">
            <div class="checkbox-list">
                <label class="checkbox-inline" style="color:red">
                    <input type="checkbox" class="form-control" id="IsDeleteFloorPlan">
                    警告！勾选此项原有地图会被删除
                </label>
            </div>
        </div>
    }
</div>
```

**转换后（使用 checkPermission）：**
```njk
<div class="form-group" id="delete-floorplan-group">
    <label class="col-md-3 control-label">删除原有地图</label>
    <div class="col-md-9">
        <div class="checkbox-list">
            <label class="checkbox-inline" style="color:red">
                <input type="checkbox" class="form-control" id="IsDeleteFloorPlan">
                警告！勾选此项原有地图会被删除
            </label>
        </div>
    </div>
</div>

{% block scripts %}
    <script type="text/javascript">
        // 控制权限相关的 DOM 显示/隐藏
        checkPermission(['DeleteFloorPlan'], document.getElementById('delete-floorplan-group'));
    </script>
{% endblock %}
```

### 6.3 权限参数映射

| 原始 Razor 权限 | checkPermission 参数 |
|----------------|---------------------|
| `MPPermissionList.DeleteFloorPlan` | `'DeleteFloorPlan'` |
| `MPPermissionList.category_Edit` | `'category_Edit'` |
| `MPPermissionList.Add` | `'Add'` |

### 6.4 注意事项

- 如果需要检查多个权限，传入数组：`checkPermission(['DeleteFloorPlan', 'EditFloorPlan'], element)`
- DOM 元素如果没有 id，需要先添加 id，然后调用 `checkPermission`
- 权限检查在 JS 中进行，模板中不需要写 `{% if %}` 条件判断

---

## 7. Mock 数据生成规则（重点）

### 7.1 生成位置

**规则：** Mock 数据必须直接生成在 njk 文件的 `{% block scripts %}` 中，**不要创建新的 js 文件**。

### 7.2 生成时机

**需要生成 Mock 数据的场景：**

1. **从 `@{}` 代码块中提取的变量**
   - 例如：`var mall = ViewBag.Mall;`

2. **从 `ViewBag` 或 `Model` 读取的数据**
   - 例如：`@Model.Name`、`@ViewBag.MallID`

3. **列表数据**
   - 例如：`Model.InviteRewardRuleList`

4. **配置数据**
   - 例如：`WebConfig` 相关变量

### 7.3 Mock 数据结构示例

**原始 Razor 代码块：**
```razor
@{
    Layout = "~/Views/Shared/_Layout.cshtml";
    ViewBag.Title = "邀请设置";
    var mall = ViewBag.Mall as MallInfoModel;
    var floorList = ViewBag.FloorList as List<FloorInfo>;
    bool IsUseFengMap = ViewBag.IsUseFengMap;
}
```

**转换后（在 njk 文件中生成 Mock）：**
```njk
{% extends "base/layout.njk" %}
{% block title %}邀请设置{% endblock %}
{% block css %}{% endblock %}

{% block content %}
<div class="row">
    <div class="col-md-12">
        <input type="hidden" id="MallID" value="{{ mall.MallID }}" />
        <input type="hidden" id="IsUseFengMap" value="{{ IsUseFengMap }}" />
    </div>
</div>
{% endblock %}

{% block scripts %}
    <script type="text/javascript">
        // Mock 数据（直接在 njk 文件中生成）
        const mockData = {
            // 项目信息
            mall: {
                MallID: 'M001',
                MallName: '测试项目',
                Address: '北京市朝阳区'
            },
            
            // 楼层列表
            floorList: [
                { ID: 0, Name: 'F1', Tag: '购物' },
                { ID: 1, Name: 'F2', Tag: '餐饮' },
                { ID: 2, Name: 'F3', Tag: '娱乐' }
            ],
            
            // 布尔变量
            IsUseFengMap: true,
            IsBaseNavigate2: false,
            
            // 权限列表
            permissions: ['Add', 'Edit', 'Delete']
        };
        
        // 将 mock 数据挂载到全局（可选）
        window.mockData = mockData;
        
        // 将单个变量挂载到全局（为了兼容旧代码）
        window.mall = mockData.mall;
        window.floorList = mockData.floorList;
        window.IsUseFengMap = mockData.IsUseFengMap;
        
        Window.appInit = function () {
            // 初始化逻辑
            Edit.init();
        };
    </script>
{% endblock %}
```

### 7.4 Mock 数据生成原则

1. **数据结构要合理**
   - 对象使用对象字面量 `{}` 表示
   - 数组使用数组字面量 `[]` 表示
   - 保持原始数据结构的层级关系

2. **提供合理的测试数据**
   - ID 使用有意义的值（如 'M001', 'F1'）
   - 名称使用中文描述（如 '测试项目'）
   - 布尔值根据业务逻辑设置

3. **保持一致性**
   - 同一类型的数据结构保持一致
   - 命名规范统一

4. **不要创建新的 js 文件**
   - 所有 Mock 数据直接写在 njk 文件中
   - 使用 `<script type="text/javascript">` 标签包裹

5. **可选：挂载到全局**
   - 为了兼容旧代码，可以将变量挂载到 `window` 对象
   - 例如：`window.mall = mockData.mall;`

---

## 8. 脚本与样式处理

### 8.1 外联 JS 处理

**规则：**
- 新增的外联 js 按普通 script 标签处理，不需要 `Tools.CreateJs`
- 遇到 `Tools.CreateJs(Menu.siteUrl + 'xx.js')`：删除 `Menu.siteUrl` 拼接，保留 `xx.js`

**原始 Razor：**
```razor
@section scripts
{
    <script type="text/javascript">
        Tools.CreateJs(Menu.siteUrl + '/assets/scripts/InviteActivity/EditInviteActivityV2.js?t=1.1', function () {
            Edit.init();
        });
    </script>
}
```

**转换后：**
```njk
{% block scripts %}
    <script src="/assets/scripts/InviteActivity/EditInviteActivityV2.js?t=1.1"></script>
    <script type="text/javascript">
        Window.appInit = function () {
            Edit.init();
        };
    </script>
{% endblock %}
```

### 8.2 位置保持规则

**原则：** js/css 依赖位置不能随意动，完全和 cshtml 保持一致

- 保持原有的加载顺序
- 保持原有的位置（head 中、body 中、section 中）
- 不要随意移动或合并

### 8.3 Tools.GetParam 使用

**规范示例：**
```javascript
// 标准（推荐）
Tools.GetParam("url")

// 不规范（错误）
'{{ Tools.GetParam("url") }}'
```


### 8.3 DOT、EJS模版规则  <script type="text/x-dot-template" id="templateInviteRule">
内部使用 {% raw %} {% endraw %} 包裹

---

## 9. 语法转换参考

详细的语法转换对照表请参考：[syntax-examples.md](./syntax-examples.md)

包括：
- 变量与表达式转换
- 控制结构转换
- URL 与路径转换
- 属性条件转换
- 三元运算符转换
- 逻辑运算符转换
- 代码块转换
- 特殊场景转换
- 权限检查转换
- 常见错误示例

---

## 10. 转换检查清单

完成转换后，检查以下项目：

### 10.1 删除类检查
- [ ] 已删除所有 `@using Namespace;`
- [ ] 已删除所有 `@* 注释 *@`
- [ ] 已删除 `@model`、`@inherits`、`@functions`、`@implements`
- [ ] 已删除 `@ViewBag.Title` 或替换为 `{% block title %}`
- [ ] 已删除所有 `@{ ... }` 代码块

### 10.2 语法转换检查
- [ ] 所有 `@variable` 已转换为 `{{ variable }}`
- [ ] 所有 `@(expression)` 已转换为 `{{ expression }}`
- [ ] 所有 `@if` 条件判断已转换为 `{% if %}`
- [ ] 所有 `@for/@foreach` 循环已转换为 `{% for %}`
- [ ] 所有 `@Url.Action` 已转换为静态 URL 或 JS 动态拼接
- [ ] 所有 `@WebConfig.SiteDomain` 已移除或转换为 `/assets/`
- [ ] 所有 `@ViewBag.xxx` 已转换为 `{{ xxx }}`（来自 Mock 数据）
- [ ] 所有 `@Html.Raw` 已添加 `| safe` 过滤器

### 10.3 动态njk script模式检查
- [ ] 需要动态 URL 的部分使用了动态njk script模式
- [ ] 使用了 `{% raw %}` 和 `{% endraw %}`
- [ ] 容器 id 命名规范正确
- [ ] 模板 id 命名规范正确
- [ ] 动态数据在 JS 中正确拼接
- [ ] 动态渲染脚本在 `{% block scripts %}` 中

### 10.4 布局区块检查
- [ ] 文件第一行是 `{% extends "base/layout.njk" %}`
- [ ] `{% block title %}` 在第二行
- [ ] `{% block css %}` 在 title 之后
- [ ] `{% block content %}` 在 css 之后
- [ ] `{% block scripts %}` 在最后
- [ ] 所有区块都正确闭合

### 10.5 Mock 数据检查
- [ ] Mock 数据直接生成在 njk 文件中
- [ ] 没有创建新的 js 文件
- [ ] 数据结构合理且完整
- [ ] 提供了合理的测试数据
- [ ] 必要的变量挂载到了 window 对象

### 10.6 权限检查检查
- [ ] `CheckLoginUtil.IsHasPermission` 已转换为 `checkPermission()`
- [ ] DOM 元素有 id 属性
- [ ] 在 `{% block scripts %}` 中调用了 `checkPermission`

### 10.7 结构检查
- [ ] 文件路径符合映射规则
- [ ] js/css 依赖位置保持不变
- [ ] `Tools.CreateJs` 已按规则处理
- [ ] 没有生成 test.html 文件

---

## 11. 常见错误与解决方案

### 错误 1：忘记使用动态njk script模式

**错误表现：**
```njk
<!-- 错误：直接静态化 -->
<a href="/InviteActivity/Add?mallID={{ Menu.mallID }}&groupID={{ Menu.groupID() }}">新增</a>
```

**正确做法：**
```njk
<!-- 使用动态njk script模式 -->
<div id="add-button-container">
    <script type="text/template" id="add-button-template">
        {% raw %}
        <a href="{{ addInviteUrl }}">新增</a>
        {% endraw %}
    </script>
</div>

<script type="text/javascript">
    (function() {
        var container = document.getElementById('add-button-container');
        var template = document.getElementById('add-button-template').innerHTML;
        var data = {
            addInviteUrl: '/InviteActivity/Add?mallID=' + Menu.mallID + '&groupID=' + Menu.groupID()
        };
        container.innerHTML = nunjucks.renderString(template, data);
    })();
</script>
```

### 错误 2：Mock 数据生成到新文件

**错误表现：**
```javascript
// 错误：创建了新的 js 文件
// file: mock-data.js
const mockData = {
    mall: { MallID: 'M001' }
};
```

**正确做法：**
```njk
<!-- 直接在 njk 文件中生成 -->
{% block scripts %}
    <script type="text/javascript">
        const mockData = {
            mall: { MallID: 'M001' }
        };
    </script>
{% endblock %}
```

### 错误 3：布局区块顺序错误

**错误表现：**
```njk
<!-- 错误：顺序混乱 -->
{% block content %}
    <div>内容</div>
{% endblock %}
{% extends "base/layout.njk" %}
```

**正确做法：**
```njk
<!-- 正确：严格顺序 -->
{% extends "base/layout.njk" %}
{% block title %}页面标题{% endblock %}
{% block css %}{% endblock %}
{% block content %}
    <div>内容</div>
{% endblock %}
{% block scripts %}{% endblock %}
```

### 错误 4：遗漏 {% raw %} 和 {% endraw %}

**错误表现：**
```njk
<!-- 错误：没有使用 raw -->
<script type="text/template" id="xxx-template">
    <a href="{{ url }}">链接</a>
</script>
```

**正确做法：**
```njk
<!-- 正确：使用 raw -->
<script type="text/template" id="xxx-template">
    {% raw %}
    <a href="{{ url }}">链接</a>
    {% endraw %}
</script>
```

### 错误 5：逻辑运算符错误

**错误表现：**
```njk
<!-- 错误：使用了 ! -->
{% if !variable %}

<!-- 错误：使用了 && -->
{% if condition1 && condition2 %}
```

**正确做法：**
```njk
<!-- 正确：使用 not -->
{% if not variable %}

<!-- 正确：使用 and -->
{% if condition1 and condition2 %}
```

---

## 12. 场景示例

### 12.1 @{} 代码块条件逻辑转换

**Razor 语法：**
```razor
@{
    var miniAppId = (long)Model;
    if (miniAppId < 1)
    {
        ViewBag.Title = "新增小程序";
    }
    else
    {
        ViewBag.Title = "修改小程序";
    }
}
```


**JavaScript 转换：**
```javascript
var miniAppId = Number(Tools.GetParam('miniAppId'))
var pageTitle = miniAppId < 1 ? '新增小程序' : '修改小程序';
document.title = pageTitle;
```


## 13. 场景示例

### Description()方法转换
在Razor模板中，C#对象的`Description()`方法调用需要转换为Nunjucks模板中的等效处理：

**原始Razor语法：**
```html
<td style="text-align: left">@item.ExportType.Description()</td>
<td style="text-align: left">@item.Status.Description()</td>
```

**转换后的Nunjucks语法：**
```html
<td style="text-align: left">{{ item.ExportTypeDesc }}</td>
<td style="text-align: left">{{ item.StatusDesc }}</td>
```

**注意事项：**
- 这种转换适用于所有包含Description()方法调用的Razor模板
- 需要确保转换后的Nunjucks模板中对应的字段或方法能够正确渲染
- 保持原有的选择器语法结构不变

---

**转换说明：**
- Razor 的 `@{}` 代码块中的条件逻辑需要转换为 JavaScript
- `ViewBag.Title` 转换为 `document.title`
- 条件判断使用三元运算符 `?:` 替代 Razor 的 `if-else`
- 参数获取使用 `Tools.GetParam()` 替代 Razor 的 `Model`

---

## 14. 参考文档

- [syntax-examples.md](./syntax-examples.md) - 详细的语法转换对照表
- [layout.md](./layout.md) - 布局模板转换规则
- [permission.js](./permission.js) - 权限检查函数