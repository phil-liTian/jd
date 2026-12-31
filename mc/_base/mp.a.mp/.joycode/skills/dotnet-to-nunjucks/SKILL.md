---
name: dotnet-to-nunjucks
description: 将.NET MVC项目（.cshtml文件）转换为前后端分离的Nunjucks模板（.njk文件）的完整流程。当用户需要转换ASP.NET Core项目中的Razor页面、将现有MVC项目进行前后端分离改造、处理.cshtml到.njk的语法转换、创建对应的mock接口。仅仅当提到"项目初始化"需求时，使用当前skill。
---

# .NET MVC 到 Nunjucks 前后端分离转换指南

## 项目初始化

在使用此skill进行转换前，需要先运行初始化脚本将必要的文件复制到项目中：

### 自动初始化（推荐）
当激活此skill时，系统会自动运行初始化脚本，将必要的文件复制到项目相应位置。

### 手动初始化
如果需要手动运行初始化：

```bash
# 运行初始化脚本
python .joycode/skills/dotnet-to-nunjucks/scripts/init_project.py
```

### 复制文件列表
初始化脚本会自动复制以下文件：

- **JavaScript工具文件** → `public/assets/js/`
  - `formatDate.js` - 日期格式化工具
  - `formatImg.js` - 图片路径格式化工具
  - `mc_Pager.js` - 分页组件
  - `nunjucks.min.js` - Nunjucks模板引擎
  - `permissions.js` - 权限控制工具

- **TypeScript插件文件** → `src/plugins/`
  - `nunjucks-build-plugin.ts` - 生产环境Nunjucks插件
  - `nunjucks-dev-plugin.ts` - 开发环境Nunjucks插件
  - `status-dict.ts` - 状态字典工具

- **配置文件** → 项目根目录
  - `vite.config.ts` - Vite配置文件

### 初始化完成后的项目结构
初始化完成后，项目将具备完整的前后端分离开发环境，包括：
- 完整的Vite配置
- Nunjucks模板引擎支持
- 必要的JavaScript工具库
- 开发和生产环境插件

此时可以开始.NET MVC到Nunjucks的转换工作。

## 核心原则

**只做语法转换，不做逻辑优化**
- 保持原有业务逻辑不变
- 仅进行Razor语法到Nunjucks语法的转换
- JavaScript代码保持原样，不做任何优化或重构
- 保持原有的页面结构和组件引入方式

## 转换流程

### 1. 分析源文件结构

在开始转换前，必须先理解项目的结构：

```
源文件位置: mallcoo.mall.core/Mc.Mall.MP.WebSite/
├── Controllers/        # 控制器（入口逻辑）
├── Views/             # Razor视图文件（转换源）
│   ├── Shared/
│   │   └── _Layout.cshtml  # 布局文件
│   ├── ControllerName/
│   │   ├── PageName.cshtml       # 主页面
│   │   └── PageNameView.cshtml # 列表数据视图
└── wwwroot/
    └── assets/          # 静态资源（保持不变）

目标位置: src/templates/
└── ControllerName/
    ├── PageName.njk       # 转换后的模板
    └── (不创建View文件，合并到主模板)
```

### 2. 查看Controller理解数据流

对于每个要转换的页面，必须先查看对应的Controller方法：

**关键信息提取：**
- 方法名称 → 决定模板文件名
- 方法参数 → 决定需要传递给模板的数据
- ViewBag赋值 → 决定模板中可用的变量
- 返回的View → 决定使用哪个.cshtml文件

**示例：**
```csharp
// TuanController.cs
public ActionResult CategoryList(long mallID)
{
    ViewBag.MallID = mallID;
    ViewBag.Title = "分类列表";
    ViewBag.CategoryList = categoryList;
    return View();
}
```

**对应模板变量：**
- `mallID` - 从URL参数获取
- `title` - "分类列表"
- `categoryList` - 需要通过mock接口获取

### 3. 布局文件转换（mallcoo.mall.core/Mc.Mall.MP.WebSite/Views/Shared/_Layout.cshtml → layout.njk）

#### 语法转换对照表

| Razor语法 | Nunjucks语法 | 说明 |
|----------|--------------|------|
| `@ViewBag.Title` | `{{ title }}` | 页面标题 |
| `@RenderBody()` | `{% block content %}{% endblock %}` | 主内容区域 |
| `@RenderSection("css", false)` | `{% block css %}{% endblock %}` | CSS区块 |
| `@RenderSection("scripts", false)` | `{% block scripts %}{% endblock %}` | 脚本区块 |
| `@WebConfig.SiteDomain` | `{{ siteDomain }}` | 站点域名 |
| `@ViewBag.MallId` | `{{ mallID }}` | 商城ID |
| `@version` | `{{ version }}` | 版本号 |
| `@(staticJs)` | `{{ staticJs }}` | 静态JS路径 |

#### 变量替换规则,这里只是一个示例, 需要按实际layout.cshtml中的结构处理，保持一致！保持一致！不要丢内容

**C#变量转换：**
```javascript
// Razor
var Menu = {
    siteUrl: '@(WebConfig.SiteDomain)',
    mallID: @(ViewBag.MallId == null ? 0 : ViewBag.MallId),
    $SiteDomain_Res: '@(WebConfig.SiteDomain_Res)'
};

// Nunjucks
var Menu = {
    siteUrl: '{{ SiteDomain }}',
    mallID: {{ MallId }},
    $SiteDomain_Res: '{{ SiteDomain_Res }}'
};
```
需要注意的是，layout中的变量 需要跟src/plugins中暴露出来的变量保持一致, 这时候应该是需要修改plugins插件中的内容，删除layout中没有用到变量.src/plugins/nunjucks-dev-plugin.ts;src/plugins/nunjucks-build-plugin.ts都要做相应调整。

#### 环境变量精简规则

在调整环境变量时，应该只保留插件中实际使用到的变量，删除未使用的变量以精简配置：

1. **分析插件代码**：查看 `src/plugins/nunjucks-build-plugin.ts` 中使用到的环境变量
2. **保留必需变量**：只保留插件中实际引用的变量，例如：
   - VITE_Site_API_Home
   - VITE_DynamicImagePath
   - VITE_SiteDomain_Res
   - VITE_SiteDomain_MP
   - 等其他在插件代码中出现的变量
3. **删除未使用变量**：删除所有在插件代码中未引用的变量，避免配置冗余
4. **保持变量命名一致**：确保环境变量名与插件中引用的名称完全一致

这样可以确保环境变量文件保持最小化，只包含实际需要的配置项。

#### 插件变量对比和清理注意事项

在维护 `nunjucks-dev-plugin.ts` 和 `layout.njk` 时，需要定期检查变量使用情况：

1. **变量使用分析**：对比插件中定义的所有变量与 layout.njk 模板中实际使用的变量
2. **删除未使用变量**：删除插件中定义但在 layout.njk 中未引用的变量，例如：
   - `SiteDomain_PQRTransferUrl` - 未在 layout.njk 中使用
   - `SiteDomain_BIService` - 未在 layout.njk 中使用
   - `Site_Commpage` - 未在 layout.njk 中使用
   - `Brand_Service` - 未在 layout.njk 中使用
   - `ParkDiscount_Service` - 未在 layout.njk 中使用
   - `PMS_Service` - 未在 layout.njk 中使用
   - `Park_Discount` - 未在 layout.njk 中使用
   - `OssUrl` - 未在 layout.njk 中使用
   - `DynamicDefaultSrc2` - 未在 layout.njk 中使用
   - `TaobaoIsvAppID` - 未在 layout.njk 中使用
   - `TaobaoIsvAppID_Sand` - 未在 layout.njk 中使用
   - `IsTaobaoSand` - 未在 layout.njk 中使用
   - `MeituanIsvAppKey` - 未在 layout.njk 中使用
   - `AuthDomain` - 未在 layout.njk 中使用
   - `ActSessionMallIDList` - 未在 layout.njk 中使用
   - `ActvityV1MallIDList` - 未在 layout.njk 中使用
   - `IndexFSMallIDList` - 未在 layout.njk 中使用
   - `VipQueueMallIDList` - 未在 layout.njk 中使用
   - `currentTime` - 未在 layout.njk 中使用
   - `Dict` - 未在 layout.njk 中使用

3. **保留必需变量**：确保以下变量保留，因为 layout.njk 中实际使用：
   - `title`, `isMall`, `isIndex`, `version`, `environmentVersion`
   - `SiteDomain_Res`, `SiteDomain_MP`, `SiteDomain_PMSN`, `SiteDomain_Passport`, `SiteDomain_Current`, `SiteDomain_MPAuth`, `SiteDomain_CardVoucherMP`, `SiteDomain_SPLapp`, `SiteDomain_UserCenter`, `Site_AppletsUrl`, `Site_API_Home`, `SiteDomain_ClientUserMP`
   - `UploadBasePath`, `VideoFilePath`, `DynamicImagePath`, `DynamicImgFolder`, `DynamicDefaultSrc`
   - `AppID`
   - `currentPagesUrl`, `mgroupID`, `mallID`, `shopID`

4. **定期维护**：随着项目发展，定期检查并清理未使用的变量，保持插件代码整洁高效


#### 必须添加的JavaScript引用
在layout.njk中必须包含以下三个引用：
```nunjucks
<script src="/a/vip/assets/js/formatImg.js" type="text/javascript"></script>
<script src="/a/vip/assets/js/mc_Pager.js" type="text/javascript"></script>
<script src="/a/vip/assets/js/permissions.js" type="text/javascript"></script>
<script src="/a/vip/assets/js/nunjucks.min.js" type="text/javascript"></script>
```

<!-- #### data-href链接处理

在layout模板中添加data-href点击事件处理：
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
``` -->

### 创建.env文件
env中的环境变量需要跟layout中menu变量保持一一对应关系，多余的变量在env中就不用定义了！

appsettings.product.json -> .env.production
appsettings.Development.json -> .env.development
保留一级key-value，主要是域名类的k-v, 变量均以VITE_开头
不要合并任何k-v,保持原来的大小写
如果环境变量中还有其他变量，则这个环境变量去掉

注意
在开发环境，解决本地开发路由菜单请求的问题，使用proxy代理请求

### 环境变量转换规则
1. 从 appsettings.json 提取配置到 .env.development
2. 从 appsettings.product.json 提取配置到 .env.production
3. 添加 VITE_ 前缀，保持原有大小写不变
4. 移除 MongoDB 相关配置（前端不需要）
5. 添加 NODE_ENV 基础配置

忽略字段有：Mongo相关、Dependency、RabbitMQ_TraceLogs、EnvironmentType以及嵌套结构

这点需特别注意：
修改 nunjucks-dev-plugin.ts和 nunjucks-build-plugin.ts中的变量跟 env中的变量保持一致,这里只要改变量取值逻辑，确保取的值都是env中定义的变量，映射关系跟_layout.cshtml保持一致 其它内容不要改动

### 4. 页面模板转换规则

#### 4.1 文件命名规则

**模板文件名必须与Controller方法名完全一致：**

| Controller方法 | 模板文件名 | 原视图文件 |
|--------------|-----------|----------|
| `CategoryList` | `CategoryList.njk` | `Tuan/CategoryList.cshtml` |
| `CategoryEdit` | `CategoryEdit.njk` | `Tuan/CategoryEdit.cshtml` |
| `TuanList` | `TuanList.njk` | `Tuan/TuanList.cshtml` |

**注意：** 不再创建单独的xxxView.njk文件，列表数据视图逻辑合并到主模板中。

#### 4.2 核心语法转换

**三元运算符转换：**

Nunjucks不支持JavaScript风格的三元运算符，必须转换为if-else：

```html
<!-- 错误 -->
<div>{{ condition ? '是' : '否' }}</div>

<!-- 正确 -->
<div>
    {% if condition %}
        是
    {% else %}
        否
    {% endif %}
</div>
```

**变量输出转换：**
```csharp
// Razor
@ViewBag.Title
@item.ID
@item.Name

// Nunjucks
{{ title }}
{{ item.id }}
{{ item.name }}
```

**条件判断转换：**
```csharp
// Razor
@if (item.IsActive)
{
    <span>激活</span>
}
else
{
    <span>禁用</span>
}

// Nunjucks
{% if item.isActive %}
    <span>激活</span>
{% else %}
    <span>禁用</span>
{% endif %}
```

**循环处理转换：**
```csharp
// Razor
@foreach (var item in list)
{
    <div>@item.Name</div>
}

// Nunjucks
{% for item in list %}
    <div>{{ item.name }}</div>
{% endfor %}
```

**JavaScript数组方法处理：**

Nunjucks不支持JavaScript的数组方法（some、find、map、filter等），必须使用原生循环：

```html
<!-- 错误 -->
{% if list.some(x => x.id == targetId) %}

<!-- 正确 -->
{% set found = false %}
{% for item in list %}
    {% if item.id == targetId %}
        {% set found = true %}
    {% endif %}
{% endfor %}
{% if found %}
```

#### 4.3 列表页面转换

对于列表页面（如CategoryList.njk），需要处理以下内容：

**1. 搜索表单区域：**
- 保持原有HTML结构和CSS类名
- 将Razor语法转换为Nunjucks语法
- 静态数据（如下拉选项）通过mock接口加载

**2. 列表数据容器：**
```html
<div class="form-body" id="divList">
    <div id="pageContainer"></div>
</div>
```

**3. 列表模板定义：**
```html
<script type="text/template" id="CategoryListTemplate">
{% raw %}
    <table class="table table-striped table-bordered table-hover">
        <thead>
            <tr>
                <th>ID</th>
                <th>名称</th>
                <th>状态</th>
                <th>操作</th>
            </tr>
        </thead>
        <tbody id="tbCategoryList">
            {% for item in data %}
            <tr>
                <td>{{ item.id }}</td>
                <td>{{ item.name }}</td>
                <td>
                    {% if item.status == 1 %}
                        <span class="label label-success">正常</span>
                    {% elif item.status == 0 %}
                        <span class="label label-warning">冻结</span>
                    {% else %}
                        <span class="label label-danger">删除</span>
                    {% endif %}
                </td>
                <td>
                    <a href="javascript:void(0)" onclick="CategoryList.edit({{ item.id }})">编辑</a>
                </td>
            </tr>
            {% endfor %}
        </tbody>
    </table>
{% endraw %}
</script>
```

**4. JavaScript逻辑调整：**

```javascript
window.appInit = function () {
    // 从URL获取mallID
    var mallID = Tools.GetParam('mallID');
    if (mallID) {
        document.getElementById('mallID').value = mallID;
    }
    
    // 加载列表处理JS
    Tools.CreateJs('/a/tuan/assets/scripts/tuan/categoryList.js', function () {
        List.init();
    });
};
```

#### 4.4 编辑页面转换

对于编辑页面（如CategoryEdit.njk），需要使用模板渲染方式：

**1. 创建模板容器：**
```html
<!-- 模板内容（隐藏） -->
<script type="text/template" id="categoryEditTemplate">
{% raw %}
    <div class="row">
        <div class="col-md-12">
            <div class="portlet box green">
                <div class="portlet-title">
                    <div class="caption"><i class="icon-user"></i>{{ title }}</div>
                </div>
                <div class="portlet-body form">
                    <form id="formCategory" class="form-horizontal" action="#">
                        <input id="mallID" name="MallID" type="hidden" value="{{ mallID }}" />
                        <input id="id" name="ID" type="hidden" value="{{ category.id }}" />
                        
                        <div class="form-body">
                            <div class="form-group">
                                <label class="control-label col-md-3">分类名称</label>
                                <div class="col-md-4">
                                    <input type="text" name="Name" class="form-control" value="{{ category.name }}" />
                                </div>
                            </div>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    </div>
{% endraw %}
</script>

<!-- 渲染容器 -->
<div id="categoryEditContainer"></div>
```

**2. JavaScript数据加载：**
```javascript
window.appInit = function () {
    // 从URL获取mallID和id
    var mallID = Tools.GetParam('mallID');
    var id = Tools.GetParam('id');
    
    // 先加载接口数据
    fetch('/api-mock/mp/Tuan/CategoryEditInit?mallID=' + mallID + '&id=' + id)
        .then(res => res.json())
        .then(data => {
            if (data.m === 1 && data.d) {
                // 准备模板数据
                var templateData = {
                    title: data.d.id > 0 ? '编辑分类' : '新增分类',
                    mallID: data.d.mallID,
                    category: data.d.category || {},
                    categoryList: data.d.categoryList || []
                };
                
                // 获取模板内容
                var template = $('#categoryEditTemplate').html();
                const result = nunjucks.renderString(template, templateData);
                
                // 将渲染结果插入到页面容器
                $('#categoryEditContainer').html(result);
                
                // 继续初始化业务组件
                initEditorAndComponents();
            }
        })
        .catch(err => {
            console.error('加载初始化数据失败:', err);
            // 即使失败也继续初始化
            initEditorAndComponents();
        });
};

function initEditorAndComponents() {
    // 加载编辑页面JS
    Tools.CreateJs('/a/tuan/assets/scripts/tuan/categoryEdit.js', function () {
        Edit.init();
    });
}
```

### 5. Mock接口创建

对于每个需要数据的页面，必须在`mock/`目录下创建对应的mock接口。

#### 5.1 接口返回数据格式

**列表数据格式：**
```typescript
{
    m: 1,
    e: '',
    d: {
        data: pageData,        // 数据数组
        totalCount: 100,       // 总记录数
        page: 1,              // 当前页
        pageSize: 10           // 每页条数
    },
}
```

**编辑页面数据格式：**
```typescript
{
    e: '',
    m: '',
    d: {
        category: {
            id: 1,
            name: '美食餐饮',
            weight: 100,
            status: 1
        },
        categoryList: [...]
    },
}
```

#### 5.2 接口命名规则

| 页面类型 | 接口路径 | Mock文件名 |
|---------|---------|----------|
| 列表页面 | `/api-mock/mp/Tuan/CategoryList` | `tuan-category-list.ts` |
| 列表数据 | `/api-mock/mp/Tuan/CategoryListView` | `tuan-category-list-view.ts` |
| 编辑页面 | `/api-mock/mp/Tuan/CategoryEditInit` | `tuan-category-edit-init.ts` |
| 编辑保存 | `/api-mock/mp/Tuan/DoEditCategory` | `tuan-do-edit-category.ts` |

#### 5.3 Mock接口示例

```typescript
import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Tuan/CategoryListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mallID, keyword } = body;
      
      // 模拟数据
      const mockData = [
        { id: 1, name: '美食餐饮', tuanCount: 15, weight: 100, status: 1 },
        { id: 2, name: '时尚购物', tuanCount: 20, weight: 90, status: 1 },
        { id: 3, name: '休闲娱乐', tuanCount: 8, weight: 80, status: 0 },
      ];
      
      return {
        code: 0,
        Message: 'success',
        Data: {
          data: mockData,
          totalCount: mockData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },
] as MockMethod[];
```

### 6. 接口路径转换规则

**规则：** 所有AJAX请求接口路径前添加`/api-mock/mp`前缀

| 原路径 | 新路径 |
|--------|--------|
| `/Tuan/CategoryListView` | `/api-mock/mp/Tuan/CategoryListView` |
| `/Tuan/DoEditCategory` | `/api-mock/mp/Tuan/DoEditCategory` |
| `/Order/OrderListView` | `/api-mock/mp/Order/OrderListView` |

### 7. 静态资源路径调整

**路径前缀规则：** 所有`/assets/`路径改为`/a/vip/assets/`或`/a/tuan/assets/`

**JavaScript引入调整：**
```html
<!-- 转换前 -->
<script type="text/javascript">
    window.appInit = function () {
        Tools.CreateJs(Menu.siteUrl + 'assets/scripts/tuan/categoryList.js', function () {
            List.init();
        });
    }
</script>

<!-- 转换后 -->
<script type="text/javascript">
    window.appInit = function () {
        Tools.CreateJs('/a/tuan/assets/scripts/tuan/categoryList.js', function () {
            List.init();
        });
    }
</script>
```

### 8. 权限系统处理

**使用data属性控制权限：**
```html
<!-- 直接在按钮元素上添加权限属性 -->
<a href="javascript:void(0);"
   class="btn default btn-xs black"
   data-permission-cell
   data-permission="CategoryEdit"
   onclick="List.edit({{ item.id }});">
   <i class="icon-edit"></i>编辑
</a>
```

**JavaScript中统一处理：**
```javascript
function renderTable() {
    // 渲染表格数据...
    
    // 处理权限控制
    $('[data-permission-cell]').each(function() {
        var $element = $(this);
        var permission = $element.data('permission');
        if (permission) {
            checkPermission([permission], $element[0]);
        }
    });
}
```

### 9. 路由跳转处理

**路由路径前缀：** 所有`/Controller/Action`路径改为`/a/vip/Controller/Action`或`/a/tuan/Controller/Action`

**data-href处理：** 使用layout中的handleDataHrefClick函数自动添加.html后缀

### 10. 特殊组件处理

#### 10.1 make-switch组件

如果模板中使用了bootstrap-switch的`make-switch` class，需要在模板渲染后动态引入插件：

```javascript
// 将渲染结果插入到页面容器
$('#editContainer').html(result);

// 动态引入 bootstrap-switch 插件
Tools.CreateJs('https://i0.mallcoo.net/public/cms/mp/plugins/bootstrap-switch/static/js/bootstrap-switch.min.js', function() {
    // 初始化保存按钮事件
    initSaveButton();
});
```

#### 10.2 下拉列表数据加载

对于下拉选项，通过JavaScript动态加载：

```javascript
function loadCategoryList() {
    $.ajax({
        type: "POST",
        url: "/api-mock/mp/Tuan/GetCategoryList",
        data: {},
        success: function(res) {
            if (res && res.d && res.d.data) {
                var categories = res.d.data;
                var select = document.getElementById('categorySelect');
                
                // 清空现有选项（保留"请选择"）
                select.innerHTML = '<option value="">请选择</option>';
                
                // 添加选项
                for (var i = 0; i < categories.length; i++) {
                    var option = document.createElement('option');
                    option.value = categories[i].id;
                    option.textContent = categories[i].name;
                    select.appendChild(option);
                }
            }
        },
        error: function() {
            console.error('加载分类列表失败');
        }
    });
}
```

### 拉出mallcoo.mall.core/Mc.Mall.MP.WebSite/Views中待处理页面,在根目录创建一个TODO.md, 后续我会根据这个文档更新处理页面进度

### package.json增加script脚本

```json
// ...
"scripts": {
  // ...
  "start": "npm run dev",
  "build:product": "vite build"
}
```

### 因为是vite

### 11. 注意事项

**必须遵循的原则：**
1. **不做逻辑优化** - 只做语法转换，保持原有业务逻辑
2. **变量名大小写** - C# PascalCase转为JavaScript camelCase
3. **三元运算符** - 必须转换为if-else语法
4. **数组方法** - 不支持JS数组方法，使用原生循环
5. **接口前缀** - 所有AJAX接口添加`/api-mock/mp`前缀
6. **静态资源** - 路径添加`/a/vip/`或`/a/tuan/`前缀
7. **列表视图** - 不创建单独的xxxView.njk文件
8. **权限控制** - 使用data属性，避免内联脚本
9. **模板渲染** - 编辑页面使用Nunjucks客户端渲染
10. **错误处理** - 必须处理接口异常情况

**常见错误：**
- 忘记将Razor的`@`符号转换为Nunjucks的`{{ }}`或`{% %}`
- 使用了JavaScript的三元运算符
- 使用了JavaScript数组方法（some、find等）
- 接口路径忘记添加`/api-mock/mp`前缀
- 静态资源路径未调整前缀
- 编辑页面未使用模板渲染方式

**验证检查清单：**
- [ ] 模板文件名与Controller方法名一致
- [ ] 所有Razor语法已转换为Nunjucks语法
- [ ] 所有接口路径添加了`/api-mock/mp`前缀
- [ ] 所有静态资源路径添加了前缀
- [ ] 列表页面定义了Nunjucks模板
- [ ] 编辑页面使用了模板渲染
- [ ] 创建了对应的mock接口
- [ ] 处理了权限控制
- [ ] JavaScript加载路径正确
- [ ] 外链的js中逻辑调整是否正确
- [ ] 没有使用JS数组方法或三元运算符