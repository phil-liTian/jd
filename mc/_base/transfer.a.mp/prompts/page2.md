# ListView 前后端分离重构指南

## 📋 任务概述

将 ASP.NET MVC 的服务器端渲染列表页面转换为前后端分离模式。使用 Nunjucks 模板（.njk）配合 JavaScript 动态渲染，**采用 njk include 方式组织模板**。

## 🎯 重构目标

### 当前架构问题
- 后端 API 直接返回渲染后的 HTML+数据混合响应
- 前端通过 `$('#divList').html(res)` 直接插入整个响应
- 前后端高度耦合，不利于维护和扩展

### 重构策略
1. **模板分离**: 从 `XXXListView.cshtml` 提取 HTML 模板结构到独立的 `.njk` 文件
2. **Include 引用**: 在主页面通过 `{% include "xxx/XXXListView.njk" %}` 引入模板
3. **数据独立**: 通过 JavaScript 传递数据到 nunjucks 渲染
4. **分页集成**: 继续使用现有的 `mc_Pager.js` 分页组件

## 📁 文件结构

### 原始文件（只读参考）
```
Views/
├── XXX/
│   ├── List.cshtml          # 主页面（搜索表单+结果容器）
│   └── ListView.cshtml      # 列表部分视图（需提取模板）
```

### 新建文件
```
src/
└── Tuan/
    ├── TuanList.njk         # 主页面（搜索表单+列表容器）
    └── TuanListView.njk    # 列表视图模板（被include）
```

### 修改文件
```
public/assets/scripts/tuan/
└── tuanList.js              # 列表页面逻辑（修改AJAX调用）
```

## 🔧 实现步骤

### STEP 1: 创建 XXXListView.njk 模板文件

在 `src/Tuan/` 目录下创建 `XXXListView.njk`，使用 `<script type="text/template">` 包裹：

```nunjucks
<script type="text/template" id="b-template">
{% raw %}
    <div class="tableinner fixed_table">
        <table class="table table-striped table-bordered table-hover ">
            <thead>
                <tr>
                    <th style="text-align: center">列名1</th>
                    <th style="text-align: center">列名2</th>
                    <!-- 更多表头列 -->
                </tr>
            </thead>
            <tbody>
                {% if dataList and dataList.length > 0 %}
                    {% for item in dataList %}
                <tr>
                    <td>{{ item.Field1 }}</td>
                    <td>{{ item.Field2 }}</td>
                    <!-- 更多数据列 -->
                </tr>
                    {% endfor %}
                {% else %}
                    <tr>
                        <td colspan="N" style="text-align: center;">暂无数据</td>
                    </tr>
                {% endif %}
            </tbody>
        </table>
    </div>
{% endraw %}
</script>
```

### STEP 2: 在主页面中 include 模板

在 `src/Tuan/XXXList.njk` 中引入模板：

```nunjucks
{% extends "base/layout.njk" %}
{% block title %}XXX列表{% endblock %}

{% block content %}
<!-- 搜索表单区域 -->
{% include "Tuan/XXXListView.njk" %}
<!-- 列表容器 -->
<div id="divList"></div>
{% endblock %}

{% block scripts %}
<script type="text/javascript">
    Window.appInit = function () {
        // 渲染表格
        (function() {
            var container = document.getElementById('divList');
            var template = document.getElementById('b-template').innerHTML;
            
            // Mock 数据（开发阶段使用）
            var mockData = {
                dataList: [
                    { ID: 1, Name: '示例数据' }
                ],
                // 权限数据
                hasEditPermission: window.checkPermission ? checkPermission(['xxx_Edit']) : false,
                mallID: Tools.GetParam('MallId')
            };
            
            // 渲染表格
            container.innerHTML = nunjucks.renderString(template, mockData);
        })();
    }
</script>
{% endblock %}
```

### STEP 3: 修改 JS 调用方式

```javascript
// 原始代码（修改前）
$.ajax({
    type: "POST",
    data: postData,
    url: "/XXX/ListView",
    success: function (res) {
        App.unblockUI(pageContent);
        if (res != null && res !== "") {
            $('#divList').html(res);
        } else {
            $('#divList').html("暂无数据");
        }
        getting = false;
    }
});

// 重构后代码（修改后）
$.ajax({
    type: "POST",
    data: postData,
    url: "/XXX/ListView",
    success: function (res) {
        App.unblockUI(pageContent);
        
        if (res != null && res !== "") {
            // 使用 nunjucks 渲染模板
            var template = document.getElementById('b-template').innerHTML;
            var html = nunjucks.renderString(template, {
                dataList: res.data,
                hasEditPermission: res.hasEditPermission,
                mallID: res.mallID
            });
            $('#divList').html(html);
            
            // 初始化分页组件
            $("#pager").mcPager({
                pageIndex: res.pager.pageIndex || 1,
                pageSize: res.pager.pageSize || 10,
                totalPageCount: res.pager.totalCount || 92,
                className: "pagination",
                ajaxProviderFormat: "List.getList({0})"
            });
        } else {
            $('#divList').html("暂无数据");
        }
        getting = false;
    },
    error: function (res) {
        getting = false;
    }
});
```

## 📊 分页集成

### mc_Pager.js 使用方法

```javascript
// 分页组件已在全局 layout 中引入，无需额外引用

// 调用方式
$("#pager").mcPager({
    pageIndex: 1,              // 当前页码
    pageSize: 10,              // 每页条数
    totalPageCount: 98,        // 总记录数
    className: "pagination",   // 样式类名
    ajaxProviderFormat: "List.getList({0})"  // 分页点击回调
});

// 回调函数格式
List.getList = function(pageIndex) {
    // 重新请求数据
    // pageIndex 为点击的页码
};
```

### 分页容器

在 `XXXList.njk` 中预留分页容器：

```html
<div id="divList">
    <!-- 列表内容 -->
</div>
<div id="pager">
    <!-- 分页内容 -->
</div>
```

## ✅ 验证清单

### 功能验证
- [ ] 所有数据字段正确显示
- [ ] 条件渲染逻辑正确
- [ ] 操作按钮功能正常
- [ ] 分页功能正常
- [ ] 权限控制正确

### 数据验证
- [ ] 空值处理正确
- [ ] 日期格式化正确
- [ ] 金额格式化正确
- [ ] 脱敏处理正确
- [ ] XSS 防护到位

### 兼容性验证
- [ ] 与原 cshtml 渲染结果一致
- [ ] 样式保持一致
- [ ] 交互行为一致

## 🔒 安全注意事项

### Nunjucks 模板转义
```nunjucks
{# 默认情况下 Nunjucks 会自动转义 HTML #}
<td>{{ item.UserName }}</td>

{# 如果需要 raw 输出（谨慎使用） #}
<td>{{ item.HtmlContent | safe }}</td>
```

### 敏感信息处理
```nunjucks
{# 手机号脱敏 #}
<td>{{ item.Mobile }}</td>

{# 姓名脱敏 #}
<td>{{ item.Name }}</td>
```

## 📝 开发流程建议

### 第一阶段：模板提取
1. 分析 `ListView.cshtml` 结构
2. 创建 `XXXListView.njk` 文件
3. 使用 `<script type="text/template">` 包裹模板
4. 使用 `{% raw %}{% endraw %}` 包裹 HTML 内容

### 第二阶段：Include 集成
1. 在 `XXXList.njk` 中使用 `{% include %}` 引入模板
2. 在 script 中通过 `document.getElementById('b-template').innerHTML` 获取模板
3. 使用 `nunjucks.renderString()` 渲染

### 第三阶段：数据对接
1. 创建 Mock 数据测试模板
2. 与后端协调 API 返回纯数据格式
3. 修改 AJAX 调用逻辑
4. 集成分页组件

## 🎯 最佳实践

1. **模板组织**: 将列表模板放在独立的 `.njk` 文件中，通过 include 引入
2. **模板标识**: 使用 `<script type="text/template" id="b-template">` 标识模板
3. **Raw 包裹**: 使用 `{% raw %}{% endraw %}` 包裹原始 HTML
4. **Mock 数据**: 在 JS 中定义 Mock 数据，便于开发调试
5. **权限控制**: 权限数据通过 JS 传入模板
6. **辅助函数**: 在 JS 中定义辅助函数，传递给模板

## 📚 参考示例

完整示例请参考：
- `src/Tuan/TuanList.njk` - 团购列表主页面
- `src/Tuan/TuanListView.njk` - 团购列表视图模板
- `src/base/layout.njk` - 布局模板
- `prompts/mc_Pager.js` - 分页组件源码

## ⚠️ 重要提醒

1. **禁止编辑** 参考目录 `Mc.Invite.MP.WebSite/` 中的任何文件
2. **使用 Nunjucks**: 采用 njk 模板引擎进行渲染
3. **Include 方式**: 模板单独存放，通过 include 引用
4. **保持兼容**: 现有的 `mc_Pager.js` 分页组件
5. **模板标识**: 使用 `id="b-template"` 标识脚本模板
6. **Raw 包裹**: 使用 `{% raw %}{% endraw %}` 避免 Nunjucks 解析冲突