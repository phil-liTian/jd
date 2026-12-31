# MP后台开发规范

## 概述

MP后台(user.mp)是用户中心的管理后台，基于ASP.NET Core MVC + cshtml前后端不分离架构。
项目: `Mc.ClientUser.MP.WebSite.csproj`

## 目录结构

```
Mc.ClientUser.MP.WebSite/
├── Controllers/        # MVC控制器
├── Views/              # Razor视图
│   ├── Shared/         # 布局和共享组件
│   │   ├── _Layout.cshtml
│   │   └── CardVoucherSelectedList.cshtml
│   ├── _ViewImports.cshtml
│   ├── _ViewStart.cshtml
│   ├── Member/         # 会员管理(最大模块,71个文件)
│   ├── Bonus/          # 积分管理
│   ├── MallCard/       # 会员卡配置
│   ├── Consume/        # 消费管理
│   ├── BaseConfig/     # 基础配置
│   ├── Checkin/        # 签到管理
│   ├── Message/        # 短信管理
│   ├── Module/         # 可复用模块
│   └── ...             # 其他功能模块
├── wwwroot/
│   ├── assets/
│   │   ├── scripts/    # 页面JS(按功能目录)
│   │   ├── css/        # 样式文件
│   │   ├── img/        # 图片
│   │   └── plugins/    # 第三方插件
│   └── Templet/        # 导入模板文件
└── appsettings.json
```

## 新增功能开发流程

会员重新实施入口为`/MemberReimplementation/List`，复用研发工具独立`MemberReimplementation`授权。项目选择、三项操作预览、项目名/MallID精确输入、原因及勾选确认均须保留；提交/继续/取消使用POST和防伪令牌。MP仅保存持久化任务，执行由`ts-usercenter.service`周期完成，禁止在页面请求或未托管Task.Run中全量刷数据。详见`docs/member-reimplementation.md`。

### 1. 创建Controller

```csharp
namespace Mc.ClientUser.MP.WebSite.Controllers
{
    public class NewFeatureController : BaseController
    {
        [CheckLogin]
        public IActionResult List()
        {
            return View();
        }

        [HttpPost]
        [CheckLogin]
        public IActionResult ListView(int pageIndex, string keyword)
        {
            // 查询数据
            var business = new NewFeatureBusiness();
            var data = business.GetPageList(pageIndex, keyword);
            return PartialView(data);
        }

        [HttpPost]
        [CheckLogin]
        public JsonResult Save(NewFeatureModel model)
        {
            try
            {
                var business = new NewFeatureBusiness();
                business.Save(model);
                return JsonSuccess("保存成功");
            }
            catch (Exception ex)
            {
                return JsonError("保存失败: " + ex.Message);
            }
        }
    }
}
```

### 2. 创建Views

#### List.cshtml (主页面)

```html
@{
    ViewBag.Title = "功能名称列表";
}

<div class="page-content">
    <div class="portlet light">
        <div class="portlet-title">
            <div class="caption">功能名称列表</div>
        </div>
        <div class="portlet-body">
            <div class="form-inline margin-bottom-10">
                <input type="text" class="form-control" id="txtKeyword" placeholder="关键词">
                <button class="btn btn-primary" id="btnSearch">搜索</button>
            </div>
            <div id="list"></div>
        </div>
    </div>
</div>

@section scripts {
<script type="text/javascript">
    Window.appInit = function () {
        Tools.CreateJs(Menu.siteUrl + 'assets/scripts/newfeature/list.js', function () {
            List.init();
        });
    };
</script>
}
```

#### ListView.cshtml (列表PartialView)

```html
@model PagedListModel<ItemModel>

<table class="table table-striped table-bordered table-hover">
    <thead>
        <tr>
            <th>ID</th>
            <th>名称</th>
            <th>状态</th>
            <th>创建时间</th>
            <th>操作</th>
        </tr>
    </thead>
    <tbody>
        @foreach (var item in Model.Items)
        {
            <tr>
                <td>@item.Id</td>
                <td>@item.Name</td>
                <td>@(item.Status == 1 ? "启用" : "禁用")</td>
                <td>@item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")</td>
                <td>
                    <a href="javascript:;" onclick="List.edit(@item.Id)">编辑</a>
                    <a href="javascript:;" onclick="List.delete(@item.Id)">删除</a>
                </td>
            </tr>
        }
    </tbody>
</table>

@Html.Raw(Model.PagerHtml)
```

### 3. 创建JS文件

路径: `wwwroot/assets/scripts/newfeature/list.js`

```javascript
var List = function () {
    var pageContent = $('.page-content');

    var searchData = function (pageIndex) {
        var rqData = {
            pageIndex: pageIndex || 1,
            keyword: $('#txtKeyword').val()
        };

        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/NewFeature/ListView",
            success: function (res) {
                $('#list').html(res);
                App.unblockUI(pageContent);
            },
            error: function () {
                App.unblockUI(pageContent);
            }
        });
    };

    var edit = function (id) {
        window.location.href = "/NewFeature/Edit?id=" + id;
    };

    var deleteItem = function (id) {
        if (!confirm("确认删除?")) return;
        
        $.ajax({
            type: "POST",
            data: { id: id },
            url: "/NewFeature/Delete",
            success: function (res) {
                App.showTips(res.success ? "删除成功" : (res.msg || "删除失败"));
                if (res.success) searchData();
            }
        });
    };

    var handleForm = function () {
        $('#btnSearch').click(function () {
            searchData();
        });

        $('#txtKeyword').keypress(function (e) {
            if (e.which === 13) searchData();
        });
    };

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
        },
        edit: edit,
        delete: deleteItem
    };
}();
```

## 认证与权限

```csharp
// Controller方法必须标记[CheckLogin]
[CheckLogin]
public IActionResult List()

// 获取当前登录用户
var currentUser = IdentityContext.Current;
var userId = currentUser.UserId;
var mallId = currentUser.MallId;
```

## Business层

MP项目的Business在 `Mc.ClientUser.MP.Business` 项目中:

```csharp
public class NewFeatureBusiness
{
    public PagedResult<ItemModel> GetPageList(int pageIndex, string keyword)
    {
        var repo = RepositoryContainer.Resolve<NewFeatureRepo>();
        // 构建filter, 查询
    }
}
```

## 重要注意事项

支付宝升级失败列表每条符合条件的记录提供“人工跳过”。接口`POST /DevConfig/SkipFailedDetail`要求现有MP登录、`AliPayCardUpgrade`工具权限和防伪令牌，操作人由服务器身份取得；原因trim后1～500字符。仅当前模型2有效轮次、配置30、状态20/21/22且非步骤5，拒绝重推/统计批次、有效明细租约、待归集回执和回滚专用明细。弹窗说明本轮停止重推及整批后续可能切31；21/22须手动恢复。保存后刷新失败/已加载明细和日志/概览；详情用Razor编码展示人工历史及原错误，远端次数未知仍显示未知。主详情按任务配置准入预生成弹窗和令牌，失败行再检查批次与明细，避免批次归集后按钮没有可用弹窗。

研发配置账号管理入口为 `/DevConfigPermission/List`，仅 `DevConfig.AccountWhitelist` 配置管理员可访问。管理员由配置维护，页面只能给已有 MP 账号分配普通工具权限、修改权限或启停；不创建登录账号、不授予管理员角色、不修改 MP 权限。所有访问继续要求 MP 登录及 `DevConfig` 或 `AliPayMemberCardConfig` 权限。

`CheckDevConfigAttribute` 在登录（Order 10）和身份初始化（Order 11）后执行（Order 12），管理控制器设置 `AdminOnly`，工具控制器设置 `Tool`；`DevConfigController.Index` 展示当前账号可用工具，其余动作统一要求 `AliPayCardUpgrade`。新增研发工具必须登记业务工具目录并配置服务器校验，不能只隐藏前端按钮。授权写接口 POST + `ValidateAntiForgeryToken`，前端携带服务端防伪令牌。权限不做跨请求缓存，停用从下次请求生效。

支付宝升级准备阶段（`CardVersion=30`、`UpgradeStatus=11/12`）的后台模板ID展示、保存及回检使用专门项目模板查询；保存任一配置页成功后同步已有项目模板的领卡表单。表单同步失败需返回可重试错误，重新保存复用已创建模板。生效开卡模板仍按 `AliPayCRMConfig.CardVersion` 选择，准备新模板不提前切换3.0开卡入口。

开卡配置页仅展示相关模板区块：3.1 配置没有原有等级模板 ID 时不展示 3.0 区块；3.0 配置没有项目模板 ID 时，有服务端编辑准入的普通配置及升级准备阶段保留 3.1 手工填写入口；不符合准入时仍可隐藏空区块。已有旧模板在升级中及升级完成后继续展示并标注生效状态。3.1 配置缺项目模板时保留创建引导；无配置且无旧模板的新建页面标注“默认配置：3.1”，不表示已切换生效版本。

3.0 与 3.1 模板区块独立折叠，按已保存的 `CardVersion` 默认展开当前版本，其余版本默认收起；新建未保存配置默认展开 3.1 创建引导。收起时仍显示版本及生效状态。旧版编辑和保存操作自动展开 3.0 区块。

开卡配置页的原生地址按已保存的生效版本生成：3.0 使用正常默认等级模板，3.1 使用专门项目查询的唯一模板；缺少默认等级、对应模板或有效授权时提示补配置并禁用复制。商场 `AuthAppId` 和服务商 `ISVAppID` 取同一有效授权记录。两版均分别展示并复制来源 21（支付宝小程序）和 27（支付宝 NFC）的地址，共用同次授权查询结果。实施地址 `out_string` 为 `{MallID}$10004$支付宝会员卡${DataSource}` 四段格式；小程序接口的七段格式及 SPI 实际来源规则保持原有约定，详见 `docs/alipay/3.1/10-后台原生开卡地址.md`。

开卡配置页与卡详情配置页的新版通知均调用现有 `NotifyAliPayConfigAsync`（30秒专用RPC客户端），选择依据服务器保存的 `CardVersion` 与 `UpgradeStatus`。项目表单的 `fields.required/optional` 使用 JSON 字符串，协议组包规则见 `api-service-conventions.md`。

支付宝 3.1 图片由 MP 在选择背景图后并发调用现有 OP `ImageUploadAsync`，保存到现有 `AliPayCRMConfig` 的 `UploadedBackgroundImage*` / `UploadedLogoImage*` 字段。源 URL 必须来自当前环境猫酷图片服务，不能用支付宝图片 ID 替代源地址。预上传只写上传快照，`UnifiedBackgroundImage` 在模板同步成功后的正式配置保存中写入；保存前只使用服务器验证的快照。3.0 沿用原流程，升级执行状态禁止 MP 上传和保存。模板同步采用独立 30 秒 RPC 客户端。

1. **不要修改 `_Layout.cshtml`**，除非是全局性变更
2. 所有列表页遵循 **List + ListView** 双文件模式
3. JS文件使用 **Revealing Module Pattern**
4. 分页通过 `window.searchData = searchData` 暴露回调
5. 新增页面JS通过 `Tools.CreateJs()` 动态加载
6. **不引入新的前端框架**(如Vue/React)，保持jQuery一致性
7. 静态资源(CSS/JS插件)优先使用CDN(`SiteDomain_MPStatic`)
8. 表单验证使用jQuery Validate
9. 文件上传新功能使用Dropzone.js
10. 下拉框选择使用Select2

3.1 项目模板 ID 使用独立 POST `DoEditAlipayProjectTemplateID`，沿用 3.0 编辑、保存本地关联、刷新交互；要求登录、`AliPayMemberCardConfigEdit`、商场权限及防伪令牌。正常 30/31 配置允许更换已有 ID，准备 10/11/12 必须当前模型2有效轮次且目标未锁定；更换后 12 原子退11。执行、回滚或未释放控制租约的已完成任务禁止编辑。该入口不调用配置保存通知、图片、模板或表单接口，不切版本或迁移旧卡；检查配置与开始升级共享控制租约。共享卡面及表单仍按现有配置保存推送，由集团统一维护。

旧 `DoEditAlipayTemplateID` 只处理本商场正常等级对应的AliPay 3.0映射（兼容缺版本/0），读取与最终更新均限定真实记录等级、渠道、版本及未删除状态；项目31映射不得通过旧等级入口修改。
