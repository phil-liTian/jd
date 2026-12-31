# 列表转换规则

## 概述
本文档记录了将Mallcoo.Promotion项目中商户活动列表页面从.NET MVC转换为前后端分离的完整规则。可参考CategoryList的实现！继承layout.njk

## 文件映射关系

### 原始MVC文件
- `CategoryList.cshtml` - 主列表页面
- `CategoryListView.cshtml` - 表格数据视图, 转换后结构在renderTable.js中
- `TuanController.cs` - 控制器逻辑

### 转换后文件
不要有CategoryListView.njk这个文件了，这个逻辑都处理到 renderTuanTable.js中了
- `src/templates/Tuan/CategoryList.njk` - Nunjucks模板
- `mock/category-list.ts` - Mock接口
- `src/assets/scripts/tuan/renderTuanTable.js` - 表格渲染函数
- `public/assets/scripts/tuan/categoryList.js` - 列表处理逻辑（保持不变）

### mallID参数获取规则
在前后端分离项目中，mallID需要从URL路径参数中获取：

#### 原MVC路径参数获取
```csharp
// 控制器方法签名
public ActionResult MerchantList(long mallID)
{
    ViewBag.mallID = mallID;
    return View();
}
```

#### 转换后路径参数获取

#### Nunjucks模板中的处理
```nunjucks
<!-- 在模板中设置mallID -->
<script>
var mallID = Tools.GetParam('mallID');
if (mallID) {
    document.getElementById('MallID').value = mallID;
}
</script>
<input id="MallID" name="MallID" type="hidden" value="{{ mallID }}" />
```

## 转换规则

### 1. ViewBag数据转换
```csharp
// 原MVC ViewBag
ViewBag.Title = "分类列表";
ViewBag.MallID = mallID;
ViewBag.CategoryList = categoryList;
```

<!-- title保持不变 -->
{%- set title = "分类列表" -%}
```javascript
// 转换后数据结构
{
    data: [...],
    totalCount: 100,
    page: 1,
    pageSize: 10
}
```

### 2. Razor语法转换

#### 2.1 三元运算符处理
Nunjucks模板引擎不支持JavaScript风格的三元运算符，需要进行以下转换：

**原始Razor语法：**
```html
<div>{{ condition ? '是' : '否' }}</div>
<div>{{ value > 0 ? value : 0 }}</div>
```

**转换后的Nunjucks语法：**
```html
<!-- 简单条件判断 -->
<div>
    {% if condition %}
        是
    {% else %}
        否
    {% endif %}
</div>

<!-- 变量赋值中的三元运算 -->
{% set result = value if value > 0 else 0 %}

<!-- 复杂表达式 -->
{% set remaining = (promotion.TotalCountLimit.Value - c) if (promotion.TotalCountLimit.Value - c) > 0 else 0 %}
```

#### 2.2 变量输出
```csharp
// Razor
@ViewBag.Title
@actEn.ID
```

```nunjucks
// Nunjucks
{{ title }}
{{ actEn.id }}
```

#### 2.2 条件判断
```csharp
// Razor
@if (actEn.NotShowInList)
{
    <span>隐藏</span>
}
else
{
    <span>展示</span>
}
```

```javascript
// JavaScript
actEn.notShowInList ? "隐藏" : "展示"
```

#### 2.3 循环处理
```csharp
// Razor
@foreach (var actEn in actList)
{
    <tr><td>@actEn.ID</td></tr>
}
```

```javascript
// JavaScript
for (var i = 0; i < data.length; i++) {
    var actEn = data[i];
    html.push('<tr><td>' + actEn.id + '</td></tr>');
}
```

### 3. 数据字段映射

| MVC字段 | 前端字段 | 说明 |
|---------|----------|------|
| ID | id | 分类ID |
| Name | name | 分类名称 |
| TuanCount | tuanCount | 团购数量 |
| Weight | weight | 排序权重 |
| Status | status | 状态（1正常，0冻结，-1删除） |
| InList | inList | 是否在列表内展示 |

### 4. 状态值映射

#### 分类状态
| 状态值 | 状态描述 | CSS类名 |
|--------|----------|---------|
| 1 | 正常 | label-success |
| 0 | 冻结 | label-warning |
| -1 | 删除 | label-danger |

### 5. Mock接口规范

#### 请求格式
```json
{
    "pageIndex": 1,
    "pageSize": 10,
    "mallID": 123,
    "keyword": "分类名称",
    "jsFunc": "List.getCategoryList"
}
```

#### 响应格式（JSON）
```json
{
    "code": 0,
    "message": "success",
    "success": true,
    "d": {
        "data": [
            {
                "id": 1,
                "name": "美食餐饮",
                "tuanCount": 15,
                "weight": 100,
                "status": 1,
                "inList": true
            }
        ],
        "totalCount": 50,
        "page": 1,
        "pageSize": 10
    }
}
```

### 5.1 数据处理逻辑

#### Mock接口返回JSON数据
- 保持原有接口路径：`/a/tuan/Tuan/CategoryListView`
- 返回JSON格式数据，不包含HTML字符串
- 支持所有原有查询参数和过滤条件

#### JavaScript处理逻辑
```javascript
// 处理不同格式的响应数据
var getCategoryList = function (pageIndex) {
    $.ajax({
        type: "POST",
        data: postData,
        url: "/Tuan/CategoryListView",
        success: function (res) {
            if (res != null && res != "") {
                // 处理不同格式的响应数据
                if (typeof res === 'object' && res.success && res.d && res.d.data) {
                    // JSON格式数据，使用渲染函数生成HTML
                    if (window.renderCategoryTable) {
                        window.renderCategoryTable(res.d);
                    } else {
                        // 如果渲染函数不可用，使用内联渲染
                        renderCategoryTableInline(res.d);
                    }
                } else if (typeof res === 'string') {
                    // HTML格式数据，直接显示（兼容旧格式）
                    $('#divList').html(res);
                }
                fixedTableColumn();
            } else {
                $('#divList').html("暂无数据");
            }
        }
    });
};

### 6. 分页容器处理规则

#### 6.1 分页容器结构
在列表页面中，分页控件需要放置在专门的容器中：

**模板结构：**
```html
<div class="portlet-body">
    <div class="table-responsive" id="divList">
        <!-- 表格数据将在这里渲染 -->
    </div>
    <div id='pageContainer'></div>  <!-- 分页控件容器 -->
</div>
```

#### 6.2 分页渲染实现
在renderTable.js中，分页控件渲染到指定的容器中：

```javascript
// 分页控件渲染到pageContainer容器
$('#pageContainer').html(html.join(''));
```

#### 6.3 与现有merchantList.js的集成
在现有的merchantList.js中添加renderTable函数，支持两种数据格式：

```javascript
var renderTable = function (res) {
    // 使用新的MerchantListTable模块处理JSON数据
    if (typeof res === 'object' && res.success && res.data) {
        // JSON格式数据，使用merchantListTable模块
        MerchantListTable.renderTable(res);
    } else if (typeof res === 'string') {
        // HTML格式数据，直接显示（兼容旧格式）
        $('#divList').html(res);
    }
};
```

#### MerchantListTable模块结构
```javascript
var MerchantListTable = function () {
    var pageSize = 10;
    var currentPage = 1;
    var total = 0;
    var currentData = [];
    var groupID = '';

    var init = function () {
        // 初始化配置和事件绑定
    };

    var renderTable = function (response) {
        // 处理JSON数据并渲染表格
    };

    var renderPagination = function () {
        // 渲染分页控件（参考Pager.cs实现）
    };

    var goToPage = function (page) {
        // 跳转到指定页面
    };

    // 工具函数
    var getActivityStage = function (startTime, endTime) {
        // 获取活动阶段
    };

    var getSessionTypeDesc = function (sessionType) {
        // 获取场次类型描述
    };

    var getMerchantReviewStatus = function (status) {
        // 获取商户审核状态
    };

    var getActionButtons = function (item) {
        // 生成操作按钮
    };

    var getOperationButtons = function (item) {
        // 生成操作列按钮
    };

    return {
        init: init,
        renderTable: renderTable,
        goToPage: goToPage
    };
}();
```

#### 与mallpromlist.js的对比改进
1. **数据结构一致性**：采用相同的分页数据结构和变量命名
2. **分页实现**：参考Pager.cs的GetJumper方法实现分页逻辑
3. **脚本引入方式**：保持原有Tools.CreateJs的加载方式，路径调整为前后端分离结构

### 9. 脚本引入规则

#### 9.1 原MVC脚本引入方式
```html
<script type="text/javascript">
    window.appInit = function () {
        Tools.CreateJs(Menu.siteUrl + 'assets/scripts/promotion/promotionreceivelist.js', function () {
            List.init();
        });
    }
</script>
```

#### 9.2 转换后的脚本引入方式
```html
<script type="text/javascript">
    window.appInit = function () {
        Tools.CreateJs('/a/tuan/src/assets/scripts/preferentialconfig/renderTable.js', function () {});
        Tools.CreateJs('/a/tuan/src/assets/scripts/preferentialconfig/index.js', function () {
            Index.init();
        });
    }
</script>
```

#### 9.3 路径调整规则
- 原路径：`Menu.siteUrl + 'assets/scripts/...'`
- 新路径：`'/a/tuan/src/wwwroot/assets/scripts/...'` 或 `'/a/tuan/src/assets/scripts/...'`
- 保持原有的`Tools.CreateJs`加载机制不变
- 保持原有的`window.appInit`初始化方式不变
3. **事件处理**：使用现代的事件绑定方式，避免内存泄漏
4. **模块化设计**：清晰的职责分离，便于维护和扩展
5. **兼容性保持**：保持与现有MerchantList.js的完全兼容

### 7. 与现有categoryList.js的集成

#### 集成方式
在现有的categoryList.js中添加renderTable函数，支持两种数据格式：

```javascript
var renderTable = function (res) {
    // 使用新的CategoryListTable模块处理JSON数据
    if (typeof res === 'object' && res.success && res.d.data) {
        // JSON格式数据，使用renderCategoryTable函数
        if (window.renderCategoryTable) {
            window.renderCategoryTable(res.d);
        } else {
            renderCategoryTableInline(res.d);
        }
    } else if (typeof res === 'string') {
        // HTML格式数据，直接显示（兼容旧格式）
        $('#divList').html(res);
    }
};
```

#### 数据结构兼容性
- 保持原有的AJAX请求参数不变
- 支持JSON和HTML两种响应格式
- 向后兼容，支持渐进式迁移

### 8. 弹窗中的表格转换规则
    
    #### 8.1 场景描述
    在某些列表页面中，点击某行记录的"查看日志"或类似按钮，会弹出模态框显示该记录的详细日志信息。这种弹窗中的表格需要特殊处理。
    
    #### 8.2 原MVC实现方式
    ```javascript
    // 主列表页面中的JS调用
    var showRefundOrderLog = function (refundOrderNo) {
        var postData = {
            refundOrderNo: refundOrderNo
        }
        
        $.ajax({
            type: "POST",
            data: postData,
            url: "/a/tuan/Activity/RefundOrderLogListView",
            success: function (res) {
                if (res != null && res != "") {
                    $('#divLogList').html(res);  // 直接插入返回的HTML
                }
                $('#divRefundOrderLog').modal('show');
            }
        });
    }
    ```
    
    #### 8.3 转换后实现方式
    
    ##### 8.3.1 在JavaScript中添加渲染函数检测
    ```javascript
    // 修改原有的showRefundOrderLog函数
    var showRefundOrderLog = function (refundOrderNo) {
        var postData = {
            refundOrderNo: refundOrderNo
        }
        
        $.ajax({
            type: "POST",
            data: postData,
            url: "/a/tuan/Activity/RefundOrderLogListView",
            success: function (res) {
                // 使用新的渲染函数处理响应数据
                if (typeof renderRefundOrderLogTable === 'function') {
                    renderRefundOrderLogTable(res);
                } else {
                    // 兼容旧格式，直接显示HTML
                    if (res != null && res != "") {
                        $('#divLogList').html(res);
                    } else {
                        $('#divLogList').html("暂无数据");
                    }
                }
                
                $(".tooltips").tooltip({ html: true, container: $('body') });
                $('#divRefundOrderLog').modal('show');
            }
        });
    }
    ```
    
    ##### 8.3.2 通用渲染逻辑模板
    这种逻辑可以推广到其他类似的弹窗表格场景：
    
    ```javascript
    // 在对应的列表JS文件中添加渲染函数检测
    success: function (res) {
        // 使用新的渲染函数处理响应数据
        if (typeof renderXXXTable === 'function') {
            renderXXXTable(res);
        } else {
            // 兼容旧格式，直接显示HTML
            if (res != null && res != "") {
                $('#divList').html(res);
            } else {
                $('#divList').html("暂无数据");
            }
        }
    }
    ```
    
    #### 8.4 应用示例
    
    ##### 报名字段列表页面
    在`promotionsignfieldlist.js`中：
    ```javascript
    success: function (res) {
        App.unblockUI(pageContent);
        
        // 使用新的渲染函数处理响应数据
        if (typeof renderPromotionSignFieldTable === 'function') {
            renderPromotionSignFieldTable(res);
        } else {
            // 兼容旧格式，直接显示HTML
            if (res != null && res != "") {
                $("#divList").html(res);
            } else {
                $("#divList").html("暂无数据");
            }
        }
        fixedTableColumn();
        $(".tooltips").tooltip({ html: true, container: $('body') });
    }
    ```
    
    ### 9. 分页工具函数提取
    
    #### 9.1 公共分页工具函数
    将 `renderPagination` 方法提取到公共工具函数中，便于多个模块复用：
    
    ```javascript
    // src/utils/pagination.js
    /**
     * 分页渲染工具函数
     * @param {number} totalCount - 总记录数
     * @param {number} currentPage - 当前页码
     * @param {number} pageSize - 每页记录数
     * @param {string} containerSelector - 分页容器选择器（可选）
     * @param {string} infoSelector - 分页信息选择器（可选）
     * @param {function} goToPageCallback - 跳转页面回调函数（可选）
     */
    function renderPagination(totalCount, currentPage, pageSize, containerSelector, infoSelector, goToPageCallback) {
        var totalPages = Math.ceil(totalCount / pageSize);
        var ul = $(containerSelector || '#dataTables_paginate ul');
        
        // 显示分页信息
        $(infoSelector || '#dataTables_info').text('共' + totalCount + '条数据，共' + totalPages + '页');
        
        if (totalPages <= 1) {
            ul.html('');
            return;
        }
        
        var html = '';
        
        // 计算分页范围
        var iFirst = currentPage - 2;
        var iLast = currentPage + 2;
        if (iFirst < 1) { iFirst = 1; }
        if (currentPage < 3) { iLast = 5; }
        if (iLast > totalPages) { iLast = totalPages; }
        
        var isFirst = currentPage <= 1;
        var isLast = currentPage >= totalPages;
        
        // 首页和上一页
        html += '<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="' + (goToPageCallback || 'goToPage') + '(1)"') + ' title="转到首页">首页</a></li>';
        html += '<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="' + (goToPageCallback || 'goToPage') + '(' + (currentPage - 1) + ')"') + ' title="转到上一页">«</a></li>';
        
        // 页码显示
        for (var i = iFirst; i <= iLast; i++) {
            if (i === currentPage) {
                html += '<li class="active" title="第' + i + '页"><a href="####">' + i + '</a></li>';
            } else {
                html += '<li><a title="转到第' + i + '页" href="javascript:void(0);" onclick="' + (goToPageCallback || 'goToPage') + '(' + i + ')">' + i + '</a></li>';
            }
        }
        
        // 下一页和尾页
        html += '<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="' + (goToPageCallback || 'goToPage') + '(' + (currentPage + 1) + ')"') + ' title="转到下一页">»</a></li>';
        html += '<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="' + (goToPageCallback || 'goToPage') + '(' + totalPages + ')"') + ' title="转到尾页">尾页</a></li>';
        
        ul.html(html);
    }
    
    // 导出函数供其他模块使用
    if (typeof module !== 'undefined' && module.exports) {
        module.exports = {
            renderPagination: renderPagination
        };
    } else if (typeof window !== 'undefined') {
        window.PaginationUtils = {
            renderPagination: renderPagination
        };
    }
    ```
    
    #### 8.2 使用方式
    在需要使用分页功能的JavaScript文件中：
    
    ```javascript
    // 方式1：使用全局命名空间
    if (window.PaginationUtils && window.PaginationUtils.renderPagination) {
        window.PaginationUtils.renderPagination(totalCount, currentPage, pageSize);
    }
    
    // 方式2：自定义回调函数
    window.PaginationUtils.renderPagination(
        response.totalCount,
        response.page,
        response.pageSize,
        '#custom_pagination ul',
        '#custom_info',
        'CustomModule.goToPage'
    );
    ```
    
    #### 8.3 与原文件集成
    在 `src/assets/scripts/activity/renderTable.js` 中：
    
    ```javascript
    function renderTable(response, groupID) {
        // ... 其他代码 ...
        
        // 渲染分页 - 使用公共工具函数
        if (window.PaginationUtils && window.PaginationUtils.renderPagination) {
            window.PaginationUtils.renderPagination(response.totalCount, response.page, response.pageSize);
        } else {
            // 如果公共工具函数不可用，使用内联实现
            renderPaginationInline(response.totalCount, response.page, response.pageSize);
        }
    }
    ```
    } else if (actEn.merchantReviewStatus == 5) {
        // 审核驳回状态：显示驳回理由按钮
    }
};
```

### 8. 与现有merchantList.js的集成

#### 集成方式
在现有的merchantList.js中添加renderTable函数，支持两种数据格式：

```javascript
var renderTable = function (res) {
    // 使用新的MerchantListTable模块处理JSON数据
    if (typeof res === 'object' && res.success && res.data) {
        // JSON格式数据，使用merchantListTable模块
        MerchantListTable.renderTable(res);
    } else if (typeof res === 'string') {
        // HTML格式数据，直接显示（兼容旧格式）
        $('#divList').html(res);
    }
};
```

#### 数据结构兼容性
- 保持原有的AJAX请求参数不变
- 支持JSON和HTML两种响应格式
- 向后兼容，支持渐进式迁移

### 9. 路由和权限

#### 路由映射
- 原MVC路由：`/a/tuan/Activity/MerchantList`
- 转换后路由：保持不变

#### 权限控制
- 保持原有的权限检查机制
- 通过API获取用户权限信息
- 使用原生JS权限检查方法替代Razor权限判断

##### 权限字段映射
| 原MVC权限 | 前端权限字段 | 说明 |
|-----------|-------------|------|
| TuanPermissionList.category_Edit | category_Edit | 分类编辑权限 |
| TuanPermissionList.category_List | category_List | 分类列表权限 |

##### 权限检查实现
**原MVC权限检查：**
```csharp
@if (CheckLoginUtil.IsHasPermission(TuanPermissionList.category_Edit))
{
    // 有权限时的HTML内容
}
else
{
    // 无权限时的HTML内容
}
```

**转换后权限检查：**
```javascript
// 在模板中使用原生JS权限检查
<script>
    checkPermission(['category_Edit'], document.getElementById('status-cell-123'));
</script>
<div id="status-cell-123">
    <!-- 权限控制的内容 -->
</div>

// 在渲染函数中使用权限检查
html.push('<script>');
html.push('checkPermission([\'category_Edit\'], document.getElementById(\'action-cell-' + cg.id + '\'));');
html.push('</script>');
html.push('<div id="action-cell-' + cg.id + '">');
// 权限控制的内容
html.push('</div>');
```

##### 权限系统引入
在模板文件中引入权限工具脚本：
```html
<script src="/a/tuan/src/utils/permissions.ts" type="text/javascript"></script>
```

### 10. 注意事项

1. **数据格式一致性**：确保API返回的数据结构与原有ViewBag结构一致
2. **状态值映射**：正确处理各种状态值的映射关系
3. **时间格式**：保持时间格式的一致性
4. **URL生成**：保持原有的URL生成规则
5. **权限继承**：完全继承原有的权限控制逻辑

### 11. 测试要点

1. **数据加载**：验证表格数据是否正确加载
2. **搜索功能**：验证各种搜索条件是否生效
3. **状态显示**：验证各种状态的显示是否正确
4. **操作按钮**：验证不同状态下的操作按钮是否显示正确
5. **分页功能**：验证分页功能是否正常工作
6. **权限控制**：验证权限控制是否生效

## 12. 弹窗中的表格转换规则

### 12.1 场景描述
在某些列表页面中，点击某行记录的"查看日志"或类似按钮，会弹出模态框显示该记录的详细日志信息。这种弹窗中的表格需要特殊处理。

### 12.2 原MVC实现方式
```csharp
// 控制器方法
public async Task<ActionResult> RefundOrderLogListView(string refundOrderNo)
{
    var orderLogList = await promotionRefundOrderLogRepo.GetList(refundOrderNo);
    ViewBag.RefundOrderLogList = orderLogList;
    return View();
}

// 主列表页面中的JS调用
var showRefundOrderLog = function (refundOrderNo) {
    var postData = {
        refundOrderNo: refundOrderNo
    }
    
    $.ajax({
        type: "POST",
        data: postData,
        url: "/a/tuan/Activity/RefundOrderLogListView",
        success: function (res) {
            if (res != null && res != "") {
                $('#divLogList').html(res);  // 直接插入返回的HTML
            }
            $('#divRefundOrderLog').modal('show');
        }
    });
}
```

### 12.3 转换后实现方式

#### 12.3.1 创建专门的渲染函数
```javascript
// src/assets/scripts/activity/renderRefundOrderLogTable.js
function renderRefundOrderLogTable(response, groupID) {
    // 处理不同格式的响应数据
    if (typeof response === 'string') {
        // 如果是HTML字符串，直接返回
        $('#divLogList').html(response);
        return;
    }
    
    // 如果返回的是JSON数据，生成HTML表格
    if (response && response.success && response.d && response.d.data) {
        var data = response.d.data;
        var html = [];
        
        html.push('<div class="tableinner">');
        html.push('<table class="table table-striped table-bordered table-hover">');
        html.push('<thead>');
        html.push('<tr>');
        html.push('<th>说明</th>');
        html.push('<th>操作人(用户)</th>');
        html.push('<th>时间</th>');
        html.push('</tr>');
        html.push('</thead>');
        html.push('<tbody>');
        
        if (data && data.length > 0) {
            for (var i = 0; i < data.length; i++) {
                var entity = data[i];
                html.push('<tr>');
                html.push('<td class="td_large">' + (entity.remark || entity.action || '') + '</td>');
                html.push('<td>' + (entity.operator || entity.userID || '') + '</td>');
                html.push('<td>' + (entity.createTime || '') + '</td>');
                html.push('</tr>');
            }
        } else {
            html.push('<tr>');
            html.push('<td colspan="3" style="text-align: center;">暂无数据</td>');
            html.push('</tr>');
        }
        
        html.push('</tbody>');
        html.push('</table>');
        html.push('</div>');
        
        $('#divLogList').html(html.join(''));
        return;
    }
    
    // 默认情况
    $('#divLogList').html('<div class="tableinner"><table class="table"><tbody><tr><td>暂无数据</td></tr></tbody></table></div>');
}

// 将函数挂载到全局window对象上
window.renderRefundOrderLogTable = renderRefundOrderLogTable;
```

#### 12.3.2 修改主列表页面的调用逻辑
```javascript
// 修改原有的showRefundOrderLog函数
var showRefundOrderLog = function (refundOrderNo) {
    var postData = {
        refundOrderNo: refundOrderNo
    }
    
    $.ajax({
        type: "POST",
        data: postData,
        url: "/a/tuan/Activity/RefundOrderLogListView",
        success: function (res) {
            // 使用新的渲染函数处理响应数据
            if (typeof renderRefundOrderLogTable === 'function') {
                renderRefundOrderLogTable(res);
            } else {
                // 兼容旧格式，直接显示HTML
                if (res != null && res != "") {
                    $('#divLogList').html(res);
                } else {
                    $('#divLogList').html("暂无数据");
                }
            }
            $('#divRefundOrderLog').modal('show');
        }
    });
}
```

#### 12.3.3 模板中引入渲染脚本
```nunjucks
{% block scripts %}
<script src="/a/tuan/src/assets/scripts/activity/renderRefundOrderLogTable.js" type="text/javascript"></script>
<!-- 其他脚本 -->
{% endblock %}
```

#### 12.3.4 创建对应的Nunjucks模板
```nunjucks
{# src/templates/Activity/RefundOrderLogListView.njk #}
{% extends "layout.njk" %}

{% block title %}退款订单日志列表{% endblock %}

{% block content %}
<div class="tableinner">
    <table class="table table-striped table-bordered table-hover">
        <thead>
            <tr>
                <th>说明</th>
                <th>操作人(用户)</th>
                <th>时间</th>
            </tr>
        </thead>
        <tbody>
            {% if refundOrderLogList and refundOrderLogList.length > 0 %}
                {% for entity in refundOrderLogList %}
                <tr>
                    <td class="td_large">{{ entity.operateDesc }}</td>
                    <td>{{ entity.userID }}</td>
                    <td>{{ entity.createTime }}</td>
                </tr>
                {% endfor %}
            {% else %}
                <tr>
                    <td colspan="3" style="text-align: center;">暂无数据</td>
                </tr>
            {% endif %}
        </tbody>
    </table>
</div>
{% endblock %}
```

### 12.4 弹窗表格转换要点

1. **数据兼容性**：支持HTML字符串和JSON两种响应格式
2. **字段映射**：根据原始ViewBag数据结构进行字段映射
3. **样式保持**：保持原有的表格样式和结构
4. **渐进式迁移**：兼容旧格式，支持逐步迁移
5. **全局函数**：将渲染函数挂载到window对象，便于调用

### 12.5 常见弹窗表格场景

| 场景 | 原始视图 | 渲染函数 | 调用函数 |
|------|----------|----------|----------|
| 退款订单日志 | RefundOrderLogListView.cshtml | renderRefundOrderLogTable | showRefundOrderLog |
| 订单操作日志 | OrderLogListView.cshtml | renderOrderLogTable | showOrderLog |
| 活动报名记录 | SignListView.cshtml | renderSignListTable | showSignList |
| 优惠领取记录 | ReceiveListView.cshtml | renderReceiveListTable | showReceiveList |

## 总结

本次转换遵循了以下原则：
1. 保持功能一致性：确保转换后的功能与原系统完全一致
2. 保持数据一致性：确保数据结构和字段映射正确
3. 保持用户体验：保持原有的界面和交互方式
4. 渐进式迁移：支持逐步迁移，保持新旧系统并行运行