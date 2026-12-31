# 高阶地图-公共设施与服务位置改造 设计文档

**日期**：2026-06-27  
**功能入口**：`/ServiceModule/ServiceItemEidt?id=xxx&mallID=xxx`  
**分支**：master_wulefu

---

## 背景

高阶版地图通过 `MallConfig.ProductModuleList` 中写入一条 `ModuleCode = "AdvancedMap"` 的记录来标识（与 ThirdMap、BaseNavigate2.0 存储方式一致）。切换为高阶版后，公共设施与服务的位置信息需重新维护，并增加"编号"字段；同时公共设施列表页新增"同步落位至地图"按钮。

MongoDB `ProductModule` 集合需人工插入：
```json
{
  "ModuleCode": "AdvancedMap",
  "VersionName": "高阶版",
  "ModuleName": "高阶地图",
  "ParentID": <地图父模块的ID>
}
```

---

## 权限点

| 权限点名称 | 枚举值 | SiteID |
|---|---|---|
| 高阶地图配置 | `AdvancedMapConfig` | 2 |

---

## 数据层

### `Location` 实体新增字段

文件：`Mc.Content.Entity\ServiceModule.cs`

```csharp
public class Location
{
    public string FrontTitle { get; set; }
    public int? BlockID { get; set; }
    public int? FloorID { get; set; } = 0;
    public int SetType { get; set; } = 0;   // 0=公共设施, 1=店铺
    public string Facility { get; set; }    // 公共设施 ClassID
    public long? ShopID { get; set; }
    public string FacilityNo { get; set; }  // 新增：公共设施编号（高阶版）
}
```

MongoDB 无需迁移，旧文档 `FacilityNo` 读出为 null，完全兼容。

---

## Controller 层

文件：`Mc.Content.MP.ClientApp.WebSite\Controllers\ServiceModuleController.cs`

### `ServiceItemEidt` Action 新增高阶版判断

在现有街区查询（`#region 查询街区`）之前插入：

```csharp
// 判断是否高阶版
var mallConfig = await new SPMallConfigRepo().GetByMallId(mallID);
model.IsAdvancedMap = mallConfig?.ProductModuleList?
    .Any(x => x.ModuleCode == "AdvancedMap") == true;
```

`SPMallConfigRepo` 已存在于 `Mc.Content.MP.Repository`，`GetByMallId` 方法直接复用。

### 新增 `SyncToAdvancedMap` 空壳 Action

```csharp
[HttpPost]
[CheckPermission(PermissionList.AdvancedMapConfig)]
public async Task<JsonResult> SyncToAdvancedMap(long mallID)
{
    // TODO: 接入高阶地图同步接口
    return Json(new { success = false, mess = "接口待接入" });
}
```

---

## Model 层

文件：`Mc.Content.MP.ClientApp.WebSite\Models\ServiceModuleModel.cs`

`ServiceModuleModel` 新增属性：

```csharp
public bool IsAdvancedMap { get; set; } = false;
```

构造函数中同步初始化：

```csharp
IsAdvancedMap = false;
```

---

## 权限枚举

文件：`Mc.Content.MP.ClientApp.WebSite\Util\PermissionList.cs`

在 `#region 服务管理` 末尾追加：

```csharp
/// <summary>
/// 高阶地图配置
/// </summary>
AdvancedMapConfig,
```

---

## View 层

### `ServiceItemEidt.cshtml`

文件：`Mc.Content.MP.ClientApp.WebSite\Views\ServiceModule\ServiceItemEidt.cshtml`

在现有 `hidIsUseBlockMap` 下方新增一行：

```html
<input type="hidden" id="hidIsAdvancedMap" value="@(Model.IsAdvancedMap ? 1 : 0)" />
```

---

## JS 层

文件：`Mc.Content.MP.ClientApp.WebSite\wwwroot\assets\scripts\serviceModule\moduleedit.js`

### 行为规则

- 非高阶版：现有逻辑完全不变
- 高阶版：
  - **回显**：`LocationList` 历史数据不渲染（传空数组），DB 原始数据不删除
  - **每行末尾**：追加"编号"文本框（class: `facilityNo`）
  - **保存**：采集 `FacilityNo` 并提交

### `initPhoto` 中添加位置行模板末尾（`shopCommon` 拼接之后、`icon-remove` 之前）

```javascript
var isAdvancedMap = $("#hidIsAdvancedMap").val() == "1";

// 在 shopCommon 末尾追加编号框（高阶版）
if (isAdvancedMap) {
    baseMapTem += '<input type="text" class="form-control facilityNo" ' +
        'style="width:100px; margin-left:4px;" placeholder="编号" />';
}
baseMapTem += '<i class="icon-remove map-remove" style="display:none;"></i></div>';
```

### `initEdit` 入口处

```javascript
var isAdvancedMap = $("#hidIsAdvancedMap").val() == "1";
if (isAdvancedMap) {
    locationArr = []; // 高阶版不回显历史位置数据
}
```

回显每行末尾（`shopCommon` 之后、`icon-remove` 之前）：

```javascript
if (isAdvancedMap) {
    baseMapTem += '<input type="text" class="form-control facilityNo" ' +
        'style="width:100px; margin-left:4px;" placeholder="编号" ' +
        'value="' + (itemValue.FacilityNo || '') + '" />';
}
```

### `saveCommValue` 采集编号

```javascript
var locationListItem = {
    BlockID: 0,
    FrontTitle: $(item).find('.mapTitle').val(),
    FloorID: $(item).find('#selLouCeng').val(),
    SetType: $(item).find('#selCommon').val() == "1" ? "1" : "0",
    Facility: $(item).find('#selShopCommon').val(),
    ShopID: 0,
    FacilityNo: isAdvancedMap ? $(item).find('.facilityNo').val() : ""
};
```

---

## 列表页

文件：`Mc.Content.MP.ClientApp.WebSite\Views\ServiceModule\ServiceModuleList.cshtml`

### 按钮（每行操作区，有权限才显示）

```html
@if (CheckLoginUtil.IsHasPermission(PermissionList.AdvancedMapConfig))
{
    <a class="btn btn-xs blue btn-sync-map" href="javascript:;"
       data-id="@item.ID" data-mallid="@item.MallID">
        <i class="icon-map-marker"></i>&nbsp;同步落位至地图
    </a>
}
```

### JS（列表页脚本）

```javascript
$(document).on('click', '.btn-sync-map', function () {
    var mallID = $(this).data('mallid');
    App.confirm('请确保落位已录入对应公共设施', function () {
        $.post('/ServiceModule/SyncToAdvancedMap', { mallID: mallID }, function (res) {
            App.showTips(res.mess || (res.success ? '同步成功' : '同步失败'));
        });
    });
});
```

---

## 改动文件汇总

| 文件 | 改动内容 |
|---|---|
| `Mc.Content.Entity\ServiceModule.cs` | `Location` 新增 `FacilityNo` 字段 |
| `Models\ServiceModuleModel.cs` | 新增 `IsAdvancedMap` 属性 |
| `Util\PermissionList.cs` | 新增 `AdvancedMapConfig` 枚举值 |
| `Controllers\ServiceModuleController.cs` | `ServiceItemEidt` 加高阶版判断；新增 `SyncToAdvancedMap` 空壳 |
| `Views\ServiceModule\ServiceItemEidt.cshtml` | 新增 `hidIsAdvancedMap` hidden input |
| `wwwroot\assets\scripts\serviceModule\moduleedit.js` | 添加/回显/保存各加编号逻辑 |
| `Views\ServiceModule\ServiceModuleList.cshtml` | 新增"同步落位至地图"按钮 + JS |

---

## 待办（后续接入）

- `SyncToAdvancedMap` 接口逻辑：收到高阶地图接口文档后补全，将公共设施与编号关联关系推送至高阶地图系统
