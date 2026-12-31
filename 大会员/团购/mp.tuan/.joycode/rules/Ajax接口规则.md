# Ajax接口规则

## 接口路径转换规则

### 规则说明
在前后端分离项目中，所有AJAX请求接口路径需要在前面添加 `/api/tuan` 前缀。

### 转换示例

#### 1. Enterprise相关接口
| 原路径 | 新路径 |
|--------|--------|
| `/Enterprise/ListView` | `/api/tuan/Enterprise/List` |
| `/Enterprise/ChangeStatus` | `/api/tuan/Enterprise/ChangeStatus` |
| `/Enterprise/Export` | `/api/tuan/Enterprise/Export` |
| `/Enterprise/DoEnterpriseEdit` | `/api/tuan/Enterprise/DoEnterpriseEdit` |

#### 2. Tuan相关接口
| 原路径 | 新路径 |
|--------|--------|
| `/Tuan/TuanListView` | `/api/tuan/Tuan/TuanListView` |
| `/Tuan/CategoryListView` | `/api/tuan/Tuan/CategoryListView` |
| `/Tuan/DoEditCategory` | `/api/tuan/Tuan/DoEditCategory` |
| `/Tuan/ActivityListView` | `/api/tuan/Tuan/ActivityListView` |
| `/Tuan/DoEditActivity` | `/api/tuan/Tuan/DoEditActivity` |
| `/Tuan/ChangeActivityStatus` | `/api/tuan/Tuan/ChangeActivityStatus` |
| `/Tuan/DoEditTuan` | `/api/tuan/Tuan/DoEditTuan` |
| `/Tuan/TuanExport` | `/api/tuan/Tuan/TuanExport` |

#### 3. Order相关接口
| 原路径 | 新路径 |
|--------|--------|
| `/Order/OrderListView` | `/api/tuan/Order/OrderListView` |
| `/Order/RefundOrderListView` | `/api/tuan/Order/RefundOrderListView` |
| `/Order/TaskListView` | `/api/tuan/Order/TaskListView` |
| `/Order/GetPaymentChannels` | `/api/tuan/Order/GetPaymentChannels` |

#### 4. ShareProfit相关接口
| 原路径 | 新路径 |
|--------|--------|
| `/api/ShareProfitApi/GetShareList` | `/api/tuan/ShareProfit/GetShareList` |

#### 5. GroupOrder相关接口
| 原路径 | 新路径 |
|--------|--------|
| `/api/GroupApi/GetGroupOrderList` | `/api/tuan/GroupOrder/GetGroupOrderList` |

#### 6. Service相关接口
| 原路径 | 新路径 |
|--------|--------|
| `/Service/GetPinYin` | `/api/tuan/Service/GetPinYin` |

### 注意事项

1. **路径前缀**: 所有接口路径前需要添加 `/api/tuan` 前缀
2. **控制器名称**: 保持原有控制器名称不变
3. **方法名称**: 保持原有方法名称不变
4. **已转换的接口**: 以下接口已经转换完成，无需再次转换:
   - `/api/tuan/Enterprise/List` - 企业列表
   - `/api/tuan/Tuan/TuanListView` - 团购列表
   - `/api/tuan/Tuan/TuanExport` - 团购导出
   - `/api/tuan/DoGlobalConfigEdit` - 全局配置编辑
   - `/api/tuan/Order/TaskListView` - 任务列表
   - `/api/tuan/Order/OrderListView` - 订单列表
   - `/api/tuan/Order/RefundOrderListView` - 退款订单列表
   - `/api/ShareProfitApi/GetShareList` - 分润列表
   - `/api/GroupApi/GetGroupOrderList` - 拼团订单列表

---

## 接口返回格式及处理方式

### 1. 请求格式

#### 列表查询接口
```javascript
$.ajax({
    type: "POST",
    data: JSON.stringify(postData),
    contentType: "application/json",
    url: "/api/tuan/Tuan/TuanListView",
    success: function (res) {
        // 处理响应
    }
});
```

#### GET请求接口
```javascript
$.ajax({
    type: "GET",
    data: postData,
    url: "/api/tuan/Enterprise/List",
    success: function (res) {
        // 处理响应
    }
});
```

#### 表单提交接口
```javascript
$.ajax({
    type: "POST",
    data: postData,
    url: "/api/tuan/Enterprise/DoEnterpriseEdit",
    success: function (res) {
        // 处理响应
    }
});
```

### 2. 返回数据格式

#### JSON格式（推荐）
```javascript
{
    "success": true,
    "d": {
        "data": [...],      // 数据列表
        "totalCount": 100,  // 总数
        "page": 1,          // 当前页
        "pageSize": 10      // 每页条数
    }
}
```

#### HTML格式（兼容旧格式）
直接返回HTML字符串，用于兼容旧系统。

### 3. 数据处理方式

#### 列表数据处理
```javascript
success: function (res) {
    App.unblockUI(pageContent);

    if (res != null && res != "") {
        // 使用新的渲染函数处理响应数据
        if (typeof renderTuanTable === 'function') {
            renderTuanTable(res);
        } else {
            // 兼容旧格式，直接显示HTML
            $('#divList').html(res);
        }
        fixedTableColumn('', '', 3);
    } else {
        $('#divList').html("暂无数据");
    }
    getting = false;
}
```

#### 判断JSON数据格式
```javascript
if (typeof res === 'object' && res.success && res.d && res.d.data) {
    // JSON格式数据，使用渲染函数生成HTML
    if (window.renderTuanTable) {
        window.renderTuanTable(res.d);
    }
} else if (typeof res === 'string') {
    // HTML格式数据，直接显示（兼容旧格式）
    $('#divList').html(res);
}
```

#### 导出接口处理
```javascript
success: function (res) {
    App.unblockUI(pageContent);

    var msg;
    if (res.m !== 1) {
        msg = res.e;
    } else {
        msg = '任务创建成功，请稍后至下载列表页查看';
    }
    getting = false;
    App.showTips(msg);
}
```

#### 表单提交成功处理
```javascript
success: function (res) {
    App.unblockUI(pageContent);
    if (res != null && res != "") {
        if (res.success) {
            App.showTips(res.err == undefined ? "保存成功" : res.err, 1500, function () {
                if ($('#id').val() > 0)
                    window.close();
                else
                    location.href = "/tuan/tuanList" + location.search;
            });
        }
        else {
            ShowError(res.err);
        }
    }
}
```

### 4. 渲染函数示例

```javascript
// 渲染列表表格
function renderTuanTable(response, mallID) {
    // 处理不同格式的响应数据
    if (typeof response === 'string') {
        $('#divList').html(response);
        return;
    }

    // 如果返回的是JSON数据，使用Nunjucks模板渲染
    if (response && response.success && response.d && response.d.data) {
        var template = $('#TuanListTemplate').html();
        var strHtml = nunjucks.renderString(template, response.d);
        $('#tbTuanList').html(strHtml);

        // 初始化分页控件
        $("#pageContainer").mcPager({
            pageIndex: response.d.page,
            pageSize: response.d.pageSize,
            className: "pagination",
            totalPageCount: response.d.totalCount,
            ajaxProviderFormat: "List.getTuanList({0})"
        });
        return;
    }

    $('#divList').html('<div class="tableinner"><table class="table"><tbody><tr><td>暂无数据</td></tr></tbody></table></div>');
}
```

### 5. 分页数据结构

```javascript
// 分页数据结构
{
    data: [...],        // 数据数组
    totalCount: 100,    // 总记录数
    page: 1,            // 当前页码
    pageSize: 10        // 每页条数
}
```

### 6. 错误处理

```javascript
error: function (res) {
    getting = false;
    App.showTips('操作失败，请重试！');
}