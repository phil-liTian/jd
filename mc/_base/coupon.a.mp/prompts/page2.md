# ListView 前后端分离重构指南

## 📋 任务概述

将 ASP.NET MVC 的服务器端渲染列表页面转换为前后端分离模式。使用纯 JavaScript 字符串拼接方式生成 HTML，**禁止使用任何模板引擎**。

## 🎯 重构目标

### 当前架构问题
- 后端 API 直接返回渲染后的 HTML+数据混合响应
- 前端通过 `$('#divList').html(res)` 直接插入整个响应
- 前后端高度耦合，不利于维护和扩展

### 重构策略
1. **模板分离**: 从 `XXXListView.cshtml` 提取 HTML 模板结构
2. **数据独立**: 创建 `xxxListView.js` 处理模板字符串拼装
3. **接口重构**: 提供纯数据 API，前端负责模板渲染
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
public/assets/scripts/xxx/
└── xxxListView.js           # 前端模板渲染器
```

### 修改文件
```
public/assets/scripts/xxx/
└── xxxList.js               # 列表页面逻辑（修改 AJAX 调用）
```

## 🔧 实现步骤

### STEP 1: 创建 xxxListView.js 模板渲染器

```javascript
/**
 * XXX List View Template Renderer
 * 列表模板渲染器 - 前后端分离实现
 */

var XXXListView = (function() {
    
    /**
     * XSS 防护 - HTML转义
     * @param {string} text - 需要转义的文本
     * @returns {string} 转义后的文本
     */
    function escapeHtml(text) {
        if (!text) return '';
        var div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
    }

    /**
     * 格式化日期时间
     * @param {string} dateStr - 日期字符串
     * @returns {string} 格式化后的日期时间
     */
    function formatDateTime(dateStr) {
        if (!dateStr) return '';
        try {
            var date = new Date(dateStr);
            var year = date.getFullYear();
            var month = String(date.getMonth() + 1).padStart(2, '0');
            var day = String(date.getDate()).padStart(2, '0');
            var hours = String(date.getHours()).padStart(2, '0');
            var minutes = String(date.getMinutes()).padStart(2, '0');
            var seconds = String(date.getSeconds()).padStart(2, '0');
            return year + '-' + month + '-' + day + ' ' + hours + ':' + minutes + ':' + seconds;
        } catch (e) {
            return dateStr;
        }
    }

    /**
     * 获取表头HTML
     * @param {Object} config - 配置信息
     * @returns {string} 表头HTML
     */
    function getTableHeader(config) {
        var html = '<div class="tableinner fixed_table" style="overflow:auto;">';
        html += '<table class="table table-striped table-bordered table-hover">';
        html += '<thead>';
        html += '<tr>';
        // 根据 config 动态生成表头列
        html += '<th>列名1</th>';
        html += '<th>列名2</th>';
        // ... 更多表头列
        html += '</tr>';
        html += '</thead>';
        return html;
    }

    /**
     * 获取表格主体HTML
     * @param {Array} list - 列表数据
     * @param {Object} config - 配置信息
     * @returns {string} 表格主体HTML
     */
    function getTableBody(list, config) {
        if (!list || list.length === 0) {
            return '<tbody><tr><td colspan="N" style="text-align: center;">暂无数据</td></tr></tbody>';
        }

        var html = '<tbody>';
        for (var i = 0; i < list.length; i++) {
            var item = list[i];
            html += '<tr>';
            html += '<td>' + escapeHtml(item.Field1) + '</td>';
            html += '<td>' + formatDateTime(item.Field2) + '</td>';
            // ... 更多数据列
            html += '</tr>';
        }
        html += '</tbody>';
        return html;
    }

    /**
     * 获取表格尾部HTML
     * @returns {string} 表格尾部HTML
     */
    function getTableFooter() {
        var html = '</table></div>';
        html += '<div id="pager"></div>';
        return html;
    }

    /**
     * Mock 数据 - 非Model数据（配置信息）
     * 来自 ListView.cshtml 中的权限配置和ViewBag
     */
    var mockConfig = {
        // 权限配置示例
        hasPermission: true,
        // 其他配置
        groupID: 'default_group'
    };

    /**
     * Mock 数据 - Model数据
     * 来自 ListView.cshtml 中的 @Model 数据
     */
    var mockModelData = {
        list: [
            {
                ID: '001',
                Name: '示例数据',
                // ... 更多字段
            }
        ],
        pager: {
            pageIndex: 1,
            pageSize: 10,
            totalCount: 1
        }
    };

    /**
     * 获取列表视图HTML
     * @param {Object} data - 列表数据对象
     * @param {Array} data.list - 列表数据数组
     * @param {Object} data.pager - 分页信息
     * @param {Object} config - 配置信息
     * @returns {string} 生成的HTML字符串
     */
    function getListView(data, config) {
        // 开发阶段：使用 mock 数据替代
        data = mockModelData;
        config = mockConfig;
        
        var html = '';
        html += getTableHeader(config);
        html += getTableBody(data.list, config);
        html += getTableFooter();
        
        return html;
    }

    // 公共API
    return {
        getListView: getListView
    };
})();
```

### STEP 2: 修改 xxxList.js 调用方式

```javascript
// 原始代码（修改前）
$.ajax({
    type: "POST",
    data: postData,
    url: "/XXX/ListView",
    success: function (res) {
        App.unblockUI(pageContent);
        
        if (res != null && res != "") {
            $('#divList').html(res);  // 直接插入HTML
        } else {
            $('#divList').html("暂无数据");
        }
        getting = false;
    },
    error: function (res) {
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
            // 使用模板渲染器生成HTML
            var html = XXXListView.getListView(res.data, res.config);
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

### STEP 3: 在页面中引入新文件

在 `List.cshtml` 或布局文件中引入：

```html
@section scripts{
    <script src="/assets/scripts/xxx/xxxListView.js"></script>
}
```

## 📊 分页集成

### mc_Pager.js 使用方法

```javascript
// 分页组件已在全局 layout 中引入，无需额外引用

// 调用方式
$("#pager").mcPager({
    pageIndex: 1,              // 当前页码
    pageSize: 10,              // 每页条数
    totalPageCount: 98,       // 总记录数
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

在 `List.cshtml` 中预留分页容器：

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

### XSS 防护
```javascript
// 所有用户输入的字段都必须转义
function escapeHtml(text) {
    if (!text) return '';
    var div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

// 使用示例
html += '<td>' + escapeHtml(item.UserName || '') + '</td>';
```

### 敏感信息处理
```javascript
// 手机号脱敏
html += '<td>' + desensitizeMobile(item.Mobile, config.desensitization.mobile) + '</td>';

// 姓名脱敏
html += '<td>' + desensitizeText(item.Name, config.desensitization.name) + '</td>';
```

## 📝 开发流程建议

### 第一阶段：模板提取
1. 分析 `ListView.cshtml` 结构
2. 提取 `<thead>` 到 `getTableHeader()`
3. 提取数据行逻辑到 `getTableBody()`
4. 提取辅助函数（格式化、脱敏等）

### 第二阶段：数据对接
1. 创建 Mock 数据测试模板
2. 与后端协调 API 返回纯数据格式
3. 修改 AJAX 调用逻辑
4. 集成分页组件

### 第三阶段：测试验证
1. 对比原页面渲染结果
2. 测试各种边界情况
3. 验证权限控制
4. 性能测试

## 🎯 最佳实践

1. **保持代码整洁**: 使用辅助函数拆分复杂逻辑
2. **统一命名规范**: 模板渲染器命名为 `XXXListView`
3. **注释清晰**: 每个函数添加 JSDoc 注释
4. **错误处理**: 增加数据有效性检查
5. **性能优化**: 避免在循环中创建重复字符串
6. **可维护性**: 保持与原 cshtml 的结构对应关系
7. **Mock 数据分离**: 将 Mock 数据独立定义，便于开发调试

## 📚 参考示例

完整示例请参考：
- `public/assets/scripts/InviteActivity/ListView.js` - 邀请活动列表模板渲染器完整实现
- `prompts/mc_Pager.js` - 分页组件源码

## ⚠️ 重要提醒

1. **禁止编辑** 参考目录 `Mc.Invite.MP.WebSite/` 中的任何文件
2. **禁止使用** 任何模板引擎（EJS、doT、Handlebars等）
3. **必须使用** 纯 JavaScript 字符串拼接方式
4. **保持兼容** 现有的 `mc_Pager.js` 分页组件
5. **确保安全** 所有用户输入必须转义处理
6. **Mock 数据注释**: 注明 Mock 数据来源（对应 cshtml 中的哪个位置）