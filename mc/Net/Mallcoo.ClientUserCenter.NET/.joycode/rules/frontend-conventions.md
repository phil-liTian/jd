# 前端开发规范

## MP后台前端 (Mc.ClientUser.MP.WebSite)

### 技术栈

- jQuery 1.10.2
- Bootstrap 3.x + Metronic Admin主题
- jQuery DataTables (表格)
- Select2 (下拉选择)
- doT.js (客户端模板)
- zTree (树形组件)
- xhEditor (富文本编辑器)
- Dropzone.js / Uploadify (文件上传)
- Bootstrap DatePicker / DateTimePicker / DateRangePicker (日期选择)
- moment.js (日期处理)

### 静态资源结构

```
wwwroot/
├── assets/
│   ├── css/           # 样式文件
│   ├── img/           # 图片
│   ├── plugins/       # 第三方插件(77个)
│   ├── scripts/       # 业务JS(按功能分目录)
│   └── unpkg/         # CDN备用
└── Templet/           # Excel/Zip模板(批量导入用)
```

### JS文件组织

按功能目录组织，与Controller/View目录对应:

```
assets/scripts/
├── app.js              # 全局工具类(App对象)
├── mptools.js           # MP专用工具
├── layoutv2.js          # 菜单/导航
├── member/              # 会员管理JS
│   ├── userlist.js
│   ├── useredit.js
│   └── ...
├── bonus/               # 积分管理JS
├── mallcard/            # 会员卡JS
├── consume/             # 消费JS
└── ...                  # 其他功能模块
```

### JS编码模式 - Revealing Module Pattern

新增页面JS必须遵循此模式:

```javascript
var List = function () {
    var searchData = function (pageIndex) {
        var rqData = {
            pageIndex: pageIndex || 1,
            keyword: $('#txtKeyword').val()
        };
        
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Controller/ActionView",
            success: function (res) {
                $('#list').html(res);
                App.unblockUI(pageContent);
            }
        });
    };

    var handleForm = function () {
        $('#btnSearch').click(function () {
            searchData();
        });
    };

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
        }
    };
}();
```

### 页面加载模式

在cshtml的 `@section scripts` 中动态加载JS:

```html
@section scripts {
<script type="text/javascript">
    Window.appInit = function () {
        Tools.CreateJs(Menu.siteUrl + 'assets/scripts/feature/pagename.js', function () {
            List.init();
        });
    };
</script>
}
```

### AJAX通信模式

#### 列表查询(返回HTML片段)

```javascript
$.ajax({
    type: "POST",
    data: rqData,
    url: "/Controller/ActionView?groupID=" + App.getQueryStringByName('groupID'),
    success: function (res) {
        $('#list').html(res);
    }
});
```

#### 数据操作(返回JSON)

```javascript
$.ajax({
    type: "POST",
    data: rqData,
    url: "/Controller/Action",
    success: function (res) {
        if (res.success) {
            App.showTips("操作成功");
            searchData();
        } else {
            App.showTips(res.msg || "操作失败");
        }
    }
});
```

### Loading状态

```javascript
var pageContent = $('.page-content');
App.blockUI(pageContent, false);   // 显示loading
App.unblockUI(pageContent);         // 隐藏loading
```

### 通知提示

```javascript
App.showTips("消息内容");
```

### 全局工具方法(App对象)

| 方法 | 用途 |
|------|------|
| `App.blockUI(el, center)` | 显示加载遮罩 |
| `App.unblockUI(el)` | 隐藏加载遮罩 |
| `App.showTips(msg)` | 显示通知消息 |
| `App.getQueryStringByName(name)` | 获取URL参数 |
| `App.CreateJs(url, callback)` | 动态加载JS |
| `App.UploadBaseURL` | 上传接口基础URL |
| `App.ImgBaseURL` | 图片基础URL |

### View文件规范

#### List + ListView模式

每个列表功能由两个cshtml组成:
- `List.cshtml` - 搜索表单 + 空容器(完整页面)
- `ListView.cshtml` - 数据表格(PartialView, AJAX加载)

```html
<!-- List.cshtml -->
<div class="search-form">
    <input type="text" id="txtKeyword" />
    <button id="btnSearch">搜索</button>
</div>
<div id="list"></div>

<!-- ListView.cshtml - PartialView -->
<table class="table table-striped">
    <thead>...</thead>
    <tbody>
        @foreach (var item in Model.Items) {
            <tr>...</tr>
        }
    </tbody>
</table>
<!-- 分页控件 -->
```

#### Layout

- 主布局: `Views/Shared/_Layout.cshtml`
- 页面CSS: `@section css { }`
- 页面JS: `@section scripts { }`
- 不要修改_Layout.cshtml，除非是全局性变更

### CSS规范

- 使用Bootstrap 3的栅格系统和组件
- 自定义样式写在 `style-mp.css` 中
- 页面专属样式可内联在cshtml中
- 不引入新的CSS框架
- 不使用CSS预处理器(无Sass/Less构建)

### UI组件使用规范

| 场景 | 组件 |
|------|------|
| 数据表格 | Bootstrap Table + jQuery DataTables |
| 下拉选择 | Select2 |
| 日期选择 | Bootstrap DatePicker / DateTimePicker |
| 日期范围 | Bootstrap DateRangePicker |
| 树形结构 | zTree |
| 文件上传 | Dropzone.js (新功能) / Uploadify (旧功能) |
| 富文本 | xhEditor |
| 模态弹窗 | Bootstrap Modal |
| 颜色选择 | Bootstrap ColorPicker |
| 消息通知 | App.showTips() |

### 缓存破坏

JS/CSS引用添加版本号:
```html
<script src="xxx.js?v=@jsVersion"></script>
```
其中 `jsVersion` 由服务端生成随机数。

---

## Mobile端前端 (Mallcoo.ClientUser.WebAPP)

### 技术栈

- Zepto.js 1.1.6 / jQuery 2.2.4
- FastClick (消除300ms延迟)
- WeUI CSS (微信原生UI)
- jQuery WeUI (WeUI jQuery组件)
- Hammer.js 2.0.6 (手势识别)
- doT.js (模板引擎)
- Mobiscroll (移动端日期选择)
- SCSS (样式预处理)

### 平台检测

```csharp
// 在cshtml中可用的平台变量
@ViewBag.IsFromMp    // 小程序
@ViewBag.IsFromApp   // APP
@ViewBag.IsFromALi   // 支付宝
```

### 微信JSSDK

通过 `jweixin-1.3.2.js` 集成微信JS-SDK。

### 视图结构

```
Views/
├── Shared/     # 布局和共享组件
├── User/       # 用户相关(注册/登录/中心/信息/卡)
├── Checkin/    # 签到
├── Bonus/      # 积分
├── Consume/    # 消费
├── Notice/     # 通知
├── Point/      # 积分商城
├── Right/      # 权益
└── ThirdCallBack/  # 第三方回调
```
