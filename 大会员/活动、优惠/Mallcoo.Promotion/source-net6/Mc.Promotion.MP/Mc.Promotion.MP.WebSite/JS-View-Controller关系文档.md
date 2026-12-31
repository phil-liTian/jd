# JavaScript - View - Controller 关系文档

## 概述

本文档详细说明 Mc.Promotion.MP.WebSite 模块中前端 JavaScript、View（.cshtml）和 Controller 之间的关系和数据流。

---

## 关系映射表

| View 文件 | JavaScript 文件 | 初始 Controller Action | AJAX 端点 (JS → Controller) |
|-----------|-----------------|------------------------|----------------------------|
| `Activity/ActivityEdit.cshtml` | `activity/activityedit.js` | `ActivityController.ActivityEdit(id?, mallID)` | `DoActivityEdit`, `GetPromotionCategoryList`, `GetMemberCard`, `GetPromotionSessionList`, `DeleteActSession` |
| `Activity/SignList.cshtml` | `activity/signlist.js` | `ActivityController.SignList()` | `SignListView`, `ExportSign`, `ChangeEnabledStatus_MAR`, `ChangeDisabledStatus_MAR` |
| `Activity/OrderList.cshtml` | `activity/orderlist.js` | `ActivityController.OrderList()` | `OrderListView`, `OrderLogListView`, `ExportOrderList`, `ReplenishOrRetreatCoupon` |
| `Activity/RefundOrderList.cshtml` | `activity/refundorderlist.js` | `ActivityController.RefundOrderList()` | `RefundOrderListView`, `RefundOrderLogListView`, `RetreatGoods`, `RefundAuditPass` |
| `Activity/MerchantList.cshtml` | `activity/merchantList.js` | `ActivityController.MerchantList()` | `MerchantListView`, `ChangeMerchant`, `ChangeRemarkt` |
| `Promotion/MallPromList.cshtml` | `promotion/mallpromlist.js` | `PromotionController.MallPromList(mallID)` | `MallPromListView`, `ChangeEnabledStatus`, `DeletePromotion`, `ChangeRank` |
| `Promotion/PromotionEdit.cshtml` | `promotion/mallpromedit.js` | `PromotionController.PromotionEdit(id?, mallID)` | `DoMallPromEdit`, `GetPromotionCategoryList` |
| `Promotion/PromotionCategoryList.cshtml` | `promotion/promotioncategorylist.js` | `PromotionController.PromotionCategoryList()` | `GetPromotionCategoryList_JSTree`, `DoPromotionCategoryEdit`, `PromotionCategoryDelete` |
| `Promotion/PromotionSignFieldList.cshtml` | `promotion/promotionsignfieldlist.js` | `PromotionController.PromotionSignFieldList()` | `PromotionSignFieldListView`, `PromotionSignFieldDoEdit` |
| `Promotion/ReceiveList.cshtml` | `promotion/promotionreceivelist.js` | `PromotionController.ReceiveList()` | `ReceiveListView`, `ExportReceiveList` |
| `PpreferentialConfig/Index.cshtml` | `preferentialconfig/Index.js` | `PpreferentialConfigController.Index()` | `IndexView`, `SetDiscountSet` |
| `PpreferentialConfig/ConfigEdit.cshtml` | `preferentialconfig/configedit.js` | `PpreferentialConfigController.CouponDeduction()` | `GetCouponConfig`, `EditCouponRightsSet` |

---

## 数据流图

### 1. 初始页面加载流程

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                           初始页面加载                                        │
└─────────────────────────────────────────────────────────────────────────────┘

用户请求                    Controller                     View                      JavaScript
    │                           │                            │                            │
    │  GET /Activity/ActivityEdit?id=123&mallID=1           │                            │
    ├──────────────────────────►│                            │                            │
    │                           │                            │                            │
    │                           │ 查询数据库 (MongoDB)        │                            │
    │                           │ - PromotionRepo.GetAsync() │                            │
    │                           │ - PromotionSessionRepo     │                            │
    │                           │                            │                            │
    │                           │ 填充 ViewBag:              │                            │
    │                           │ ├── ViewBag.promotion      │                            │
    │                           │ ├── ViewBag.mallID         │                            │
    │                           │ ├── ViewBag.RewardPlanList │                            │
    │                           │ └── ViewBag.FlagId         │                            │
    │                           │                            │                            │
    │                           │ Return View()              │                            │
    │                           ├───────────────────────────►│                            │
    │                           │                            │                            │
    │                           │                            │ 渲染 HTML:                 │
    │                           │                            │ ├── 表单字段               │
    │                           │                            │ ├── 隐藏输入               │
    │                           │                            │ └── @section scripts       │
    │                           │                            │                            │
    │                           │                            │ 加载 Layout:               │
    │                           │                            │ ├── jQuery, Bootstrap      │
    │                           │                            │ ├── mptools.js, app.js     │
    │                           │                            │ └── 初始化 Menu 对象       │
    │                           │                            │                            │
    │                           │                            │ 执行 @section scripts      │
    │                           │                            ├───────────────────────────►│
    │                           │                            │                            │
    │                           │                            │         Tools.CreateJs() 加载│
    │                           │                            │         activityedit.js    │
    │                           │                            │                            │
    │                           │                            │         Edit.init()        │
    │                           │                            │         ├── LoadCategory() │
    │                           │                            │         ├── initImages()   │
    │                           │                            │         └── initUpdate()   │
    │                           │                            │                            │
    │  渲染完成页面              │                            │                            │
    │◄──────────────────────────┼────────────────────────────┼────────────────────────────┤
```

### 2. 用户交互 → AJAX → Controller → 响应流程

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                           用户交互流程                                        │
└─────────────────────────────────────────────────────────────────────────────┘

用户操作                   JavaScript                   Controller                  数据库
    │                           │                            │                          │
    │  点击"保存"按钮           │                            │                          │
    ├──────────────────────────►│                            │                          │
    │                           │                            │                          │
    │                           │ 验证表单                   │                          │
    │                           │ form.validate().form()     │                          │
    │                           │                            │                          │
    │                           │ 收集表单数据:               │                          │
    │                           │ ├── form.serializeObject() │                          │
    │                           │ ├── PromotionData 对象     │                          │
    │                           │ ├── rewardPlanData         │                          │
    │                           │ └── strArticle (富文本)    │                          │
    │                           │                            │                          │
    │                           │ POST /Activity/DoActivityEdit                       │
    │                           │ {                          │                          │
    │                           │   postData: JSON.stringify,│                          │
    │                           │   rewardPlanData: JSON,    │                          │
    │                           │   strArticle: encoded      │                          │
    │                           │ }                          │                          │
    │                           ├───────────────────────────►│                          │
    │                           │                            │                          │
    │                           │                            │ [ValidateInput(false)]   │
    │                           │                            │ [CheckPermission]        │
    │                           │                            │                          │
    │                           │                            │ 反序列化 JSON            │
    │                           │                            │                          │
    │                           │                            │ 业务逻辑:                │
    │                           │                            │ ├── 验证数据            │
    │                           │                            │ ├── XSS 过滤            │
    │                           │                            │ ├── 插入/更新 MongoDB   │
    │                           │                            │ └── 更新 Redis 缓存     │
    │                           │                            │                          │
    │                           │                            │ 返回 JSON:               │
    │                           │                            │ {success: true/false,   │
    │                           │                            │  err: "message"}        │
    │                           │◄───────────────────────────┤                          │
    │                           │                            │                          │
    │                           │ 处理响应:                   │                          │
    │                           │ if (res.success) {         │                          │
    │                           │   App.showTips("成功")     │                          │
    │                           │   跳转到列表页              │                          │
    │                           │ } else {                   │                          │
    │                           │   App.showTips(res.err)    │                          │
    │                           │ }                          │                          │
    │                           │                            │                          │
    │  显示结果给用户            │                            │                          │
    │◄──────────────────────────┤                            │                          │
```

### 3. 表单提交流程

```
┌──────────────────┐     ┌──────────────────┐     ┌──────────────────┐     ┌──────────────────┐
│   View (.cshtml) │     │   JavaScript     │     │   Controller     │     │   Database       │
└────────┬─────────┘     └────────┬─────────┘     └────────┬─────────┘     └────────┬─────────┘
         │                        │                        │                        │
         │  表单含隐藏字段         │                        │                        │
         │  <form id="form">      │                        │                        │
         │  <input id="ID">       │                        │                        │
         │  <input id="MallID">   │                        │                        │
         │                        │                        │                        │
         │  用户填写表单           │                        │                        │
         │                        │                        │                        │
         │  点击"保存"             │                        │                        │
         ├───────────────────────►│                        │                        │
         │                        │                        │                        │
         │                        │ 1. 客户端验证           │                        │
         │                        │    - 必填字段检查       │                        │
         │                        │    - 格式校验          │                        │
         │                        │    - XSS 过滤         │                        │
         │                        │                        │                        │
         │                        │ 2. 序列化表单          │                        │
         │                        │    var PromotionData = │                        │
         │                        │    form.serializeObject()                      │
         │                        │                        │                        │
         │                        │ 3. 附加数据            │                        │
         │                        │    - 富文本内容        │                        │
         │                        │    - 上传数据          │                        │
         │                        │    - 场次数据          │                        │
         │                        │                        │                        │
         │                        │ 4. AJAX POST          │                        │
         │                        ├───────────────────────►│                        │
         │                        │                        │                        │
         │                        │                        │ 1. XSS 验证            │
         │                        │                        │    (HtmlSanitizer)     │
         │                        │                        │                        │
         │                        │                        │ 2. 权限检查            │
         │                        │                        │    [CheckPermission]   │
         │                        │                        │                        │
         │                        │                        │ 3. 反序列化 JSON       │
         │                        │                        │                        │
         │                        │                        │ 4. 业务逻辑            │
         │                        │                        ├───────────────────────►│
         │                        │                        │                        │
         │                        │                        │    MongoDB 操作        │
         │                        │                        │    - 插入/更新         │
         │                        │                        │    - Redis 缓存        │
         │                        │                        │                        │
         │                        │                        │◄───────────────────────┤
         │                        │                        │                        │
         │                        │                        │ 5. 返回 JSON 结果      │
         │                        │◄───────────────────────┤                        │
         │                        │                        │                        │
         │                        │ 6. 更新 UI             │                        │
         │                        │    - 显示成功/失败     │                        │
         │                        │    - 必要时跳转        │                        │
         │                        │                        │                        │
         │◄───────────────────────┤                        │                        │
```

---

## 关键集成点代码示例

### 1. JavaScript 文件引用模式

**在 View 中 (ActivityEdit.cshtml):**

```cshtml
@section scripts
{
    <script type="text/javascript">
        Window.appInit = function () {
            Tools.CreateJs(Menu.siteUrl + 'assets/scripts/activity/activityedit.js', function () {
                Edit.init();
            });
        }
    </script>
}
```

**在 Layout 中 (_Layout.cshtml):**

```cshtml
<script type="text/javascript">
    jQuery(document).ready(function () {
        Menu.init();  // 初始化 Menu 对象并调用 Window.appInit()
    });
</script>
```

### 2. 数据传递: Controller → View → JavaScript

**Controller (ActivityController.cs):**

```csharp
public async Task<ActionResult> ActivityEdit(long? id, long mallID)
{
    // ... 业务逻辑 ...
    
    // 填充 ViewBag 数据
    ViewBag.mallID = Identity.MallID;
    ViewBag.mallName = Identity.MallName;
    ViewBag.promotion = model;                    // 复杂对象
    ViewBag.RewardPlanList = rewardPlanList;      // 对象列表
    ViewBag.ActSession = actSession;              // 场次数据
    ViewBag.FlagId = Guid.NewGuid().ToString();   // 唯一标识
    
    return View();
}
```

**View (ActivityEdit.cshtml) - 直接数据注入:**

```cshtml
@{
    var promotion = ViewBag.promotion as Mc.Promotion.ActivityEntity.Promotion;
    var rewardPlanList = ViewBag.RewardPlanList as List<VoucherBonusViewModel>;
}

<!-- JavaScript 访问的隐藏字段 -->
<input id="ID" name="ID" type="hidden" value="@(promotion.ID)" />
<input id="MallID" name="MallID" type="hidden" value="@ViewBag.mallID" />
<input id="FlagID" name="FlagID" type="hidden" value="@(ViewBag.FlagId)" />

<!-- 带初始值的表单字段 -->
<input id="Name" name="Name" type="text" value="@promotion.Name" />
```

**JavaScript (activityedit.js) - 读取数据:**

```javascript
var LoadCategory = function () {
    var PostData = {};
    PostData.mallID = $("#MallID").val();      // 从隐藏字段获取
    PostData.usedForType = $('#usedForType').val();
    
    $.ajax({
        type: "POST",
        data: PostData,
        url: Menu.$Domain_Port_Url + "/Promotion/GetPromotionCategoryList/",
        success: function (res) {
            // 填充下拉框
            $(res.data).each(function (index, item) {
                // 构建选项...
            });
        }
    });
};
```

### 3. Menu 对象初始化 (域名 URLs)

**在 Layout 中 (_Layout.cshtml):**

```cshtml
<script type="text/javascript">
    var Menu = {
        $Domain_Port_Url: '@(WebConfig.Domain_Port_Url)',
        $SiteDomain_Res: '@(WebConfig.SiteDomain_Res)',
        $SiteDomain_MP: '@(WebConfig.SiteDomain_MP)',
        $SiteDomain_PMSN: '@(WebConfig.SiteDomain_PMSN)',
        $SiteDomain_Passport: '@(WebConfig.SiteDomain_Login)',
        siteUrl: '@(WebConfig.SiteDomain_Current)',
        MpSiteUrl: '@(WebConfig.SiteDomain_MP)a/',
        siteUrl_Menu: '@(WebConfig.SiteDomain_MPAuth)',
        currentPagesUrl: '@(ViewBag.currentPagesUrl)',
        mgroupID: @(ViewBag.mgroupID == null ? 0 : ViewBag.mgroupID),
        mallID: @(ViewBag.mallID == null ? 0 : ViewBag.mallID),
        shopID: @(ViewBag.shopID == null ? 0 : ViewBag.shopID),
        
        init: function () {
            App.init();
            // 初始化代码...
            if (typeof Window.appInit === 'function') {
                Window.appInit();
            }
        }
    };
</script>
```

### 4. AJAX 表单提交模式

**JavaScript (activityedit.js):**

```javascript
var postData = function () {
    // 验证表单
    if (form.validate().form()) {
        $("#btn_Save").attr("disabled", "disabled").text("数据提交中...");
        
        // 序列化表单数据
        var PromotionData = form.serializeObject();
        
        // 富文本 XSS 过滤
        var strArticle = encodeURIComponent(
            window.filterXSSVal($("#txtArticle").xheditor().getSource())
        );
        
        // 构建请求对象
        var postDataObj = {
            postData: encodeURIComponent(JSON.stringify(PromotionData)),
            rewardPlanData: encodeURIComponent(rewardPlanData),
            strArticle: strArticle,
            pact: PromotionData.Pact,
            signFieldData: encodeURIComponent(JSON.stringify(wriArr)),
            actSessionData: encodeURIComponent(JSON.stringify(actSession)),
            mallID: Tools.GetParam("mallid")
        };
        
        // AJAX 调用
        $.ajax({
            type: "Post",
            data: postDataObj,
            url: Menu.$Domain_Port_Url + "/Activity/DoActivityEdit/",
            success: function (res) {
                $("#btn_Save").removeAttr("disabled").text("保存");
                if (res.success) {
                    App.showTips("保存成功");
                    setTimeout(function () {
                        window.location.href = Menu.$Domain_Port_Url + 
                            '/Promotion/ActivityList?mallid=' + Tools.GetParam("mallid");
                    }, 2000);
                } else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                $("#btn_Save").removeAttr("disabled").text("保存");
                App.showTips("网络异常，请重试");
            }
        });
    }
};
```

**Controller (ActivityController.cs):**

```csharp
[HttpPost]
[CheckPermission(PermissionList.PromotionEdit)]
[ValidateInput(false)]  // 禁用请求验证以支持富文本
public async Task<JsonResult> DoActivityEdit(
    string postData, 
    string rewardPlanData, 
    string strArticle, 
    string actSessionData, 
    long mallID = 0)
{
    try
    {
        // 解码并反序列化
        strArticle = HttpUtility.UrlDecode(strArticle, Encoding.UTF8);
        var model = JsonConvert.DeserializeObject<ActEntity>(postData);
        
        // 富文本 XSS 过滤
        strArticle = CommonBLL.AnitXssForRichText(strArticle);
        
        // 业务逻辑...
        await promotionRepo.UpdateAsync(model.ID, model);
        
        return Json(new { success = true, err = "" });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, err = ex.Message });
    }
}
```

---

## 错误处理

### 客户端错误处理

```javascript
// JavaScript (mallpromlist.js)
var getPromotionList = function (pageIndex) {
    var pageContent = $('#divList');
    App.blockUI(pageContent, false);  // 显示加载遮罩
    
    $.ajax({
        type: "POST",
        data: postData,
        url: Menu.$Domain_Port_Url + "/Promotion/MallPromListView",
        success: function (res) {
            App.unblockUI(pageContent);
            if (res != null && res != "") {
                $('#divList').html(res);
            } else {
                $('#divList').html("暂无数据");
            }
        },
        error: function (res) {
            App.unblockUI(pageContent);
            App.showTips("获取列表异常，" + res.responseText);
        }
    });
};
```

### 服务端错误处理

```csharp
// Controller (BaseController.cs)
public virtual JsonResult JsonSuccess(string msg = "操作成功", object obj = null)
{
    return Json(new { Code = 200, data = obj, msg = msg });
}

public virtual JsonResult JsonError(string msg = "操作失败", int code = 400, object obj = null)
{
    return Json(new { Code = code, data = obj, msg = msg });
}
```

---

## 通用模式

### 1. JSON 响应模式

所有 AJAX 响应遵循一致格式:

```javascript
// 成功
{ success: true, err: "", data: {...} }

// 失败
{ success: false, err: "错误信息", data: null }
```

### 2. 局部视图模式（用于 AJAX 列表）

```csharp
// Controller 返回局部视图
public async Task<ActionResult> MallPromListView(...)
{
    var list = await promotionRepo.GetList(...);
    ViewBag.PromotionList = list;
    ViewBag.pager = new Pager().GetJumperForAjax(...);
    
    return View();  // 返回 MallPromListView.cshtml（局部视图）
}

// JavaScript 加载到容器
$('#divList').html(res);  // res 是局部视图渲染的 HTML
```

### 3. 初始数据加载模式

```javascript
// 模式: Window.appInit 回调
Window.appInit = function () {
    Tools.CreateJs(Menu.siteUrl + 'assets/scripts/xxx.js', function () {
        ModuleName.init();
    });
};

// 在模块的 init() 中
init: function () {
    handleForm();           // 设置表单验证
    getPromotionList();     // 加载初始数据
    handlePromotion();      // 设置事件处理器
}
```

### 4. 表单序列化模式

```javascript
// 使用自定义 serializeObject 插件
var PromotionData = form.serializeObject();

// 扩展计算值
PromotionData.NotShowInList = $("#cb_NotShowInList").is(":checked");
PromotionData.IsSupportShare = $("#IsSupportShare").is(":checked");
```

---

## 安全模式

### XSS 防护（无 Anti-CSRF Token）

**注意:** 应用未使用 ASP.NET Core 内置的 anti-CSRF token。而是依赖:

1. **基于会话的认证** (`[CheckLogin]` 过滤器)
2. **基于权限的授权** (`[CheckPermission]` 过滤器)
3. **XSS 输入过滤** (BaseController 中的 HtmlSanitizer)
4. **富文本过滤** (自定义 `AnitXssForRichText` 方法)

```csharp
// 富文本 XSS 过滤
strArticle = CommonBLL.AnitXssForRichText(strArticle);
```

```javascript
// JavaScript 富文本 XSS 过滤
var content = window.filterXSSVal(editor.getSource());
```

---

## 总结

| 方面 | 使用的模式 |
|------|-----------|
| **View→JS 加载** | 通过 `@section scripts` 中的 `Tools.CreateJs()` 动态加载 |
| **数据传递 (C#→JS)** | 从 ViewBag 填充隐藏输入字段 |
| **数据传递 (JS→C#)** | AJAX POST 带 `encodeURIComponent(JSON.stringify())` |
| **表单提交** | AJAX POST 带 JSON 负载，无传统表单提交 |
| **验证** | 客户端 jQuery Validation，服务端 Data Annotations + XSS 过滤 |
| **URL 管理** | 从 WebConfig 填充的 `Menu` 全局对象 |
| **错误处理** | Controller 中 try-catch，JSON 响应 `{success, err}` |
| **列表渲染** | 通过 AJAX 返回局部视图，注入到容器 |
| **富文本** | XHEditor，使用 `filterXSS()` 进行 XSS 过滤 |
| **文件上传** | 自定义 cropper/uploadifive 组件 |
| **状态管理** | 隐藏字段 (ID, MallID, FlagId) 用于跟踪状态 |
