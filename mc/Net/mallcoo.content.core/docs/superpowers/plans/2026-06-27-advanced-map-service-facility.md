# 高阶地图-公共设施与服务位置改造 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 编辑页在高阶地图模式下位置区块新增"编号"文本框，回显时清空历史位置展示，保存时带入编号；公共设施列表页新增"同步落位至地图"按钮（带权限控制）。

**Architecture:** 在 `Location` 实体加 `FacilityNo` 字段；Controller 读 `MallConfig.ProductModuleList` 判断是否高阶版并传给 View；JS 根据 `hidIsAdvancedMap` 值控制添加/回显/保存三处行为。

**Tech Stack:** .NET 6 / ASP.NET Core MVC、MongoDB（`[BsonIgnoreExtraElements]` 兼容旧文档）、jQuery / select2

## Global Constraints

- MongoDB 实体类必须标注 `[BsonIgnoreExtraElements]`，新增可空字段无需数据迁移
- 权限检查统一使用 `[CheckPermission(PermissionList.Xxx)]` 特性
- JS 文件路径：`wwwroot/assets/scripts/serviceModule/moduleedit.js`，修改后需更新版本号查询串（view 中 `?v=`）
- 所有 C# 改动在 `master_wulefu` 分支提交

---

### Task 1：实体层 — `Location` 新增 `FacilityNo` 字段

**Files:**
- Modify: `Mc.Content.Entity\ServiceModule.cs:150`

**Interfaces:**
- Produces: `Location.FacilityNo` (string, nullable) — Task 4（Controller）、Task 5（JS 保存）依赖此字段名

- [ ] **Step 1：在 `Location` 类 `ShopID` 字段后插入新字段**

  文件：`Mc.Content.Entity\ServiceModule.cs`，当前第 150 行为：
  ```csharp
  public long? ShopID { get; set; }
  ```
  在其后（第 151 行，即 `}` 之前）插入：
  ```csharp
  /// <summary>
  /// 公共设施编号（高阶版）
  /// </summary>
  public string FacilityNo { get; set; }
  ```
  修改后 `Location` 末尾：
  ```csharp
      public long? ShopID { get; set; }
      /// <summary>
      /// 公共设施编号（高阶版）
      /// </summary>
      public string FacilityNo { get; set; }
  }
  ```

- [ ] **Step 2：验证编译通过**

  ```powershell
  dotnet build Mc.Content.Entity\Mc.Content.Entity.csproj
  ```
  期望：`Build succeeded`，0 errors

- [ ] **Step 3：提交**

  ```powershell
  git add Mc.Content.Entity\ServiceModule.cs
  git commit -m "feat: add FacilityNo field to Location entity"
  ```

---

### Task 2：权限枚举 — 新增 `AdvancedMapConfig`

**Files:**
- Modify: `Mc.Content.MP.ClientApp.WebSite\Util\PermissionList.cs:96-97`

**Interfaces:**
- Produces: `PermissionList.AdvancedMapConfig` — Task 4（Controller）、Task 6（列表页）依赖此枚举值

- [ ] **Step 1：在 `ServiceModuleAddPhoto` 之后、`#endregion` 之前插入新权限点**

  文件：`Mc.Content.MP.ClientApp.WebSite\Util\PermissionList.cs`，当前第 96–97 行：
  ```csharp
  ServiceModuleAddPhoto,
  #endregion
  ```
  改为：
  ```csharp
  ServiceModuleAddPhoto,
  /// <summary>
  /// 高阶地图配置
  /// </summary>
  AdvancedMapConfig,
  #endregion
  ```

- [ ] **Step 2：验证编译通过**

  ```powershell
  dotnet build Mc.Content.MP.ClientApp.WebSite\Mc.Content.MP.ClientApp.WebSite.csproj
  ```
  期望：`Build succeeded`，0 errors

- [ ] **Step 3：提交**

  ```powershell
  git add Mc.Content.MP.ClientApp.WebSite\Util\PermissionList.cs
  git commit -m "feat: add AdvancedMapConfig permission"
  ```

---

### Task 3：Model 层 — `ServiceModuleModel` 新增 `IsAdvancedMap`

**Files:**
- Modify: `Mc.Content.MP.ClientApp.WebSite\Models\ServiceModuleModel.cs:22,45`

**Interfaces:**
- Produces: `ServiceModuleModel.IsAdvancedMap` (bool) — Task 4（Controller 赋值）、Task 5（View 读取）依赖

- [ ] **Step 1：在 `IsUseBlockMap` 属性后插入 `IsAdvancedMap` 属性**

  文件：`Models\ServiceModuleModel.cs`，当前第 22 行：
  ```csharp
  public bool IsUseBlockMap { get; set; } = false;
  ```
  在其后插入：
  ```csharp
  /// <summary>
  /// 是否高阶版地图
  /// </summary>
  public bool IsAdvancedMap { get; set; } = false;
  ```

- [ ] **Step 2：在构造函数 `IsUseBlockMap = false;`（第 45 行）后插入初始化**

  当前：
  ```csharp
  IsUseBlockMap = false;
  BlockItems = new List<MallBlockItem>();
  ```
  改为：
  ```csharp
  IsUseBlockMap = false;
  IsAdvancedMap = false;
  BlockItems = new List<MallBlockItem>();
  ```

- [ ] **Step 3：验证编译通过**

  ```powershell
  dotnet build Mc.Content.MP.ClientApp.WebSite\Mc.Content.MP.ClientApp.WebSite.csproj
  ```
  期望：`Build succeeded`，0 errors

- [ ] **Step 4：提交**

  ```powershell
  git add Mc.Content.MP.ClientApp.WebSite\Models\ServiceModuleModel.cs
  git commit -m "feat: add IsAdvancedMap to ServiceModuleModel"
  ```

---

### Task 4：Controller 层 — 高阶版判断 + 空壳同步接口

**Files:**
- Modify: `Mc.Content.MP.ClientApp.WebSite\Controllers\ServiceModuleController.cs:87-229,444`

**Interfaces:**
- Consumes: `ServiceModuleModel.IsAdvancedMap`（Task 3）、`PermissionList.AdvancedMapConfig`（Task 2）、`SPMallConfigRepo.GetByMallId(long)`（已存在于 `Mc.Content.MP.Repository`）
- Produces: `ServiceItemEidt` 向 View 传 `model.IsAdvancedMap`；新增 `POST /ServiceModule/SyncToAdvancedMap`

- [ ] **Step 1：在 `ServiceItemEidt` 的 `var model = new ServiceModuleModel();` 之后、`#region 查询街区` 之前插入高阶版判断**

  文件：`Controllers\ServiceModuleController.cs`，当前第 89–112 行片段：
  ```csharp
  var model = new ServiceModuleModel();
  if (id.HasValue)//编辑
  {
      model.ServiceModuleVM = await ServiceModuleBusiness.GetAsync(id.Value);
  }
  /*#region 查询商场配置
  ...
  #endregion*/

  #region 查询街区
  ```
  在 `/*#region 查询商场配置` 注释块之后（即第 111 行空行处）、`#region 查询街区` 之前插入：
  ```csharp
  #region 判断是否高阶版地图
  try
  {
      var mallConfig = await new SPMallConfigRepo().GetByMallId(mallID);
      model.IsAdvancedMap = mallConfig?.ProductModuleList?
          .Any(x => x.ModuleCode == "AdvancedMap") == true;
  }
  catch
  {
  }
  #endregion
  ```

- [ ] **Step 2：确认 using / namespace 中已引用 `Mc.Content.MP.Repository`**

  文件顶部已有：
  ```csharp
  using Mc.Content.MP.Repository;
  ```
  若无则添加。`SPMallConfigRepo` 在该命名空间下，无需额外 NuGet 引用。

- [ ] **Step 3：在 `#region add`（第 374 行）之前、`#endregion`（第 372 行）之后添加 `SyncToAdvancedMap` action**

  在现有 `#region 基础服务模块` 的 `#endregion`（第 372 行）之后、`#region add` 之前插入：
  ```csharp
  /// <summary>
  /// 同步落位至高阶地图（空壳，待接入）
  /// </summary>
  [HttpPost]
  [CheckPermission(PermissionList.AdvancedMapConfig)]
  public async Task<JsonResult> SyncToAdvancedMap(long mallID)
  {
      // TODO: 接入高阶地图同步接口
      return Json(new { success = false, mess = "接口待接入" });
  }
  ```

- [ ] **Step 4：验证编译通过**

  ```powershell
  dotnet build Mc.Content.MP.ClientApp.WebSite\Mc.Content.MP.ClientApp.WebSite.csproj
  ```
  期望：`Build succeeded`，0 errors

- [ ] **Step 5：提交**

  ```powershell
  git add Mc.Content.MP.ClientApp.WebSite\Controllers\ServiceModuleController.cs
  git commit -m "feat: detect AdvancedMap in ServiceItemEidt, add SyncToAdvancedMap stub"
  ```

---

### Task 5：View + JS — 编辑页编号字段

**Files:**
- Modify: `Mc.Content.MP.ClientApp.WebSite\Views\ServiceModule\ServiceItemEidt.cshtml:28`
- Modify: `Mc.Content.MP.ClientApp.WebSite\wwwroot\assets\scripts\serviceModule\moduleedit.js:143,172,461,494,403`

**Interfaces:**
- Consumes: `ServiceModuleModel.IsAdvancedMap`（Task 3）、`Location.FacilityNo`（Task 1）
- Produces: 保存时 `postData.LocationList[i].FacilityNo` 提交到后端

#### View 改动

- [ ] **Step 1：在 `hidIsUseBlockMap`（第 28 行）后插入 `hidIsAdvancedMap`**

  文件：`Views\ServiceModule\ServiceItemEidt.cshtml`，当前第 28 行：
  ```html
  <input type="hidden" id="hidIsUseBlockMap" value="@(Model.IsUseBlockMap?1:0)" />
  ```
  在其后插入：
  ```html
  <input type="hidden" id="hidIsAdvancedMap" value="@(Model.IsAdvancedMap?1:0)" />
  ```

#### JS 改动

- [ ] **Step 2：在 `initPhoto` 中的添加位置行模板里加编号框**

  文件：`moduleedit.js`，当前第 170–173 行：
  ```javascript
  var shopCommon = '<label><select name="" id="selShopCommon" class="shopcommon selLocationC" style="width:150px;">';
  shopCommon += '<option value="">请选择</option>';
  shopCommon += '</select></label><i class="icon-remove map-remove" style="display:none;"></i></div>';
  baseMapTem += shopCommon;
  ```
  改为：
  ```javascript
  var shopCommon = '<label><select name="" id="selShopCommon" class="shopcommon selLocationC" style="width:150px;">';
  shopCommon += '<option value="">请选择</option>';
  shopCommon += '</select></label>';
  baseMapTem += shopCommon;
  var isAdvancedMap = $("#hidIsAdvancedMap").val() == "1";
  if (isAdvancedMap) {
      baseMapTem += '<input type="text" class="form-control facilityNo" style="width:100px; margin-left:4px;" placeholder="编号" />';
  }
  baseMapTem += '<i class="icon-remove map-remove" style="display:none;"></i></div>';
  ```

- [ ] **Step 3：在 `initEdit` 入口处加高阶版清空回显逻辑**

  文件：`moduleedit.js`，当前第 461–466 行：
  ```javascript
  var initEdit = function (locationArr) {
      if ($("#hidId").val() == "0") {
          return;
      }
      var isShowJieQu = $("#hidIsUseBlockMap").val() == "1" ? true : false;
      var baseMapTem = '';
  ```
  改为：
  ```javascript
  var initEdit = function (locationArr) {
      if ($("#hidId").val() == "0") {
          return;
      }
      var isAdvancedMap = $("#hidIsAdvancedMap").val() == "1";
      if (isAdvancedMap) {
          locationArr = []; // 高阶版不回显历史位置数据，但DB数据不删除
      }
      var isShowJieQu = $("#hidIsUseBlockMap").val() == "1" ? true : false;
      var baseMapTem = '';
  ```

- [ ] **Step 4：在 `initEdit` 的回显行模板里加编号框**

  当前第 492–495 行：
  ```javascript
  var shopCommon = '<label><select name="" id="selShopCommon" class="shopcommon selLocationC" style="width:150px;">';
  shopCommon += editCommon(itemValue.SetType,itemValue.Facility);
  shopCommon += '</select></label><i class="icon-remove map-remove" style="display:none;"></i></div>';
  baseMapTem += shopCommon;
  ```
  改为：
  ```javascript
  var shopCommon = '<label><select name="" id="selShopCommon" class="shopcommon selLocationC" style="width:150px;">';
  shopCommon += editCommon(itemValue.SetType,itemValue.Facility);
  shopCommon += '</select></label>';
  baseMapTem += shopCommon;
  if (isAdvancedMap) {
      baseMapTem += '<input type="text" class="form-control facilityNo" style="width:100px; margin-left:4px;" placeholder="编号" value="' + (itemValue.FacilityNo || '') + '" />';
  }
  baseMapTem += '<i class="icon-remove map-remove" style="display:none;"></i></div>';
  ```

- [ ] **Step 5：在 `saveCommValue` 的 `locationListItem` 构造中加 `FacilityNo`**

  当前第 403–411 行：
  ```javascript
  var locationListItem = {
      BlockID:0,
      FrontTitle: $(item).find('.mapTitle').val(),
      FloorID: $(item).find('#selLouCeng').val(),
      SetType: $(item).find('#selCommon').val() == "1"?"1":"0",
      Facility: $(item).find('#selShopCommon').val(),
      ShopID:0
  };
  ```
  改为（注意 `isAdvancedMap` 需在 `saveCommValue` 函数顶部声明）：

  首先在 `saveCommValue` 函数开头（`var postData = {};` 之后）加：
  ```javascript
  var isAdvancedMap = $("#hidIsAdvancedMap").val() == "1";
  ```

  然后 `locationListItem` 改为：
  ```javascript
  var locationListItem = {
      BlockID:0,
      FrontTitle: $(item).find('.mapTitle').val(),
      FloorID: $(item).find('#selLouCeng').val(),
      SetType: $(item).find('#selCommon').val() == "1"?"1":"0",
      Facility: $(item).find('#selShopCommon').val(),
      ShopID:0,
      FacilityNo: isAdvancedMap ? $(item).find('.facilityNo').val() : ""
  };
  ```

- [ ] **Step 6：更新 view 中 JS 版本号，避免浏览器缓存**

  文件：`Views\ServiceModule\ServiceItemEidt.cshtml`，找到：
  ```javascript
  Tools.CreateJs(Menu.siteUrl + 'assets/scripts/serviceModule/moduleedit.js?v= 1.0', function () {
  ```
  改为：
  ```javascript
  Tools.CreateJs(Menu.siteUrl + 'assets/scripts/serviceModule/moduleedit.js?v=1.1', function () {
  ```

- [ ] **Step 7：验证编译通过**

  ```powershell
  dotnet build Mc.Content.MP.ClientApp.WebSite\Mc.Content.MP.ClientApp.WebSite.csproj
  ```
  期望：`Build succeeded`，0 errors

- [ ] **Step 8：提交**

  ```powershell
  git add Mc.Content.MP.ClientApp.WebSite\Views\ServiceModule\ServiceItemEidt.cshtml
  git add Mc.Content.MP.ClientApp.WebSite\wwwroot\assets\scripts\serviceModule\moduleedit.js
  git commit -m "feat: add FacilityNo input in edit page for advanced map mode"
  ```

---

### Task 6：列表页 — "同步落位至地图"按钮

**Files:**
- Modify: `Mc.Content.MP.ClientApp.WebSite\Views\ServiceModule\ServiceModuleList.cshtml:169-173`

**Interfaces:**
- Consumes: `PermissionList.AdvancedMapConfig`（Task 2）、`POST /ServiceModule/SyncToAdvancedMap`（Task 4）

- [ ] **Step 1：在编辑/删除按钮之后追加同步按钮**

  文件：`Views\ServiceModule\ServiceModuleList.cshtml`，当前第 169–173 行：
  ```html
  @if (Model.IsAdmin || (ViewBag.mallID != 45 && CheckLoginUtil.IsHasPermission(PermissionList.ServiceModuleEdit)))
  {
      <a data-href="@Url.Action("ServiceItemEidt", "ServiceModule", new { id = item.ID, mallID = item.MallID })" class="btn default btn-xs purple"><i class="icon-edit"></i>编辑</a>
      <a class="index-nav-delete btn btn-xs red" href="javascript:;" onclick="List.changeStatus(@item.ID, -1,'@item.Title',@((int)item.Status))"><i class="icon-remove"></i>&nbsp;删除</a>
  }
  ```
  改为：
  ```html
  @if (Model.IsAdmin || (ViewBag.mallID != 45 && CheckLoginUtil.IsHasPermission(PermissionList.ServiceModuleEdit)))
  {
      <a data-href="@Url.Action("ServiceItemEidt", "ServiceModule", new { id = item.ID, mallID = item.MallID })" class="btn default btn-xs purple"><i class="icon-edit"></i>编辑</a>
      <a class="index-nav-delete btn btn-xs red" href="javascript:;" onclick="List.changeStatus(@item.ID, -1,'@item.Title',@((int)item.Status))"><i class="icon-remove"></i>&nbsp;删除</a>
  }
  @if (CheckLoginUtil.IsHasPermission(PermissionList.AdvancedMapConfig))
  {
      <a class="btn btn-xs blue btn-sync-map" href="javascript:;" data-id="@item.ID" data-mallid="@item.MallID"><i class="icon-map-marker"></i>&nbsp;同步落位至地图</a>
  }
  ```

- [ ] **Step 2：在列表页 scripts section 中添加同步按钮点击事件**

  在列表页 `@section scripts` 内现有 JS 末尾追加：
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

- [ ] **Step 3：验证编译通过**

  ```powershell
  dotnet build Mc.Content.MP.ClientApp.WebSite\Mc.Content.MP.ClientApp.WebSite.csproj
  ```
  期望：`Build succeeded`，0 errors

- [ ] **Step 4：提交**

  ```powershell
  git add Mc.Content.MP.ClientApp.WebSite\Views\ServiceModule\ServiceModuleList.cshtml
  git commit -m "feat: add sync-to-map button in service module list"
  ```
