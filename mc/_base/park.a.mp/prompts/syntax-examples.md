# Razor 语法转换示例对照表

本文档提供详细的 Razor 到 Nunjucks 语法转换对照示例。

## 1. 变量与表达式转换

### 1.1 简单变量
```razor
@variable
```
```njk
{{ variable }}
```

### 1.2 表达式输出
```razor
@(expression)
```
```njk
{{ expression }}
```

### 1.3 HTML 不转义
```razor
@Html.Raw(variable)
```
```njk
{{ variable | safe }}
```

### 1.4 ViewBag 访问
```razor
@ViewBag.Property
```
```njk
{{ Property }}  <!-- 从 Mock 数据读取 -->
```

### 1.5 Model 访问
```razor
@Model.Property
```
```njk
{{ Property }}  <!-- 从 Mock 数据读取 -->
```

---

## 2. 控制结构转换

### 2.1 条件判断 - 简单 if
```razor
@if (condition)
{
    <div>内容</div>
}
```
```njk
{% if condition %}
    <div>内容</div>
{% endif %}
```

### 2.2 条件判断 - if-else
```razor
@if (condition)
{
    <div>真</div>
}
else
{
    <div>假</div>
}
```
```njk
{% if condition %}
    <div>真</div>
{% else %}
    <div>假</div>
{% endif %}
```

### 2.3 for 循环
```razor
@for (var i = 0; i < 10; i++)
{
    <div>@i</div>
}
```
```njk
{% for i in range(10) %}
    <div>{{ i }}</div>
{% endfor %}
```

### 2.4 foreach 循环
```razor
@foreach (var item in list)
{
    <div>@item.Name</div>
}
```
```njk
{% for item in list %}
    <div>{{ item.Name }}</div>
{% endfor %}
```

### 2.5 循环索引（重要）
```razor
@for (var i = 0; i < mall.FloorList.Count(); i++)
{
    <td>
        @if (floorPlan != null && !string.IsNullOrEmpty(floorPlan.ID))
        {
            <a href="...">导出</a>
        }
    </td>
}
```
```njk
{% for floor in sortedFloorList %}
    <td>
        {% if floorPlan and floorPlan.ID %}
            <a href="...">导出</a>
        {% endif %}
    </td>
{% endfor %}
```

**注意**：Razor 中的 `for` 循环通常需要转换为 `foreach` 模式，直接遍历集合而非使用索引。

---

## 3. 布局与区块转换

### 3.1 布局继承
```razor
@{
    Layout = "~/Views/Shared/_Layout.cshtml";
}
```
```njk
{% extends "src/base/layout.njk" %}
```

### 3.2 页面标题
```razor
@{
    ViewBag.Title = "页面标题";
}
```
```njk
{% block title %}页面标题{% endblock %}
```

### 3.3 内容区块
```razor
@RenderBody()
```
```njk
{% block content %}{% endblock %}
```

### 3.4 CSS 区块
```razor
@section css
{
    <link href="~/assets/css/custom.css" rel="stylesheet" />
}
```
```njk
{% block css %}
    <link href="/assets/css/custom.css" rel="stylesheet" />
{% endblock %}
```

### 3.5 Scripts 区块
```razor
@section scripts
{
    <script src="~/assets/scripts/page.js"></script>
}
```
```njk
{% block scripts %}
    <script src="/assets/scripts/page.js"></script>
{% endblock %}
```

---

## 4. URL 与路径转换

### 4.1 资源路径
```razor
~/assets/css/style.css
```
```njk
/assets/css/style.css
```

### 4.2 Url.Content
```razor
@Url.Content("~/assets/js/script.js")
```
```njk
/assets/js/script.js
```

### 4.3 WebConfig.SiteDomain
```razor
@(WebConfig.SiteDomain)/api/action
```
```njk
/api/action
```

### 4.4 Url.Action - 无参数
```razor
@Url.Action("Index", "Home")
```
```njk
/Home/Index
```

### 4.5 Url.Action - 带参数
```razor
@Url.Action("Edit", "User", new { id = 123 })
```
```njk
/User/Edit?id=123
```

### 4.6 复杂 URL 拼接（动态）
```razor
<a href="@(WebConfig.SiteDomain_Current)/MallFP/GetFloorPlanSVG?mallID=@mall.MallID&floorID=@(sortedFloorList[i].ID)">
    <i class="icon-eye"></i>导出
</a>
```
```njk
<!-- 如果 URL 需要运行时动态拼接，使用动态njk script模式 -->
<div id="export-link-container">
    <script type="text/template" id="export-link-template">
        {% raw %}
        <a href="/MallFP/GetFloorPlanSVG?mallID={{ mall.MallID }}&floorID={{ floorID }}">
            <i class="icon-eye"></i>导出
        </a>
        {% endraw %}
    </script>
</div>
```

---

## 5. 属性条件转换

### 5.1 条件属性 - selected
```razor
<option value="false" @(!sortedFloorList[i].IsHavePark ? "selected" : "")>否</option>
```
```njk
<option value="false" {% if not sortedFloorList[i].IsHavePark %}selected{% endif %}>否</option>
```

### 5.2 条件属性 - checked
```razor
<input type="radio" name="ActivityType" @(Model.ActivityType == 1 ? "checked" : "") value="1" />
```
```njk
<input type="radio" name="ActivityType" {% if Model.ActivityType == 1 %}checked{% endif %} value="1" />
```

### 5.3 条件属性 - disabled
```razor
<input type="text" @(Model.Status != 0 ? "disabled" : "") />
```
```njk
<input type="text" {% if Model.Status != 0 %}disabled{% endif %} />
```

### 5.4 条件 style
```razor
<div style="display:@(Model.ActivityType == 1 ? "block" : "none")">内容</div>
```
```njk
<div style="display:{% if Model.ActivityType == 1 %}block{% else %}none{% endif %}">内容</div>
```

---

## 6. 三元运算符转换

### 6.1 简单三元运算符
```razor
<a onclick="edit('@(item != null ? item.ID : "")')">编辑</a>
```
```njk
<a onclick="edit('{{ item.ID if item else "" }}')">编辑</a>
```

### 6.2 字符串拼接三元
```razor
@(floorPlan != null ? floorPlan.ID : "")
```
```njk
{{ floorPlan.ID if floorPlan else "" }}
```

### 6.3 复杂表达式三元
```razor
value="@(Model.ID>0?(Model.StartTime.ToString("yyyy-MM-dd HH:mm:ss")+"~"+Model.EndTime.ToString("yyyy-MM-dd HH:mm:ss")):"")"
```
```njk
value="{{ Model.StartTime + '~' + Model.EndTime if Model.ID > 0 else '' }}"
```

---

## 7. 逻辑运算符转换

### 7.1 逻辑非
```razor
@if (!variable)
```
```njk
{% if not variable %}
```

### 7.2 逻辑与
```razor
@if (condition1 && condition2)
```
```njk
{% if condition1 and condition2 %}
```

### 7.3 逻辑或
```razor
@if (condition1 || condition2)
```
```njk
{% if condition1 or condition2 %}
```

### 7.4 复杂条件判断
```razor
@if (mallFloorPlanList != null && mallFloorPlanList.Count > 0 && mallFloorPlanList.Select(f => f.FloorID).Contains(sortedFloorList[i].ID))
{
    <text>是</text>
}
else
{
    <text>否</text>
}
```
```njk
{% if mallFloorPlanList and mallFloorPlanList.length > 0 %}
    <text>是</text>
{% else %}
    <text>否</text>
{% endif %}
```

**注意**：复杂的 LINQ 表达式需要简化，保留核心逻辑。

---

## 8. 代码块转换

### 8.1 @{} 代码块 - 全部删除
```razor
@{
    Layout = "~/Views/Shared/_Layout.cshtml";
    ViewBag.Title = "页面标题";
    var variable = 123;
}
```
```njk
{% extends "src/base/layout.njk" %}
{% block title %}页面标题{% endblock %}

<!-- 所有变量迁移到 Mock 数据，不在模板中定义 -->
```

### 8.2 @using 语句 - 删除
```razor
@using Mc.Invite.Entity.Invite;
@using Mc.Invite.Enum;
```
```njk
<!-- 直接删除，不需要转换 -->
```

### 8.3 @model 语句 - 删除
```razor
@model InvitingActivity
```
```njk
<!-- 直接删除，不需要转换 -->
```

---

## 9. 特殊场景转换

### 9.1 onclick 中的动态值
```razor
onclick="editFloorPlan('@sortedFloorList[i].ID','@(floorPlan != null ? floorPlan.ID : "")')"
```
```njk
<!-- 如果 ID 是运行时动态获取的，使用动态njk script模式 -->
<div id="floorplan-actions">
    <script type="text/template" id="floorplan-actions-template">
        {% raw %}
        <a onclick="editFloorPlan('{{ floorID }}','{{ floorPlanID }}')">编辑</a>
        {% endraw %}
    </script>
</div>
```

### 9.2 WebConfig.UserHostAddress + ViewBag 拼接
```razor
value="@(WebConfig.UserHostAddress)/a/custom/@(ViewBag.MallID)/invite/index"
```
```njk
<!-- 运行时动态拼接，使用动态njk script模式 -->
<div id="link-container">
    <script type="text/template" id="link-template">
        {% raw %}
        <input id="txtLinkUrl" readonly class="form-control" value="{{ UserHostAddress }}/a/custom/{{ MallID }}/invite/index">
        {% endraw %}
    </script>
</div>
```

### 9.3 时间格式化
```razor
@(game.EStartTime.ToString("yyyy-MM-dd HH:mm:ss") + "至" + game.EEndTime.ToString("yyyy-MM-dd HH:mm:ss"))
```
```njk
{{ game.EStartTime + '至' + game.EEndTime }}
```

### 9.4 Json 序列化
```razor
<tr data-t="@Newtonsoft.Json.JsonConvert.SerializeObject(game)">
```
```njk
<tr data-t="{{ game | dump }}">
```

### 9.5 空值判断
```razor
@(crule.IsPwdForVerify ? "是" : "否")
```
```njk
{{ '是' if crule.IsPwdForVerify else '否' }}
```

---

## 10. 权限检查转换

### 10.1 IsHasPermission
```razor
@{
    var HasPermission = CheckLoginUtil.IsHasPermission(PermissionList.InviteFriendsReward);
}

@if (HasPermission)
{
    <button>操作</button>
}
```
```njk
<div id="permission-container">
    <button>操作</button>
</div>

<script type="text/javascript">
    checkPermission(['InviteFriendsReward'], document.getElementById('permission-container'));
</script>
```

### 10.2 布尔显示控制
```razor
<button style="display:@(HasPermission?"":"none")">操作</button>
```
```njk
<button id="btn-operation">操作</button>

<script type="text/javascript">
    checkPermission(['InviteFriendsReward'], document.getElementById('btn-operation'));
</script>
```

---

## 11. 常见错误示例

### 错误 1：遗漏 @ 符号转换
```razor
<!-- 错误 -->
<a href="@ViewBag.Url">链接</a>

<!-- 正确 -->
<a href="{{ Url }}">链接</a>
```

### 错误 2：使用错误的逻辑运算符
```razor
<!-- 错误 -->
{% if !variable %}

<!-- 正确 -->
{% if not variable %}
```

### 错误 3：忘记闭合标签
```razor
<!-- 错误 -->
{% if condition %}
    <div>内容</div>
<!-- 缺少 {% endif %} -->

<!-- 正确 -->
{% if condition %}
    <div>内容</div>
{% endif %}
```

### 错误 4：动态URL未使用动态njk script模式
```razor
<!-- 错误：直接静态化 -->
<a href="/InviteActivity/Add?mallID={{ Menu.mallID }}&groupID={{ Menu.groupID() }}">新增</a>

<!-- 正确：使用动态njk script模式 -->
<div id="add-button-container">
    <script type="text/template" id="add-button-template">
        {% raw %}
        <a href="{{ addUrl }}">新增</a>
        {% endraw %}
    </script>
</div>

<script type="text/javascript">
    (function() {
        var container = document.getElementById('add-button-container');
        var template = document.getElementById('add-button-template').innerHTML;
        var data = {
            addUrl: '/InviteActivity/Add?mallID=' + Menu.mallID + '&groupID=' + Menu.groupID()
        };
        container.innerHTML = nunjucks.renderString(template, data);
    })();
</script>
```

---

## 12. 快速查找索引

| 转换类型 | 章节索引 |
|---------|---------|
| 变量输出 | 1.1-1.5 |
| 控制结构 | 2.1-2.5 |
| 布局区块 | 3.1-3.5 |
| URL 路径 | 4.1-4.6 |
| 条件属性 | 5.1-5.4 |
| 三元运算符 | 6.1-6.3 |
| 逻辑运算符 | 7.1-7.4 |
| 代码块处理 | 8.1-8.3 |
| 特殊场景 | 9.1-9.5 |
| 权限检查 | 10.1-10.2 |
| 常见错误 | 11.1-11.4 |